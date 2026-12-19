#!/usr/bin/env python3
"""Generate the F# REFPROP wrapper and native-comparison tests.

Signatures are read from the Python ctypes wrapper that ships in this
repository (wrappers/python/ctypes/ctREFPROP/ctREFPROP.py). That file is
the maintained full export list of the REFPROP shared library.
"""

from __future__ import annotations

import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent
REPO = ROOT.parent.parent
PY_WRAPPER = REPO / "wrappers" / "python" / "ctypes" / "ctREFPROP" / "ctREFPROP.py"

FS_KEYWORDS = {
    "abstract", "and", "as", "asr", "assert", "base", "begin", "class", "default",
    "delegate", "do", "done", "downcast", "downto", "elif", "else", "end", "exception",
    "extern", "false", "finally", "fixed", "for", "fun", "function", "global", "if",
    "in", "inherit", "inline", "interface", "internal", "land", "lazy", "let", "lor",
    "lsl", "lsr", "lxor", "match", "member", "mod", "module", "mutable", "namespace",
    "new", "not", "null", "of", "open", "or", "override", "private", "public", "rec",
    "return", "sig", "static", "struct", "then", "to", "true", "try", "type", "upcast",
    "use", "val", "void", "when", "while", "with", "yield", "const", "method",
}


def fs_ident(name: str) -> str:
    if name in FS_KEYWORDS or not re.match(r"^[A-Za-z_][A-Za-z0-9_']*$", name):
        return f"``{name}``"
    return name


def parse_functions(text: str):
    # The class defines RPVersion twice. Keep the direct DLL form and drop the
    # later Python-only convenience override.
    method_re = re.compile(
        r"^    def (?P<name>[A-Za-z0-9_]+)\(self(?P<args>[^)]*)\):\n"
        r"(?P<body>.*?)(?=^    def |\Z)",
        re.M | re.S,
    )
    seen = set()
    functions = []
    for match in method_re.finditer(text):
        name = match.group("name")
        if name.startswith("_") or name in seen:
            continue
        body = match.group("body")
        if f"self._{name}" not in body and name != "RPVersion":
            continue
        if name == "RPVersion" and "REFPROPdll" in body:
            continue
        seen.add(name)
        functions.append(parse_one(name, match.group("args"), body))
    return functions


