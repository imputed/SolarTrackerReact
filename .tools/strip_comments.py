#!/usr/bin/env python3
"""Strip all human-facing comments from handwritten C#/TS/TSX source files.

Respects string literals (including C# verbatim, interpolated, and raw
strings, plus TypeScript template literals) so that things like
"http://..." inside a string survive untouched. Drops lines that turn
entirely blank as a result of stripping a full-line comment.

Out of scope: EF Core migrations, AssemblyInfo, next-env.d.ts, build
output, node_modules.
"""

from __future__ import annotations

import os
import sys
from pathlib import Path


REPO_ROOT = Path(__file__).resolve().parent.parent

SOURCE_EXTENSIONS = {".cs", ".ts", ".tsx"}

EXCLUDED_PATH_FRAGMENTS = (
    "/bin/",
    "/obj/",
    "/node_modules/",
    "/.next/",
    "/.git/",
    "/publish/",
    "/.tools/",
)

EXCLUDED_FILES = {
    "next-env.d.ts",
    "AssemblyInfo.cs",
}


def is_excluded(path: Path) -> bool:
    posix = path.as_posix()
    if "/Migrations/" in posix:
        return True
    if any(fragment in f"/{posix}/" for fragment in EXCLUDED_PATH_FRAGMENTS):
        return True
    if path.name in EXCLUDED_FILES:
        return True
    if path.name.endswith(".Designer.cs"):
        return True
    return False


TS_LINE_DIRECTIVE_PREFIXES: tuple[str, ...] = (
    "@ts-ignore",
    "@ts-expect-error",
    "@ts-nocheck",
    "@ts-check",
    "eslint-disable-line",
    "eslint-disable-next-line",
    "eslint-disable ",
    "eslint-enable ",
    "eslint-disable",
    "eslint-enable",
    "prettier-ignore",
)

TS_BLOCK_DIRECTIVE_PREFIXES: tuple[str, ...] = (
    "eslint-disable",
    "eslint-enable",
    "prettier-ignore",
)

TS_TRIPLE_SLASH_DIRECTIVE_PREFIXES: tuple[str, ...] = (
    "<reference",
    "<amd-module",
)


def _is_directive_line_comment(payload: str, prefixes: tuple[str, ...]) -> bool:
    stripped = payload.lstrip()
    return any(stripped.startswith(p) for p in prefixes)


