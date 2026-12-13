// SPDX-License-Identifier: GPL-2.0-only
using System.Buffers.Binary;
using System.IO;
using System.Reflection.PortableExecutable;

namespace AmericasLauncher.Services;

/// <summary>Read a runner's Direct3D SDK version without loading it or copying the executable into memory.</summary>
internal static class AgilityVersion
{
    public static int? Read(string path)
    {
        try
        {
            using var file = File.OpenRead(path);
            return Read(file);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or BadImageFormatException
                                  or ArgumentException or OverflowException or NotSupportedException)
        {
            return null;
        }
    }

    private static int? Read(Stream file)
    {
        var headers = new PEHeaders(file);
        if (headers.PEHeader is not { Magic: PEMagic.PE32Plus } pe) return null;
        var exports = pe.ExportTableDirectory;
        if (exports.RelativeVirtualAddress <= 0 || exports.Size < 40) return null;

        // An RVA can be in virtual padding without corresponding bytes on disk. Require
        // the whole field to fit in the same file-backed section, including the terminator.
        bool TryRead(long rva, Span<byte> destination)
        {
            if (rva is <= 0 or > int.MaxValue) return false;
            var index = headers.GetContainingSectionIndex((int)rva);
            if (index < 0) return false;
            var section = headers.SectionHeaders[index];
            var offset = rva - section.VirtualAddress;
            if (section.PointerToRawData <= 0 || offset < 0 ||
                offset + destination.Length > Math.Min(section.VirtualSize, section.SizeOfRawData)) return false;
            var position = section.PointerToRawData + offset;
            if (position + destination.Length > file.Length) return false;
            file.Position = position;
            file.ReadExactly(destination);
            return true;
        }

        static int Int32(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadInt32LittleEndian(bytes);
        Span<byte> directory = stackalloc byte[40];
        if (!TryRead(exports.RelativeVirtualAddress, directory)) return null;
        int functionCount = Int32(directory[20..]), nameCount = Int32(directory[24..]);
        int functions = Int32(directory[28..]), names = Int32(directory[32..]), ordinals = Int32(directory[36..]);
        if (nameCount is <= 0 or > 65536 || functionCount <= 0 ||
            functions <= 0 || names <= 0 || ordinals <= 0) return null;

        ReadOnlySpan<byte> expected = "D3D12SDKVersion\0"u8;
        Span<byte> name = stackalloc byte[expected.Length];
        Span<byte> field = stackalloc byte[4];
        for (var i = 0; i < nameCount; i++)
        {
            if (!TryRead(names + 4L * i, field)) return null;
            if (!TryRead(Int32(field), name) || !name.SequenceEqual(expected)) continue;
            if (!TryRead(ordinals + 2L * i, field[..2])) return null;
            var ordinal = BinaryPrimitives.ReadUInt16LittleEndian(field);
            if (ordinal >= functionCount || !TryRead(functions + 4L * ordinal, field)) return null;
            var address = Int32(field);
            // An address inside the export directory is a forwarder string, not a version.
            if (address >= exports.RelativeVirtualAddress && address < (long)exports.RelativeVirtualAddress + exports.Size)
                return null;
            if (TryRead(address, field) && Int32(field) > 0) return Int32(field);
            return null;
        }
        return null;
    }
}