def parse_one(name: str, args: str, body: str):
    params = [p.strip() for p in args.split(",") if p.strip()]
    buffers = {}
    for line in body.splitlines():
        line = line.strip()
        m = re.match(r"(\w+) = ct\.c_double\(", line)
        if m:
            buffers[m.group(1)] = ("double", None, "scalar")
            continue
        m = re.match(r"(\w+) = ct\.c_int\(", line)
        if m:
            buffers[m.group(1)] = ("int", None, "scalar")
            continue
        m = re.match(r"(\w+) = ct\.c_double\(\)$", line)
        if m:
            buffers[m.group(1)] = ("double", None, "scalar")
            continue
        m = re.match(r"(\w+) = ct\.c_int\(\)$", line)
        if m:
            buffers[m.group(1)] = ("int", None, "scalar")
            continue
        m = re.match(r"(\w+) = ct\.create_string_buffer\((.*)\)$", line)
        if m:
            spec = m.group(2)
            size_m = re.search(r",\s*(\d+)\s*$", spec) or re.match(r"(\d+)$", spec)
            if not size_m:
                raise RuntimeError(f"{name}: cannot parse string buffer {line}")
            buffers[m.group(1)] = ("string", int(size_m.group(1)), "string")
            continue
        m = re.match(r"(\w+) = \((\d+)\*ct\.c_double\)\(", line)
        if m:
            buffers[m.group(1)] = ("double[]", int(m.group(2)), "array")
            continue
        m = re.match(r"(\w+) = \((\d+)\*ct\.c_int\)\(", line)
        if m:
            buffers[m.group(1)] = ("int[]", int(m.group(2)), "array")
            continue
        m = re.match(r"(\w+) = \(len\((\w+)\)\*ct\.c_double\)\(", line)
        if m:
            buffers[m.group(1)] = ("double[]", None, "array")
            continue
        m = re.match(r"(\w+) = \(len\((\w+)\)\*ct\.c_int\)\(", line)
        if m:
            buffers[m.group(1)] = ("int[]", None, "array")
            continue

    call_m = re.search(rf"self\._{re.escape(name)}\((.*)\)\s*$", body, re.M)
    if not call_m:
        raise RuntimeError(f"{name}: native call not found")
    call_args = split_args(call_m.group(1))

    native = []
    for arg in call_args:
        arg = arg.strip()
        if re.fullmatch(r"-?\d+", arg):
            native.append(("len", int(arg)))
            continue
        byref = re.fullmatch(r"ct\.byref\((\w+)\)", arg)
        if byref:
            native.append(("ref", byref.group(1)))
            continue
        if re.fullmatch(r"\w+", arg):
            native.append(("buf", arg))
            continue
        raise RuntimeError(f"{name}: unsupported call arg {arg}")

    ret_m = re.search(r'return(?:\s+(.*))?\s*$', body, re.M)
    ret = ret_m.group(1).strip() if ret_m and ret_m.group(1) else ""

    outputs = []
    if ret == "":
        kind = "unit"
    elif ret.endswith(".value") and ret[:-6] in buffers:
        kind = "scalar"
        outputs = [ret[:-6]]
    elif ret.startswith("trim("):
        kind = "string"
        outputs = [re.search(r"trim\((\w+)\.raw\)", ret).group(1)]
    elif ret.startswith("to_double_array(") or ret.startswith("to_int_array("):
        kind = "array"
        outputs = [re.search(r"\((\w+)\)", ret).group(1)]
    elif "output_tuple" in ret:
        kind = "tuple"
        inner = ret[ret.find("(") + 1 : ret.rfind(")")]
        for item in split_args(inner):
            item = item.strip()
            if item.endswith(".value"):
                outputs.append(item[:-6])
            elif item.startswith("trim("):
                outputs.append(re.search(r"trim\((\w+)\.raw\)", item).group(1))
            elif item.startswith("to_double_array(") or item.startswith("to_int_array("):
                outputs.append(re.search(r"\((\w+)\)", item).group(1))
            else:
                raise RuntimeError(f"{name}: unsupported return item {item}")
    else:
        raise RuntimeError(f"{name}: unsupported return {ret}")

    # Classify buffers that never appeared in the assignment scan.
    for _, buf_name in [n for n in native if n[0] != "len"]:
        if buf_name not in buffers:
            raise RuntimeError(f"{name}: buffer {buf_name} was not declared")

    inputs = []
    for p in params:
        if p not in buffers:
            raise RuntimeError(f"{name}: parameter {p} missing buffer")
        inputs.append(p)

    return {
        "name": name,
        "params": params,
        "buffers": buffers,
        "native": native,
        "outputs": outputs,
        "kind": kind,
        "inputs": inputs,
    }


def split_args(text: str):
    parts = []
    depth = 0
    current = []
    for ch in text:
        if ch == "(":
            depth += 1
            current.append(ch)
        elif ch == ")":
            depth -= 1
            current.append(ch)
        elif ch == "," and depth == 0:
            parts.append("".join(current).strip())
            current = []
        else:
            current.append(ch)
    if current:
        parts.append("".join(current).strip())
    return [p for p in parts if p]


def fs_type(kind: str) -> str:
    return {
        "double": "float",
        "int": "int",
        "string": "string",
        "double[]": "float[]",
        "int[]": "int[]",
    }[kind]


def result_type_name(fn) -> str:
    return fn["name"] + "Result"


