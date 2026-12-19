#!/usr/bin/env python3
"""Generate one MSTest native-comparison method for every wrapped REFPROP function."""

from pathlib import Path
import importlib.util

ROOT = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("generate_wrapper", ROOT / "generate_wrapper.py")
gen = importlib.util.module_from_spec(spec)
spec.loader.exec_module(gen)

STRING_ARGS = {
    "hFiles": "LibrarySetup.fluidFile",
    "hFld": "LibrarySetup.fluidFile",
    "hFmix": "\"HMX.BNC\"",
    "hrf": "\"DEF\"",
    "hpth": "LibrarySetup.fluidDirectory",
    "hMixNme": "\"R410A.MIX\"",
    "hOut": "\"D\"",
    "hIn": "\"TP\"",
    "hFlag": "\"Cache\"",
    "htyp": "\"EOS\"",
    "htype": "\"EOS\"",
    "hmix": "\"NBS\"",
    "hcomp": "\"NBS\"",
    "hEnum": "\"MOLAR BASE SI\"",
    "ab": "\"TP\"",
    "hab": "\"TP\"",
    "hmodij": "\"LJ \"",
    "hvr": "NCOMP",
    "hstr": "\"\"",
}

INT_ARGS = {
    "ncomp": "1",
    "icomp": "1",
    "jcomp": "1",
    "icmp": "1",
    "icmp2": "1",
    "i": "1",
    "j": "1",
    "kph": "1",
    "kq": "1",
    "ksat": "0",
    "iFlag": "0",
    "iUnits": "0",
    "iMass": "0",
    "iFlash": "0",
    "iFlsh": "0",
    "iGuess": "0",
    "kguess": "0",
    "kr": "1",
    "ixflag": "1",
    "ix": "0",
    "iset": "0",
    "ilng": "0",
    "jFlag": "0",
    "itau": "0",
    "idel": "0",
    "iderv": "1",
    "isp": "1",
    "ipv": "0",
    "ityp": "0",
    "iprop": "0",
    "ierr": "0",
}

FLOAT_ARGS = {
    "T": "LibrarySetup.temperature",
    "Tm": "LibrarySetup.temperature",
    "Tc": "LibrarySetup.temperature",
    "P": "LibrarySetup.pressure",
    "Pc": "LibrarySetup.pressure",
    "D": "LibrarySetup.density",
    "Dl": "LibrarySetup.density",
    "Dv": "LibrarySetup.density",
    "Dx": "LibrarySetup.density",
    "Dy": "LibrarySetup.density",
    "Dmin": "0.0",
    "Dmax": "LibrarySetup.density",
    "h": "LibrarySetup.enthalpy",
    "s": "LibrarySetup.entropy",
    "e": "LibrarySetup.energy",
    "h0": "0.0",
    "s0": "0.0",
    "T0": "LibrarySetup.temperature",
    "P0": "LibrarySetup.pressure",
    "q": "0.0",
    "qmol": "0.0",
    "qkg": "0.0",
    "a": "LibrarySetup.temperature",
    "b": "LibrarySetup.pressure",
    "v": "LibrarySetup.density",
    "vf": "0.5",
    "beta": "0.0",
    "rf": "0.0",
    "tau": "1.0",
    "delta": "1.0",
    "f": "0.0",
    "dbl": "0.0",
}

ARRAY_ARGS = {
    "z": "LibrarySetup.composition",
    "x": "LibrarySetup.composition",
    "y": "LibrarySetup.composition",
    "xl": "LibrarySetup.composition",
    "xv": "LibrarySetup.composition",
    "xmol": "LibrarySetup.composition",
    "xkg": "LibrarySetup.composition",
    "xlkg": "LibrarySetup.composition",
    "xvkg": "LibrarySetup.composition",
    "x0": "LibrarySetup.composition",
    "arr": "(Array.zeroCreate<float> 100)",
    "fij": "(Array.zeroCreate<float> 6)",
    "iOut": "[| 1 |]",
}

