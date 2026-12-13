#!/usr/bin/env python3
"""Draws AmericasIcons.ttf: the launcher's own line icons, at the code points the Windows build takes from
Segoe Fluent Icons (which Linux does not have and which may not be redistributed). Needs only Python.

    python3 make_icons.py        # writes AmericasIcons.ttf beside this file
"""
import math, os, struct

W = 1.35   # stroke width on the 20 x 20 design grid


def disc(cx, cy, r, n=16):
    return [(cx + r * math.cos(2 * math.pi * i / n), cy + r * math.sin(2 * math.pi * i / n)) for i in range(n)]


def line(*pts, w=W):
    """A polyline with round ends: one quad per segment and a disc per point (overlaps fill as one shape)."""
    out = [disc(x, y, w / 2, 12) for x, y in pts]
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        length = math.hypot(x1 - x0, y1 - y0) or 1
        nx, ny = -(y1 - y0) / length * w / 2, (x1 - x0) / length * w / 2
        out.append([(x0 + nx, y0 + ny), (x1 + nx, y1 + ny), (x1 - nx, y1 - ny), (x0 - nx, y0 - ny)])
    return out


def closed(*pts, w=W):
    return line(*pts, pts[0], w=w)


def arc(cx, cy, r, a0, a1, w=W):
    """Angles in degrees, clockwise from the right (y grows downward)."""
    n = max(4, int(abs(a1 - a0) / 12))
    return line(*[(cx + r * math.cos(math.radians(a0 + (a1 - a0) * i / n)),
                   cy + r * math.sin(math.radians(a0 + (a1 - a0) * i / n))) for i in range(n + 1)], w=w)


def circle(cx, cy, r, w=W):
    return arc(cx, cy, r, 0, 360, w)


def rect(x, y, w_, h, r=1.5):
    pts = []
    for cx, cy, a in ((x + w_ - r, y + r, 270), (x + w_ - r, y + h - r, 0), (x + r, y + h - r, 90), (x + r, y + r, 180)):
        pts += [(cx + r * math.cos(math.radians(a + i * 30)), cy + r * math.sin(math.radians(a + i * 30))) for i in range(4)]
    return closed(*pts)


def fill(*pts):
    return [list(pts)]


def dot(cx, cy, r=1.1):
    return [disc(cx, cy, r, 12)]


def star(cx=10, cy=10.5, outer=8, inner=3.6):
    return [(cx + (outer if i % 2 == 0 else inner) * math.cos(math.radians(-90 + 36 * i)),
             cy + (outer if i % 2 == 0 else inner) * math.sin(math.radians(-90 + 36 * i))) for i in range(10)]


def gear():
    out = circle(10, 10, 2.6) + circle(10, 10, 6)
    for i in range(8):
        a = math.radians(45 * i + 22.5)
        out += line((10 + 6 * math.cos(a), 10 + 6 * math.sin(a)), (10 + 8 * math.cos(a), 10 + 8 * math.sin(a)), w=2.4)
    return out


def head(x, y, angle, size=3.2):
    """An arrow head with its tip at (x, y), pointing along angle (degrees)."""
    a = math.radians(angle)
    return line(*[(x - size * math.cos(a + d), y - size * math.sin(a + d)) for d in (math.radians(42),)], (x, y),
                (x - size * math.cos(a - math.radians(42)), y - size * math.sin(a - math.radians(42))))


def refresh(a0=20, a1=330, r=6.5):
    end = (10 + r * math.cos(math.radians(a1)), 10 + r * math.sin(math.radians(a1)))
    return arc(10, 10, r, a0, a1) + head(end[0], end[1], a1 + 90)


def sync():
    out = []
    for a0 in (200, 20):
        a1 = a0 + 140
        end = (10 + 6.5 * math.cos(math.radians(a1)), 10 + 6.5 * math.sin(math.radians(a1)))
        out += arc(10, 10, 6.5, a0, a1) + head(end[0], end[1], a1 + 90)
    return out


def folder():
    return closed((2.5, 5), (7.5, 5), (9.5, 7), (17.5, 7), (17.5, 15.5), (2.5, 15.5))


def bubble(x, y, w_, h):
    return rect(x, y, w_, h, 2.5) + line((x + 3, y + h), (x + 2.5, y + h + 2.8), (x + 6.5, y + h))