def strip_cs(source: str) -> str:
    out: list[str] = []
    i = 0
    n = len(source)
    line_buf: list[str] = []
    line_has_code = False

    def flush_line(trailing_newline: bool) -> None:
        nonlocal line_has_code
        text = "".join(line_buf)
        if line_has_code:
            out.append(text.rstrip() + ("\n" if trailing_newline else ""))
        else:
            stripped = text.strip()
            if stripped == "":
                if trailing_newline:
                    out.append("\n")
            else:
                out.append(text.rstrip() + ("\n" if trailing_newline else ""))
        line_buf.clear()
        line_has_code = False

    while i < n:
        c = source[i]

        if c == "\n":
            flush_line(trailing_newline=True)
            i += 1
            continue

        if c == "/" and i + 1 < n and source[i + 1] == "/":
            while i < n and source[i] != "\n":
                i += 1
            continue

        if c == "/" and i + 1 < n and source[i + 1] == "*":
            i += 2
            while i < n:
                if source[i] == "*" and i + 1 < n and source[i + 1] == "/":
                    i += 2
                    break
                if source[i] == "\n":
                    flush_line(trailing_newline=True)
                i += 1
            continue

        if c == "@" and i + 1 < n and source[i + 1] == '"':
            line_buf.append(source[i])
            line_buf.append(source[i + 1])
            line_has_code = True
            i += 2
            while i < n:
                if source[i] == '"' and i + 1 < n and source[i + 1] == '"':
                    line_buf.append('""')
                    i += 2
                    continue
                if source[i] == '"':
                    line_buf.append('"')
                    i += 1
                    break
                if source[i] == "\n":
                    line_buf.append("\n")
                    flush_line(trailing_newline=True)
                    i += 1
                    continue
                line_buf.append(source[i])
                i += 1
            continue

        if c == "$" and i + 1 < n and source[i + 1] == '"':
            line_buf.append("$")
            line_buf.append('"')
            line_has_code = True
            i += 2
            while i < n:
                if source[i] == "\\" and i + 1 < n:
                    line_buf.append(source[i])
                    line_buf.append(source[i + 1])
                    i += 2
                    continue
                if source[i] == '"':
                    line_buf.append('"')
                    i += 1
                    break
                if source[i] == "\n":
                    line_buf.append("\n")
                    flush_line(trailing_newline=True)
                    i += 1
                    continue
                line_buf.append(source[i])
                i += 1
            continue

        if c == '"' and i + 2 < n and source[i + 1] == '"' and source[i + 2] == '"':
            line_buf.append('"""')
            line_has_code = True
            i += 3
            while i < n:
                if (
                    source[i] == '"'
                    and i + 2 < n
                    and source[i + 1] == '"'
                    and source[i + 2] == '"'
                ):
                    line_buf.append('"""')
                    i += 3
                    break
                if source[i] == "\n":
                    line_buf.append("\n")
                    flush_line(trailing_newline=True)
                    i += 1
                    continue
                line_buf.append(source[i])
                i += 1
            continue

        if c == '"':
            line_buf.append('"')
            line_has_code = True
            i += 1
            while i < n:
                if source[i] == "\\" and i + 1 < n:
                    line_buf.append(source[i])
                    line_buf.append(source[i + 1])
                    i += 2
                    continue
                if source[i] == '"':
                    line_buf.append('"')
                    i += 1
                    break
                line_buf.append(source[i])
                i += 1
            continue

        if c == "'":
            line_buf.append("'")
            line_has_code = True
            i += 1
            while i < n:
                if source[i] == "\\" and i + 1 < n:
                    line_buf.append(source[i])
                    line_buf.append(source[i + 1])
                    i += 2
                    continue
                if source[i] == "'":
                    line_buf.append("'")
                    i += 1
                    break
                line_buf.append(source[i])
                i += 1
            continue

        line_buf.append(c)
        if not c.isspace():
            line_has_code = True
        i += 1

    if line_buf:
        flush_line(trailing_newline=False)

    return "".join(out)