UNIT_OBSERVATIONS = {
    "SETPATHdll": [
        "NativeDirect.SETPATHdll LibrarySetup.fluidDirectory",
        "let nativeAfter = NativeDirect.SETUPdll 1 LibrarySetup.fluidFile \"HMX.BNC\" \"DEF\"",
        "let nativeName = NativeDirect.NAMEdll 1",
        "RefProp.SETPATHdll LibrarySetup.fluidDirectory",
        "let wrapperAfter = NativeDirect.SETUPdll 1 LibrarySetup.fluidFile \"HMX.BNC\" \"DEF\"",
        "let wrapperName = NativeDirect.NAMEdll 1",
        "Compare.equal nativeAfter wrapperAfter",
        "Compare.equal nativeName wrapperName",
    ],
    "SETREFDIRdll": [
        "NativeDirect.SETREFDIRdll LibrarySetup.fluidDirectory",
        "let nativeDir = NativeDirect.GETREFDIRdll ()",
        "RefProp.SETREFDIRdll LibrarySetup.fluidDirectory",
        "let wrapperDir = NativeDirect.GETREFDIRdll ()",
        "Compare.equal nativeDir wrapperDir",
    ],
    "SETNCdll": [
        "NativeDirect.SETNCdll 1",
        "let nativeW = NativeDirect.WMOLdll LibrarySetup.composition",
        "RefProp.SETNCdll 1",
        "let wrapperW = NativeDirect.WMOLdll LibrarySetup.composition",
        "Compare.equal nativeW wrapperW",
    ],
    "PREOSdll": [
        "NativeDirect.PREOSdll 2",
        "let nativeP = NativeDirect.PRESSdll LibrarySetup.temperature LibrarySetup.density LibrarySetup.composition",
        "LibrarySetup.resetWater ()",
        "RefProp.PREOSdll 2",
        "let wrapperP = NativeDirect.PRESSdll LibrarySetup.temperature LibrarySetup.density LibrarySetup.composition",
        "Compare.equal nativeP wrapperP",
    ],
    "PUREFLDdll": [
        "NativeDirect.PUREFLDdll 1",
        "let nativeInfo = NativeDirect.INFOdll 1",
        "RefProp.PUREFLDdll 1",
        "let wrapperInfo = NativeDirect.INFOdll 1",
        "Compare.equal nativeInfo wrapperInfo",
    ],
    "UNSETAGAdll": [
        "NativeDirect.UNSETAGAdll ()",
        "let nativeP = NativeDirect.PRESSdll LibrarySetup.temperature LibrarySetup.density LibrarySetup.composition",
        "LibrarySetup.resetWater ()",
        "RefProp.UNSETAGAdll ()",
        "let wrapperP = NativeDirect.PRESSdll LibrarySetup.temperature LibrarySetup.density LibrarySetup.composition",
        "Compare.equal nativeP wrapperP",
    ],
}


def arg_expr(fn, param):
    typ = fn["buffers"][param][0]
    if typ == "string":
        if param not in STRING_ARGS:
            raise SystemExit(f"No string fixture for {fn['name']} parameter {param}")
        value = STRING_ARGS[param]
        if param == "hvr":
            return "\"NCOMP\""
        return value
    if typ == "int":
        return INT_ARGS.get(param, "0")
    if typ == "double":
        if param not in FLOAT_ARGS:
            raise SystemExit(f"No float fixture for {fn['name']} parameter {param}")
        return FLOAT_ARGS[param]
    if typ in ("double[]", "int[]"):
        if param not in ARRAY_ARGS:
            raise SystemExit(f"No array fixture for {fn['name']} parameter {param}")
        return ARRAY_ARGS[param]
    raise SystemExit(typ)


def call(module, fn):
    if not fn["params"]:
        return f"{module}.{fn['name']} ()"
    args = " ".join(f"({arg_expr(fn, p)})" for p in fn["params"])
    return f"{module}.{fn['name']} {args}"


def main():
    functions = gen.parse_functions(gen.PY_WRAPPER.read_text(encoding="utf-8"))
    lines = [
        "namespace RefProp.FSharp.Tests",
        "",
        "open System",
        "open Microsoft.VisualStudio.TestTools.UnitTesting",
        "open NIST.REFPROP",
        "",
        "/// Each test calls the native REFPROP export and the F# wrapper with the",
        "/// same inputs, then asserts that the results match.",
        "[<TestClass>]",
        "[<DoNotParallelize>]",
        "type ComparisonTests () =",
        "",
        "    [<ClassInitialize>]",
        "    static member Init (_: TestContext) =",
        "        LibrarySetup.initialize ()",
        "",
    ]
    for fn in functions:
        lines.append("    [<TestMethod>]")
        lines.append(f"    member _.{fn['name']}_matches_native () =")
        lines.append("        LibrarySetup.requireNativeComparison ()")
        if fn["kind"] == "unit":
            for row in UNIT_OBSERVATIONS[fn["name"]]:
                lines.append("        " + row)
        else:
            lines.append(f"        let nativeResult = {call('NativeDirect', fn)}")
            lines.append("        LibrarySetup.resetWater ()")
            lines.append(f"        let wrapperResult = {call('RefProp', fn)}")
            lines.append("        Compare.equal nativeResult wrapperResult")
        lines.append("")
    out = ROOT / "tests" / "RefProp.FSharp.Tests" / "ComparisonTests.fs"
    out.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(f"Wrote {len(functions)} comparison tests")


if __name__ == "__main__":
    main()