ICONS = {
    0xE700: line((3, 5.5), (17, 5.5)) + line((3, 10), (17, 10)) + line((3, 14.5), (17, 14.5)),
    0xE70D: line((4.5, 7.5), (10, 13), (15.5, 7.5)),
    0xE70F: closed((3.5, 16.5), (4.6, 12.6), (13.4, 3.8), (16.2, 6.6), (7.4, 15.4)) + line((11.6, 5.6), (14.4, 8.4)),
    0xE710: line((10, 3.5), (10, 16.5)) + line((3.5, 10), (16.5, 10)),
    0xE711: line((5, 5), (15, 15)) + line((15, 5), (5, 15)),
    0xE712: dot(4.5, 10, 1.4) + dot(10, 10, 1.4) + dot(15.5, 10, 1.4),
    0xE71B: arc(6.5, 10, 3.5, 90, 270) + line((6.5, 6.5), (8.5, 6.5)) + line((6.5, 13.5), (8.5, 13.5))
            + arc(13.5, 10, 3.5, 270, 450) + line((11.5, 6.5), (13.5, 6.5)) + line((11.5, 13.5), (13.5, 13.5)) + line((7, 10), (13, 10)),
    0xE721: circle(8.5, 8.5, 5.2) + line((12.4, 12.4), (16.8, 16.8)),
    0xE72E: rect(4.5, 9, 11, 8) + line((7, 8.8), (7, 6.5)) + arc(10, 6.5, 3, 180, 360) + line((13, 6.5), (13, 8.8)) + dot(10, 13),
    0xE785: rect(4.5, 9, 11, 8) + line((7, 8.8), (7, 6)) + arc(10, 6, 3, 180, 360) + dot(10, 13),
    0xE823: circle(10, 10, 7) + line((10, 6), (10, 10), (13, 11.8)),
    0xE8C8: rect(7, 6.5, 9.5, 11) + line((4, 13.5), (3.5, 13.5), (3.5, 2.5), (12.5, 2.5), (12.5, 3.5)),
    0xE922: rect(4, 4, 12, 12),
    # People, All apps, Back, Code and Heart (Portwatch)
    0xE716: circle(7.5, 7, 2.8) + arc(7.5, 17, 5, 180, 360) + circle(14, 8, 2.2) + arc(14, 16.5, 4, 270, 360),
    0xE71D: rect(3, 3, 5.5, 5.5) + rect(11.5, 3, 5.5, 5.5) + rect(3, 11.5, 5.5, 5.5) + rect(11.5, 11.5, 5.5, 5.5),
    0xE72B: line((16.5, 10), (3.5, 10)) + line((8.5, 5), (3.5, 10), (8.5, 15)),
    0xE943: line((7, 5), (2.5, 10), (7, 15)) + line((13, 5), (17.5, 10), (13, 15)),
    0xEB51: arc(6.5, 7.5, 3.6, 150, 330) + arc(13.5, 7.5, 3.6, 210, 390) + line((3.4, 9.3), (10, 16.5), (16.6, 9.3)),
    0xE9D9: line((3, 3.5), (3, 16.5), (17, 16.5)) + line((5.5, 12.5), (8.5, 8), (11.5, 11), (16, 5)),
    0xE713: gear(),
    0xE71A: fill((5, 5), (15, 5), (15, 15), (5, 15)),
    0xE72A: line((3, 10), (16.5, 10)) + line((11.5, 5), (16.5, 10), (11.5, 15)),
    0xE72C: refresh(),
    0xE734: closed(*star()),
    0xE735: fill(*star()) + closed(*star()),
    0xE73E: line((3.5, 10.5), (8, 15), (16.5, 5.5), w=1.6),
    0xE74D: line((3.5, 5.5), (16.5, 5.5)) + line((7.5, 5.2), (7.5, 3.5), (12.5, 3.5), (12.5, 5.2))
            + line((5.2, 5.8), (6, 16.5), (14, 16.5), (14.8, 5.8)) + line((8.4, 8.5), (8.6, 13.8)) + line((11.6, 8.5), (11.4, 13.8)),
    0xE74E: closed((3.5, 3.5), (13.5, 3.5), (16.5, 6.5), (16.5, 16.5), (3.5, 16.5))
            + line((6.5, 3.8), (6.5, 7.5), (12.5, 7.5), (12.5, 3.8)) + line((6, 16.2), (6, 11), (14, 11), (14, 16.2)),
    0xE756: rect(2.5, 4, 15, 12) + line((5.5, 8), (8, 10), (5.5, 12)) + line((10, 12.5), (14, 12.5)),
    0xE768: fill((6, 4), (16, 10), (6, 16)) + closed((6, 4), (16, 10), (6, 16)),
    0xE76C: line((7.5, 4.5), (13, 10), (7.5, 15.5)),
    0xE774: circle(10, 10, 7) + line((3, 10), (17, 10)) + line((10, 3), (7.3, 6.5), (7, 10), (7.3, 13.5), (10, 17))
            + line((10, 3), (12.7, 6.5), (13, 10), (12.7, 13.5), (10, 17)),
    0xE777: refresh(300, 610) + line((10, 6.5), (10, 10), (12.5, 11.5)),
    0xE783: circle(10, 10, 7) + line((10, 6), (10, 11), w=1.7) + dot(10, 14),
    0xE790: circle(10, 10, 7) + dot(7, 7.5) + dot(11.5, 6.3) + dot(14, 9.8) + circle(11.5, 13.2, 1.7),
    0xE799: line((4, 16), (16, 4)) + line((10.5, 4), (16, 4), (16, 9.5)) + line((4, 10.5), (4, 16), (9.5, 16)),
    0xE7B8: closed((10, 2.5), (16.5, 6), (16.5, 14), (10, 17.5), (3.5, 14), (3.5, 6))
            + line((3.8, 6.2), (10, 9.5), (16.2, 6.2)) + line((10, 9.5), (10, 17)),
    0xE7BA: closed((10, 3), (17.5, 16), (2.5, 16)) + line((10, 8), (10, 11.5), w=1.6) + dot(10, 13.8, 0.95),
    0xE7E8: arc(10, 10.8, 6.3, 300, 600) + line((10, 2.8), (10, 9.5)),
    0xE7F4: rect(2.5, 3.5, 15, 10) + line((10, 13.8), (10, 16.5)) + line((6.5, 16.5), (13.5, 16.5)),
    0xE7FC: line((6, 6), (14, 6), (16.5, 8), (17.8, 13.5), (16, 15.3), (13, 12.5), (7, 12.5), (4, 15.3), (2.2, 13.5), (3.5, 8), (6, 6))
            + line((6.5, 8), (6.5, 10.6)) + line((5.2, 9.3), (7.8, 9.3)) + dot(12.7, 8.6, 0.9) + dot(14.4, 10.2, 0.9),
    0xE80F: line((3, 9.5), (10, 3.5), (17, 9.5)) + line((5, 8.2), (5, 16.5), (8.2, 16.5), (8.2, 12), (11.8, 12), (11.8, 16.5), (15, 16.5), (15, 8.2)),
    0xE82D: line((10, 5.5), (7.5, 4), (3, 4), (3, 15), (7.5, 15), (10, 16.5), (12.5, 15), (17, 15), (17, 4), (12.5, 4), (10, 5.5), (10, 16.2)),
    0xE82F: arc(10, 8, 5, 130, 410) + line((6.8, 11.8), (7.8, 14), (12.2, 14), (13.2, 11.8)) + line((8.2, 16.5), (11.8, 16.5)),
    0xE838: closed((2.5, 15.5), (2.5, 4.5), (7.5, 4.5), (9.5, 6.5), (15.5, 6.5), (15.5, 9)) + closed((2.7, 15.5), (5.5, 9), (18, 9), (15.3, 15.5)),
    0xE895: sync(),
    0xE896: line((10, 3), (10, 12.5)) + line((5.5, 8.5), (10, 13), (14.5, 8.5)) + line((4, 16.5), (16, 16.5)),
    0xE8A5: closed((4.5, 2.5), (11.5, 2.5), (15.5, 6.5), (15.5, 17.5), (4.5, 17.5)) + line((11.3, 2.8), (11.3, 6.8), (15.2, 6.8))
            + line((7, 10), (13, 10)) + line((7, 13.5), (13, 13.5)),
    0xE8A7: line((9, 4.5), (4, 4.5), (4, 16), (15.5, 16), (15.5, 11)) + line((12, 3.5), (16.5, 3.5), (16.5, 8)) + line((16.2, 3.8), (9.5, 10.5)),
    0xE8AB: line((3, 7), (16, 7)) + head(16.5, 7, 0) + line((17, 13), (4, 13)) + head(3.5, 13, 180),
    0xE8B7: folder(),
    0xE8BD: bubble(2.5, 3.5, 15, 10.5),
    0xE8DE: folder() + line((7, 11.2), (13, 11.2)) + line((10.8, 9), (13, 11.2), (10.8, 13.4)),
    0xE8F2: bubble(2.5, 3, 11.5, 8) + line((15.8, 7.5), (17.5, 9), (17.5, 14.5), (16, 16), (15.8, 18), (13.5, 16), (8.5, 16), (7.5, 14)),
    0xE8F4: folder() + line((10, 9), (10, 13.5)) + line((7.8, 11.2), (12.2, 11.2)),
    0xE8FD: line((7.5, 5.5), (17, 5.5)) + line((7.5, 10), (17, 10)) + line((7.5, 14.5), (17, 14.5)) + dot(3.8, 5.5) + dot(3.8, 10) + dot(3.8, 14.5),
    0xE90F: arc(13, 7, 4.2, 320, 600) + line((10, 10), (3.8, 16.2), w=2.6),
    0xE945: closed((11, 2.5), (4.5, 11), (9, 11), (8, 17.5), (15, 8.5), (10.5, 8.5)),
    0xE946: circle(10, 10, 7) + line((10, 9), (10, 14), w=1.6) + dot(10, 6.3),
    0xE968: rect(3, 3.5, 14, 5.5) + rect(3, 11, 14, 5.5) + dot(6, 6.2, 0.9) + dot(6, 13.8, 0.9) + line((10, 6.2), (14, 6.2)) + line((10, 13.8), (14, 13.8)),
    0xE9CE: circle(10, 10, 7) + arc(10, 8.3, 2.2, 190, 420) + line((11.1, 10.2), (10, 11.4), (10, 12.2)) + dot(10, 14.4, 0.95),
    0xE9F9: rect(3.5, 3, 13, 14) + line((7, 13.5), (7, 10.5)) + line((10, 13.5), (10, 6.5)) + line((13, 13.5), (13, 8.5)),
    0xEA86: line((3.5, 6.5), (7.5, 6.5)) + arc(9.5, 5.3, 2.2, 150, 390) + line((11.5, 6.5), (13.5, 6.5), (13.5, 8.8))
            + arc(14.8, 10.8, 2.2, 240, 480) + line((13.5, 12.8), (13.5, 16.5), (3.5, 16.5), (3.5, 6.5)),
    0xEDA2: rect(2.5, 6, 15, 8.5, 2) + dot(14, 10.2) + line((5.5, 10.2), (10, 10.2)),
    0xF2B7: line((2.5, 5), (10, 5)) + line((6.2, 3), (6.2, 5)) + line((8.8, 5), (7, 9), (3, 12.5)) + line((4, 7.5), (6, 10.5), (9, 12.5))
            + line((9.5, 17), (13.5, 8), (17.5, 17)) + line((11, 14), (16, 14)),
}

