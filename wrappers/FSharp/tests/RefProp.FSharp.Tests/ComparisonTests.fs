namespace RefProp.FSharp.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting
open NIST.REFPROP

/// Each test calls the native REFPROP export and the F# wrapper with the
/// same inputs, then asserts that the results match.
[<TestClass>]
[<DoNotParallelize>]
type ComparisonTests () =

    [<ClassInitialize>]
    static member Init (_: TestContext) =
        LibrarySetup.initialize ()

    [<TestMethod>]
    member _.ABFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ABFL1dll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (1) ("TP") (0.0) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ABFL1dll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (1) ("TP") (0.0) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ABFL2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ABFL2dll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (1) (0) ("TP")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ABFL2dll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (1) (0) ("TP")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ABFLASHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ABFLASHdll ("TP") (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ABFLASHdll ("TP") (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ABFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ABFLSHdll ("TP") (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ABFLSHdll ("TP") (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.AGdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.AGdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.AGdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ALLPROPS0dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ALLPROPS0dll (0) ([| 1 |]) (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ALLPROPS0dll (0) ([| 1 |]) (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ALLPROPS1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ALLPROPS1dll ("D") (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ALLPROPS1dll ("D") (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ALLPROPS20dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ALLPROPS20dll ("D") (0) (0) (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ALLPROPS20dll ("D") (0) (0) (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ALLPROPSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ALLPROPSdll ("D") (0) (0) (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ALLPROPSdll ("D") (0) (0) (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.B12dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.B12dll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.B12dll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.BLCRVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.BLCRVdll (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.BLCRVdll (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CCRITdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CCRITdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CCRITdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CHEMPOTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CHEMPOTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CHEMPOTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CP0dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CP0dll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CP0dll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CRITPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CRITPdll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CRITPdll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CRTPNTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CRTPNTdll (LibrarySetup.composition) (LibrarySetup.temperature) (LibrarySetup.pressure)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CRTPNTdll (LibrarySetup.composition) (LibrarySetup.temperature) (LibrarySetup.pressure)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CSATKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CSATKdll (1) (LibrarySetup.temperature) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CSATKdll (1) (LibrarySetup.temperature) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CSTARdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CSTARdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CSTARdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CV2PKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CV2PKdll (1) (LibrarySetup.temperature) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CV2PKdll (1) (LibrarySetup.temperature) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CVCPKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CVCPKdll (1) (LibrarySetup.temperature) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CVCPKdll (1) (LibrarySetup.temperature) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.CVCPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.CVCPdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.CVCPdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DBDTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DBDTdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DBDTdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DBFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DBFL1dll (LibrarySetup.density) (LibrarySetup.pressure) (LibrarySetup.composition) ("TP")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DBFL1dll (LibrarySetup.density) (LibrarySetup.pressure) (LibrarySetup.composition) ("TP")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DBFL2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DBFL2dll (LibrarySetup.density) (LibrarySetup.pressure) (LibrarySetup.composition) (1) ("TP")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DBFL2dll (LibrarySetup.density) (LibrarySetup.pressure) (LibrarySetup.composition) (1) ("TP")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DDDPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DDDPdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DDDPdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DDDTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DDDTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DDDTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DEFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DEFL1dll (LibrarySetup.density) (LibrarySetup.energy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DEFL1dll (LibrarySetup.density) (LibrarySetup.energy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DEFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DEFLSHdll (LibrarySetup.density) (LibrarySetup.energy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DEFLSHdll (LibrarySetup.density) (LibrarySetup.energy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DERVPVTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DERVPVTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DERVPVTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DHD1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DHD1dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DHD1dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DHFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DHFL1dll (LibrarySetup.density) (LibrarySetup.enthalpy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DHFL1dll (LibrarySetup.density) (LibrarySetup.enthalpy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DHFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DHFLSHdll (LibrarySetup.density) (LibrarySetup.enthalpy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DHFLSHdll (LibrarySetup.density) (LibrarySetup.enthalpy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DIELECdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DIELECdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DIELECdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DLSATKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DLSATKdll (1) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DLSATKdll (1) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DPDD2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DPDD2dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DPDD2dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DPDDdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DPDDdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DPDDdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DPDTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DPDTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DPDTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DPTSATKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DPTSATKdll (1) (LibrarySetup.temperature) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DPTSATKdll (1) (LibrarySetup.temperature) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DQFL2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DQFL2dll (LibrarySetup.density) (0.0) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DQFL2dll (LibrarySetup.density) (0.0) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DSD1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DSD1dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DSD1dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DSFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DSFL1dll (LibrarySetup.density) (LibrarySetup.entropy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DSFL1dll (LibrarySetup.density) (LibrarySetup.entropy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DSFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DSFLSHdll (LibrarySetup.density) (LibrarySetup.entropy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DSFLSHdll (LibrarySetup.density) (LibrarySetup.entropy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.DVSATKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.DVSATKdll (1) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.DVSATKdll (1) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ENTHALdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ENTHALdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ENTHALdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ENTROdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ENTROdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ENTROdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ERRMSGdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ERRMSGdll (0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ERRMSGdll (0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.ESFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.ESFLSHdll (LibrarySetup.energy) (LibrarySetup.entropy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.ESFLSHdll (LibrarySetup.energy) (LibrarySetup.entropy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.EXCESSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.EXCESSdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (1) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.EXCESSdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (1) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.FGCTY2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.FGCTY2dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.FGCTY2dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.FGCTYdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.FGCTYdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.FGCTYdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.FLAGSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.FLAGSdll ("Cache") (0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.FLAGSdll ("Cache") (0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.FPVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.FPVdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.FPVdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.FUGCOFdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.FUGCOFdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.FUGCOFdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.GERG04dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.GERG04dll (1) (0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.GERG04dll (1) (0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.GERG08dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.GERG08dll (1) (0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.GERG08dll (1) (0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.GETENUMdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.GETENUMdll (0) ("MOLAR BASE SI")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.GETENUMdll (0) ("MOLAR BASE SI")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.GETFIJdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.GETFIJdll ("LJ ")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.GETFIJdll ("LJ ")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.GETKTVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.GETKTVdll (1) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.GETKTVdll (1) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.GETMODdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.GETMODdll (1) ("EOS")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.GETMODdll (1) ("EOS")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.GETREFDIRdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.GETREFDIRdll ()
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.GETREFDIRdll ()
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.GIBBSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.GIBBSdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.GIBBSdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.HEATFRMdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.HEATFRMdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.HEATFRMdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.HEATdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.HEATdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.HEATdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.HMXORDERdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.HMXORDERdll (1) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.HMXORDERdll (1) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.HSFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.HSFL1dll (LibrarySetup.enthalpy) (LibrarySetup.entropy) (LibrarySetup.composition) (0.0) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.HSFL1dll (LibrarySetup.enthalpy) (LibrarySetup.entropy) (LibrarySetup.composition) (0.0) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.HSFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.HSFLSHdll (LibrarySetup.enthalpy) (LibrarySetup.entropy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.HSFLSHdll (LibrarySetup.enthalpy) (LibrarySetup.entropy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.IDCRVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.IDCRVdll (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.IDCRVdll (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.INFOdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.INFOdll (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.INFOdll (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.JICRVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.JICRVdll (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.JICRVdll (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.JTCRVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.JTCRVdll (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.JTCRVdll (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.LIMITKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.LIMITKdll ("EOS") (1) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.pressure)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.LIMITKdll ("EOS") (1) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.pressure)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.LIMITSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.LIMITSdll ("EOS") (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.LIMITSdll ("EOS") (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.LIMITXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.LIMITXdll ("EOS") (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.LIMITXdll ("EOS") (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.LIQSPNDLdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.LIQSPNDLdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.LIQSPNDLdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.MASSFLUXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.MASSFLUXdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0.0) (0.0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.MASSFLUXdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0.0) (0.0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.MAXPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.MAXPdll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.MAXPdll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.MAXTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.MAXTdll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.MAXTdll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.MELTKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.MELTKdll (1) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.MELTKdll (1) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.MELTPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.MELTPdll (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.MELTPdll (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.MELTTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.MELTTdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.MELTTdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.MLTH2Odll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.MLTH2Odll (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.MLTH2Odll (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.NAMEdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.NAMEdll (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.NAMEdll (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PASSCMNdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PASSCMNdll ("NCOMP") (0) (1) (1) ("") (0) (0.0) ((Array.zeroCreate<float> 100))
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PASSCMNdll ("NCOMP") (0) (1) (1) ("") (0) (0.0) ((Array.zeroCreate<float> 100))
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PDFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PDFL1dll (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PDFL1dll (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PDFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PDFLSHdll (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PDFLSHdll (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PEFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PEFL1dll (LibrarySetup.pressure) (LibrarySetup.energy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PEFL1dll (LibrarySetup.pressure) (LibrarySetup.energy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PEFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PEFLSHdll (LibrarySetup.pressure) (LibrarySetup.energy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PEFLSHdll (LibrarySetup.pressure) (LibrarySetup.energy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PHFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PHFL1dll (LibrarySetup.pressure) (LibrarySetup.enthalpy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PHFL1dll (LibrarySetup.pressure) (LibrarySetup.enthalpy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PHFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PHFLSHdll (LibrarySetup.pressure) (LibrarySetup.enthalpy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PHFLSHdll (LibrarySetup.pressure) (LibrarySetup.enthalpy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PHI0dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PHI0dll (0) (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PHI0dll (0) (0) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PHIDERVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PHIDERVdll (1) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PHIDERVdll (1) (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PHIHMXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PHIHMXdll (0) (0) (1.0) (1.0) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PHIHMXdll (0) (0) (1.0) (1.0) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PHIKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PHIKdll (1) (0) (0) (1.0) (1.0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PHIKdll (1) (0) (0) (1.0) (1.0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PHIMIXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PHIMIXdll (1) (1) (0) (0) (1.0) (1.0) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PHIMIXdll (1) (1) (0) (0) (1.0) (1.0) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PHIXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PHIXdll (0) (0) (1.0) (1.0) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PHIXdll (0) (0) (1.0) (1.0) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PQFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PQFLSHdll (LibrarySetup.pressure) (0.0) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PQFLSHdll (LibrarySetup.pressure) (0.0) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PREOSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        NativeDirect.PREOSdll 2
        let nativeP = NativeDirect.PRESSdll LibrarySetup.temperature LibrarySetup.density LibrarySetup.composition
        LibrarySetup.resetWater ()
        RefProp.PREOSdll 2
        let wrapperP = NativeDirect.PRESSdll LibrarySetup.temperature LibrarySetup.density LibrarySetup.composition
        Compare.equal nativeP wrapperP

    [<TestMethod>]
    member _.PRESSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PRESSdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PRESSdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PSATKdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PSATKdll (1) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PSATKdll (1) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PSFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PSFL1dll (LibrarySetup.pressure) (LibrarySetup.entropy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PSFL1dll (LibrarySetup.pressure) (LibrarySetup.entropy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PSFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.PSFLSHdll (LibrarySetup.pressure) (LibrarySetup.entropy) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.PSFLSHdll (LibrarySetup.pressure) (LibrarySetup.entropy) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.PUREFLDdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        NativeDirect.PUREFLDdll 1
        let nativeInfo = NativeDirect.INFOdll 1
        RefProp.PUREFLDdll 1
        let wrapperInfo = NativeDirect.INFOdll 1
        Compare.equal nativeInfo wrapperInfo

    [<TestMethod>]
    member _.QMASSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.QMASSdll (0.0) (LibrarySetup.composition) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.QMASSdll (0.0) (LibrarySetup.composition) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.QMOLEdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.QMOLEdll (0.0) (LibrarySetup.composition) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.QMOLEdll (0.0) (LibrarySetup.composition) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.RDXHMXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.RDXHMXdll (0) (1) (1) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.RDXHMXdll (0) (1) (1) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.REDXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.REDXdll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.REDXdll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.REFPROP1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.REFPROP1dll ("TP") ("D") (0) (0) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.REFPROP1dll ("TP") ("D") (0) (0) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.REFPROP2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.REFPROP2dll (LibrarySetup.fluidFile) ("TP") ("D") (0) (0) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.REFPROP2dll (LibrarySetup.fluidFile) ("TP") ("D") (0) (0) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.REFPROPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.REFPROPdll (LibrarySetup.fluidFile) ("TP") ("D") (0) (0) (0) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.REFPROPdll (LibrarySetup.fluidFile) ("TP") ("D") (0) (0) (0) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.RESIDUALdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.RESIDUALdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.RESIDUALdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.RIEMdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.RIEMdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.RIEMdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.RMIX2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.RMIX2dll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.RMIX2dll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.RPVersion_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.RPVersion ()
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.RPVersion ()
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATDdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATDdll (LibrarySetup.density) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATDdll (LibrarySetup.density) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATESTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATESTdll (0) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATESTdll (0) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATEdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATEdll (LibrarySetup.energy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATEdll (LibrarySetup.energy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATGUESSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATGUESSdll (1) (0) (LibrarySetup.composition) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.enthalpy) (LibrarySetup.entropy) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATGUESSdll (1) (0) (LibrarySetup.composition) (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.density) (LibrarySetup.enthalpy) (LibrarySetup.entropy) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATGVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATGVdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0.5) (LibrarySetup.pressure) (0) (0) (1) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATGVdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0.5) (LibrarySetup.pressure) (0) (0) (1) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATHdll (LibrarySetup.enthalpy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATHdll (LibrarySetup.enthalpy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATPESTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATPESTdll (LibrarySetup.pressure) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATPESTdll (LibrarySetup.pressure) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATPdll (LibrarySetup.pressure) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATPdll (LibrarySetup.pressure) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATSPLNdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATSPLNdll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATSPLNdll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATSdll (LibrarySetup.entropy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATSdll (LibrarySetup.entropy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATTESTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATTESTdll (LibrarySetup.temperature) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATTESTdll (LibrarySetup.temperature) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATTPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATTPdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0) (0) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATTPdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (0) (0) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SATTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SATTdll (LibrarySetup.temperature) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SATTdll (LibrarySetup.temperature) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SETAGAdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SETAGAdll ()
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SETAGAdll ()
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SETFLUIDSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SETFLUIDSdll (LibrarySetup.fluidFile)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SETFLUIDSdll (LibrarySetup.fluidFile)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SETKTVdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SETKTVdll (1) (1) ("LJ ") ((Array.zeroCreate<float> 6)) ("HMX.BNC")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SETKTVdll (1) (1) ("LJ ") ((Array.zeroCreate<float> 6)) ("HMX.BNC")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SETMIXTUREdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SETMIXTUREdll ("R410A.MIX")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SETMIXTUREdll ("R410A.MIX")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SETMIXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SETMIXdll ("R410A.MIX") ("HMX.BNC") ("DEF")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SETMIXdll ("R410A.MIX") ("HMX.BNC") ("DEF")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SETMODdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SETMODdll (1) ("EOS") ("NBS") ("NBS")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SETMODdll (1) ("EOS") ("NBS") ("NBS")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SETNCdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        NativeDirect.SETNCdll 1
        let nativeW = NativeDirect.WMOLdll LibrarySetup.composition
        RefProp.SETNCdll 1
        let wrapperW = NativeDirect.WMOLdll LibrarySetup.composition
        Compare.equal nativeW wrapperW

    [<TestMethod>]
    member _.SETPATHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        NativeDirect.SETPATHdll LibrarySetup.fluidDirectory
        let nativeAfter = NativeDirect.SETUPdll 1 LibrarySetup.fluidFile "HMX.BNC" "DEF"
        let nativeName = NativeDirect.NAMEdll 1
        RefProp.SETPATHdll LibrarySetup.fluidDirectory
        let wrapperAfter = NativeDirect.SETUPdll 1 LibrarySetup.fluidFile "HMX.BNC" "DEF"
        let wrapperName = NativeDirect.NAMEdll 1
        Compare.equal nativeAfter wrapperAfter
        Compare.equal nativeName wrapperName

    [<TestMethod>]
    member _.SETREFDIRdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        NativeDirect.SETREFDIRdll LibrarySetup.fluidDirectory
        let nativeDir = NativeDirect.GETREFDIRdll ()
        RefProp.SETREFDIRdll LibrarySetup.fluidDirectory
        let wrapperDir = NativeDirect.GETREFDIRdll ()
        Compare.equal nativeDir wrapperDir

    [<TestMethod>]
    member _.SETREFdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SETREFdll ("DEF") (1) (LibrarySetup.composition) (0.0) (0.0) (LibrarySetup.temperature) (LibrarySetup.pressure)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SETREFdll ("DEF") (1) (LibrarySetup.composition) (0.0) (0.0) (LibrarySetup.temperature) (LibrarySetup.pressure)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SETUPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SETUPdll (1) (LibrarySetup.fluidFile) ("HMX.BNC") ("DEF")
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SETUPdll (1) (LibrarySetup.fluidFile) ("HMX.BNC") ("DEF")
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SPLNROOTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SPLNROOTdll (1) (1) (0.0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SPLNROOTdll (1) (1) (0.0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SPLNVALdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SPLNVALdll (1) (1) (LibrarySetup.temperature)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SPLNVALdll (1) (1) (LibrarySetup.temperature)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.STNdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.STNdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.STNdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SUBLPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SUBLPdll (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SUBLPdll (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SUBLTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SUBLTdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SUBLTdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SURFTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SURFTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SURFTdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.SURTENdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.SURTENdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.SURTENdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.density) (LibrarySetup.composition) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TDFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TDFLSHdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TDFLSHdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TEFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TEFL1dll (LibrarySetup.temperature) (LibrarySetup.energy) (LibrarySetup.composition) (0.0) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TEFL1dll (LibrarySetup.temperature) (LibrarySetup.energy) (LibrarySetup.composition) (0.0) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TEFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TEFLSHdll (LibrarySetup.temperature) (LibrarySetup.energy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TEFLSHdll (LibrarySetup.temperature) (LibrarySetup.energy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.THERM0dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.THERM0dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.THERM0dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.THERM2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.THERM2dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.THERM2dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.THERM3dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.THERM3dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.THERM3dll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.THERMdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.THERMdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.THERMdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.THFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.THFL1dll (LibrarySetup.temperature) (LibrarySetup.enthalpy) (LibrarySetup.composition) (0.0) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.THFL1dll (LibrarySetup.temperature) (LibrarySetup.enthalpy) (LibrarySetup.composition) (0.0) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.THFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.THFLSHdll (LibrarySetup.temperature) (LibrarySetup.enthalpy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.THFLSHdll (LibrarySetup.temperature) (LibrarySetup.enthalpy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TPFL2dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TPFL2dll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TPFL2dll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TPFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TPFLSHdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TPFLSHdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TPRHOPRdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TPRHOPRdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TPRHOPRdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TPRHOdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TPRHOdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (1) (0) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TPRHOdll (LibrarySetup.temperature) (LibrarySetup.pressure) (LibrarySetup.composition) (1) (0) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TQFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TQFLSHdll (LibrarySetup.temperature) (0.0) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TQFLSHdll (LibrarySetup.temperature) (0.0) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TRNPRPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TRNPRPdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TRNPRPdll (LibrarySetup.temperature) (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TSATDdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TSATDdll (LibrarySetup.density) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TSATDdll (LibrarySetup.density) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TSATPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TSATPdll (LibrarySetup.pressure) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TSATPdll (LibrarySetup.pressure) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TSFL1dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TSFL1dll (LibrarySetup.temperature) (LibrarySetup.entropy) (LibrarySetup.composition) (0.0) (LibrarySetup.density)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TSFL1dll (LibrarySetup.temperature) (LibrarySetup.entropy) (LibrarySetup.composition) (0.0) (LibrarySetup.density)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.TSFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.TSFLSHdll (LibrarySetup.temperature) (LibrarySetup.entropy) (LibrarySetup.composition) (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.TSFLSHdll (LibrarySetup.temperature) (LibrarySetup.entropy) (LibrarySetup.composition) (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.UNSETAGAdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        NativeDirect.UNSETAGAdll ()
        let nativeP = NativeDirect.PRESSdll LibrarySetup.temperature LibrarySetup.density LibrarySetup.composition
        LibrarySetup.resetWater ()
        RefProp.UNSETAGAdll ()
        let wrapperP = NativeDirect.PRESSdll LibrarySetup.temperature LibrarySetup.density LibrarySetup.composition
        Compare.equal nativeP wrapperP

    [<TestMethod>]
    member _.VAPSPNDLdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.VAPSPNDLdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.VAPSPNDLdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.VIRBAdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.VIRBAdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.VIRBAdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.VIRBCD12dll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.VIRBCD12dll (LibrarySetup.temperature) (LibrarySetup.composition) (0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.VIRBCD12dll (LibrarySetup.temperature) (LibrarySetup.composition) (0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.VIRBCDdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.VIRBCDdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.VIRBCDdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.VIRBdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.VIRBdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.VIRBdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.VIRCAdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.VIRCAdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.VIRCAdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.VIRCdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.VIRCdll (LibrarySetup.temperature) (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.VIRCdll (LibrarySetup.temperature) (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.VIRTAUdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.VIRTAUdll (LibrarySetup.temperature) (LibrarySetup.composition) (0)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.VIRTAUdll (LibrarySetup.temperature) (LibrarySetup.composition) (0)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.WMOLIdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.WMOLIdll (1)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.WMOLIdll (1)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.WMOLdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.WMOLdll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.WMOLdll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.XMASSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.XMASSdll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.XMASSdll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

    [<TestMethod>]
    member _.XMOLEdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeResult = NativeDirect.XMOLEdll (LibrarySetup.composition)
        LibrarySetup.resetWater ()
        let wrapperResult = RefProp.XMOLEdll (LibrarySetup.composition)
        Compare.equal nativeResult wrapperResult