def emit_delegate(fn) -> str:
    parts = []
    for kind, payload in fn["native"]:
        if kind == "len":
            parts.append("int")
        elif kind == "ref":
            typ = fn["buffers"][payload][0]
            parts.append(f"byref<{fs_type(typ)}>")
        else:
            typ = fn["buffers"][payload][0]
            if typ == "string":
                parts.append("byte[]")
            elif typ == "double[]":
                parts.append("float[]")
            elif typ == "int[]":
                parts.append("int[]")
            else:
                raise RuntimeError(typ)
    signature = " * ".join(parts) if parts else "unit"
    return (
        "    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]\n"
        f"    type {fn['name']}Delegate = delegate of {signature} -> unit\n"
    )


def emit_result_type(fn) -> str:
    if fn["kind"] in ("unit", "scalar", "string", "array"):
        return ""
    fields = []
    for out in fn["outputs"]:
        typ = fn["buffers"][out][0]
        fields.append(f"        {fs_ident(out)}: {fs_type(typ)}")
    body = "\n".join(fields)
    return f"    type {result_type_name(fn)} =\n        {{\n{body}\n        }}\n"


def public_return_type(fn) -> str:
    if fn["kind"] == "unit":
        return "unit"
    if fn["kind"] == "scalar":
        return fs_type(fn["buffers"][fn["outputs"][0]][0])
    if fn["kind"] == "string":
        return "string"
    if fn["kind"] == "array":
        return fs_type(fn["buffers"][fn["outputs"][0]][0])
    return result_type_name(fn)


def emit_public_function(fn, owner: str) -> str:
    params = []
    for p in fn["params"]:
        typ = fn["buffers"][p][0]
        params.append(f"{fs_ident(p)}: {fs_type(typ)}")
    param_text = " ".join(f"({p})" for p in params) if params else "()"
    lines = []
    lines.append(f"    let {fn['name']} {param_text} : {public_return_type(fn)} =")
    lines.append(f"        {owner}.requireLoaded ()")
    lines.append(f"        match {owner}.tryGet<{fn['name']}Delegate> \"{fn['name']}\" with")
    lines.append("        | None ->")
    lines.append(f"            failwith \"The function {fn['name']} could not be loaded from the shared library.\"")
    lines.append("        | Some native ->")

    declared = set()
    for p in fn["params"]:
        typ, size, form = fn["buffers"][p]
        ident = fs_ident(p)
        if form == "scalar":
            lines.append(f"            let mutable {ident}Value = {ident}")
        elif form == "string":
            lines.append(f"            let {ident}Bytes = {owner}.encodeString {ident} {size}")
        elif form == "array":
            if size is None:
                lines.append(f"            let {ident}Buf = {owner}.copyArray {ident}")
            elif typ == "double[]":
                lines.append(f"            let {ident}Buf = {owner}.padDoubles {ident} {size}")
            else:
                lines.append(f"            let {ident}Buf = {owner}.padInts {ident} {size}")
        declared.add(p)

    for kind, payload in fn["native"]:
        if kind == "len":
            continue
        if payload in declared:
            continue
        typ, size, form = fn["buffers"][payload]
        ident = fs_ident(payload)
        if form == "scalar":
            init = "0.0" if typ == "double" else "0"
            lines.append(f"            let mutable {ident}Value = {init}")
        elif form == "string":
            lines.append(f"            let {ident}Bytes = Array.zeroCreate<byte> {size}")
        elif form == "array":
            if typ == "double[]":
                lines.append(f"            let {ident}Buf = Array.zeroCreate<float> {size}")
            else:
                lines.append(f"            let {ident}Buf = Array.zeroCreate<int> {size}")
        declared.add(payload)

    call_args = []
    for kind, payload in fn["native"]:
        if kind == "len":
            call_args.append(str(payload))
        elif kind == "ref":
            call_args.append(f"&{fs_ident(payload)}Value")
        else:
            typ = fn["buffers"][payload][0]
            if typ == "string":
                call_args.append(f"{fs_ident(payload)}Bytes")
            else:
                call_args.append(f"{fs_ident(payload)}Buf")
    if call_args:
        lines.append(f"            native.Invoke({', '.join(call_args)})")
    else:
        lines.append("            native.Invoke()")

    if fn["kind"] == "unit":
        lines.append("            ()")
    elif fn["kind"] == "scalar":
        lines.append(f"            {fs_ident(fn['outputs'][0])}Value")
    elif fn["kind"] == "string":
        out = fn["outputs"][0]
        lines.append(f"            {owner}.decodeString {fs_ident(out)}Bytes")
    elif fn["kind"] == "array":
        lines.append(f"            {fs_ident(fn['outputs'][0])}Buf")
    else:
        lines.append(f"            {{")
        for out in fn["outputs"]:
            typ, size, form = fn["buffers"][out]
            ident = fs_ident(out)
            if form == "scalar":
                lines.append(f"                {ident} = {ident}Value")
            elif form == "string":
                lines.append(f"                {ident} = {owner}.decodeString {ident}Bytes")
            else:
                lines.append(f"                {ident} = {ident}Buf")
        lines.append("            }")
    lines.append("")
    return "\n".join(lines)