# ------------------------------------------------------------------ a minimal TrueType writer

UNITS = 1000


def glyph(contours):
    """(bytes, xMin) for a simple glyph; every contour is wound clockwise, so overlaps add up."""
    shapes = []
    for c in contours:
        pts = [(int(round(x * UNITS / 20)), int(round(UNITS - y * UNITS / 20))) for x, y in c]
        area = sum(x0 * y1 - x1 * y0 for (x0, y0), (x1, y1) in zip(pts, pts[1:] + pts[:1]))
        if area > 0:
            pts.reverse()
        shapes.append(pts)
    if not shapes:
        return b'', 0
    xs = [p[0] for s in shapes for p in s]
    ys = [p[1] for s in shapes for p in s]
    data = struct.pack('>hhhhh', len(shapes), min(xs), min(ys), max(xs), max(ys))
    end = -1
    for s in shapes:
        end += len(s)
        data += struct.pack('>H', end)
    data += struct.pack('>H', 0)
    flat = [p for s in shapes for p in s]
    data += b'\x01' * len(flat)   # on-curve, 16-bit deltas
    for axis in (0, 1):
        previous = 0
        for p in flat:
            data += struct.pack('>h', p[axis] - previous)
            previous = p[axis]
    return data + b'\0' * (-len(data) % 4), min(xs)


