namespace RefProp.FSharp.Tests

#nowarn "49"

open System
open System.IO
open System.Runtime.InteropServices
open NIST.REFPROP
open NIST.REFPROP.RefProp

/// Independent native calls used only by the comparison tests.
/// This module loads the REFPROP shared library itself and does not
/// call through the F# wrapper marshalling helpers.
module NativeDirect =

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ABFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byte[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ABFL2dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<int> * byte[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ABFLASHdllDelegate = delegate of byte[] * byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ABFLSHdllDelegate = delegate of byte[] * byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type AGdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ALLPROPS0dllDelegate = delegate of byref<int> * int[] * byref<int> * byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ALLPROPS1dllDelegate = delegate of byte[] * byref<int> * byref<float> * byref<float> * float[] * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ALLPROPS20dllDelegate = delegate of byte[] * byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * float[] * float[] * byte[] * int[] * byref<int> * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ALLPROPSdllDelegate = delegate of byte[] * byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * float[] * float[] * byte[] * int[] * byref<int> * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type B12dllDelegate = delegate of byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type BLCRVdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CCRITdllDelegate = delegate of byref<float> * byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CHEMPOTdllDelegate = delegate of byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CP0dllDelegate = delegate of byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CRITPdllDelegate = delegate of float[] * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CRTPNTdllDelegate = delegate of float[] * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CSATKdllDelegate = delegate of byref<int> * byref<float> * byref<int> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CSTARdllDelegate = delegate of byref<float> * byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CV2PKdllDelegate = delegate of byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CVCPKdllDelegate = delegate of byref<int> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type CVCPdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DBDTdllDelegate = delegate of byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DBFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byte[] * byref<float> * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DBFL2dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byte[] * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DDDPdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DDDTdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DEFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DEFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DERVPVTdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DHD1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DHFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DHFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DIELECdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DLSATKdllDelegate = delegate of byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DPDD2dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DPDDdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DPDTdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DPTSATKdllDelegate = delegate of byref<int> * byref<float> * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DQFL2dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DSD1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DSFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DSFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type DVSATKdllDelegate = delegate of byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ENTHALdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ENTROdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ERRMSGdllDelegate = delegate of byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type ESFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type EXCESSdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type FGCTY2dllDelegate = delegate of byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type FGCTYdllDelegate = delegate of byref<float> * byref<float> * float[] * float[] -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type FLAGSdllDelegate = delegate of byte[] * byref<int> * byref<int> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type FPVdllDelegate = delegate of byref<float> * byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type FUGCOFdllDelegate = delegate of byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type GERG04dllDelegate = delegate of byref<int> * byref<int> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type GERG08dllDelegate = delegate of byref<int> * byref<int> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type GETENUMdllDelegate = delegate of byref<int> * byte[] * byref<int> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type GETFIJdllDelegate = delegate of byte[] * float[] * byte[] * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type GETKTVdllDelegate = delegate of byref<int> * byref<int> * byte[] * float[] * byte[] * byte[] * byte[] * byte[] * int * int * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type GETMODdllDelegate = delegate of byref<int> * byte[] * byte[] * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type GETREFDIRdllDelegate = delegate of byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type GIBBSdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type HEATFRMdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type HEATdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type HMXORDERdllDelegate = delegate of byref<int> * byref<int> * byte[] * byte[] * byref<int> * byref<int> * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type HSFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type HSFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type IDCRVdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type INFOdllDelegate = delegate of byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type JICRVdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type JTCRVdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type LIMITKdllDelegate = delegate of byte[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type LIMITSdllDelegate = delegate of byte[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type LIMITXdllDelegate = delegate of byte[] * byref<float> * byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type LIQSPNDLdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type MASSFLUXdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type MAXPdllDelegate = delegate of float[] * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type MAXTdllDelegate = delegate of float[] * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type MELTKdllDelegate = delegate of byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type MELTPdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type MELTTdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type MLTH2OdllDelegate = delegate of byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type NAMEdllDelegate = delegate of byref<int> * byte[] * byte[] * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PASSCMNdllDelegate = delegate of byte[] * byref<int> * byref<int> * byref<int> * byte[] * byref<int> * byref<float> * float[] * byref<int> * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PDFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PDFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PEFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PEFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PHFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PHFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PHI0dllDelegate = delegate of byref<int> * byref<int> * byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PHIDERVdllDelegate = delegate of byref<int> * byref<float> * byref<float> * float[] * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PHIHMXdllDelegate = delegate of byref<int> * byref<int> * byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PHIKdllDelegate = delegate of byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PHIMIXdllDelegate = delegate of byref<int> * byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PHIXdllDelegate = delegate of byref<int> * byref<int> * byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PQFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PREOSdllDelegate = delegate of byref<int> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PRESSdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PSATKdllDelegate = delegate of byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PSFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PSFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type PUREFLDdllDelegate = delegate of byref<int> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type QMASSdllDelegate = delegate of byref<float> * float[] * float[] * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type QMOLEdllDelegate = delegate of byref<float> * float[] * float[] * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type RDXHMXdllDelegate = delegate of byref<int> * byref<int> * byref<int> * float[] * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type REDXdllDelegate = delegate of float[] * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type REFPROP1dllDelegate = delegate of byte[] * byte[] * byref<int> * byref<int> * byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<int> * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type REFPROP2dllDelegate = delegate of byte[] * byte[] * byte[] * byref<int> * byref<int> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<int> * byte[] * int * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type REFPROPdllDelegate = delegate of byte[] * byte[] * byte[] * byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * float[] * float[] * byte[] * byref<int> * float[] * float[] * float[] * byref<float> * byref<int> * byte[] * int * int * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type RESIDUALdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type RIEMdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type RMIX2dllDelegate = delegate of float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type RPVersionDelegate = delegate of byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATDdllDelegate = delegate of byref<float> * float[] * byref<int> * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATESTdllDelegate = delegate of byref<int> * byref<float> * byref<float> * float[] * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATEdllDelegate = delegate of byref<float> * float[] * byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * byref<float> * byref<int> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATGUESSdllDelegate = delegate of byref<int> * byref<int> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATGVdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATHdllDelegate = delegate of byref<float> * float[] * byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * byref<float> * byref<int> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATPESTdllDelegate = delegate of byref<float> * float[] * byref<int> * byref<float> * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATPdllDelegate = delegate of byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATSPLNdllDelegate = delegate of float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATSdllDelegate = delegate of byref<float> * float[] * byref<int> * byref<int> * byref<int> * byref<float> * byref<float> * byref<float> * byref<int> * byref<float> * byref<float> * byref<float> * byref<int> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATTESTdllDelegate = delegate of byref<float> * float[] * byref<int> * byref<float> * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATTPdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<int> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SATTdllDelegate = delegate of byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETAGAdllDelegate = delegate of byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETFLUIDSdllDelegate = delegate of byte[] * byref<int> * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETKTVdllDelegate = delegate of byref<int> * byref<int> * byte[] * float[] * byte[] * byref<int> * byte[] * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETMIXTUREdllDelegate = delegate of byte[] * float[] * byref<int> * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETMIXdllDelegate = delegate of byte[] * byte[] * byte[] * byref<int> * byte[] * float[] * byref<int> * byte[] * int * int * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETMODdllDelegate = delegate of byref<int> * byte[] * byte[] * byte[] * byref<int> * byte[] * int * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETNCdllDelegate = delegate of byref<int> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETPATHdllDelegate = delegate of byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETREFDIRdllDelegate = delegate of byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETREFdllDelegate = delegate of byte[] * byref<int> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SETUPdllDelegate = delegate of byref<int> * byte[] * byte[] * byte[] * byref<int> * byte[] * int * int * int * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SPLNROOTdllDelegate = delegate of byref<int> * byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SPLNVALdllDelegate = delegate of byref<int> * byref<int> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type STNdllDelegate = delegate of byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SUBLPdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SUBLTdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SURFTdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type SURTENdllDelegate = delegate of byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TDFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TEFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TEFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type THERM0dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type THERM2dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type THERM3dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type THERMdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type THFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type THFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TPFL2dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TPFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TPRHOPRdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TPRHOdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<int> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TQFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TRNPRPdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TSATDdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TSATPdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TSFL1dllDelegate = delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type TSFLSHdllDelegate = delegate of byref<float> * byref<float> * float[] * byref<int> * byref<float> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type UNSETAGAdllDelegate = delegate of unit -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type VAPSPNDLdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type VIRBAdllDelegate = delegate of byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type VIRBCD12dllDelegate = delegate of byref<float> * float[] * byref<int> * float[] * float[] * float[] * float[] -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type VIRBCDdllDelegate = delegate of byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type VIRBdllDelegate = delegate of byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type VIRCAdllDelegate = delegate of byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type VIRCdllDelegate = delegate of byref<float> * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type VIRTAUdllDelegate = delegate of byref<float> * float[] * byref<int> * float[] * float[] * float[] * float[] * byref<int> * byte[] * int -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type WMOLIdllDelegate = delegate of byref<int> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type WMOLdllDelegate = delegate of float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type XMASSdllDelegate = delegate of float[] * float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type XMOLEdllDelegate = delegate of float[] * float[] * byref<float> -> unit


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


    let ABFL1dll (a: float) (b: float) (z: float[]) (kph: int) (ab: string) (Dmin: float) (Dmax: float) : ABFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ABFL1dllDelegate> "ABFL1dll" with
        | None ->
            failwith "The native export ABFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = copyArray z
            let mutable kphValue = kph
            let abBytes = encodeString ab 2
            let mutable DminValue = Dmin
            let mutable DmaxValue = Dmax
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&aValue, &bValue, zBuf, &kphValue, abBytes, &DminValue, &DmaxValue, &TValue, &PValue, &DValue, &ierrValue, herrBytes, 2, 255)
            {
                T = TValue
                P = PValue
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let ABFL2dll (a: float) (b: float) (z: float[]) (kq: int) (ksat: int) (ab: string) : ABFL2dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ABFL2dllDelegate> "ABFL2dll" with
        | None ->
            failwith "The native export ABFL2dll could not be loaded from the shared library."
        | Some native ->
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = copyArray z
            let mutable kqValue = kq
            let mutable ksatValue = ksat
            let abBytes = encodeString ab 2
            let mutable TbubValue = 0.0
            let mutable TdewValue = 0.0
            let mutable PbubValue = 0.0
            let mutable PdewValue = 0.0
            let mutable DlbubValue = 0.0
            let mutable DvdewValue = 0.0
            let ybubBuf = Array.zeroCreate<float> 20
            let xdewBuf = Array.zeroCreate<float> 20
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&aValue, &bValue, zBuf, &kqValue, &ksatValue, abBytes, &TbubValue, &TdewValue, &PbubValue, &PdewValue, &DlbubValue, &DvdewValue, ybubBuf, xdewBuf, &TValue, &PValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &ierrValue, herrBytes, 2, 255)
            {
                Tbub = TbubValue
                Tdew = TdewValue
                Pbub = PbubValue
                Pdew = PdewValue
                Dlbub = DlbubValue
                Dvdew = DvdewValue
                ybub = ybubBuf
                xdew = xdewBuf
                T = TValue
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let ABFLASHdll (ab: string) (a: float) (b: float) (z: float[]) (iFlag: int) : ABFLASHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ABFLASHdllDelegate> "ABFLASHdll" with
        | None ->
            failwith "The native export ABFLASHdll could not be loaded from the shared library."
        | Some native ->
            let abBytes = encodeString ab 2
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = copyArray z
            let mutable iFlagValue = iFlag
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(abBytes, &aValue, &bValue, zBuf, &iFlagValue, &TValue, &PValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 2, 255)
            {
                T = TValue
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let ABFLSHdll (ab: string) (a: float) (b: float) (z: float[]) (iFlag: int) : ABFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ABFLSHdllDelegate> "ABFLSHdll" with
        | None ->
            failwith "The native export ABFLSHdll could not be loaded from the shared library."
        | Some native ->
            let abBytes = encodeString ab 2
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = copyArray z
            let mutable iFlagValue = iFlag
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(abBytes, &aValue, &bValue, zBuf, &iFlagValue, &TValue, &PValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 2, 255)
            {
                T = TValue
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let AGdll (T: float) (D: float) (z: float[]) : AGdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<AGdllDelegate> "AGdll" with
        | None ->
            failwith "The native export AGdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable aValue = 0.0
            let mutable gValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &aValue, &gValue)
            {
                a = aValue
                g = gValue
            }

    let ALLPROPS0dll (iIn: int) (iOut: int[]) (iFlag: int) (T: float) (D: float) (z: float[]) : ALLPROPS0dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ALLPROPS0dllDelegate> "ALLPROPS0dll" with
        | None ->
            failwith "The native export ALLPROPS0dll could not be loaded from the shared library."
        | Some native ->
            let mutable iInValue = iIn
            let iOutBuf = copyArray iOut
            let mutable iFlagValue = iFlag
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let OutputBuf = Array.zeroCreate<float> 200
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&iInValue, iOutBuf, &iFlagValue, &TValue, &DValue, zBuf, OutputBuf, &ierrValue, herrBytes, 255)
            {
                Output = OutputBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let ALLPROPS1dll (hOut: string) (iUnits: int) (T: float) (D: float) (z: float[]) : ALLPROPS1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ALLPROPS1dllDelegate> "ALLPROPS1dll" with
        | None ->
            failwith "The native export ALLPROPS1dll could not be loaded from the shared library."
        | Some native ->
            let hOutBytes = encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable cValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hOutBytes, &iUnitsValue, &TValue, &DValue, zBuf, &cValue, &ierrValue, herrBytes, 255, 255)
            {
                c = cValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let ALLPROPS20dll (hOut: string) (iUnits: int) (iMass: int) (iFlag: int) (T: float) (D: float) (z: float[]) : ALLPROPS20dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ALLPROPS20dllDelegate> "ALLPROPS20dll" with
        | None ->
            failwith "The native export ALLPROPS20dll could not be loaded from the shared library."
        | Some native ->
            let hOutBytes = encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable iMassValue = iMass
            let mutable iFlagValue = iFlag
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let OutputBuf = Array.zeroCreate<float> 20
            let hUnitsArrayBytes = Array.zeroCreate<byte> 1000
            let iUCodeArrayBuf = Array.zeroCreate<int> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hOutBytes, &iUnitsValue, &iMassValue, &iFlagValue, &TValue, &DValue, zBuf, OutputBuf, hUnitsArrayBytes, iUCodeArrayBuf, &ierrValue, herrBytes, 255, 1000, 255)
            {
                Output = OutputBuf
                hUnitsArray = decodeString hUnitsArrayBytes
                iUCodeArray = iUCodeArrayBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let ALLPROPSdll (hOut: string) (iUnits: int) (iMass: int) (iFlag: int) (T: float) (D: float) (z: float[]) : ALLPROPSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ALLPROPSdllDelegate> "ALLPROPSdll" with
        | None ->
            failwith "The native export ALLPROPSdll could not be loaded from the shared library."
        | Some native ->
            let hOutBytes = encodeString hOut 10000
            let mutable iUnitsValue = iUnits
            let mutable iMassValue = iMass
            let mutable iFlagValue = iFlag
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let OutputBuf = Array.zeroCreate<float> 200
            let hUnitsArrayBytes = Array.zeroCreate<byte> 10000
            let iUCodeArrayBuf = Array.zeroCreate<int> 200
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hOutBytes, &iUnitsValue, &iMassValue, &iFlagValue, &TValue, &DValue, zBuf, OutputBuf, hUnitsArrayBytes, iUCodeArrayBuf, &ierrValue, herrBytes, 10000, 10000, 255)
            {
                Output = OutputBuf
                hUnitsArray = decodeString hUnitsArrayBytes
                iUCodeArray = iUCodeArrayBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let B12dll (T: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<B12dllDelegate> "B12dll" with
        | None ->
            failwith "The native export B12dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable BValue = 0.0
            native.Invoke(&TValue, zBuf, &BValue)
            BValue

    let BLCRVdll (D: float) (z: float[]) (T: float) : BLCRVdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<BLCRVdllDelegate> "BLCRVdll" with
        | None ->
            failwith "The native export BLCRVdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable TValue = T
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let CCRITdll (T: float) (P: float) (v: float) (z: float[]) : CCRITdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CCRITdllDelegate> "CCRITdll" with
        | None ->
            failwith "The native export CCRITdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let mutable vValue = v
            let zBuf = copyArray z
            let mutable CsValue = 0.0
            let mutable TsValue = 0.0
            let mutable DsValue = 0.0
            let mutable PsValue = 0.0
            let mutable wsValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, &vValue, zBuf, &CsValue, &TsValue, &DsValue, &PsValue, &wsValue, &ierrValue, herrBytes, 255)
            {
                Cs = CsValue
                Ts = TsValue
                Ds = DsValue
                Ps = PsValue
                ws = wsValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let CHEMPOTdll (T: float) (D: float) (z: float[]) : CHEMPOTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CHEMPOTdllDelegate> "CHEMPOTdll" with
        | None ->
            failwith "The native export CHEMPOTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let uBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, uBuf, &ierrValue, herrBytes, 255)
            {
                u = uBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let CP0dll (T: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CP0dllDelegate> "CP0dll" with
        | None ->
            failwith "The native export CP0dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable CpValue = 0.0
            native.Invoke(&TValue, zBuf, &CpValue)
            CpValue

    let CRITPdll (z: float[]) : CRITPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CRITPdllDelegate> "CRITPdll" with
        | None ->
            failwith "The native export CRITPdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = copyArray z
            let mutable TcValue = 0.0
            let mutable PcValue = 0.0
            let mutable DcValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(zBuf, &TcValue, &PcValue, &DcValue, &ierrValue, herrBytes, 255)
            {
                Tc = TcValue
                Pc = PcValue
                Dc = DcValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let CRTPNTdll (z: float[]) (Tc: float) (Pc: float) : CRTPNTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CRTPNTdllDelegate> "CRTPNTdll" with
        | None ->
            failwith "The native export CRTPNTdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = copyArray z
            let mutable TcValue = Tc
            let mutable PcValue = Pc
            let mutable DcValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(zBuf, &TcValue, &PcValue, &DcValue, &ierrValue, herrBytes, 255)
            {
                Tc = TcValue
                Pc = PcValue
                Dc = DcValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let CSATKdll (icomp: int) (T: float) (kph: int) : CSATKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CSATKdllDelegate> "CSATKdll" with
        | None ->
            failwith "The native export CSATKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable kphValue = kph
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable CsatValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &TValue, &kphValue, &PValue, &DValue, &CsatValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                D = DValue
                Csat = CsatValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let CSTARdll (T: float) (P: float) (v: float) (z: float[]) : CSTARdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CSTARdllDelegate> "CSTARdll" with
        | None ->
            failwith "The native export CSTARdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let mutable vValue = v
            let zBuf = copyArray z
            let mutable CsValue = 0.0
            let mutable TsValue = 0.0
            let mutable DsValue = 0.0
            let mutable PsValue = 0.0
            let mutable wsValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, &vValue, zBuf, &CsValue, &TsValue, &DsValue, &PsValue, &wsValue, &ierrValue, herrBytes, 255)
            {
                Cs = CsValue
                Ts = TsValue
                Ds = DsValue
                Ps = PsValue
                ws = wsValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let CV2PKdll (icomp: int) (T: float) (D: float) : CV2PKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CV2PKdllDelegate> "CV2PKdll" with
        | None ->
            failwith "The native export CV2PKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable DValue = D
            let mutable Cv2pValue = 0.0
            let mutable CsatValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &TValue, &DValue, &Cv2pValue, &CsatValue, &ierrValue, herrBytes, 255)
            {
                Cv2p = Cv2pValue
                Csat = CsatValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let CVCPKdll (icomp: int) (T: float) (D: float) : CVCPKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CVCPKdllDelegate> "CVCPKdll" with
        | None ->
            failwith "The native export CVCPKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable DValue = D
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            native.Invoke(&icompValue, &TValue, &DValue, &CvValue, &CpValue)
            {
                Cv = CvValue
                Cp = CpValue
            }

    let CVCPdll (T: float) (D: float) (z: float[]) : CVCPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<CVCPdllDelegate> "CVCPdll" with
        | None ->
            failwith "The native export CVCPdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &CvValue, &CpValue)
            {
                Cv = CvValue
                Cp = CpValue
            }

    let DBDTdll (T: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DBDTdllDelegate> "DBDTdll" with
        | None ->
            failwith "The native export DBDTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable dBTValue = 0.0
            native.Invoke(&TValue, zBuf, &dBTValue)
            dBTValue

    let DBFL1dll (D: float) (b: float) (z: float[]) (hab: string) : DBFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DBFL1dllDelegate> "DBFL1dll" with
        | None ->
            failwith "The native export DBFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable bValue = b
            let zBuf = copyArray z
            let habBytes = encodeString hab 2
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &bValue, zBuf, habBytes, &TValue, &PValue, &ierrValue, herrBytes, 2, 255)
            {
                T = TValue
                P = PValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DBFL2dll (D: float) (b: float) (z: float[]) (kq: int) (ab: string) : DBFL2dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DBFL2dllDelegate> "DBFL2dll" with
        | None ->
            failwith "The native export DBFL2dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable bValue = b
            let zBuf = copyArray z
            let mutable kqValue = kq
            let abBytes = encodeString ab 2
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &bValue, zBuf, &kqValue, abBytes, &TValue, &PValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &ierrValue, herrBytes, 2, 255)
            {
                T = TValue
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DDDPdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DDDPdllDelegate> "DDDPdll" with
        | None ->
            failwith "The native export DDDPdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable dDdPValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dDdPValue)
            dDdPValue

    let DDDTdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DDDTdllDelegate> "DDDTdll" with
        | None ->
            failwith "The native export DDDTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable dDdTValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dDdTValue)
            dDdTValue

    let DEFL1dll (D: float) (e: float) (z: float[]) : DEFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DEFL1dllDelegate> "DEFL1dll" with
        | None ->
            failwith "The native export DEFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable eValue = e
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &eValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DEFLSHdll (D: float) (e: float) (z: float[]) : DEFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DEFLSHdllDelegate> "DEFLSHdll" with
        | None ->
            failwith "The native export DEFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable eValue = e
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &eValue, zBuf, &TValue, &PValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DERVPVTdll (T: float) (D: float) (z: float[]) : DERVPVTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DERVPVTdllDelegate> "DERVPVTdll" with
        | None ->
            failwith "The native export DERVPVTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable dPdDValue = 0.0
            let mutable dPdTValue = 0.0
            let mutable d2PdD2Value = 0.0
            let mutable d2PdT2Value = 0.0
            let mutable d2PdTDValue = 0.0
            let mutable dDdPValue = 0.0
            let mutable dDdTValue = 0.0
            let mutable d2DdP2Value = 0.0
            let mutable d2DdT2Value = 0.0
            let mutable d2DdPTValue = 0.0
            let mutable dTdPValue = 0.0
            let mutable dTdDValue = 0.0
            let mutable d2TdP2Value = 0.0
            let mutable d2TdD2Value = 0.0
            let mutable d2TdPDValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dPdDValue, &dPdTValue, &d2PdD2Value, &d2PdT2Value, &d2PdTDValue, &dDdPValue, &dDdTValue, &d2DdP2Value, &d2DdT2Value, &d2DdPTValue, &dTdPValue, &dTdDValue, &d2TdP2Value, &d2TdD2Value, &d2TdPDValue)
            {
                dPdD = dPdDValue
                dPdT = dPdTValue
                d2PdD2 = d2PdD2Value
                d2PdT2 = d2PdT2Value
                d2PdTD = d2PdTDValue
                dDdP = dDdPValue
                dDdT = dDdTValue
                d2DdP2 = d2DdP2Value
                d2DdT2 = d2DdT2Value
                d2DdPT = d2DdPTValue
                dTdP = dTdPValue
                dTdD = dTdDValue
                d2TdP2 = d2TdP2Value
                d2TdD2 = d2TdD2Value
                d2TdPD = d2TdPDValue
            }

    let DHD1dll (T: float) (D: float) (z: float[]) : DHD1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DHD1dllDelegate> "DHD1dll" with
        | None ->
            failwith "The native export DHD1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable dhdt_dValue = 0.0
            let mutable dhdt_pValue = 0.0
            let mutable dhdd_tValue = 0.0
            let mutable dhdd_pValue = 0.0
            let mutable dhdp_tValue = 0.0
            let mutable dhdp_dValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dhdt_dValue, &dhdt_pValue, &dhdd_tValue, &dhdd_pValue, &dhdp_tValue, &dhdp_dValue)
            {
                dhdt_d = dhdt_dValue
                dhdt_p = dhdt_pValue
                dhdd_t = dhdd_tValue
                dhdd_p = dhdd_pValue
                dhdp_t = dhdp_tValue
                dhdp_d = dhdp_dValue
            }

    let DHFL1dll (D: float) (h: float) (z: float[]) : DHFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DHFL1dllDelegate> "DHFL1dll" with
        | None ->
            failwith "The native export DHFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable hValue = h
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &hValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DHFLSHdll (D: float) (h: float) (z: float[]) : DHFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DHFLSHdllDelegate> "DHFLSHdll" with
        | None ->
            failwith "The native export DHFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable hValue = h
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &hValue, zBuf, &TValue, &PValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DIELECdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DIELECdllDelegate> "DIELECdll" with
        | None ->
            failwith "The native export DIELECdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable deValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &deValue)
            deValue

    let DLSATKdll (icomp: int) (T: float) : DLSATKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DLSATKdllDelegate> "DLSATKdll" with
        | None ->
            failwith "The native export DLSATKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &TValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DPDD2dll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DPDD2dllDelegate> "DPDD2dll" with
        | None ->
            failwith "The native export DPDD2dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable d2PdD2Value = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &d2PdD2Value)
            d2PdD2Value

    let DPDDdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DPDDdllDelegate> "DPDDdll" with
        | None ->
            failwith "The native export DPDDdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable dPdDValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dPdDValue)
            dPdDValue

    let DPDTdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DPDTdllDelegate> "DPDTdll" with
        | None ->
            failwith "The native export DPDTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable dPdTValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dPdTValue)
            dPdTValue

    let DPTSATKdll (icomp: int) (T: float) (kph: int) : DPTSATKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DPTSATKdllDelegate> "DPTSATKdll" with
        | None ->
            failwith "The native export DPTSATKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable kphValue = kph
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable CsatValue = 0.0
            let mutable dPdTValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &TValue, &kphValue, &PValue, &DValue, &CsatValue, &dPdTValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                D = DValue
                Csat = CsatValue
                dPdT = dPdTValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DQFL2dll (D: float) (q: float) (z: float[]) (kq: int) : DQFL2dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DQFL2dllDelegate> "DQFL2dll" with
        | None ->
            failwith "The native export DQFL2dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable qValue = q
            let zBuf = copyArray z
            let mutable kqValue = kq
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &qValue, zBuf, &kqValue, &TValue, &PValue, &DlValue, &DvValue, xBuf, yBuf, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DSD1dll (T: float) (D: float) (z: float[]) : DSD1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DSD1dllDelegate> "DSD1dll" with
        | None ->
            failwith "The native export DSD1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable dsdt_dValue = 0.0
            let mutable dsdt_pValue = 0.0
            let mutable dsdd_tValue = 0.0
            let mutable dsdd_pValue = 0.0
            let mutable dsdp_tValue = 0.0
            let mutable dsdp_dValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dsdt_dValue, &dsdt_pValue, &dsdd_tValue, &dsdd_pValue, &dsdp_tValue, &dsdp_dValue)
            {
                dsdt_d = dsdt_dValue
                dsdt_p = dsdt_pValue
                dsdd_t = dsdd_tValue
                dsdd_p = dsdd_pValue
                dsdp_t = dsdp_tValue
                dsdp_d = dsdp_dValue
            }

    let DSFL1dll (D: float) (s: float) (z: float[]) : DSFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DSFL1dllDelegate> "DSFL1dll" with
        | None ->
            failwith "The native export DSFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &sValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DSFLSHdll (D: float) (s: float) (z: float[]) : DSFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DSFLSHdllDelegate> "DSFLSHdll" with
        | None ->
            failwith "The native export DSFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &sValue, zBuf, &TValue, &PValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &hValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                h = hValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let DVSATKdll (icomp: int) (T: float) : DVSATKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<DVSATKdllDelegate> "DVSATKdll" with
        | None ->
            failwith "The native export DVSATKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &TValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let ENTHALdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ENTHALdllDelegate> "ENTHALdll" with
        | None ->
            failwith "The native export ENTHALdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable hValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &hValue)
            hValue

    let ENTROdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ENTROdllDelegate> "ENTROdll" with
        | None ->
            failwith "The native export ENTROdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable sValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &sValue)
            sValue

    let ERRMSGdll (ierr: int) : string =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ERRMSGdllDelegate> "ERRMSGdll" with
        | None ->
            failwith "The native export ERRMSGdll could not be loaded from the shared library."
        | Some native ->
            let mutable ierrValue = ierr
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ierrValue, herrBytes, 255)
            decodeString herrBytes

    let ESFLSHdll (e: float) (s: float) (z: float[]) : ESFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<ESFLSHdllDelegate> "ESFLSHdll" with
        | None ->
            failwith "The native export ESFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable eValue = e
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable hValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&eValue, &sValue, zBuf, &TValue, &PValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &hValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                h = hValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let EXCESSdll (T: float) (P: float) (z: float[]) (kph: int) (D: float) : EXCESSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<EXCESSdllDelegate> "EXCESSdll" with
        | None ->
            failwith "The native export EXCESSdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable DValue = D
            let mutable vEValue = 0.0
            let mutable eEValue = 0.0
            let mutable hEValue = 0.0
            let mutable sEValue = 0.0
            let mutable aEValue = 0.0
            let mutable gEValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, zBuf, &kphValue, &DValue, &vEValue, &eEValue, &hEValue, &sEValue, &aEValue, &gEValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                vE = vEValue
                eE = eEValue
                hE = hEValue
                sE = sEValue
                aE = aEValue
                gE = gEValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let FGCTY2dll (T: float) (D: float) (z: float[]) : FGCTY2dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<FGCTY2dllDelegate> "FGCTY2dll" with
        | None ->
            failwith "The native export FGCTY2dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let fBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, fBuf, &ierrValue, herrBytes, 255)
            {
                f = fBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let FGCTYdll (T: float) (D: float) (z: float[]) : float[] =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<FGCTYdllDelegate> "FGCTYdll" with
        | None ->
            failwith "The native export FGCTYdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let fBuf = Array.zeroCreate<float> 20
            native.Invoke(&TValue, &DValue, zBuf, fBuf)
            fBuf

    let FLAGSdll (hFlag: string) (jFlag: int) : FLAGSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<FLAGSdllDelegate> "FLAGSdll" with
        | None ->
            failwith "The native export FLAGSdll could not be loaded from the shared library."
        | Some native ->
            let hFlagBytes = encodeString hFlag 255
            let mutable jFlagValue = jFlag
            let mutable kFlagValue = 0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hFlagBytes, &jFlagValue, &kFlagValue, &ierrValue, herrBytes, 255, 255)
            {
                kFlag = kFlagValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let FPVdll (T: float) (D: float) (P: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<FPVdllDelegate> "FPVdll" with
        | None ->
            failwith "The native export FPVdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable FpvxValue = 0.0
            native.Invoke(&TValue, &DValue, &PValue, zBuf, &FpvxValue)
            FpvxValue

    let FUGCOFdll (T: float) (D: float) (z: float[]) : FUGCOFdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<FUGCOFdllDelegate> "FUGCOFdll" with
        | None ->
            failwith "The native export FUGCOFdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let phiBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, phiBuf, &ierrValue, herrBytes, 255)
            {
                phi = phiBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let GERG04dll (ncomp: int) (iFlag: int) : GERG04dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<GERG04dllDelegate> "GERG04dll" with
        | None ->
            failwith "The native export GERG04dll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            let mutable iFlagValue = iFlag
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ncompValue, &iFlagValue, &ierrValue, herrBytes, 255)
            {
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let GERG08dll (ncomp: int) (iFlag: int) : GERG08dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<GERG08dllDelegate> "GERG08dll" with
        | None ->
            failwith "The native export GERG08dll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            let mutable iFlagValue = iFlag
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ncompValue, &iFlagValue, &ierrValue, herrBytes, 255)
            {
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let GETENUMdll (iFlag: int) (hEnum: string) : GETENUMdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<GETENUMdllDelegate> "GETENUMdll" with
        | None ->
            failwith "The native export GETENUMdll could not be loaded from the shared library."
        | Some native ->
            let mutable iFlagValue = iFlag
            let hEnumBytes = encodeString hEnum 255
            let mutable iEnumValue = 0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&iFlagValue, hEnumBytes, &iEnumValue, &ierrValue, herrBytes, 255, 255)
            {
                iEnum = iEnumValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let GETFIJdll (hmodij: string) : GETFIJdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<GETFIJdllDelegate> "GETFIJdll" with
        | None ->
            failwith "The native export GETFIJdll could not be loaded from the shared library."
        | Some native ->
            let hmodijBytes = encodeString hmodij 3
            let fijBuf = Array.zeroCreate<float> 6
            let hfijBytes = Array.zeroCreate<byte> 255
            let hmxrulBytes = Array.zeroCreate<byte> 255
            native.Invoke(hmodijBytes, fijBuf, hfijBytes, hmxrulBytes, 3, 255, 255)
            {
                fij = fijBuf
                hfij = decodeString hfijBytes
                hmxrul = decodeString hmxrulBytes
            }

    let GETKTVdll (icomp: int) (jcomp: int) : GETKTVdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<GETKTVdllDelegate> "GETKTVdll" with
        | None ->
            failwith "The native export GETKTVdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable jcompValue = jcomp
            let hmodijBytes = Array.zeroCreate<byte> 3
            let fijBuf = Array.zeroCreate<float> 6
            let hFmixBytes = Array.zeroCreate<byte> 255
            let hfijBytes = Array.zeroCreate<byte> 255
            let hbinpBytes = Array.zeroCreate<byte> 255
            let hmxrulBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &jcompValue, hmodijBytes, fijBuf, hFmixBytes, hfijBytes, hbinpBytes, hmxrulBytes, 3, 255, 255, 255, 255)
            {
                hmodij = decodeString hmodijBytes
                fij = fijBuf
                hFmix = decodeString hFmixBytes
                hfij = decodeString hfijBytes
                hbinp = decodeString hbinpBytes
                hmxrul = decodeString hmxrulBytes
            }

    let GETMODdll (icomp: int) (htype: string) : GETMODdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<GETMODdllDelegate> "GETMODdll" with
        | None ->
            failwith "The native export GETMODdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let htypeBytes = encodeString htype 3
            let hcodeBytes = Array.zeroCreate<byte> 3
            let hciteBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, htypeBytes, hcodeBytes, hciteBytes, 3, 3, 255)
            {
                hcode = decodeString hcodeBytes
                hcite = decodeString hciteBytes
            }

    let GETREFDIRdll () : string =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<GETREFDIRdllDelegate> "GETREFDIRdll" with
        | None ->
            failwith "The native export GETREFDIRdll could not be loaded from the shared library."
        | Some native ->
            let hpthBytes = Array.zeroCreate<byte> 255
            native.Invoke(hpthBytes, 255)
            decodeString hpthBytes

    let GIBBSdll (T: float) (D: float) (z: float[]) : GIBBSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<GIBBSdllDelegate> "GIBBSdll" with
        | None ->
            failwith "The native export GIBBSdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable arValue = 0.0
            let mutable grValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &arValue, &grValue)
            {
                ar = arValue
                gr = grValue
            }

    let HEATFRMdll (T: float) (D: float) (z: float[]) : HEATFRMdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<HEATFRMdllDelegate> "HEATFRMdll" with
        | None ->
            failwith "The native export HEATFRMdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable hFrmValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, &hFrmValue, &ierrValue, herrBytes, 255)
            {
                hFrm = hFrmValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let HEATdll (T: float) (D: float) (z: float[]) : HEATdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<HEATdllDelegate> "HEATdll" with
        | None ->
            failwith "The native export HEATdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable hgValue = 0.0
            let mutable hnValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, &hgValue, &hnValue, &ierrValue, herrBytes, 255)
            {
                hg = hgValue
                hn = hnValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let HMXORDERdll (i: int) (j: int) : HMXORDERdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<HMXORDERdllDelegate> "HMXORDERdll" with
        | None ->
            failwith "The native export HMXORDERdll could not be loaded from the shared library."
        | Some native ->
            let mutable iValue = i
            let mutable jValue = j
            let hcasiBytes = Array.zeroCreate<byte> 255
            let hcasjBytes = Array.zeroCreate<byte> 255
            let mutable iFlagValue = 0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&iValue, &jValue, hcasiBytes, hcasjBytes, &iFlagValue, &ierrValue, herrBytes, 255, 255, 255)
            {
                hcasi = decodeString hcasiBytes
                hcasj = decodeString hcasjBytes
                iFlag = iFlagValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let HSFL1dll (h: float) (s: float) (z: float[]) (Dmin: float) (Dmax: float) : HSFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<HSFL1dllDelegate> "HSFL1dll" with
        | None ->
            failwith "The native export HSFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable hValue = h
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable DminValue = Dmin
            let mutable DmaxValue = Dmax
            let mutable TValue = 0.0
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&hValue, &sValue, zBuf, &DminValue, &DmaxValue, &TValue, &DValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let HSFLSHdll (h: float) (s: float) (z: float[]) : HSFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<HSFLSHdllDelegate> "HSFLSHdll" with
        | None ->
            failwith "The native export HSFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable hValue = h
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&hValue, &sValue, zBuf, &TValue, &PValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let IDCRVdll (D: float) (z: float[]) (T: float) : IDCRVdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<IDCRVdllDelegate> "IDCRVdll" with
        | None ->
            failwith "The native export IDCRVdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable TValue = T
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let INFOdll (icomp: int) : INFOdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<INFOdllDelegate> "INFOdll" with
        | None ->
            failwith "The native export INFOdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable wmmValue = 0.0
            let mutable TtrpValue = 0.0
            let mutable TnbptValue = 0.0
            let mutable TcValue = 0.0
            let mutable PcValue = 0.0
            let mutable DcValue = 0.0
            let mutable ZcValue = 0.0
            let mutable acfValue = 0.0
            let mutable dipValue = 0.0
            let mutable RgasValue = 0.0
            native.Invoke(&icompValue, &wmmValue, &TtrpValue, &TnbptValue, &TcValue, &PcValue, &DcValue, &ZcValue, &acfValue, &dipValue, &RgasValue)
            {
                wmm = wmmValue
                Ttrp = TtrpValue
                Tnbpt = TnbptValue
                Tc = TcValue
                Pc = PcValue
                Dc = DcValue
                Zc = ZcValue
                acf = acfValue
                dip = dipValue
                Rgas = RgasValue
            }

    let JICRVdll (D: float) (z: float[]) (T: float) : JICRVdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<JICRVdllDelegate> "JICRVdll" with
        | None ->
            failwith "The native export JICRVdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable TValue = T
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let JTCRVdll (D: float) (z: float[]) (T: float) : JTCRVdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<JTCRVdllDelegate> "JTCRVdll" with
        | None ->
            failwith "The native export JTCRVdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable TValue = T
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let LIMITKdll (htyp: string) (icomp: int) (T: float) (D: float) (P: float) : LIMITKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<LIMITKdllDelegate> "LIMITKdll" with
        | None ->
            failwith "The native export LIMITKdll could not be loaded from the shared library."
        | Some native ->
            let htypBytes = encodeString htyp 3
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable DValue = D
            let mutable PValue = P
            let mutable TminValue = 0.0
            let mutable TmaxValue = 0.0
            let mutable DmaxValue = 0.0
            let mutable PmaxValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(htypBytes, &icompValue, &TValue, &DValue, &PValue, &TminValue, &TmaxValue, &DmaxValue, &PmaxValue, &ierrValue, herrBytes, 3, 255)
            {
                Tmin = TminValue
                Tmax = TmaxValue
                Dmax = DmaxValue
                Pmax = PmaxValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let LIMITSdll (htyp: string) (z: float[]) : LIMITSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<LIMITSdllDelegate> "LIMITSdll" with
        | None ->
            failwith "The native export LIMITSdll could not be loaded from the shared library."
        | Some native ->
            let htypBytes = encodeString htyp 3
            let zBuf = copyArray z
            let mutable TminValue = 0.0
            let mutable TmaxValue = 0.0
            let mutable DmaxValue = 0.0
            let mutable PmaxValue = 0.0
            native.Invoke(htypBytes, zBuf, &TminValue, &TmaxValue, &DmaxValue, &PmaxValue, 3)
            {
                Tmin = TminValue
                Tmax = TmaxValue
                Dmax = DmaxValue
                Pmax = PmaxValue
            }

    let LIMITXdll (htyp: string) (T: float) (D: float) (P: float) (z: float[]) : LIMITXdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<LIMITXdllDelegate> "LIMITXdll" with
        | None ->
            failwith "The native export LIMITXdll could not be loaded from the shared library."
        | Some native ->
            let htypBytes = encodeString htyp 3
            let mutable TValue = T
            let mutable DValue = D
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable TminValue = 0.0
            let mutable TmaxValue = 0.0
            let mutable DmaxValue = 0.0
            let mutable PmaxValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(htypBytes, &TValue, &DValue, &PValue, zBuf, &TminValue, &TmaxValue, &DmaxValue, &PmaxValue, &ierrValue, herrBytes, 3, 255)
            {
                Tmin = TminValue
                Tmax = TmaxValue
                Dmax = DmaxValue
                Pmax = PmaxValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let LIQSPNDLdll (T: float) (z: float[]) : LIQSPNDLdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<LIQSPNDLdllDelegate> "LIQSPNDLdll" with
        | None ->
            failwith "The native export LIQSPNDLdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let MASSFLUXdll (Tm: float) (P: float) (z: float[]) (beta: float) (rf: float) : MASSFLUXdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<MASSFLUXdllDelegate> "MASSFLUXdll" with
        | None ->
            failwith "The native export MASSFLUXdll could not be loaded from the shared library."
        | Some native ->
            let mutable TmValue = Tm
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable betaValue = beta
            let mutable rfValue = rf
            let mutable fluxmValue = 0.0
            let mutable CsValue = 0.0
            let mutable T0Value = 0.0
            let mutable P0Value = 0.0
            let mutable xMachValue = 0.0
            let mutable uValue = 0.0
            let mutable TsValue = 0.0
            let mutable PsValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TmValue, &PValue, zBuf, &betaValue, &rfValue, &fluxmValue, &CsValue, &T0Value, &P0Value, &xMachValue, &uValue, &TsValue, &PsValue, &ierrValue, herrBytes, 255)
            {
                fluxm = fluxmValue
                Cs = CsValue
                T0 = T0Value
                P0 = P0Value
                xMach = xMachValue
                u = uValue
                Ts = TsValue
                Ps = PsValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let MAXPdll (z: float[]) : MAXPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<MAXPdllDelegate> "MAXPdll" with
        | None ->
            failwith "The native export MAXPdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = copyArray z
            let mutable TmValue = 0.0
            let mutable PmValue = 0.0
            let mutable DmValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(zBuf, &TmValue, &PmValue, &DmValue, &ierrValue, herrBytes, 255)
            {
                Tm = TmValue
                Pm = PmValue
                Dm = DmValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let MAXTdll (z: float[]) : MAXTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<MAXTdllDelegate> "MAXTdll" with
        | None ->
            failwith "The native export MAXTdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = copyArray z
            let mutable TmValue = 0.0
            let mutable PmValue = 0.0
            let mutable DmValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(zBuf, &TmValue, &PmValue, &DmValue, &ierrValue, herrBytes, 255)
            {
                Tm = TmValue
                Pm = PmValue
                Dm = DmValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let MELTKdll (icomp: int) (T: float) : MELTKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<MELTKdllDelegate> "MELTKdll" with
        | None ->
            failwith "The native export MELTKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable PValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &TValue, &PValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let MELTPdll (P: float) (z: float[]) : MELTPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<MELTPdllDelegate> "MELTPdll" with
        | None ->
            failwith "The native export MELTPdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let MELTTdll (T: float) (z: float[]) : MELTTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<MELTTdllDelegate> "MELTTdll" with
        | None ->
            failwith "The native export MELTTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable PValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &PValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let MLTH2Odll (T: float) : MLTH2OdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<MLTH2OdllDelegate> "MLTH2Odll" with
        | None ->
            failwith "The native export MLTH2Odll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable P1Value = 0.0
            let mutable P2Value = 0.0
            native.Invoke(&TValue, &P1Value, &P2Value)
            {
                P1 = P1Value
                P2 = P2Value
            }

    let NAMEdll (icomp: int) : NAMEdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<NAMEdllDelegate> "NAMEdll" with
        | None ->
            failwith "The native export NAMEdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let hnamBytes = Array.zeroCreate<byte> 12
            let hn80Bytes = Array.zeroCreate<byte> 80
            let hcasnBytes = Array.zeroCreate<byte> 12
            native.Invoke(&icompValue, hnamBytes, hn80Bytes, hcasnBytes, 12, 80, 12)
            {
                hnam = decodeString hnamBytes
                hn80 = decodeString hn80Bytes
                hcasn = decodeString hcasnBytes
            }

    let PASSCMNdll (hvr: string) (iset: int) (icomp: int) (jcomp: int) (hstr: string) (ilng: int) (dbl: float) (arr: float[]) : PASSCMNdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PASSCMNdllDelegate> "PASSCMNdll" with
        | None ->
            failwith "The native export PASSCMNdll could not be loaded from the shared library."
        | Some native ->
            let hvrBytes = encodeString hvr 255
            let mutable isetValue = iset
            let mutable icompValue = icomp
            let mutable jcompValue = jcomp
            let hstrBytes = encodeString hstr 255
            let mutable ilngValue = ilng
            let mutable dblValue = dbl
            let arrBuf = padDoubles arr 100
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hvrBytes, &isetValue, &icompValue, &jcompValue, hstrBytes, &ilngValue, &dblValue, arrBuf, &ierrValue, herrBytes, 255, 255, 255)
            {
                hstr = decodeString hstrBytes
                ilng = ilngValue
                dbl = dblValue
                arr = arrBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PDFL1dll (P: float) (D: float) (z: float[]) : PDFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PDFL1dllDelegate> "PDFL1dll" with
        | None ->
            failwith "The native export PDFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PDFLSHdll (P: float) (D: float) (z: float[]) : PDFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PDFLSHdllDelegate> "PDFLSHdll" with
        | None ->
            failwith "The native export PDFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &DValue, zBuf, &TValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PEFL1dll (P: float) (e: float) (z: float[]) (kph: int) : PEFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PEFL1dllDelegate> "PEFL1dll" with
        | None ->
            failwith "The native export PEFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable eValue = e
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable TValue = 0.0
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &eValue, zBuf, &kphValue, &TValue, &DValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PEFLSHdll (P: float) (e: float) (z: float[]) : PEFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PEFLSHdllDelegate> "PEFLSHdll" with
        | None ->
            failwith "The native export PEFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable eValue = e
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &eValue, zBuf, &TValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PHFL1dll (P: float) (h: float) (z: float[]) (kph: int) : PHFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PHFL1dllDelegate> "PHFL1dll" with
        | None ->
            failwith "The native export PHFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable hValue = h
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable TValue = 0.0
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &hValue, zBuf, &kphValue, &TValue, &DValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PHFLSHdll (P: float) (h: float) (z: float[]) : PHFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PHFLSHdllDelegate> "PHFLSHdll" with
        | None ->
            failwith "The native export PHFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable hValue = h
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &hValue, zBuf, &TValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PHI0dll (itau: int) (idel: int) (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PHI0dllDelegate> "PHI0dll" with
        | None ->
            failwith "The native export PHI0dll could not be loaded from the shared library."
        | Some native ->
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable phi00Value = 0.0
            native.Invoke(&itauValue, &idelValue, &TValue, &DValue, zBuf, &phi00Value)
            phi00Value

    let PHIDERVdll (iderv: int) (T: float) (D: float) (z: float[]) : PHIDERVdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PHIDERVdllDelegate> "PHIDERVdll" with
        | None ->
            failwith "The native export PHIDERVdll could not be loaded from the shared library."
        | Some native ->
            let mutable idervValue = iderv
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let dadnBuf = Array.zeroCreate<float> 20
            let dnadnBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&idervValue, &TValue, &DValue, zBuf, dadnBuf, dnadnBuf, &ierrValue, herrBytes, 255)
            {
                dadn = dadnBuf
                dnadn = dnadnBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PHIHMXdll (itau: int) (idel: int) (tau: float) (delta: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PHIHMXdllDelegate> "PHIHMXdll" with
        | None ->
            failwith "The native export PHIHMXdll could not be loaded from the shared library."
        | Some native ->
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable tauValue = tau
            let mutable deltaValue = delta
            let zBuf = copyArray z
            let mutable phiValue = 0.0
            native.Invoke(&itauValue, &idelValue, &tauValue, &deltaValue, zBuf, &phiValue)
            phiValue

    let PHIKdll (icomp: int) (itau: int) (idel: int) (tau: float) (delta: float) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PHIKdllDelegate> "PHIKdll" with
        | None ->
            failwith "The native export PHIKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable tauValue = tau
            let mutable deltaValue = delta
            let mutable phiValue = 0.0
            native.Invoke(&icompValue, &itauValue, &idelValue, &tauValue, &deltaValue, &phiValue)
            phiValue

    let PHIMIXdll (i: int) (j: int) (itau: int) (idel: int) (tau: float) (delta: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PHIMIXdllDelegate> "PHIMIXdll" with
        | None ->
            failwith "The native export PHIMIXdll could not be loaded from the shared library."
        | Some native ->
            let mutable iValue = i
            let mutable jValue = j
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable tauValue = tau
            let mutable deltaValue = delta
            let zBuf = copyArray z
            let mutable phiValue = 0.0
            native.Invoke(&iValue, &jValue, &itauValue, &idelValue, &tauValue, &deltaValue, zBuf, &phiValue)
            phiValue

    let PHIXdll (itau: int) (idel: int) (tau: float) (delta: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PHIXdllDelegate> "PHIXdll" with
        | None ->
            failwith "The native export PHIXdll could not be loaded from the shared library."
        | Some native ->
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable tauValue = tau
            let mutable deltaValue = delta
            let zBuf = copyArray z
            let mutable phixxValue = 0.0
            native.Invoke(&itauValue, &idelValue, &tauValue, &deltaValue, zBuf, &phixxValue)
            phixxValue

    let PQFLSHdll (P: float) (q: float) (z: float[]) (kq: int) : PQFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PQFLSHdllDelegate> "PQFLSHdll" with
        | None ->
            failwith "The native export PQFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable qValue = q
            let zBuf = copyArray z
            let mutable kqValue = kq
            let mutable TValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &qValue, zBuf, &kqValue, &TValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PREOSdll (i: int) : unit =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PREOSdllDelegate> "PREOSdll" with
        | None ->
            failwith "The native export PREOSdll could not be loaded from the shared library."
        | Some native ->
            let mutable iValue = i
            native.Invoke(&iValue)
            ()

    let PRESSdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PRESSdllDelegate> "PRESSdll" with
        | None ->
            failwith "The native export PRESSdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable PValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &PValue)
            PValue

    let PSATKdll (icomp: int) (T: float) : PSATKdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PSATKdllDelegate> "PSATKdll" with
        | None ->
            failwith "The native export PSATKdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable TValue = T
            let mutable PValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &TValue, &PValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PSFL1dll (P: float) (s: float) (z: float[]) (kph: int) : PSFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PSFL1dllDelegate> "PSFL1dll" with
        | None ->
            failwith "The native export PSFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable TValue = 0.0
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &sValue, zBuf, &kphValue, &TValue, &DValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PSFLSHdll (P: float) (s: float) (z: float[]) : PSFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PSFLSHdllDelegate> "PSFLSHdll" with
        | None ->
            failwith "The native export PSFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &sValue, zBuf, &TValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &hValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                h = hValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let PUREFLDdll (icomp: int) : unit =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<PUREFLDdllDelegate> "PUREFLDdll" with
        | None ->
            failwith "The native export PUREFLDdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            native.Invoke(&icompValue)
            ()

    let QMASSdll (qmol: float) (xl: float[]) (xv: float[]) : QMASSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<QMASSdllDelegate> "QMASSdll" with
        | None ->
            failwith "The native export QMASSdll could not be loaded from the shared library."
        | Some native ->
            let mutable qmolValue = qmol
            let xlBuf = copyArray xl
            let xvBuf = copyArray xv
            let mutable qkgValue = 0.0
            let xlkgBuf = Array.zeroCreate<float> 20
            let xvkgBuf = Array.zeroCreate<float> 20
            let mutable wliqValue = 0.0
            let mutable wvapValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&qmolValue, xlBuf, xvBuf, &qkgValue, xlkgBuf, xvkgBuf, &wliqValue, &wvapValue, &ierrValue, herrBytes, 255)
            {
                qkg = qkgValue
                xlkg = xlkgBuf
                xvkg = xvkgBuf
                wliq = wliqValue
                wvap = wvapValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let QMOLEdll (qkg: float) (xlkg: float[]) (xvkg: float[]) : QMOLEdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<QMOLEdllDelegate> "QMOLEdll" with
        | None ->
            failwith "The native export QMOLEdll could not be loaded from the shared library."
        | Some native ->
            let mutable qkgValue = qkg
            let xlkgBuf = copyArray xlkg
            let xvkgBuf = copyArray xvkg
            let mutable qmolValue = 0.0
            let xlBuf = Array.zeroCreate<float> 20
            let xvBuf = Array.zeroCreate<float> 20
            let mutable wliqValue = 0.0
            let mutable wvapValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&qkgValue, xlkgBuf, xvkgBuf, &qmolValue, xlBuf, xvBuf, &wliqValue, &wvapValue, &ierrValue, herrBytes, 255)
            {
                qmol = qmolValue
                xl = xlBuf
                xv = xvBuf
                wliq = wliqValue
                wvap = wvapValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let RDXHMXdll (ix: int) (icmp: int) (icmp2: int) (z: float[]) : RDXHMXdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<RDXHMXdllDelegate> "RDXHMXdll" with
        | None ->
            failwith "The native export RDXHMXdll could not be loaded from the shared library."
        | Some native ->
            let mutable ixValue = ix
            let mutable icmpValue = icmp
            let mutable icmp2Value = icmp2
            let zBuf = copyArray z
            let mutable TredValue = 0.0
            let mutable DredValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ixValue, &icmpValue, &icmp2Value, zBuf, &TredValue, &DredValue, &ierrValue, herrBytes, 255)
            {
                Tred = TredValue
                Dred = DredValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let REDXdll (z: float[]) : REDXdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<REDXdllDelegate> "REDXdll" with
        | None ->
            failwith "The native export REDXdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = copyArray z
            let mutable TredValue = 0.0
            let mutable DredValue = 0.0
            native.Invoke(zBuf, &TredValue, &DredValue)
            {
                Tred = TredValue
                Dred = DredValue
            }

    let REFPROP1dll (hIn: string) (hOut: string) (iUnits: int) (iMass: int) (a: float) (b: float) (z: float[]) : REFPROP1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<REFPROP1dllDelegate> "REFPROP1dll" with
        | None ->
            failwith "The native export REFPROP1dll could not be loaded from the shared library."
        | Some native ->
            let hInBytes = encodeString hIn 255
            let hOutBytes = encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable iMassValue = iMass
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = padDoubles z 20
            let mutable cValue = 0.0
            let mutable qValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hInBytes, hOutBytes, &iUnitsValue, &iMassValue, &aValue, &bValue, zBuf, &cValue, &qValue, &ierrValue, herrBytes, 255, 255, 255)
            {
                z = zBuf
                c = cValue
                q = qValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let REFPROP2dll (hFld: string) (hIn: string) (hOut: string) (iUnits: int) (iFlag: int) (a: float) (b: float) (z: float[]) : REFPROP2dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<REFPROP2dllDelegate> "REFPROP2dll" with
        | None ->
            failwith "The native export REFPROP2dll could not be loaded from the shared library."
        | Some native ->
            let hFldBytes = encodeString hFld 10000
            let hInBytes = encodeString hIn 255
            let hOutBytes = encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable iFlagValue = iFlag
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = padDoubles z 20
            let OutputBuf = Array.zeroCreate<float> 200
            let mutable qValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hFldBytes, hInBytes, hOutBytes, &iUnitsValue, &iFlagValue, &aValue, &bValue, zBuf, OutputBuf, &qValue, &ierrValue, herrBytes, 10000, 255, 255, 255)
            {
                z = zBuf
                Output = OutputBuf
                q = qValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let REFPROPdll (hFld: string) (hIn: string) (hOut: string) (iUnits: int) (iMass: int) (iFlag: int) (a: float) (b: float) (z: float[]) : REFPROPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<REFPROPdllDelegate> "REFPROPdll" with
        | None ->
            failwith "The native export REFPROPdll could not be loaded from the shared library."
        | Some native ->
            let hFldBytes = encodeString hFld 10000
            let hInBytes = encodeString hIn 255
            let hOutBytes = encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable iMassValue = iMass
            let mutable iFlagValue = iFlag
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = padDoubles z 20
            let OutputBuf = Array.zeroCreate<float> 200
            let hUnitsBytes = Array.zeroCreate<byte> 255
            let mutable iUCodeValue = 0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let x3Buf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hFldBytes, hInBytes, hOutBytes, &iUnitsValue, &iMassValue, &iFlagValue, &aValue, &bValue, zBuf, OutputBuf, hUnitsBytes, &iUCodeValue, xBuf, yBuf, x3Buf, &qValue, &ierrValue, herrBytes, 10000, 255, 255, 255, 255)
            {
                z = zBuf
                Output = OutputBuf
                hUnits = decodeString hUnitsBytes
                iUCode = iUCodeValue
                x = xBuf
                y = yBuf
                x3 = x3Buf
                q = qValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let RESIDUALdll (T: float) (D: float) (z: float[]) : RESIDUALdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<RESIDUALdllDelegate> "RESIDUALdll" with
        | None ->
            failwith "The native export RESIDUALdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable PrValue = 0.0
            let mutable erValue = 0.0
            let mutable hrValue = 0.0
            let mutable srValue = 0.0
            let mutable CvrValue = 0.0
            let mutable CprValue = 0.0
            let mutable arValue = 0.0
            let mutable grValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &PrValue, &erValue, &hrValue, &srValue, &CvrValue, &CprValue, &arValue, &grValue)
            {
                Pr = PrValue
                er = erValue
                hr = hrValue
                sr = srValue
                Cvr = CvrValue
                Cpr = CprValue
                ar = arValue
                gr = grValue
            }

    let RIEMdll (T: float) (D: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<RIEMdllDelegate> "RIEMdll" with
        | None ->
            failwith "The native export RIEMdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable riemcValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &riemcValue)
            riemcValue

    let RMIX2dll (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<RMIX2dllDelegate> "RMIX2dll" with
        | None ->
            failwith "The native export RMIX2dll could not be loaded from the shared library."
        | Some native ->
            let zBuf = copyArray z
            let mutable RgasValue = 0.0
            native.Invoke(zBuf, &RgasValue)
            RgasValue

    let RPVersion () : string =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<RPVersionDelegate> "RPVersion" with
        | None ->
            failwith "The native export RPVersion could not be loaded from the shared library."
        | Some native ->
            let hvBytes = Array.zeroCreate<byte> 255
            native.Invoke(hvBytes, 255)
            decodeString hvBytes

    let SATDdll (D: float) (z: float[]) (kph: int) : SATDdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATDdllDelegate> "SATDdll" with
        | None ->
            failwith "The native export SATDdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable krValue = 0
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &kphValue, &krValue, &TValue, &PValue, &DlValue, &DvValue, xBuf, yBuf, &ierrValue, herrBytes, 255)
            {
                kr = krValue
                T = TValue
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATESTdll (iFlash: int) (T: float) (P: float) (z: float[]) : SATESTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATESTdllDelegate> "SATESTdll" with
        | None ->
            failwith "The native export SATESTdll could not be loaded from the shared library."
        | Some native ->
            let mutable iFlashValue = iFlash
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = copyArray z
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&iFlashValue, &TValue, &PValue, zBuf, xBuf, yBuf, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                x = xBuf
                y = yBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATEdll (e: float) (z: float[]) (kph: int) : SATEdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATEdllDelegate> "SATEdll" with
        | None ->
            failwith "The native export SATEdll could not be loaded from the shared library."
        | Some native ->
            let mutable eValue = e
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable nrootValue = 0
            let mutable k1Value = 0
            let mutable T1Value = 0.0
            let mutable P1Value = 0.0
            let mutable D1Value = 0.0
            let mutable k2Value = 0
            let mutable T2Value = 0.0
            let mutable P2Value = 0.0
            let mutable D2Value = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&eValue, zBuf, &kphValue, &nrootValue, &k1Value, &T1Value, &P1Value, &D1Value, &k2Value, &T2Value, &P2Value, &D2Value, &ierrValue, herrBytes, 255)
            {
                nroot = nrootValue
                k1 = k1Value
                T1 = T1Value
                P1 = P1Value
                D1 = D1Value
                k2 = k2Value
                T2 = T2Value
                P2 = P2Value
                D2 = D2Value
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATGUESSdll (kph: int) (iprop: int) (x: float[]) (T: float) (P: float) (D: float) (h: float) (s: float) (Dy: float) (y: float[]) : SATGUESSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATGUESSdllDelegate> "SATGUESSdll" with
        | None ->
            failwith "The native export SATGUESSdll could not be loaded from the shared library."
        | Some native ->
            let mutable kphValue = kph
            let mutable ipropValue = iprop
            let xBuf = copyArray x
            let mutable TValue = T
            let mutable PValue = P
            let mutable DValue = D
            let mutable hValue = h
            let mutable sValue = s
            let mutable DyValue = Dy
            let yBuf = padDoubles y 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&kphValue, &ipropValue, xBuf, &TValue, &PValue, &DValue, &hValue, &sValue, &DyValue, yBuf, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                D = DValue
                h = hValue
                s = sValue
                Dy = DyValue
                y = yBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATGVdll (T: float) (P: float) (z: float[]) (vf: float) (b: float) (ipv: int) (ityp: int) (isp: int) (Dx: float) (Dy: float) (x: float[]) (y: float[]) : SATGVdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATGVdllDelegate> "SATGVdll" with
        | None ->
            failwith "The native export SATGVdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable vfValue = vf
            let mutable bValue = b
            let mutable ipvValue = ipv
            let mutable itypValue = ityp
            let mutable ispValue = isp
            let mutable DxValue = Dx
            let mutable DyValue = Dy
            let xBuf = padDoubles x 20
            let yBuf = padDoubles y 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, zBuf, &vfValue, &bValue, &ipvValue, &itypValue, &ispValue, &DxValue, &DyValue, xBuf, yBuf, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                Dx = DxValue
                Dy = DyValue
                x = xBuf
                y = yBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATHdll (h: float) (z: float[]) (kph: int) : SATHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATHdllDelegate> "SATHdll" with
        | None ->
            failwith "The native export SATHdll could not be loaded from the shared library."
        | Some native ->
            let mutable hValue = h
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable nrootValue = 0
            let mutable k1Value = 0
            let mutable T1Value = 0.0
            let mutable P1Value = 0.0
            let mutable D1Value = 0.0
            let mutable k2Value = 0
            let mutable T2Value = 0.0
            let mutable P2Value = 0.0
            let mutable D2Value = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&hValue, zBuf, &kphValue, &nrootValue, &k1Value, &T1Value, &P1Value, &D1Value, &k2Value, &T2Value, &P2Value, &D2Value, &ierrValue, herrBytes, 255)
            {
                nroot = nrootValue
                k1 = k1Value
                T1 = T1Value
                P1 = P1Value
                D1 = D1Value
                k2 = k2Value
                T2 = T2Value
                P2 = P2Value
                D2 = D2Value
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATPESTdll (P: float) (z: float[]) (kph: int) : SATPESTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATPESTdllDelegate> "SATPESTdll" with
        | None ->
            failwith "The native export SATPESTdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable TValue = 0.0
            let x2Buf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, zBuf, &kphValue, &TValue, x2Buf, &ierrValue, herrBytes, 255)
            {
                T = TValue
                x2 = x2Buf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATPdll (P: float) (z: float[]) (kph: int) : SATPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATPdllDelegate> "SATPdll" with
        | None ->
            failwith "The native export SATPdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable TValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, zBuf, &kphValue, &TValue, &DlValue, &DvValue, xBuf, yBuf, &ierrValue, herrBytes, 255)
            {
                T = TValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATSPLNdll (z: float[]) : SATSPLNdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATSPLNdllDelegate> "SATSPLNdll" with
        | None ->
            failwith "The native export SATSPLNdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = copyArray z
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(zBuf, &ierrValue, herrBytes, 255)
            {
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATSdll (s: float) (z: float[]) (kph: int) : SATSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATSdllDelegate> "SATSdll" with
        | None ->
            failwith "The native export SATSdll could not be loaded from the shared library."
        | Some native ->
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable nrootValue = 0
            let mutable k1Value = 0
            let mutable T1Value = 0.0
            let mutable P1Value = 0.0
            let mutable D1Value = 0.0
            let mutable k2Value = 0
            let mutable T2Value = 0.0
            let mutable P2Value = 0.0
            let mutable D2Value = 0.0
            let mutable k3Value = 0
            let mutable T3Value = 0.0
            let mutable P3Value = 0.0
            let mutable D3Value = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&sValue, zBuf, &kphValue, &nrootValue, &k1Value, &T1Value, &P1Value, &D1Value, &k2Value, &T2Value, &P2Value, &D2Value, &k3Value, &T3Value, &P3Value, &D3Value, &ierrValue, herrBytes, 255)
            {
                nroot = nrootValue
                k1 = k1Value
                T1 = T1Value
                P1 = P1Value
                D1 = D1Value
                k2 = k2Value
                T2 = T2Value
                P2 = P2Value
                D2 = D2Value
                k3 = k3Value
                T3 = T3Value
                P3 = P3Value
                D3 = D3Value
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATTESTdll (T: float) (z: float[]) (kph: int) : SATTESTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATTESTdllDelegate> "SATTESTdll" with
        | None ->
            failwith "The native export SATTESTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable PValue = 0.0
            let x2Buf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &kphValue, &PValue, x2Buf, &ierrValue, herrBytes, 255)
            {
                P = PValue
                x2 = x2Buf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATTPdll (T: float) (P: float) (z: float[]) (iFlsh: int) (iGuess: int) (D: float) (Dl: float) (Dv: float) (x: float[]) (y: float[]) : SATTPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATTPdllDelegate> "SATTPdll" with
        | None ->
            failwith "The native export SATTPdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable iFlshValue = iFlsh
            let mutable iGuessValue = iGuess
            let mutable DValue = D
            let mutable DlValue = Dl
            let mutable DvValue = Dv
            let xBuf = padDoubles x 20
            let yBuf = padDoubles y 20
            let mutable qValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, zBuf, &iFlshValue, &iGuessValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SATTdll (T: float) (z: float[]) (kph: int) : SATTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SATTdllDelegate> "SATTdll" with
        | None ->
            failwith "The native export SATTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &kphValue, &PValue, &DlValue, &DvValue, xBuf, yBuf, &ierrValue, herrBytes, 255)
            {
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SETAGAdll () : SETAGAdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETAGAdllDelegate> "SETAGAdll" with
        | None ->
            failwith "The native export SETAGAdll could not be loaded from the shared library."
        | Some native ->
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ierrValue, herrBytes, 255)
            {
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SETFLUIDSdll (hFld: string) : int =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETFLUIDSdllDelegate> "SETFLUIDSdll" with
        | None ->
            failwith "The native export SETFLUIDSdll could not be loaded from the shared library."
        | Some native ->
            let hFldBytes = encodeString hFld 10000
            let mutable ierrValue = 0
            native.Invoke(hFldBytes, &ierrValue, 10000)
            ierrValue

    let SETKTVdll (icomp: int) (jcomp: int) (hmodij: string) (fij: float[]) (hFmix: string) : SETKTVdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETKTVdllDelegate> "SETKTVdll" with
        | None ->
            failwith "The native export SETKTVdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable jcompValue = jcomp
            let hmodijBytes = encodeString hmodij 3
            let fijBuf = copyArray fij
            let hFmixBytes = encodeString hFmix 255
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &jcompValue, hmodijBytes, fijBuf, hFmixBytes, &ierrValue, herrBytes, 3, 255, 255)
            {
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SETMIXTUREdll (hMixNme: string) : SETMIXTUREdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETMIXTUREdllDelegate> "SETMIXTUREdll" with
        | None ->
            failwith "The native export SETMIXTUREdll could not be loaded from the shared library."
        | Some native ->
            let hMixNmeBytes = encodeString hMixNme 10000
            let zBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            native.Invoke(hMixNmeBytes, zBuf, &ierrValue, 10000)
            {
                z = zBuf
                ierr = ierrValue
            }

    let SETMIXdll (hMixNme: string) (hFmix: string) (hrf: string) : SETMIXdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETMIXdllDelegate> "SETMIXdll" with
        | None ->
            failwith "The native export SETMIXdll could not be loaded from the shared library."
        | Some native ->
            let hMixNmeBytes = encodeString hMixNme 255
            let hFmixBytes = encodeString hFmix 255
            let hrfBytes = encodeString hrf 3
            let mutable nccValue = 0
            let hFilesBytes = Array.zeroCreate<byte> 10000
            let zBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hMixNmeBytes, hFmixBytes, hrfBytes, &nccValue, hFilesBytes, zBuf, &ierrValue, herrBytes, 255, 255, 3, 10000, 255)
            {
                ncc = nccValue
                hFiles = decodeString hFilesBytes
                z = zBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SETMODdll (ncomp: int) (htype: string) (hmix: string) (hcomp: string) : SETMODdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETMODdllDelegate> "SETMODdll" with
        | None ->
            failwith "The native export SETMODdll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            let htypeBytes = encodeString htype 3
            let hmixBytes = encodeString hmix 3
            let hcompBytes = encodeString hcomp 60
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ncompValue, htypeBytes, hmixBytes, hcompBytes, &ierrValue, herrBytes, 3, 3, 60, 255)
            {
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SETNCdll (ncomp: int) : unit =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETNCdllDelegate> "SETNCdll" with
        | None ->
            failwith "The native export SETNCdll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            native.Invoke(&ncompValue)
            ()

    let SETPATHdll (hpth: string) : unit =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETPATHdllDelegate> "SETPATHdll" with
        | None ->
            failwith "The native export SETPATHdll could not be loaded from the shared library."
        | Some native ->
            let hpthBytes = encodeString hpth 255
            native.Invoke(hpthBytes, 255)
            ()

    let SETREFDIRdll (hpth: string) : unit =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETREFDIRdllDelegate> "SETREFDIRdll" with
        | None ->
            failwith "The native export SETREFDIRdll could not be loaded from the shared library."
        | Some native ->
            let hpthBytes = encodeString hpth 255
            native.Invoke(hpthBytes, 255)
            ()

    let SETREFdll (hrf: string) (ixflag: int) (x0: float[]) (h0: float) (s0: float) (T0: float) (P0: float) : SETREFdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETREFdllDelegate> "SETREFdll" with
        | None ->
            failwith "The native export SETREFdll could not be loaded from the shared library."
        | Some native ->
            let hrfBytes = encodeString hrf 3
            let mutable ixflagValue = ixflag
            let x0Buf = copyArray x0
            let mutable h0Value = h0
            let mutable s0Value = s0
            let mutable T0Value = T0
            let mutable P0Value = P0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hrfBytes, &ixflagValue, x0Buf, &h0Value, &s0Value, &T0Value, &P0Value, &ierrValue, herrBytes, 3, 255)
            {
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SETUPdll (ncomp: int) (hFiles: string) (hFmix: string) (hrf: string) : SETUPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SETUPdllDelegate> "SETUPdll" with
        | None ->
            failwith "The native export SETUPdll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            let hFilesBytes = encodeString hFiles 10000
            let hFmixBytes = encodeString hFmix 255
            let hrfBytes = encodeString hrf 3
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ncompValue, hFilesBytes, hFmixBytes, hrfBytes, &ierrValue, herrBytes, 10000, 255, 3, 255)
            {
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SPLNROOTdll (isp: int) (iderv: int) (f: float) : SPLNROOTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SPLNROOTdllDelegate> "SPLNROOTdll" with
        | None ->
            failwith "The native export SPLNROOTdll could not be loaded from the shared library."
        | Some native ->
            let mutable ispValue = isp
            let mutable idervValue = iderv
            let mutable fValue = f
            let mutable aValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ispValue, &idervValue, &fValue, &aValue, &ierrValue, herrBytes, 255)
            {
                a = aValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SPLNVALdll (isp: int) (iderv: int) (a: float) : SPLNVALdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SPLNVALdllDelegate> "SPLNVALdll" with
        | None ->
            failwith "The native export SPLNVALdll could not be loaded from the shared library."
        | Some native ->
            let mutable ispValue = isp
            let mutable idervValue = iderv
            let mutable aValue = a
            let mutable fValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ispValue, &idervValue, &aValue, &fValue, &ierrValue, herrBytes, 255)
            {
                f = fValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let STNdll (T: float) (Dl: float) (Dv: float) (x: float[]) (y: float[]) : STNdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<STNdllDelegate> "STNdll" with
        | None ->
            failwith "The native export STNdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DlValue = Dl
            let mutable DvValue = Dv
            let xBuf = copyArray x
            let yBuf = copyArray y
            let mutable sigmaValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DlValue, &DvValue, xBuf, yBuf, &sigmaValue, &ierrValue, herrBytes, 255)
            {
                sigma = sigmaValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SUBLPdll (P: float) (z: float[]) : SUBLPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SUBLPdllDelegate> "SUBLPdll" with
        | None ->
            failwith "The native export SUBLPdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SUBLTdll (T: float) (z: float[]) : SUBLTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SUBLTdllDelegate> "SUBLTdll" with
        | None ->
            failwith "The native export SUBLTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable PValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &PValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SURFTdll (T: float) (Dl: float) (z: float[]) : SURFTdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SURFTdllDelegate> "SURFTdll" with
        | None ->
            failwith "The native export SURFTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DlValue = Dl
            let zBuf = copyArray z
            let mutable sigmaValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DlValue, zBuf, &sigmaValue, &ierrValue, herrBytes, 255)
            {
                sigma = sigmaValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let SURTENdll (T: float) (Dl: float) (Dv: float) (x: float[]) (y: float[]) : SURTENdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<SURTENdllDelegate> "SURTENdll" with
        | None ->
            failwith "The native export SURTENdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DlValue = Dl
            let mutable DvValue = Dv
            let xBuf = copyArray x
            let yBuf = copyArray y
            let mutable sigmaValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DlValue, &DvValue, xBuf, yBuf, &sigmaValue, &ierrValue, herrBytes, 255)
            {
                sigma = sigmaValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TDFLSHdll (T: float) (D: float) (z: float[]) : TDFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TDFLSHdllDelegate> "TDFLSHdll" with
        | None ->
            failwith "The native export TDFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable PValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, &PValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TEFL1dll (T: float) (e: float) (z: float[]) (Dmin: float) (Dmax: float) : TEFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TEFL1dllDelegate> "TEFL1dll" with
        | None ->
            failwith "The native export TEFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable eValue = e
            let zBuf = copyArray z
            let mutable DminValue = Dmin
            let mutable DmaxValue = Dmax
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &eValue, zBuf, &DminValue, &DmaxValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TEFLSHdll (T: float) (e: float) (z: float[]) (kr: int) : TEFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TEFLSHdllDelegate> "TEFLSHdll" with
        | None ->
            failwith "The native export TEFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable eValue = e
            let zBuf = copyArray z
            let mutable krValue = kr
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &eValue, zBuf, &krValue, &PValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let THERM0dll (T: float) (D: float) (z: float[]) : THERM0dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<THERM0dllDelegate> "THERM0dll" with
        | None ->
            failwith "The native export THERM0dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable P0Value = 0.0
            let mutable e0Value = 0.0
            let mutable h0Value = 0.0
            let mutable s0Value = 0.0
            let mutable Cv0Value = 0.0
            let mutable Cp00Value = 0.0
            let mutable w0Value = 0.0
            let mutable a0Value = 0.0
            let mutable g0Value = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &P0Value, &e0Value, &h0Value, &s0Value, &Cv0Value, &Cp00Value, &w0Value, &a0Value, &g0Value)
            {
                P0 = P0Value
                e0 = e0Value
                h0 = h0Value
                s0 = s0Value
                Cv0 = Cv0Value
                Cp00 = Cp00Value
                w0 = w0Value
                a0 = a0Value
                g0 = g0Value
            }

    let THERM2dll (T: float) (D: float) (z: float[]) : THERM2dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<THERM2dllDelegate> "THERM2dll" with
        | None ->
            failwith "The native export THERM2dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable PValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable zzValue = 0.0
            let mutable hjtValue = 0.0
            let mutable aValue = 0.0
            let mutable gValue = 0.0
            let mutable xkappaValue = 0.0
            let mutable betaValue = 0.0
            let mutable dPdDValue = 0.0
            let mutable d2PdD2Value = 0.0
            let mutable dPdTValue = 0.0
            let mutable dDdTValue = 0.0
            let mutable dDdPValue = 0.0
            let mutable d2PdT2Value = 0.0
            let mutable d2PdTDValue = 0.0
            let mutable spare3Value = 0.0
            let mutable spare4Value = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &PValue, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &zzValue, &hjtValue, &aValue, &gValue, &xkappaValue, &betaValue, &dPdDValue, &d2PdD2Value, &dPdTValue, &dDdTValue, &dDdPValue, &d2PdT2Value, &d2PdTDValue, &spare3Value, &spare4Value)
            {
                P = PValue
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                zz = zzValue
                hjt = hjtValue
                a = aValue
                g = gValue
                xkappa = xkappaValue
                beta = betaValue
                dPdD = dPdDValue
                d2PdD2 = d2PdD2Value
                dPdT = dPdTValue
                dDdT = dDdTValue
                dDdP = dDdPValue
                d2PdT2 = d2PdT2Value
                d2PdTD = d2PdTDValue
                spare3 = spare3Value
                spare4 = spare4Value
            }

    let THERM3dll (T: float) (D: float) (z: float[]) : THERM3dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<THERM3dllDelegate> "THERM3dll" with
        | None ->
            failwith "The native export THERM3dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable xkappaValue = 0.0
            let mutable betaValue = 0.0
            let mutable xisenkValue = 0.0
            let mutable xktValue = 0.0
            let mutable betasValue = 0.0
            let mutable bsValue = 0.0
            let mutable xkktValue = 0.0
            let mutable throttValue = 0.0
            let mutable piValue = 0.0
            let mutable sphtValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &xkappaValue, &betaValue, &xisenkValue, &xktValue, &betasValue, &bsValue, &xkktValue, &throttValue, &piValue, &sphtValue)
            {
                xkappa = xkappaValue
                beta = betaValue
                xisenk = xisenkValue
                xkt = xktValue
                betas = betasValue
                bs = bsValue
                xkkt = xkktValue
                thrott = throttValue
                pi = piValue
                spht = sphtValue
            }

    let THERMdll (T: float) (D: float) (z: float[]) : THERMdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<THERMdllDelegate> "THERMdll" with
        | None ->
            failwith "The native export THERMdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable PValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable hjtValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &PValue, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &hjtValue)
            {
                P = PValue
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                hjt = hjtValue
            }

    let THFL1dll (T: float) (h: float) (z: float[]) (Dmin: float) (Dmax: float) : THFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<THFL1dllDelegate> "THFL1dll" with
        | None ->
            failwith "The native export THFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable hValue = h
            let zBuf = copyArray z
            let mutable DminValue = Dmin
            let mutable DmaxValue = Dmax
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &hValue, zBuf, &DminValue, &DmaxValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let THFLSHdll (T: float) (h: float) (z: float[]) (kr: int) : THFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<THFLSHdllDelegate> "THFLSHdll" with
        | None ->
            failwith "The native export THFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable hValue = h
            let zBuf = copyArray z
            let mutable krValue = kr
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &hValue, zBuf, &krValue, &PValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TPFL2dll (T: float) (P: float) (z: float[]) : TPFL2dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TPFL2dllDelegate> "TPFL2dll" with
        | None ->
            failwith "The native export TPFL2dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, zBuf, &DlValue, &DvValue, xBuf, yBuf, &qValue, &ierrValue, herrBytes, 255)
            {
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TPFLSHdll (T: float) (P: float) (z: float[]) : TPFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TPFLSHdllDelegate> "TPFLSHdll" with
        | None ->
            failwith "The native export TPFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, zBuf, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TPRHOPRdll (T: float) (P: float) (z: float[]) : TPRHOPRdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TPRHOPRdllDelegate> "TPRHOPRdll" with
        | None ->
            failwith "The native export TPRHOPRdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable D1Value = 0.0
            let mutable D2Value = 0.0
            native.Invoke(&TValue, &PValue, zBuf, &D1Value, &D2Value)
            {
                D1 = D1Value
                D2 = D2Value
            }

    let TPRHOdll (T: float) (P: float) (z: float[]) (kph: int) (kguess: int) (D: float) : TPRHOdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TPRHOdllDelegate> "TPRHOdll" with
        | None ->
            failwith "The native export TPRHOdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable kphValue = kph
            let mutable kguessValue = kguess
            let mutable DValue = D
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, zBuf, &kphValue, &kguessValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TQFLSHdll (T: float) (q: float) (z: float[]) (kq: int) : TQFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TQFLSHdllDelegate> "TQFLSHdll" with
        | None ->
            failwith "The native export TQFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable qValue = q
            let zBuf = copyArray z
            let mutable kqValue = kq
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable sValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &qValue, zBuf, &kqValue, &PValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &eValue, &hValue, &sValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                e = eValue
                h = hValue
                s = sValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TRNPRPdll (T: float) (D: float) (z: float[]) : TRNPRPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TRNPRPdllDelegate> "TRNPRPdll" with
        | None ->
            failwith "The native export TRNPRPdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable etaValue = 0.0
            let mutable tcxValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, &etaValue, &tcxValue, &ierrValue, herrBytes, 255)
            {
                eta = etaValue
                tcx = tcxValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TSATDdll (D: float) (z: float[]) : TSATDdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TSATDdllDelegate> "TSATDdll" with
        | None ->
            failwith "The native export TSATDdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TSATPdll (P: float) (z: float[]) : TSATPdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TSATPdllDelegate> "TSATPdll" with
        | None ->
            failwith "The native export TSATPdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TSFL1dll (T: float) (s: float) (z: float[]) (Dmin: float) (Dmax: float) : TSFL1dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TSFL1dllDelegate> "TSFL1dll" with
        | None ->
            failwith "The native export TSFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable DminValue = Dmin
            let mutable DmaxValue = Dmax
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &sValue, zBuf, &DminValue, &DmaxValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let TSFLSHdll (T: float) (s: float) (z: float[]) (kr: int) : TSFLSHdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<TSFLSHdllDelegate> "TSFLSHdll" with
        | None ->
            failwith "The native export TSFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable sValue = s
            let zBuf = copyArray z
            let mutable krValue = kr
            let mutable PValue = 0.0
            let mutable DValue = 0.0
            let mutable DlValue = 0.0
            let mutable DvValue = 0.0
            let xBuf = Array.zeroCreate<float> 20
            let yBuf = Array.zeroCreate<float> 20
            let mutable qValue = 0.0
            let mutable eValue = 0.0
            let mutable hValue = 0.0
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            let mutable wValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &sValue, zBuf, &krValue, &PValue, &DValue, &DlValue, &DvValue, xBuf, yBuf, &qValue, &eValue, &hValue, &CvValue, &CpValue, &wValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                D = DValue
                Dl = DlValue
                Dv = DvValue
                x = xBuf
                y = yBuf
                q = qValue
                e = eValue
                h = hValue
                Cv = CvValue
                Cp = CpValue
                w = wValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let UNSETAGAdll () : unit =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<UNSETAGAdllDelegate> "UNSETAGAdll" with
        | None ->
            failwith "The native export UNSETAGAdll could not be loaded from the shared library."
        | Some native ->
            native.Invoke()
            ()

    let VAPSPNDLdll (T: float) (z: float[]) : VAPSPNDLdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<VAPSPNDLdllDelegate> "VAPSPNDLdll" with
        | None ->
            failwith "The native export VAPSPNDLdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let VIRBAdll (T: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<VIRBAdllDelegate> "VIRBAdll" with
        | None ->
            failwith "The native export VIRBAdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable BaValue = 0.0
            native.Invoke(&TValue, zBuf, &BaValue)
            BaValue

    let VIRBCD12dll (T: float) (z: float[]) (iFlag: int) : VIRBCD12dllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<VIRBCD12dllDelegate> "VIRBCD12dll" with
        | None ->
            failwith "The native export VIRBCD12dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable iFlagValue = iFlag
            let BBuf = Array.zeroCreate<float> 6
            let CBuf = Array.zeroCreate<float> 6
            let DBuf = Array.zeroCreate<float> 6
            let EBuf = Array.zeroCreate<float> 6
            native.Invoke(&TValue, zBuf, &iFlagValue, BBuf, CBuf, DBuf, EBuf)
            {
                B = BBuf
                C = CBuf
                D = DBuf
                E = EBuf
            }

    let VIRBCDdll (T: float) (z: float[]) : VIRBCDdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<VIRBCDdllDelegate> "VIRBCDdll" with
        | None ->
            failwith "The native export VIRBCDdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable BValue = 0.0
            let mutable CValue = 0.0
            let mutable DValue = 0.0
            let mutable EValue = 0.0
            native.Invoke(&TValue, zBuf, &BValue, &CValue, &DValue, &EValue)
            {
                B = BValue
                C = CValue
                D = DValue
                E = EValue
            }

    let VIRBdll (T: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<VIRBdllDelegate> "VIRBdll" with
        | None ->
            failwith "The native export VIRBdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable BValue = 0.0
            native.Invoke(&TValue, zBuf, &BValue)
            BValue

    let VIRCAdll (T: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<VIRCAdllDelegate> "VIRCAdll" with
        | None ->
            failwith "The native export VIRCAdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable CaValue = 0.0
            native.Invoke(&TValue, zBuf, &CaValue)
            CaValue

    let VIRCdll (T: float) (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<VIRCdllDelegate> "VIRCdll" with
        | None ->
            failwith "The native export VIRCdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable CValue = 0.0
            native.Invoke(&TValue, zBuf, &CValue)
            CValue

    let VIRTAUdll (T: float) (z: float[]) (iFlag: int) : VIRTAUdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<VIRTAUdllDelegate> "VIRTAUdll" with
        | None ->
            failwith "The native export VIRTAUdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = copyArray z
            let mutable iFlagValue = iFlag
            let BTauBuf = Array.zeroCreate<float> 6
            let CTauBuf = Array.zeroCreate<float> 6
            let DTauBuf = Array.zeroCreate<float> 6
            let ETauBuf = Array.zeroCreate<float> 6
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &iFlagValue, BTauBuf, CTauBuf, DTauBuf, ETauBuf, &ierrValue, herrBytes, 255)
            {
                BTau = BTauBuf
                CTau = CTauBuf
                DTau = DTauBuf
                ETau = ETauBuf
                ierr = ierrValue
                herr = decodeString herrBytes
            }

    let WMOLIdll (icomp: int) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<WMOLIdllDelegate> "WMOLIdll" with
        | None ->
            failwith "The native export WMOLIdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable wmmValue = 0.0
            native.Invoke(&icompValue, &wmmValue)
            wmmValue

    let WMOLdll (z: float[]) : float =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<WMOLdllDelegate> "WMOLdll" with
        | None ->
            failwith "The native export WMOLdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = copyArray z
            let mutable wmmValue = 0.0
            native.Invoke(zBuf, &wmmValue)
            wmmValue

    let XMASSdll (xmol: float[]) : XMASSdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<XMASSdllDelegate> "XMASSdll" with
        | None ->
            failwith "The native export XMASSdll could not be loaded from the shared library."
        | Some native ->
            let xmolBuf = copyArray xmol
            let xkgBuf = Array.zeroCreate<float> 20
            let mutable wmixValue = 0.0
            native.Invoke(xmolBuf, xkgBuf, &wmixValue)
            {
                xkg = xkgBuf
                wmix = wmixValue
            }

    let XMOLEdll (xkg: float[]) : XMOLEdllResult =
        if libraryHandle = IntPtr.Zero then failwith "NativeDirect is not loaded."
        match tryGet<XMOLEdllDelegate> "XMOLEdll" with
        | None ->
            failwith "The native export XMOLEdll could not be loaded from the shared library."
        | Some native ->
            let xkgBuf = copyArray xkg
            let xmolBuf = Array.zeroCreate<float> 20
            let mutable wmixValue = 0.0
            native.Invoke(xkgBuf, xmolBuf, &wmixValue)
            {
                xmol = xmolBuf
                wmix = wmixValue
            }