def emit_library(functions) -> str:
    chunks = [
        "namespace NIST.REFPROP",
        "",
        "#nowarn \"49\"",
        "",
        "open System",
        "open System.IO",
        "open System.Runtime.InteropServices",
        "",
        "/// Result records and REFPROP entry points.",
        "/// Signatures follow wrappers/python/ctypes/ctREFPROP/ctREFPROP.py.",
        "module RefProp =",
        "",
    ]
    for fn in functions:
        text = emit_result_type(fn)
        if text:
            chunks.append(text)
    chunks.append("    // Native delegates. CallingConvention.Winapi is stdcall on Windows")
    chunks.append("    // and cdecl on Linux and macOS, matching the LabWindows loader.")
    for fn in functions:
        chunks.append(emit_delegate(fn))
    chunks.append("    let private gate = obj()")
    chunks.append("    let mutable private libraryHandle = IntPtr.Zero")
    chunks.append("    let mutable private loadedPath = \"\"")
    chunks.append("")
    chunks.append(NATIVE_HELPERS)
    for fn in functions:
        chunks.append(emit_public_function(fn, "Native"))
    chunks.append("    let loadedLibraryPath () = loadedPath")
    chunks.append("")
    chunks.append("    let isLoaded () = libraryHandle <> IntPtr.Zero")
    chunks.append("")
    return "\n".join(chunks)


