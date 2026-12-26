// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Reads which components a runner's scripts/get-runtimes.ps1 can download and runs it for Build and Runtime.
/// The script refuses the whole request when one name is unknown to it, so the names are checked before it runs.
/// </summary>
public static class RuntimeScript
{
    /// <summary>The components that <paramref name="script"/> (its text) does not define, in the order asked for.</summary>
    public static string[] Unknown(string script, IEnumerable<string> components) => components.Where(c => !Regex.IsMatch(
        script, @"(?m)^\s*" + Regex.Escape(c) + @"\s*=\s*@\{")).ToArray();

    internal static async Task<bool> RunAsync(string script, string workingDirectory, string destination,
        string[] components, Action<string> log, CancellationToken ct)
    {
        if (!File.Exists(script))
        {
            log($"[!!] Runtime script not found: {script}");
            return false;
        }

        log($"=== Runtime: {string.Join(", ", components)} into {destination} ===");

#if AVALONIA
        try
        {
            await VodkaRuntimeDownload.DownloadAsync(script, components, destination, log, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log($"[!!] The runtime download did not finish: {ex.Message}");
            return false;
        }
#else
        // -Command gives a real PowerShell array for -Components ('A','B'); -File does not split values.
        static string Quote(string value) => "'" + value.Replace("'", "''") + "'";
        var names = string.Join(",", components.Select(Quote));
        var command = $"& {Quote(script)} -Destination {Quote(destination)} -Components {names}";
        var args = $"-NoProfile -ExecutionPolicy Bypass -Command \"{command}\"";

        // Windows' curl (schannel) fails on PCs that cannot reach the certificate revocation servers
        // ("the revocation function was unable to check revocation"). Approved for these downloads only:
        // revocation checking is off for this one curl run, via a config file in CURL_HOME. The script
        // still checks the SHA-256 of each file or release archive before installing it.
        var curlHome = Path.Combine(Path.GetTempPath(), "AmericasLauncher-curl");
        Directory.CreateDirectory(curlHome);
        await File.WriteAllTextAsync(Path.Combine(curlHome, "_curlrc"), "ssl-no-revoke\n", ct);
        // PSModulePath is removed: one inherited from PowerShell 7 (a pwsh or VS Code terminal) lists PS7's module
        // folders first, and Windows PowerShell 5.1 then cannot find Get-FileHash, which the script uses to check
        // every file. Without it, powershell.exe uses its own default module folders.
        var env = new Dictionary<string, string?> { ["CURL_HOME"] = curlHome, ["PSModulePath"] = null };

        var code = await ProcessRunner.RunAsync("powershell.exe", args, workingDirectory, log, ct, env);
        if (code != 0)
        {
            log($"[!!] The runtime download did not finish (exit code {code}). Check the messages above.");
            return false;
        }
#endif

        if (components.Contains("Shaders"))
        {
            // RDNA reads the pack directly from this folder. A GPU-specific subfolder alone is insufficient.
            var pack = new DirectoryInfo(Path.Combine(destination, "shader-replace"));
            var hasShaders = pack.Exists && pack.EnumerateFiles("*.dxil").Any(file => file.Length > 0);
            if (!hasShaders)
            {
                log($"[!!] Expected at least one non-empty .dxil file in {pack.FullName}. Run Shader Replace again.");
                return false;
            }
        }

        return true;
    }
}
