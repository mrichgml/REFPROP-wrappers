namespace RefProp.FSharp.Tests

open System
open System.IO
open System.Runtime.InteropServices
open Microsoft.VisualStudio.TestTools.UnitTesting
open NIST.REFPROP

/// Locates the native REFPROP library and restores a known fluid state
/// before each native-versus-wrapper comparison.
module LibrarySetup =
    let temperature = 300.0
    let pressure = 1000.0
    let mutable density = 1.0
    let mutable enthalpy = 0.0
    let mutable entropy = 0.0
    let mutable energy = 0.0

    let composition =
        let z = Array.zeroCreate<float> 20
        z[0] <- 1.0
        z

    let mutable libraryPath = ""
    let mutable fluidDirectory = ""
    let mutable fluidFile = "WATER.FLD"
    let mutable unavailableReason = "REFPROP native library was not found."
    let mutable ready = false

    let private candidateFiles () =
        let explicitFile = Environment.GetEnvironmentVariable "REFPROP_DLL"
        let roots =
            [ Environment.GetEnvironmentVariable "RPPREFIX"
              Environment.GetEnvironmentVariable "REFPROP_PATH"
              "/usr/local/lib"
              "/usr/lib" ]
            |> List.filter (fun value -> not (String.IsNullOrWhiteSpace value))
        let names =
            if RuntimeInformation.IsOSPlatform OSPlatform.Windows then
                [ "REFPRP64.dll"; "REFPROP.dll"; "REFPROP.DLL" ]
            elif RuntimeInformation.IsOSPlatform OSPlatform.OSX then
                [ "librefprop.dylib" ]
            else
                [ "librefprop.so"; "librefprop.so.10" ]
        seq {
            if not (String.IsNullOrWhiteSpace explicitFile) then
                yield explicitFile
            for root in roots do
                if File.Exists root then
                    yield root
                elif Directory.Exists root then
                    for name in names do
                        yield Path.Combine(root, name)
        }

    let resetWater () =
        NativeDirect.SETPATHdll fluidDirectory
        let setup = NativeDirect.SETUPdll 1 fluidFile "HMX.BNC" "DEF"
        if setup.ierr <> 0 then
            // Keep going. The comparison still requires the wrapper and the
            // native DLL to agree, including when the fluid files are absent.
            ()
        else
            let flash = NativeDirect.TPFLSHdll temperature pressure composition
            if flash.ierr <= 0 && flash.D <> 0.0 then
                density <- flash.D
                enthalpy <- flash.h
                entropy <- flash.s
                energy <- flash.e

    let initialize () =
        ready <- false
        match candidateFiles () |> Seq.tryFind File.Exists with
        | None ->
            unavailableReason <-
                "The native REFPROP shared library was not found. Set REFPROP_DLL to the library file, or set RPPREFIX to the REFPROP installation directory. See wrappers/FSharp/README.md."
        | Some path ->
            libraryPath <- Path.GetFullPath path
            let configuredRoot = Environment.GetEnvironmentVariable "RPPREFIX"
            fluidDirectory <-
                if not (String.IsNullOrWhiteSpace configuredRoot) && Directory.Exists configuredRoot then
                    configuredRoot
                else
                    Path.GetDirectoryName libraryPath
            try
                NativeDirect.load libraryPath
                RefProp.load libraryPath
                resetWater ()
                ready <- true
            with ex ->
                unavailableReason <- $"The native REFPROP library at '{libraryPath}' could not be loaded: {ex.Message}"

    let requireNativeComparison () =
        if not ready then
            Assert.Inconclusive unavailableReason
        else
            resetWater ()