NATIVE_HELPERS = r'''
    module private Native =
        let requireLoaded () =
            if libraryHandle = IntPtr.Zero then
                failwith "REFPROP is not loaded. Call RefProp.load before calling REFPROP functions."

        let encodeString (value: string) (size: int) =
            let bytes = Array.zeroCreate<byte> size
            if not (isNull value) then
                let raw = Text.Encoding.ASCII.GetBytes(value)
                let n = min raw.Length size
                Array.blit raw 0 bytes 0 n
            bytes

        let decodeString (bytes: byte[]) =
            let text = Text.Encoding.ASCII.GetString(bytes)
            text.Replace("\u0000", "").Trim()

        let copyArray (values: 'T[]) =
            if isNull values then Array.zeroCreate<'T> 0 else Array.copy values

        let padDoubles (values: float[]) (size: int) =
            let buf = Array.zeroCreate<float> size
            if not (isNull values) then
                let n = min values.Length size
                Array.blit values 0 buf 0 n
            buf

        let padInts (values: int[]) (size: int) =
            let buf = Array.zeroCreate<int> size
            if not (isNull values) then
                let n = min values.Length size
                Array.blit values 0 buf 0 n
            buf

        let trySymbol (name: string) =
            let candidates = [ name; name.ToLowerInvariant(); name.ToLowerInvariant() + "_" ]
            candidates
            |> List.tryPick (fun candidate ->
                match NativeLibrary.TryGetExport(libraryHandle, candidate) with
                | true, ptr -> Some ptr
                | _ -> None)

        let tryGet<'T when 'T :> Delegate> (name: string) : 'T option =
            match trySymbol name with
            | None -> None
            | Some ptr -> Some(Marshal.GetDelegateForFunctionPointer(ptr, typeof<'T>) :?> 'T)

        let defaultLibraryNames () =
            if Runtime.InteropServices.RuntimeInformation.IsOSPlatform(OSPlatform.Windows) then
                if IntPtr.Size = 8 then [ "REFPRP64.dll"; "REFPROP.dll" ] else [ "REFPROP.DLL"; "REFPROP.dll" ]
            elif Runtime.InteropServices.RuntimeInformation.IsOSPlatform(OSPlatform.OSX) then
                [ "librefprop.dylib" ]
            else
                [ "librefprop.so" ]

        let resolveLibraryPath (path: string) =
            if String.IsNullOrWhiteSpace path then
                invalidArg "path" "A REFPROP library file or directory is required."
            if File.Exists path then Path.GetFullPath path
            elif Directory.Exists path then
                let names = defaultLibraryNames ()
                let found =
                    names
                    |> List.tryPick (fun name ->
                        let candidate = Path.Combine(path, name)
                        if File.Exists candidate then Some candidate else None)
                match found with
                | Some file -> Path.GetFullPath file
                | None ->
                    let matches =
                        Directory.GetFiles(path)
                        |> Array.filter (fun file ->
                            let name = Path.GetFileName file
                            let ext = Path.GetExtension(file).ToLowerInvariant()
                            (ext = ".dll" || ext = ".so" || ext = ".dylib")
                            && name.IndexOf("ISOCHR", StringComparison.OrdinalIgnoreCase) < 0
                            && name.IndexOf("refprop", StringComparison.OrdinalIgnoreCase) >= 0)
                    if matches.Length = 1 then Path.GetFullPath matches[0]
                    else failwith $"No REFPROP shared library was found in '{path}'."
            else
                failwith $"'{path}' is neither a file nor a directory."

    /// Load REFPROP from a shared-library file or from a directory that contains it.
    /// Search order for a directory matches the LabWindows and Python wrappers:
    /// REFPRP64.dll / REFPROP.dll on Windows, librefprop.so on Linux, librefprop.dylib on macOS.
    let load (path: string) =
        lock gate (fun () ->
            let resolved = Native.resolveLibraryPath path
            if libraryHandle <> IntPtr.Zero then
                NativeLibrary.Free libraryHandle
                libraryHandle <- IntPtr.Zero
            libraryHandle <- NativeLibrary.Load resolved
            loadedPath <- resolved)

    let unload () =
        lock gate (fun () ->
            if libraryHandle <> IntPtr.Zero then
                NativeLibrary.Free libraryHandle
                libraryHandle <- IntPtr.Zero
                loadedPath <- "")

'''


def emit_direct(functions) -> str:
    chunks = [
        "namespace RefProp.FSharp.Tests",
        "",
        "#nowarn \"49\"",
        "",
        "open System",
        "open System.IO",
        "open System.Runtime.InteropServices",
        "open NIST.REFPROP",
        "open NIST.REFPROP.RefProp",
        "",
        "/// Independent native calls used only by the comparison tests.",
        "/// This module loads the REFPROP shared library itself and does not",
        "/// call through the F# wrapper marshalling helpers.",
        "module NativeDirect =",
        "",
    ]
    for fn in functions:
        chunks.append(emit_delegate(fn).replace("    type ", "    type "))
    chunks.append(DIRECT_HELPERS)
    for fn in functions:
        chunks.append(emit_direct_function(fn))
    return "\n".join(chunks)


