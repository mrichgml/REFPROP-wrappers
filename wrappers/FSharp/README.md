# F# wrapper for REFPROP

This directory contains an F# wrapper around the NIST REFPROP shared library. The public API covers the same exported routines as the Python ctypes wrapper in `wrappers/python/ctypes/ctREFPROP/ctREFPROP.py`, which is the full export list maintained in this repository. The LabWindows header `wrappers/LabWindows/REFPROP_lib.h` lists the same routine names and the same hidden Fortran string-length arguments.

The older C# wrapper in `wrappers/Csharp` demonstrates a smaller subset of the legacy API and hard-codes the DLL path. The F# wrapper follows the Python and LabWindows loading model instead: the caller supplies the library path, integers are 32-bit Fortran `INTEGER` values, and each call returns the outputs rather than requiring the caller to allocate every output buffer.

REFPROP itself is a licensed NIST product. This wrapper does not include the REFPROP library or the fluid files.

## What the wrapper exposes

`NIST.REFPROP.RefProp` provides:

- `load` and `unload` for the native library
- `isLoaded` and `loadedLibraryPath`
- one function for each REFPROP export listed in `function-list.txt`, including the high-level routines `REFPROPdll`, `REFPROP1dll`, `REFPROP2dll`, `SETFLUIDSdll`, and `ALLPROPSdll`

Composition arrays may be shorter than 20 elements. Arrays that the Python wrapper allocates at a fixed REFPROP length, such as the length-20 composition arguments of `REFPROPdll`, are padded with zeros to that length. Callers should still pass a complete composition whose mole fractions sum to 1.

String arguments are encoded as ASCII and copied into zero-filled buffers of the length used by the Python wrapper. Returned strings are trimmed of trailing nulls and spaces.

Integer arguments and outputs are 32-bit, matching `ctypes.c_int` in the Python wrapper and `int` in the MATLAB and LabWindows headers. Hidden Fortran string lengths are also passed as 32-bit integers, matching the Python wrapper.

The native calling convention is `stdcall` on Windows and `cdecl` on Linux and macOS. The loader tries the export name, the lowercase name, and the lowercase name with a trailing underscore, which is the same mangling search used by the LabWindows loader.

REFPROP keeps global state and is not thread-safe. Use one process per concurrent REFPROP instance, as described in the Python wrapper notes.

## Requirements

- .NET 8 SDK, including the F# compiler
- A REFPROP shared library built for the current process architecture:
  - Windows 64-bit: `REFPRP64.dll`
  - Windows 32-bit: `REFPROP.dll`
  - Linux: `librefprop.so`
  - macOS: `librefprop.dylib`
- The matching `FLUIDS` and `MIXTURES` files from the same REFPROP installation

On Linux and macOS, build the shared library from the REFPROP sources with the CMake project at https://github.com/usnistgov/REFPROP-cmake.

## Build

From this directory:

```bash
dotnet build RefProp.FSharp.sln -c Release
```

The library project is `src/RefProp.FSharp/RefProp.FSharp.fsproj`.

## Use

```fsharp
open NIST.REFPROP

RefProp.load "/path/to/REFPROP"
RefProp.SETPATHdll "/path/to/REFPROP"
let setup = RefProp.SETUPdll 1 "WATER.FLD" "HMX.BNC" "DEF"
if setup.ierr <> 0 then
    failwith setup.herr

let z = Array.zeroCreate<float> 20
z[0] <- 1.0
let flash = RefProp.TPFLSHdll 300.0 1000.0 z
printfn "D = %g mol/L, ierr = %d, %s" flash.D flash.ierr flash.herr
```

`load` accepts either the shared-library file or a directory that contains it. Directory search uses the platform library names above, then a single file whose name contains `refprop`.

Fluid-file names depend on the installed REFPROP version. The Python examples in this repository use both `PROPANE` and `WATER.FLD`. Use the names that exist in your `FLUIDS` directory.

## Tests

The test project uses MSTest. There is one comparison test for every wrapped REFPROP function. Each test:

1. Calls the native export directly.
2. Calls the F# wrapper with the same inputs.
3. Asserts that the results match.

Integer and string results must match exactly. Floating-point results match when the absolute difference is at most `1e-10`, or the relative difference is at most `1e-10`. The tolerance is there because some REFPROP iterations keep an internal guess, so two identical calls in one process can differ in the last digits. The tests do not assert published property values.

Functions that return no value, such as `SETPATHdll`, are compared by calling the native library and the wrapper and then reading the same subsequent native result from both paths.

Run the tests only after the native library and fluid files are available:

```bash
export REFPROP_DLL=/absolute/path/to/REFPRP64.dll   # or librefprop.so
export RPPREFIX=/absolute/path/to/REFPROP
dotnet test RefProp.FSharp.sln -c Release
```

`REFPROP_DLL` may also point at a directory. If it is unset, the tests look under `RPPREFIX`, then `REFPROP_PATH`.

When the native library is absent, each comparison test reports inconclusive and does not substitute invented REFPROP results. The coverage test, which checks that every wrapped function has a comparison test, still runs.

## Regenerating the bindings

The F# bindings and the comparison tests are generated from the Python wrapper signatures:

```bash
python3 generate_wrapper.py
python3 generate_tests.py
```

Regenerate both after the Python wrapper gains or changes an export.

## Differences a caller may need to decide

- The C# wrapper uses 64-bit `long` for Fortran integers and a fixed `C:\Program Files (x86)\REFPROP\REFPRP64.dll` path. This F# wrapper uses 32-bit integers and an explicit `load` path, matching the Python, MATLAB, and LabWindows wrappers.
- The C# wrapper exposes 13 legacy routines. This F# wrapper exposes the 176 exports listed by the Python ctypes wrapper.
- The Python `RPVersion` helper falls back to `REFPROPdll` when it wants a semantic version string. The F# `RPVersion` function calls the native `RPVersion` export directly so the comparison tests can check that export.