def cmap(codes):
    segments = []   # (start, end, first glyph)
    for gid, code in enumerate(codes, 1):
        if segments and segments[-1][1] == code - 1:
            segments[-1][1] = code
        else:
            segments.append([code, code, gid])
    segments.append([0xFFFF, 0xFFFF, 0])
    n = len(segments)
    power = 2 ** int(math.log2(n))
    body = struct.pack('>HHHH', n * 2, power * 2, int(math.log2(power)), (n - power) * 2)
    body += b''.join(struct.pack('>H', s[1]) for s in segments) + b'\0\0'
    body += b''.join(struct.pack('>H', s[0]) for s in segments)
    body += b''.join(struct.pack('>H', (s[2] - s[0]) & 0xFFFF if s[0] != 0xFFFF else 1) for s in segments)
    body += b'\0\0' * n
    sub = struct.pack('>HHH', 4, 6 + len(body), 0) + body
    return struct.pack('>HHHHI', 0, 1, 3, 1, 12) + sub


def name_table():
    records = [(1, 'AmericasIcons'), (2, 'Regular'), (3, 'AmericasIcons 1.0'), (4, 'AmericasIcons'), (5, 'Version 1.0'), (6, 'AmericasIcons')]
    strings, entries = b'', b''
    for nid, text in records:
        raw = text.encode('utf-16-be')
        entries += struct.pack('>HHHHHH', 3, 1, 0x409, nid, len(raw), len(strings))
        strings += raw
    return struct.pack('>HHH', 0, len(records), 6 + 12 * len(records)) + entries + strings