DIRECT_HELPERS = r'''
    let mutable private libraryHandle = IntPtr.Zero

    let load (path: string) =
        if libraryHandle <> IntPtr.Zero then
            NativeLibrary.Free libraryHandle
        libraryHandle <- NativeLibrary.Load path

    let isLoaded () = libraryHandle <> IntPtr.Zero

    let private encodeString (value: string) (size: int) =
        let bytes = Array.zeroCreate<byte> size
        if not (isNull value) then
            let raw = Text.Encoding.ASCII.GetBytes(value)
            let n = min raw.Length size
            Array.blit raw 0 bytes 0 n
        bytes

    let private decodeString (bytes: byte[]) =
        Text.Encoding.ASCII.GetString(bytes).Replace("\u0000", "").Trim()

    let private padDoubles (values: float[]) (size: int) =
        let buf = Array.zeroCreate<float> size
        if not (isNull values) then
            Array.blit values 0 buf 0 (min values.Length size)
        buf

    let private padInts (values: int[]) (size: int) =
        let buf = Array.zeroCreate<int> size
        if not (isNull values) then
            Array.blit values 0 buf 0 (min values.Length size)
        buf

    let private copyArray (values: 'T[]) =
        if isNull values then Array.zeroCreate<'T> 0 else Array.copy values

    let private tryGet<'T when 'T :> Delegate> (name: string) : 'T option =
        let candidates = [ name; name.ToLowerInvariant(); name.ToLowerInvariant() + "_" ]
        let ptr =
            candidates
            |> List.tryPick (fun candidate ->
                match NativeLibrary.TryGetExport(libraryHandle, candidate) with
                | true, found -> Some found
                | _ -> None)
        match ptr with
        | None -> None
        | Some found -> Some(Marshal.GetDelegateForFunctionPointer(found, typeof<'T>) :?> 'T)

    let hasExport (name: string) =
        tryGet<Delegate> name |> Option.isSome
        ||
        (let candidates = [ name; name.ToLowerInvariant(); name.ToLowerInvariant() + "_" ]
         candidates |> List.exists (fun candidate ->
            match NativeLibrary.TryGetExport(libraryHandle, candidate) with
            | true, _ -> true
            | _ -> false))

'''


def emit_direct_function(fn) -> str:
    # Same body as the public wrapper, but results use the wrapper record types
    # and the loader is NativeDirect's own handle.
    text = emit_public_function(fn, "Direct")
    text = text.replace("Direct.requireLoaded ()", "if libraryHandle = IntPtr.Zero then failwith \"NativeDirect is not loaded.\"")
    text = text.replace("Direct.tryGet", "tryGet")
    text = text.replace("Direct.encodeString", "encodeString")
    text = text.replace("Direct.decodeString", "decodeString")
    text = text.replace("Direct.copyArray", "copyArray")
    text = text.replace("Direct.padDoubles", "padDoubles")
    text = text.replace("Direct.padInts", "padInts")
    text = text.replace(
        f"The function {fn['name']} could not be loaded from the shared library.",
        f"The native export {fn['name']} could not be loaded from the shared library.",
    )
    return text


def main():
    text = PY_WRAPPER.read_text(encoding="utf-8")
    functions = parse_functions(text)
    if len(functions) < 150:
        raise SystemExit(f"Expected the full REFPROP export list, parsed {len(functions)} functions")
    names = [fn["name"] for fn in functions]
    (ROOT / "src" / "RefProp.FSharp" / "RefProp.fs").write_text(emit_library(functions), encoding="utf-8")
    (ROOT / "tests" / "RefProp.FSharp.Tests" / "NativeDirect.fs").write_text(emit_direct(functions), encoding="utf-8")
    (ROOT / "function-list.txt").write_text("\n".join(names) + "\n", encoding="utf-8")
    print(f"Generated {len(functions)} functions")
    for fn in functions:
        print(fn["name"], fn["kind"], ",".join(fn["params"]), "->", ",".join(fn["outputs"]))


if __name__ == "__main__":
    main()