def strip_ts(source: str) -> str:
    out: list[str] = []
    i = 0
    n = len(source)
    line_buf: list[str] = []
    line_has_code = False

    def flush_line(trailing_newline: bool) -> None:
        nonlocal line_has_code
        text = "".join(line_buf)
        if line_has_code:
            out.append(text.rstrip() + ("\n" if trailing_newline else ""))
        else:
            stripped = text.strip()
            if stripped == "":
                if trailing_newline:
                    out.append("\n")
            else:
                out.append(text.rstrip() + ("\n" if trailing_newline else ""))
        line_buf.clear()
        line_has_code = False

    while i < n:
        c = source[i]

        if c == "\n":
            flush_line(trailing_newline=True)
            i += 1
            continue

        if c == "/" and i + 1 < n and source[i + 1] == "/":
            j = i + 2
            triple_slash = False
            if j < n and source[j] == "/":
                triple_slash = True
                j += 1
            end = j
            while end < n and source[end] != "\n":
                end += 1
            payload = source[j:end]
            if triple_slash:
                stripped_payload = payload.lstrip()
                keep = any(
                    stripped_payload.startswith(p)
                    for p in TS_TRIPLE_SLASH_DIRECTIVE_PREFIXES
                )
            else:
                keep = _is_directive_line_comment(payload, TS_LINE_DIRECTIVE_PREFIXES)
            if keep:
                line_buf.append(source[i:end])
                line_has_code = True
                i = end
                continue
            i = end
            continue

        if c == "/" and i + 1 < n and source[i + 1] == "*":
            j = i + 2
            end = j
            while end + 1 < n and not (source[end] == "*" and source[end + 1] == "/"):
                end += 1
            if end + 1 >= n:
                while i < n:
                    if source[i] == "\n":
                        flush_line(trailing_newline=True)
                    i += 1
                continue
            payload = source[j:end]
            stripped_payload = payload.lstrip()
            keep = any(stripped_payload.startswith(p) for p in TS_BLOCK_DIRECTIVE_PREFIXES)
            block_end = end + 2
            if keep:
                line_buf.append(source[i:block_end])
                line_has_code = True
                i = block_end
                continue
            i = j
            while i < block_end:
                if source[i] == "\n":
                    flush_line(trailing_newline=True)
                i += 1
            continue

        if c == "{" and i + 2 < n and source[i + 1] == "/" and source[i + 2] == "*":
            i += 3
            while i < n:
                if (
                    source[i] == "*"
                    and i + 2 < n
                    and source[i + 1] == "/"
                    and source[i + 2] == "}"
                ):
                    i += 3
                    break
                if source[i] == "\n":
                    flush_line(trailing_newline=True)
                i += 1
            continue

        if c in ('"', "'"):
            quote = c
            line_buf.append(c)
            line_has_code = True
            i += 1
            while i < n:
                if source[i] == "\\" and i + 1 < n:
                    line_buf.append(source[i])
                    line_buf.append(source[i + 1])
                    i += 2
                    continue
                if source[i] == quote:
                    line_buf.append(quote)
                    i += 1
                    break
                if source[i] == "\n":
                    line_buf.append("\n")
                    flush_line(trailing_newline=True)
                    i += 1
                    continue
                line_buf.append(source[i])
                i += 1
            continue

        if c == "`":
            line_buf.append("`")
            line_has_code = True
            i += 1
            depth = 0
            while i < n:
                if source[i] == "\\" and i + 1 < n:
                    line_buf.append(source[i])
                    line_buf.append(source[i + 1])
                    i += 2
                    continue
                if depth == 0 and source[i] == "`":
                    line_buf.append("`")
                    i += 1
                    break
                if source[i] == "$" and i + 1 < n and source[i + 1] == "{":
                    line_buf.append("${")
                    depth += 1
                    i += 2
                    continue
                if depth > 0 and source[i] == "}":
                    line_buf.append("}")
                    depth -= 1
                    i += 1
                    continue
                if source[i] == "\n":
                    line_buf.append("\n")
                    flush_line(trailing_newline=True)
                    i += 1
                    continue
                line_buf.append(source[i])
                i += 1
            continue

        line_buf.append(c)
        if not c.isspace():
            line_has_code = True
        i += 1

    if line_buf:
        flush_line(trailing_newline=False)

    return "".join(out)


def collapse_blank_runs(text: str) -> str:
    out_lines: list[str] = []
    blank_run = 0
    for line in text.splitlines(keepends=True):
        if line.strip() == "":
            blank_run += 1
            if blank_run <= 1:
                out_lines.append(line)
        else:
            blank_run = 0
            out_lines.append(line)
    return "".join(out_lines)


def process_file(path: Path) -> tuple[int, int]:
    text = path.read_text(encoding="utf-8")
    if path.suffix == ".cs":
        stripped = strip_cs(text)
    else:
        stripped = strip_ts(text)
    stripped = collapse_blank_runs(stripped)
    if stripped == text:
        return 0, 0
    path.write_text(stripped, encoding="utf-8")
    return 1, len(text) - len(stripped)


def main() -> int:
    changed = 0
    bytes_saved = 0
    for root, dirs, files in os.walk(REPO_ROOT):
        root_path = Path(root)
        dirs[:] = [
            d
            for d in dirs
            if d not in {"bin", "obj", "node_modules", ".next", ".git", "publish"}
        ]
        for name in files:
            ext = Path(name).suffix
            if ext not in SOURCE_EXTENSIONS:
                continue
            path = root_path / name
            rel = path.relative_to(REPO_ROOT)
            if is_excluded(rel):
                continue
            try:
                file_changed, saved = process_file(path)
            except Exception as exc:
                print(f"FAILED {rel}: {exc}", file=sys.stderr)
                return 2
            if file_changed:
                changed += 1
                bytes_saved += saved
                print(f"stripped {rel} ({saved} bytes)")
    print(f"\nfiles changed: {changed}, total bytes removed: {bytes_saved}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