def checksum(data):
    data += b'\0' * (-len(data) % 4)
    return sum(struct.unpack('>%dI' % (len(data) // 4), data)) & 0xFFFFFFFF


def build():
    codes = sorted(ICONS)
    glyphs = [(b'', 0)] + [glyph(ICONS[c]) for c in codes]
    count = len(glyphs)
    glyf, loca = b'', [0]
    for data, _ in glyphs:
        glyf += data
        loca.append(len(glyf))
    points = max(sum(len(c) for c in ICONS[k]) for k in codes)
    contours = max(len(ICONS[k]) for k in codes)
    tables = {
        b'head': struct.pack('>IIIIHHqqhhhhHHhhh', 0x00010000, 0x00010000, 0, 0x5F0F3CF5, 0x000B, UNITS, 0, 0,
                             0, 0, UNITS, UNITS, 0, 8, 2, 1, 0),
        b'hhea': struct.pack('>IhhhHhhhhhhhhhhhH', 0x00010000, UNITS, 0, 0, UNITS, 0, 0, UNITS, 1, 0, 0, 0, 0, 0, 0, 0, count),
        b'maxp': struct.pack('>IHHHHHHHHHHHHHH', 0x00010000, count, points, contours, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0),
        b'OS/2': struct.pack('>HhHHHhhhhhhhhhhh10sIIII4sHHHhhhHHIIhhHHH', 4, UNITS, 400, 5, 0, 650, 700, 0, 140, 650, 700, 0, 480, 49, 258, 0,
                             b'\0' * 10, 0, 0x10000000, 0, 0, b'ALCH', 0x40, codes[0], codes[-1], UNITS, 0, 0, UNITS, 0, 1, 0, 500, 700, 0, 32, 1),
        b'hmtx': b''.join(struct.pack('>Hh', UNITS, x) for _, x in glyphs),
        b'cmap': cmap(codes),
        b'loca': b''.join(struct.pack('>I', o) for o in loca),
        b'glyf': glyf,
        b'name': name_table(),
        b'post': struct.pack('>IIhhIIIII', 0x00030000, 0, -100, 50, 0, 0, 0, 0, 0),
    }
    n = len(tables)
    power = 2 ** int(math.log2(n))
    header = struct.pack('>IHHHH', 0x00010000, n, power * 16, int(math.log2(power)), n * 16 - power * 16)
    offset = 12 + 16 * n
    directory, body = b'', b''
    for tag in sorted(tables):
        data = tables[tag]
        directory += struct.pack('>4sIII', tag, checksum(data), offset + len(body), len(data))
        body += data + b'\0' * (-len(data) % 4)
    font = bytearray(header + directory + body)
    head_at = next(struct.unpack('>I', font[12 + 16 * i + 8:12 + 16 * i + 12])[0] for i in range(n) if font[12 + 16 * i:16 + 16 * i] == b'head')
    font[head_at + 8:head_at + 12] = struct.pack('>I', (0xB1B0AFBA - checksum(bytes(font))) & 0xFFFFFFFF)
    with open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'AmericasIcons.ttf'), 'wb') as f:
        f.write(font)
    print(len(codes), 'icons')


if __name__ == '__main__':
    build()
