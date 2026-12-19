namespace NIST.REFPROP

#nowarn "49"

open System
open System.IO
open System.Runtime.InteropServices

/// Result records and REFPROP entry points.
/// Signatures follow wrappers/python/ctypes/ctREFPROP/ctREFPROP.py.
module RefProp =

    type ABFL1dllResult =
        {
        T: float
        P: float
        D: float
        ierr: int
        herr: string
        }

    type ABFL2dllResult =
        {
        Tbub: float
        Tdew: float
        Pbub: float
        Pdew: float
        Dlbub: float
        Dvdew: float
        ybub: float[]
        xdew: float[]
        T: float
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        ierr: int
        herr: string
        }

    type ABFLASHdllResult =
        {
        T: float
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type ABFLSHdllResult =
        {
        T: float
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type AGdllResult =
        {
        a: float
        g: float
        }

    type ALLPROPS0dllResult =
        {
        Output: float[]
        ierr: int
        herr: string
        }

    type ALLPROPS1dllResult =
        {
        c: float
        ierr: int
        herr: string
        }

    type ALLPROPS20dllResult =
        {
        Output: float[]
        hUnitsArray: string
        iUCodeArray: int[]
        ierr: int
        herr: string
        }

    type ALLPROPSdllResult =
        {
        Output: float[]
        hUnitsArray: string
        iUCodeArray: int[]
        ierr: int
        herr: string
        }

    type BLCRVdllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type CCRITdllResult =
        {
        Cs: float
        Ts: float
        Ds: float
        Ps: float
        ws: float
        ierr: int
        herr: string
        }

    type CHEMPOTdllResult =
        {
        u: float[]
        ierr: int
        herr: string
        }

    type CRITPdllResult =
        {
        Tc: float
        Pc: float
        Dc: float
        ierr: int
        herr: string
        }

    type CRTPNTdllResult =
        {
        Tc: float
        Pc: float
        Dc: float
        ierr: int
        herr: string
        }

    type CSATKdllResult =
        {
        P: float
        D: float
        Csat: float
        ierr: int
        herr: string
        }

    type CSTARdllResult =
        {
        Cs: float
        Ts: float
        Ds: float
        Ps: float
        ws: float
        ierr: int
        herr: string
        }

    type CV2PKdllResult =
        {
        Cv2p: float
        Csat: float
        ierr: int
        herr: string
        }

    type CVCPKdllResult =
        {
        Cv: float
        Cp: float
        }

    type CVCPdllResult =
        {
        Cv: float
        Cp: float
        }

    type DBFL1dllResult =
        {
        T: float
        P: float
        ierr: int
        herr: string
        }

    type DBFL2dllResult =
        {
        T: float
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        ierr: int
        herr: string
        }

    type DEFL1dllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type DEFLSHdllResult =
        {
        T: float
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type DERVPVTdllResult =
        {
        dPdD: float
        dPdT: float
        d2PdD2: float
        d2PdT2: float
        d2PdTD: float
        dDdP: float
        dDdT: float
        d2DdP2: float
        d2DdT2: float
        d2DdPT: float
        dTdP: float
        dTdD: float
        d2TdP2: float
        d2TdD2: float
        d2TdPD: float
        }

    type DHD1dllResult =
        {
        dhdt_d: float
        dhdt_p: float
        dhdd_t: float
        dhdd_p: float
        dhdp_t: float
        dhdp_d: float
        }

    type DHFL1dllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type DHFLSHdllResult =
        {
        T: float
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type DLSATKdllResult =
        {
        D: float
        ierr: int
        herr: string
        }

    type DPTSATKdllResult =
        {
        P: float
        D: float
        Csat: float
        dPdT: float
        ierr: int
        herr: string
        }

    type DQFL2dllResult =
        {
        T: float
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        ierr: int
        herr: string
        }

    type DSD1dllResult =
        {
        dsdt_d: float
        dsdt_p: float
        dsdd_t: float
        dsdd_p: float
        dsdp_t: float
        dsdp_d: float
        }

    type DSFL1dllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type DSFLSHdllResult =
        {
        T: float
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        h: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type DVSATKdllResult =
        {
        D: float
        ierr: int
        herr: string
        }

    type ESFLSHdllResult =
        {
        T: float
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        h: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type EXCESSdllResult =
        {
        D: float
        vE: float
        eE: float
        hE: float
        sE: float
        aE: float
        gE: float
        ierr: int
        herr: string
        }

    type FGCTY2dllResult =
        {
        f: float[]
        ierr: int
        herr: string
        }

    type FLAGSdllResult =
        {
        kFlag: int
        ierr: int
        herr: string
        }

    type FUGCOFdllResult =
        {
        phi: float[]
        ierr: int
        herr: string
        }

    type GERG04dllResult =
        {
        ierr: int
        herr: string
        }

    type GERG08dllResult =
        {
        ierr: int
        herr: string
        }

    type GETENUMdllResult =
        {
        iEnum: int
        ierr: int
        herr: string
        }

    type GETFIJdllResult =
        {
        fij: float[]
        hfij: string
        hmxrul: string
        }

    type GETKTVdllResult =
        {
        hmodij: string
        fij: float[]
        hFmix: string
        hfij: string
        hbinp: string
        hmxrul: string
        }

    type GETMODdllResult =
        {
        hcode: string
        hcite: string
        }

    type GIBBSdllResult =
        {
        ar: float
        gr: float
        }

    type HEATFRMdllResult =
        {
        hFrm: float
        ierr: int
        herr: string
        }

    type HEATdllResult =
        {
        hg: float
        hn: float
        ierr: int
        herr: string
        }

    type HMXORDERdllResult =
        {
        hcasi: string
        hcasj: string
        iFlag: int
        ierr: int
        herr: string
        }

    type HSFL1dllResult =
        {
        T: float
        D: float
        ierr: int
        herr: string
        }

    type HSFLSHdllResult =
        {
        T: float
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type IDCRVdllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type INFOdllResult =
        {
        wmm: float
        Ttrp: float
        Tnbpt: float
        Tc: float
        Pc: float
        Dc: float
        Zc: float
        acf: float
        dip: float
        Rgas: float
        }

    type JICRVdllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type JTCRVdllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type LIMITKdllResult =
        {
        Tmin: float
        Tmax: float
        Dmax: float
        Pmax: float
        ierr: int
        herr: string
        }

    type LIMITSdllResult =
        {
        Tmin: float
        Tmax: float
        Dmax: float
        Pmax: float
        }

    type LIMITXdllResult =
        {
        Tmin: float
        Tmax: float
        Dmax: float
        Pmax: float
        ierr: int
        herr: string
        }

    type LIQSPNDLdllResult =
        {
        D: float
        ierr: int
        herr: string
        }

    type MASSFLUXdllResult =
        {
        fluxm: float
        Cs: float
        T0: float
        P0: float
        xMach: float
        u: float
        Ts: float
        Ps: float
        ierr: int
        herr: string
        }

    type MAXPdllResult =
        {
        Tm: float
        Pm: float
        Dm: float
        ierr: int
        herr: string
        }

    type MAXTdllResult =
        {
        Tm: float
        Pm: float
        Dm: float
        ierr: int
        herr: string
        }

    type MELTKdllResult =
        {
        P: float
        ierr: int
        herr: string
        }

    type MELTPdllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type MELTTdllResult =
        {
        P: float
        ierr: int
        herr: string
        }

    type MLTH2OdllResult =
        {
        P1: float
        P2: float
        }

    type NAMEdllResult =
        {
        hnam: string
        hn80: string
        hcasn: string
        }

    type PASSCMNdllResult =
        {
        hstr: string
        ilng: int
        dbl: float
        arr: float[]
        ierr: int
        herr: string
        }

    type PDFL1dllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type PDFLSHdllResult =
        {
        T: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type PEFL1dllResult =
        {
        T: float
        D: float
        ierr: int
        herr: string
        }

    type PEFLSHdllResult =
        {
        T: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type PHFL1dllResult =
        {
        T: float
        D: float
        ierr: int
        herr: string
        }

    type PHFLSHdllResult =
        {
        T: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type PHIDERVdllResult =
        {
        dadn: float[]
        dnadn: float[]
        ierr: int
        herr: string
        }

    type PQFLSHdllResult =
        {
        T: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type PSATKdllResult =
        {
        P: float
        ierr: int
        herr: string
        }

    type PSFL1dllResult =
        {
        T: float
        D: float
        ierr: int
        herr: string
        }

    type PSFLSHdllResult =
        {
        T: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        h: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type QMASSdllResult =
        {
        qkg: float
        xlkg: float[]
        xvkg: float[]
        wliq: float
        wvap: float
        ierr: int
        herr: string
        }

    type QMOLEdllResult =
        {
        qmol: float
        xl: float[]
        xv: float[]
        wliq: float
        wvap: float
        ierr: int
        herr: string
        }

    type RDXHMXdllResult =
        {
        Tred: float
        Dred: float
        ierr: int
        herr: string
        }

    type REDXdllResult =
        {
        Tred: float
        Dred: float
        }

    type REFPROP1dllResult =
        {
        z: float[]
        c: float
        q: float
        ierr: int
        herr: string
        }

    type REFPROP2dllResult =
        {
        z: float[]
        Output: float[]
        q: float
        ierr: int
        herr: string
        }

    type REFPROPdllResult =
        {
        z: float[]
        Output: float[]
        hUnits: string
        iUCode: int
        x: float[]
        y: float[]
        x3: float[]
        q: float
        ierr: int
        herr: string
        }

    type RESIDUALdllResult =
        {
        Pr: float
        er: float
        hr: float
        sr: float
        Cvr: float
        Cpr: float
        ar: float
        gr: float
        }

    type SATDdllResult =
        {
        kr: int
        T: float
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        ierr: int
        herr: string
        }

    type SATESTdllResult =
        {
        T: float
        P: float
        x: float[]
        y: float[]
        ierr: int
        herr: string
        }

    type SATEdllResult =
        {
        nroot: int
        k1: int
        T1: float
        P1: float
        D1: float
        k2: int
        T2: float
        P2: float
        D2: float
        ierr: int
        herr: string
        }

    type SATGUESSdllResult =
        {
        T: float
        P: float
        D: float
        h: float
        s: float
        Dy: float
        y: float[]
        ierr: int
        herr: string
        }

    type SATGVdllResult =
        {
        T: float
        P: float
        Dx: float
        Dy: float
        x: float[]
        y: float[]
        ierr: int
        herr: string
        }

    type SATHdllResult =
        {
        nroot: int
        k1: int
        T1: float
        P1: float
        D1: float
        k2: int
        T2: float
        P2: float
        D2: float
        ierr: int
        herr: string
        }

    type SATPESTdllResult =
        {
        T: float
        x2: float[]
        ierr: int
        herr: string
        }

    type SATPdllResult =
        {
        T: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        ierr: int
        herr: string
        }

    type SATSPLNdllResult =
        {
        ierr: int
        herr: string
        }

    type SATSdllResult =
        {
        nroot: int
        k1: int
        T1: float
        P1: float
        D1: float
        k2: int
        T2: float
        P2: float
        D2: float
        k3: int
        T3: float
        P3: float
        D3: float
        ierr: int
        herr: string
        }

    type SATTESTdllResult =
        {
        P: float
        x2: float[]
        ierr: int
        herr: string
        }

    type SATTPdllResult =
        {
        T: float
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        ierr: int
        herr: string
        }

    type SATTdllResult =
        {
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        ierr: int
        herr: string
        }

    type SETAGAdllResult =
        {
        ierr: int
        herr: string
        }

    type SETKTVdllResult =
        {
        ierr: int
        herr: string
        }

    type SETMIXTUREdllResult =
        {
        z: float[]
        ierr: int
        }

    type SETMIXdllResult =
        {
        ncc: int
        hFiles: string
        z: float[]
        ierr: int
        herr: string
        }

    type SETMODdllResult =
        {
        ierr: int
        herr: string
        }

    type SETREFdllResult =
        {
        ierr: int
        herr: string
        }

    type SETUPdllResult =
        {
        ierr: int
        herr: string
        }

    type SPLNROOTdllResult =
        {
        a: float
        ierr: int
        herr: string
        }

    type SPLNVALdllResult =
        {
        f: float
        ierr: int
        herr: string
        }

    type STNdllResult =
        {
        sigma: float
        ierr: int
        herr: string
        }

    type SUBLPdllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type SUBLTdllResult =
        {
        P: float
        ierr: int
        herr: string
        }

    type SURFTdllResult =
        {
        sigma: float
        ierr: int
        herr: string
        }

    type SURTENdllResult =
        {
        sigma: float
        ierr: int
        herr: string
        }

    type TDFLSHdllResult =
        {
        P: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type TEFL1dllResult =
        {
        D: float
        ierr: int
        herr: string
        }

    type TEFLSHdllResult =
        {
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type THERM0dllResult =
        {
        P0: float
        e0: float
        h0: float
        s0: float
        Cv0: float
        Cp00: float
        w0: float
        a0: float
        g0: float
        }

    type THERM2dllResult =
        {
        P: float
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        zz: float
        hjt: float
        a: float
        g: float
        xkappa: float
        beta: float
        dPdD: float
        d2PdD2: float
        dPdT: float
        dDdT: float
        dDdP: float
        d2PdT2: float
        d2PdTD: float
        spare3: float
        spare4: float
        }

    type THERM3dllResult =
        {
        xkappa: float
        beta: float
        xisenk: float
        xkt: float
        betas: float
        bs: float
        xkkt: float
        thrott: float
        pi: float
        spht: float
        }

    type THERMdllResult =
        {
        P: float
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        hjt: float
        }

    type THFL1dllResult =
        {
        D: float
        ierr: int
        herr: string
        }

    type THFLSHdllResult =
        {
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type TPFL2dllResult =
        {
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        ierr: int
        herr: string
        }

    type TPFLSHdllResult =
        {
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type TPRHOPRdllResult =
        {
        D1: float
        D2: float
        }

    type TPRHOdllResult =
        {
        D: float
        ierr: int
        herr: string
        }

    type TQFLSHdllResult =
        {
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        e: float
        h: float
        s: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type TRNPRPdllResult =
        {
        eta: float
        tcx: float
        ierr: int
        herr: string
        }

    type TSATDdllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type TSATPdllResult =
        {
        T: float
        ierr: int
        herr: string
        }

    type TSFL1dllResult =
        {
        D: float
        ierr: int
        herr: string
        }

    type TSFLSHdllResult =
        {
        P: float
        D: float
        Dl: float
        Dv: float
        x: float[]
        y: float[]
        q: float
        e: float
        h: float
        Cv: float
        Cp: float
        w: float
        ierr: int
        herr: string
        }

    type VAPSPNDLdllResult =
        {
        D: float
        ierr: int
        herr: string
        }

    type VIRBCD12dllResult =
        {
        B: float[]
        C: float[]
        D: float[]
        E: float[]
        }

    type VIRBCDdllResult =
        {
        B: float
        C: float
        D: float
        E: float
        }

    type VIRTAUdllResult =
        {
        BTau: float[]
        CTau: float[]
        DTau: float[]
        ETau: float[]
        ierr: int
        herr: string
        }

    type XMASSdllResult =
        {
        xkg: float[]
        wmix: float
        }

    type XMOLEdllResult =
        {
        xmol: float[]
        wmix: float
        }

    // Native delegates. CallingConvention.Winapi is stdcall on Windows
    // and cdecl on Linux and macOS, matching the LabWindows loader.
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

    let private gate = obj()
    let mutable private libraryHandle = IntPtr.Zero
    let mutable private loadedPath = ""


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


    let ABFL1dll (a: float) (b: float) (z: float[]) (kph: int) (ab: string) (Dmin: float) (Dmax: float) : ABFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<ABFL1dllDelegate> "ABFL1dll" with
        | None ->
            failwith "The function ABFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = Native.copyArray z
            let mutable kphValue = kph
            let abBytes = Native.encodeString ab 2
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
                herr = Native.decodeString herrBytes
            }

    let ABFL2dll (a: float) (b: float) (z: float[]) (kq: int) (ksat: int) (ab: string) : ABFL2dllResult =
        Native.requireLoaded ()
        match Native.tryGet<ABFL2dllDelegate> "ABFL2dll" with
        | None ->
            failwith "The function ABFL2dll could not be loaded from the shared library."
        | Some native ->
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = Native.copyArray z
            let mutable kqValue = kq
            let mutable ksatValue = ksat
            let abBytes = Native.encodeString ab 2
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
                herr = Native.decodeString herrBytes
            }

    let ABFLASHdll (ab: string) (a: float) (b: float) (z: float[]) (iFlag: int) : ABFLASHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<ABFLASHdllDelegate> "ABFLASHdll" with
        | None ->
            failwith "The function ABFLASHdll could not be loaded from the shared library."
        | Some native ->
            let abBytes = Native.encodeString ab 2
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let ABFLSHdll (ab: string) (a: float) (b: float) (z: float[]) (iFlag: int) : ABFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<ABFLSHdllDelegate> "ABFLSHdll" with
        | None ->
            failwith "The function ABFLSHdll could not be loaded from the shared library."
        | Some native ->
            let abBytes = Native.encodeString ab 2
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let AGdll (T: float) (D: float) (z: float[]) : AGdllResult =
        Native.requireLoaded ()
        match Native.tryGet<AGdllDelegate> "AGdll" with
        | None ->
            failwith "The function AGdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable aValue = 0.0
            let mutable gValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &aValue, &gValue)
            {
                a = aValue
                g = gValue
            }

    let ALLPROPS0dll (iIn: int) (iOut: int[]) (iFlag: int) (T: float) (D: float) (z: float[]) : ALLPROPS0dllResult =
        Native.requireLoaded ()
        match Native.tryGet<ALLPROPS0dllDelegate> "ALLPROPS0dll" with
        | None ->
            failwith "The function ALLPROPS0dll could not be loaded from the shared library."
        | Some native ->
            let mutable iInValue = iIn
            let iOutBuf = Native.copyArray iOut
            let mutable iFlagValue = iFlag
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let OutputBuf = Array.zeroCreate<float> 200
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&iInValue, iOutBuf, &iFlagValue, &TValue, &DValue, zBuf, OutputBuf, &ierrValue, herrBytes, 255)
            {
                Output = OutputBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let ALLPROPS1dll (hOut: string) (iUnits: int) (T: float) (D: float) (z: float[]) : ALLPROPS1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<ALLPROPS1dllDelegate> "ALLPROPS1dll" with
        | None ->
            failwith "The function ALLPROPS1dll could not be loaded from the shared library."
        | Some native ->
            let hOutBytes = Native.encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable cValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hOutBytes, &iUnitsValue, &TValue, &DValue, zBuf, &cValue, &ierrValue, herrBytes, 255, 255)
            {
                c = cValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let ALLPROPS20dll (hOut: string) (iUnits: int) (iMass: int) (iFlag: int) (T: float) (D: float) (z: float[]) : ALLPROPS20dllResult =
        Native.requireLoaded ()
        match Native.tryGet<ALLPROPS20dllDelegate> "ALLPROPS20dll" with
        | None ->
            failwith "The function ALLPROPS20dll could not be loaded from the shared library."
        | Some native ->
            let hOutBytes = Native.encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable iMassValue = iMass
            let mutable iFlagValue = iFlag
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let OutputBuf = Array.zeroCreate<float> 20
            let hUnitsArrayBytes = Array.zeroCreate<byte> 1000
            let iUCodeArrayBuf = Array.zeroCreate<int> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hOutBytes, &iUnitsValue, &iMassValue, &iFlagValue, &TValue, &DValue, zBuf, OutputBuf, hUnitsArrayBytes, iUCodeArrayBuf, &ierrValue, herrBytes, 255, 1000, 255)
            {
                Output = OutputBuf
                hUnitsArray = Native.decodeString hUnitsArrayBytes
                iUCodeArray = iUCodeArrayBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let ALLPROPSdll (hOut: string) (iUnits: int) (iMass: int) (iFlag: int) (T: float) (D: float) (z: float[]) : ALLPROPSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<ALLPROPSdllDelegate> "ALLPROPSdll" with
        | None ->
            failwith "The function ALLPROPSdll could not be loaded from the shared library."
        | Some native ->
            let hOutBytes = Native.encodeString hOut 10000
            let mutable iUnitsValue = iUnits
            let mutable iMassValue = iMass
            let mutable iFlagValue = iFlag
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let OutputBuf = Array.zeroCreate<float> 200
            let hUnitsArrayBytes = Array.zeroCreate<byte> 10000
            let iUCodeArrayBuf = Array.zeroCreate<int> 200
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hOutBytes, &iUnitsValue, &iMassValue, &iFlagValue, &TValue, &DValue, zBuf, OutputBuf, hUnitsArrayBytes, iUCodeArrayBuf, &ierrValue, herrBytes, 10000, 10000, 255)
            {
                Output = OutputBuf
                hUnitsArray = Native.decodeString hUnitsArrayBytes
                iUCodeArray = iUCodeArrayBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let B12dll (T: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<B12dllDelegate> "B12dll" with
        | None ->
            failwith "The function B12dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable BValue = 0.0
            native.Invoke(&TValue, zBuf, &BValue)
            BValue

    let BLCRVdll (D: float) (z: float[]) (T: float) : BLCRVdllResult =
        Native.requireLoaded ()
        match Native.tryGet<BLCRVdllDelegate> "BLCRVdll" with
        | None ->
            failwith "The function BLCRVdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable TValue = T
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let CCRITdll (T: float) (P: float) (v: float) (z: float[]) : CCRITdllResult =
        Native.requireLoaded ()
        match Native.tryGet<CCRITdllDelegate> "CCRITdll" with
        | None ->
            failwith "The function CCRITdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let mutable vValue = v
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let CHEMPOTdll (T: float) (D: float) (z: float[]) : CHEMPOTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<CHEMPOTdllDelegate> "CHEMPOTdll" with
        | None ->
            failwith "The function CHEMPOTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let uBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, uBuf, &ierrValue, herrBytes, 255)
            {
                u = uBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let CP0dll (T: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<CP0dllDelegate> "CP0dll" with
        | None ->
            failwith "The function CP0dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable CpValue = 0.0
            native.Invoke(&TValue, zBuf, &CpValue)
            CpValue

    let CRITPdll (z: float[]) : CRITPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<CRITPdllDelegate> "CRITPdll" with
        | None ->
            failwith "The function CRITPdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let CRTPNTdll (z: float[]) (Tc: float) (Pc: float) : CRTPNTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<CRTPNTdllDelegate> "CRTPNTdll" with
        | None ->
            failwith "The function CRTPNTdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let CSATKdll (icomp: int) (T: float) (kph: int) : CSATKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<CSATKdllDelegate> "CSATKdll" with
        | None ->
            failwith "The function CSATKdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let CSTARdll (T: float) (P: float) (v: float) (z: float[]) : CSTARdllResult =
        Native.requireLoaded ()
        match Native.tryGet<CSTARdllDelegate> "CSTARdll" with
        | None ->
            failwith "The function CSTARdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let mutable vValue = v
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let CV2PKdll (icomp: int) (T: float) (D: float) : CV2PKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<CV2PKdllDelegate> "CV2PKdll" with
        | None ->
            failwith "The function CV2PKdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let CVCPKdll (icomp: int) (T: float) (D: float) : CVCPKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<CVCPKdllDelegate> "CVCPKdll" with
        | None ->
            failwith "The function CVCPKdll could not be loaded from the shared library."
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
        Native.requireLoaded ()
        match Native.tryGet<CVCPdllDelegate> "CVCPdll" with
        | None ->
            failwith "The function CVCPdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable CvValue = 0.0
            let mutable CpValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &CvValue, &CpValue)
            {
                Cv = CvValue
                Cp = CpValue
            }

    let DBDTdll (T: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<DBDTdllDelegate> "DBDTdll" with
        | None ->
            failwith "The function DBDTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable dBTValue = 0.0
            native.Invoke(&TValue, zBuf, &dBTValue)
            dBTValue

    let DBFL1dll (D: float) (b: float) (z: float[]) (hab: string) : DBFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<DBFL1dllDelegate> "DBFL1dll" with
        | None ->
            failwith "The function DBFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable bValue = b
            let zBuf = Native.copyArray z
            let habBytes = Native.encodeString hab 2
            let mutable TValue = 0.0
            let mutable PValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &bValue, zBuf, habBytes, &TValue, &PValue, &ierrValue, herrBytes, 2, 255)
            {
                T = TValue
                P = PValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let DBFL2dll (D: float) (b: float) (z: float[]) (kq: int) (ab: string) : DBFL2dllResult =
        Native.requireLoaded ()
        match Native.tryGet<DBFL2dllDelegate> "DBFL2dll" with
        | None ->
            failwith "The function DBFL2dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable bValue = b
            let zBuf = Native.copyArray z
            let mutable kqValue = kq
            let abBytes = Native.encodeString ab 2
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
                herr = Native.decodeString herrBytes
            }

    let DDDPdll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<DDDPdllDelegate> "DDDPdll" with
        | None ->
            failwith "The function DDDPdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable dDdPValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dDdPValue)
            dDdPValue

    let DDDTdll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<DDDTdllDelegate> "DDDTdll" with
        | None ->
            failwith "The function DDDTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable dDdTValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dDdTValue)
            dDdTValue

    let DEFL1dll (D: float) (e: float) (z: float[]) : DEFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<DEFL1dllDelegate> "DEFL1dll" with
        | None ->
            failwith "The function DEFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable eValue = e
            let zBuf = Native.copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &eValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let DEFLSHdll (D: float) (e: float) (z: float[]) : DEFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<DEFLSHdllDelegate> "DEFLSHdll" with
        | None ->
            failwith "The function DEFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable eValue = e
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let DERVPVTdll (T: float) (D: float) (z: float[]) : DERVPVTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<DERVPVTdllDelegate> "DERVPVTdll" with
        | None ->
            failwith "The function DERVPVTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<DHD1dllDelegate> "DHD1dll" with
        | None ->
            failwith "The function DHD1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<DHFL1dllDelegate> "DHFL1dll" with
        | None ->
            failwith "The function DHFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable hValue = h
            let zBuf = Native.copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &hValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let DHFLSHdll (D: float) (h: float) (z: float[]) : DHFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<DHFLSHdllDelegate> "DHFLSHdll" with
        | None ->
            failwith "The function DHFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable hValue = h
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let DIELECdll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<DIELECdllDelegate> "DIELECdll" with
        | None ->
            failwith "The function DIELECdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable deValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &deValue)
            deValue

    let DLSATKdll (icomp: int) (T: float) : DLSATKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<DLSATKdllDelegate> "DLSATKdll" with
        | None ->
            failwith "The function DLSATKdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let DPDD2dll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<DPDD2dllDelegate> "DPDD2dll" with
        | None ->
            failwith "The function DPDD2dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable d2PdD2Value = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &d2PdD2Value)
            d2PdD2Value

    let DPDDdll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<DPDDdllDelegate> "DPDDdll" with
        | None ->
            failwith "The function DPDDdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable dPdDValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dPdDValue)
            dPdDValue

    let DPDTdll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<DPDTdllDelegate> "DPDTdll" with
        | None ->
            failwith "The function DPDTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable dPdTValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &dPdTValue)
            dPdTValue

    let DPTSATKdll (icomp: int) (T: float) (kph: int) : DPTSATKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<DPTSATKdllDelegate> "DPTSATKdll" with
        | None ->
            failwith "The function DPTSATKdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let DQFL2dll (D: float) (q: float) (z: float[]) (kq: int) : DQFL2dllResult =
        Native.requireLoaded ()
        match Native.tryGet<DQFL2dllDelegate> "DQFL2dll" with
        | None ->
            failwith "The function DQFL2dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable qValue = q
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let DSD1dll (T: float) (D: float) (z: float[]) : DSD1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<DSD1dllDelegate> "DSD1dll" with
        | None ->
            failwith "The function DSD1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<DSFL1dllDelegate> "DSFL1dll" with
        | None ->
            failwith "The function DSFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable sValue = s
            let zBuf = Native.copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, &sValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let DSFLSHdll (D: float) (s: float) (z: float[]) : DSFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<DSFLSHdllDelegate> "DSFLSHdll" with
        | None ->
            failwith "The function DSFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let mutable sValue = s
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let DVSATKdll (icomp: int) (T: float) : DVSATKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<DVSATKdllDelegate> "DVSATKdll" with
        | None ->
            failwith "The function DVSATKdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let ENTHALdll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<ENTHALdllDelegate> "ENTHALdll" with
        | None ->
            failwith "The function ENTHALdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable hValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &hValue)
            hValue

    let ENTROdll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<ENTROdllDelegate> "ENTROdll" with
        | None ->
            failwith "The function ENTROdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable sValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &sValue)
            sValue

    let ERRMSGdll (ierr: int) : string =
        Native.requireLoaded ()
        match Native.tryGet<ERRMSGdllDelegate> "ERRMSGdll" with
        | None ->
            failwith "The function ERRMSGdll could not be loaded from the shared library."
        | Some native ->
            let mutable ierrValue = ierr
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ierrValue, herrBytes, 255)
            Native.decodeString herrBytes

    let ESFLSHdll (e: float) (s: float) (z: float[]) : ESFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<ESFLSHdllDelegate> "ESFLSHdll" with
        | None ->
            failwith "The function ESFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable eValue = e
            let mutable sValue = s
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let EXCESSdll (T: float) (P: float) (z: float[]) (kph: int) (D: float) : EXCESSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<EXCESSdllDelegate> "EXCESSdll" with
        | None ->
            failwith "The function EXCESSdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let FGCTY2dll (T: float) (D: float) (z: float[]) : FGCTY2dllResult =
        Native.requireLoaded ()
        match Native.tryGet<FGCTY2dllDelegate> "FGCTY2dll" with
        | None ->
            failwith "The function FGCTY2dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let fBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, fBuf, &ierrValue, herrBytes, 255)
            {
                f = fBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let FGCTYdll (T: float) (D: float) (z: float[]) : float[] =
        Native.requireLoaded ()
        match Native.tryGet<FGCTYdllDelegate> "FGCTYdll" with
        | None ->
            failwith "The function FGCTYdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let fBuf = Array.zeroCreate<float> 20
            native.Invoke(&TValue, &DValue, zBuf, fBuf)
            fBuf

    let FLAGSdll (hFlag: string) (jFlag: int) : FLAGSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<FLAGSdllDelegate> "FLAGSdll" with
        | None ->
            failwith "The function FLAGSdll could not be loaded from the shared library."
        | Some native ->
            let hFlagBytes = Native.encodeString hFlag 255
            let mutable jFlagValue = jFlag
            let mutable kFlagValue = 0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hFlagBytes, &jFlagValue, &kFlagValue, &ierrValue, herrBytes, 255, 255)
            {
                kFlag = kFlagValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let FPVdll (T: float) (D: float) (P: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<FPVdllDelegate> "FPVdll" with
        | None ->
            failwith "The function FPVdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let mutable PValue = P
            let zBuf = Native.copyArray z
            let mutable FpvxValue = 0.0
            native.Invoke(&TValue, &DValue, &PValue, zBuf, &FpvxValue)
            FpvxValue

    let FUGCOFdll (T: float) (D: float) (z: float[]) : FUGCOFdllResult =
        Native.requireLoaded ()
        match Native.tryGet<FUGCOFdllDelegate> "FUGCOFdll" with
        | None ->
            failwith "The function FUGCOFdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let phiBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, phiBuf, &ierrValue, herrBytes, 255)
            {
                phi = phiBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let GERG04dll (ncomp: int) (iFlag: int) : GERG04dllResult =
        Native.requireLoaded ()
        match Native.tryGet<GERG04dllDelegate> "GERG04dll" with
        | None ->
            failwith "The function GERG04dll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            let mutable iFlagValue = iFlag
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ncompValue, &iFlagValue, &ierrValue, herrBytes, 255)
            {
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let GERG08dll (ncomp: int) (iFlag: int) : GERG08dllResult =
        Native.requireLoaded ()
        match Native.tryGet<GERG08dllDelegate> "GERG08dll" with
        | None ->
            failwith "The function GERG08dll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            let mutable iFlagValue = iFlag
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ncompValue, &iFlagValue, &ierrValue, herrBytes, 255)
            {
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let GETENUMdll (iFlag: int) (hEnum: string) : GETENUMdllResult =
        Native.requireLoaded ()
        match Native.tryGet<GETENUMdllDelegate> "GETENUMdll" with
        | None ->
            failwith "The function GETENUMdll could not be loaded from the shared library."
        | Some native ->
            let mutable iFlagValue = iFlag
            let hEnumBytes = Native.encodeString hEnum 255
            let mutable iEnumValue = 0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&iFlagValue, hEnumBytes, &iEnumValue, &ierrValue, herrBytes, 255, 255)
            {
                iEnum = iEnumValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let GETFIJdll (hmodij: string) : GETFIJdllResult =
        Native.requireLoaded ()
        match Native.tryGet<GETFIJdllDelegate> "GETFIJdll" with
        | None ->
            failwith "The function GETFIJdll could not be loaded from the shared library."
        | Some native ->
            let hmodijBytes = Native.encodeString hmodij 3
            let fijBuf = Array.zeroCreate<float> 6
            let hfijBytes = Array.zeroCreate<byte> 255
            let hmxrulBytes = Array.zeroCreate<byte> 255
            native.Invoke(hmodijBytes, fijBuf, hfijBytes, hmxrulBytes, 3, 255, 255)
            {
                fij = fijBuf
                hfij = Native.decodeString hfijBytes
                hmxrul = Native.decodeString hmxrulBytes
            }

    let GETKTVdll (icomp: int) (jcomp: int) : GETKTVdllResult =
        Native.requireLoaded ()
        match Native.tryGet<GETKTVdllDelegate> "GETKTVdll" with
        | None ->
            failwith "The function GETKTVdll could not be loaded from the shared library."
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
                hmodij = Native.decodeString hmodijBytes
                fij = fijBuf
                hFmix = Native.decodeString hFmixBytes
                hfij = Native.decodeString hfijBytes
                hbinp = Native.decodeString hbinpBytes
                hmxrul = Native.decodeString hmxrulBytes
            }

    let GETMODdll (icomp: int) (htype: string) : GETMODdllResult =
        Native.requireLoaded ()
        match Native.tryGet<GETMODdllDelegate> "GETMODdll" with
        | None ->
            failwith "The function GETMODdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let htypeBytes = Native.encodeString htype 3
            let hcodeBytes = Array.zeroCreate<byte> 3
            let hciteBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, htypeBytes, hcodeBytes, hciteBytes, 3, 3, 255)
            {
                hcode = Native.decodeString hcodeBytes
                hcite = Native.decodeString hciteBytes
            }

    let GETREFDIRdll () : string =
        Native.requireLoaded ()
        match Native.tryGet<GETREFDIRdllDelegate> "GETREFDIRdll" with
        | None ->
            failwith "The function GETREFDIRdll could not be loaded from the shared library."
        | Some native ->
            let hpthBytes = Array.zeroCreate<byte> 255
            native.Invoke(hpthBytes, 255)
            Native.decodeString hpthBytes

    let GIBBSdll (T: float) (D: float) (z: float[]) : GIBBSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<GIBBSdllDelegate> "GIBBSdll" with
        | None ->
            failwith "The function GIBBSdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable arValue = 0.0
            let mutable grValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &arValue, &grValue)
            {
                ar = arValue
                gr = grValue
            }

    let HEATFRMdll (T: float) (D: float) (z: float[]) : HEATFRMdllResult =
        Native.requireLoaded ()
        match Native.tryGet<HEATFRMdllDelegate> "HEATFRMdll" with
        | None ->
            failwith "The function HEATFRMdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable hFrmValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, &hFrmValue, &ierrValue, herrBytes, 255)
            {
                hFrm = hFrmValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let HEATdll (T: float) (D: float) (z: float[]) : HEATdllResult =
        Native.requireLoaded ()
        match Native.tryGet<HEATdllDelegate> "HEATdll" with
        | None ->
            failwith "The function HEATdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable hgValue = 0.0
            let mutable hnValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, &hgValue, &hnValue, &ierrValue, herrBytes, 255)
            {
                hg = hgValue
                hn = hnValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let HMXORDERdll (i: int) (j: int) : HMXORDERdllResult =
        Native.requireLoaded ()
        match Native.tryGet<HMXORDERdllDelegate> "HMXORDERdll" with
        | None ->
            failwith "The function HMXORDERdll could not be loaded from the shared library."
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
                hcasi = Native.decodeString hcasiBytes
                hcasj = Native.decodeString hcasjBytes
                iFlag = iFlagValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let HSFL1dll (h: float) (s: float) (z: float[]) (Dmin: float) (Dmax: float) : HSFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<HSFL1dllDelegate> "HSFL1dll" with
        | None ->
            failwith "The function HSFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable hValue = h
            let mutable sValue = s
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let HSFLSHdll (h: float) (s: float) (z: float[]) : HSFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<HSFLSHdllDelegate> "HSFLSHdll" with
        | None ->
            failwith "The function HSFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable hValue = h
            let mutable sValue = s
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let IDCRVdll (D: float) (z: float[]) (T: float) : IDCRVdllResult =
        Native.requireLoaded ()
        match Native.tryGet<IDCRVdllDelegate> "IDCRVdll" with
        | None ->
            failwith "The function IDCRVdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable TValue = T
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let INFOdll (icomp: int) : INFOdllResult =
        Native.requireLoaded ()
        match Native.tryGet<INFOdllDelegate> "INFOdll" with
        | None ->
            failwith "The function INFOdll could not be loaded from the shared library."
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
        Native.requireLoaded ()
        match Native.tryGet<JICRVdllDelegate> "JICRVdll" with
        | None ->
            failwith "The function JICRVdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable TValue = T
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let JTCRVdll (D: float) (z: float[]) (T: float) : JTCRVdllResult =
        Native.requireLoaded ()
        match Native.tryGet<JTCRVdllDelegate> "JTCRVdll" with
        | None ->
            failwith "The function JTCRVdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable TValue = T
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let LIMITKdll (htyp: string) (icomp: int) (T: float) (D: float) (P: float) : LIMITKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<LIMITKdllDelegate> "LIMITKdll" with
        | None ->
            failwith "The function LIMITKdll could not be loaded from the shared library."
        | Some native ->
            let htypBytes = Native.encodeString htyp 3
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
                herr = Native.decodeString herrBytes
            }

    let LIMITSdll (htyp: string) (z: float[]) : LIMITSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<LIMITSdllDelegate> "LIMITSdll" with
        | None ->
            failwith "The function LIMITSdll could not be loaded from the shared library."
        | Some native ->
            let htypBytes = Native.encodeString htyp 3
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<LIMITXdllDelegate> "LIMITXdll" with
        | None ->
            failwith "The function LIMITXdll could not be loaded from the shared library."
        | Some native ->
            let htypBytes = Native.encodeString htyp 3
            let mutable TValue = T
            let mutable DValue = D
            let mutable PValue = P
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let LIQSPNDLdll (T: float) (z: float[]) : LIQSPNDLdllResult =
        Native.requireLoaded ()
        match Native.tryGet<LIQSPNDLdllDelegate> "LIQSPNDLdll" with
        | None ->
            failwith "The function LIQSPNDLdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let MASSFLUXdll (Tm: float) (P: float) (z: float[]) (beta: float) (rf: float) : MASSFLUXdllResult =
        Native.requireLoaded ()
        match Native.tryGet<MASSFLUXdllDelegate> "MASSFLUXdll" with
        | None ->
            failwith "The function MASSFLUXdll could not be loaded from the shared library."
        | Some native ->
            let mutable TmValue = Tm
            let mutable PValue = P
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let MAXPdll (z: float[]) : MAXPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<MAXPdllDelegate> "MAXPdll" with
        | None ->
            failwith "The function MAXPdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let MAXTdll (z: float[]) : MAXTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<MAXTdllDelegate> "MAXTdll" with
        | None ->
            failwith "The function MAXTdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let MELTKdll (icomp: int) (T: float) : MELTKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<MELTKdllDelegate> "MELTKdll" with
        | None ->
            failwith "The function MELTKdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let MELTPdll (P: float) (z: float[]) : MELTPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<MELTPdllDelegate> "MELTPdll" with
        | None ->
            failwith "The function MELTPdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = Native.copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let MELTTdll (T: float) (z: float[]) : MELTTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<MELTTdllDelegate> "MELTTdll" with
        | None ->
            failwith "The function MELTTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable PValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &PValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let MLTH2Odll (T: float) : MLTH2OdllResult =
        Native.requireLoaded ()
        match Native.tryGet<MLTH2OdllDelegate> "MLTH2Odll" with
        | None ->
            failwith "The function MLTH2Odll could not be loaded from the shared library."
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
        Native.requireLoaded ()
        match Native.tryGet<NAMEdllDelegate> "NAMEdll" with
        | None ->
            failwith "The function NAMEdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let hnamBytes = Array.zeroCreate<byte> 12
            let hn80Bytes = Array.zeroCreate<byte> 80
            let hcasnBytes = Array.zeroCreate<byte> 12
            native.Invoke(&icompValue, hnamBytes, hn80Bytes, hcasnBytes, 12, 80, 12)
            {
                hnam = Native.decodeString hnamBytes
                hn80 = Native.decodeString hn80Bytes
                hcasn = Native.decodeString hcasnBytes
            }

    let PASSCMNdll (hvr: string) (iset: int) (icomp: int) (jcomp: int) (hstr: string) (ilng: int) (dbl: float) (arr: float[]) : PASSCMNdllResult =
        Native.requireLoaded ()
        match Native.tryGet<PASSCMNdllDelegate> "PASSCMNdll" with
        | None ->
            failwith "The function PASSCMNdll could not be loaded from the shared library."
        | Some native ->
            let hvrBytes = Native.encodeString hvr 255
            let mutable isetValue = iset
            let mutable icompValue = icomp
            let mutable jcompValue = jcomp
            let hstrBytes = Native.encodeString hstr 255
            let mutable ilngValue = ilng
            let mutable dblValue = dbl
            let arrBuf = Native.padDoubles arr 100
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hvrBytes, &isetValue, &icompValue, &jcompValue, hstrBytes, &ilngValue, &dblValue, arrBuf, &ierrValue, herrBytes, 255, 255, 255)
            {
                hstr = Native.decodeString hstrBytes
                ilng = ilngValue
                dbl = dblValue
                arr = arrBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let PDFL1dll (P: float) (D: float) (z: float[]) : PDFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<PDFL1dllDelegate> "PDFL1dll" with
        | None ->
            failwith "The function PDFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, &DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let PDFLSHdll (P: float) (D: float) (z: float[]) : PDFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<PDFLSHdllDelegate> "PDFLSHdll" with
        | None ->
            failwith "The function PDFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let PEFL1dll (P: float) (e: float) (z: float[]) (kph: int) : PEFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<PEFL1dllDelegate> "PEFL1dll" with
        | None ->
            failwith "The function PEFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable eValue = e
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let PEFLSHdll (P: float) (e: float) (z: float[]) : PEFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<PEFLSHdllDelegate> "PEFLSHdll" with
        | None ->
            failwith "The function PEFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable eValue = e
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let PHFL1dll (P: float) (h: float) (z: float[]) (kph: int) : PHFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<PHFL1dllDelegate> "PHFL1dll" with
        | None ->
            failwith "The function PHFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable hValue = h
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let PHFLSHdll (P: float) (h: float) (z: float[]) : PHFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<PHFLSHdllDelegate> "PHFLSHdll" with
        | None ->
            failwith "The function PHFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable hValue = h
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let PHI0dll (itau: int) (idel: int) (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<PHI0dllDelegate> "PHI0dll" with
        | None ->
            failwith "The function PHI0dll could not be loaded from the shared library."
        | Some native ->
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable phi00Value = 0.0
            native.Invoke(&itauValue, &idelValue, &TValue, &DValue, zBuf, &phi00Value)
            phi00Value

    let PHIDERVdll (iderv: int) (T: float) (D: float) (z: float[]) : PHIDERVdllResult =
        Native.requireLoaded ()
        match Native.tryGet<PHIDERVdllDelegate> "PHIDERVdll" with
        | None ->
            failwith "The function PHIDERVdll could not be loaded from the shared library."
        | Some native ->
            let mutable idervValue = iderv
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let dadnBuf = Array.zeroCreate<float> 20
            let dnadnBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&idervValue, &TValue, &DValue, zBuf, dadnBuf, dnadnBuf, &ierrValue, herrBytes, 255)
            {
                dadn = dadnBuf
                dnadn = dnadnBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let PHIHMXdll (itau: int) (idel: int) (tau: float) (delta: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<PHIHMXdllDelegate> "PHIHMXdll" with
        | None ->
            failwith "The function PHIHMXdll could not be loaded from the shared library."
        | Some native ->
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable tauValue = tau
            let mutable deltaValue = delta
            let zBuf = Native.copyArray z
            let mutable phiValue = 0.0
            native.Invoke(&itauValue, &idelValue, &tauValue, &deltaValue, zBuf, &phiValue)
            phiValue

    let PHIKdll (icomp: int) (itau: int) (idel: int) (tau: float) (delta: float) : float =
        Native.requireLoaded ()
        match Native.tryGet<PHIKdllDelegate> "PHIKdll" with
        | None ->
            failwith "The function PHIKdll could not be loaded from the shared library."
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
        Native.requireLoaded ()
        match Native.tryGet<PHIMIXdllDelegate> "PHIMIXdll" with
        | None ->
            failwith "The function PHIMIXdll could not be loaded from the shared library."
        | Some native ->
            let mutable iValue = i
            let mutable jValue = j
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable tauValue = tau
            let mutable deltaValue = delta
            let zBuf = Native.copyArray z
            let mutable phiValue = 0.0
            native.Invoke(&iValue, &jValue, &itauValue, &idelValue, &tauValue, &deltaValue, zBuf, &phiValue)
            phiValue

    let PHIXdll (itau: int) (idel: int) (tau: float) (delta: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<PHIXdllDelegate> "PHIXdll" with
        | None ->
            failwith "The function PHIXdll could not be loaded from the shared library."
        | Some native ->
            let mutable itauValue = itau
            let mutable idelValue = idel
            let mutable tauValue = tau
            let mutable deltaValue = delta
            let zBuf = Native.copyArray z
            let mutable phixxValue = 0.0
            native.Invoke(&itauValue, &idelValue, &tauValue, &deltaValue, zBuf, &phixxValue)
            phixxValue

    let PQFLSHdll (P: float) (q: float) (z: float[]) (kq: int) : PQFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<PQFLSHdllDelegate> "PQFLSHdll" with
        | None ->
            failwith "The function PQFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable qValue = q
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let PREOSdll (i: int) : unit =
        Native.requireLoaded ()
        match Native.tryGet<PREOSdllDelegate> "PREOSdll" with
        | None ->
            failwith "The function PREOSdll could not be loaded from the shared library."
        | Some native ->
            let mutable iValue = i
            native.Invoke(&iValue)
            ()

    let PRESSdll (T: float) (D: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<PRESSdllDelegate> "PRESSdll" with
        | None ->
            failwith "The function PRESSdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable PValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &PValue)
            PValue

    let PSATKdll (icomp: int) (T: float) : PSATKdllResult =
        Native.requireLoaded ()
        match Native.tryGet<PSATKdllDelegate> "PSATKdll" with
        | None ->
            failwith "The function PSATKdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let PSFL1dll (P: float) (s: float) (z: float[]) (kph: int) : PSFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<PSFL1dllDelegate> "PSFL1dll" with
        | None ->
            failwith "The function PSFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable sValue = s
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let PSFLSHdll (P: float) (s: float) (z: float[]) : PSFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<PSFLSHdllDelegate> "PSFLSHdll" with
        | None ->
            failwith "The function PSFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let mutable sValue = s
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let PUREFLDdll (icomp: int) : unit =
        Native.requireLoaded ()
        match Native.tryGet<PUREFLDdllDelegate> "PUREFLDdll" with
        | None ->
            failwith "The function PUREFLDdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            native.Invoke(&icompValue)
            ()

    let QMASSdll (qmol: float) (xl: float[]) (xv: float[]) : QMASSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<QMASSdllDelegate> "QMASSdll" with
        | None ->
            failwith "The function QMASSdll could not be loaded from the shared library."
        | Some native ->
            let mutable qmolValue = qmol
            let xlBuf = Native.copyArray xl
            let xvBuf = Native.copyArray xv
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
                herr = Native.decodeString herrBytes
            }

    let QMOLEdll (qkg: float) (xlkg: float[]) (xvkg: float[]) : QMOLEdllResult =
        Native.requireLoaded ()
        match Native.tryGet<QMOLEdllDelegate> "QMOLEdll" with
        | None ->
            failwith "The function QMOLEdll could not be loaded from the shared library."
        | Some native ->
            let mutable qkgValue = qkg
            let xlkgBuf = Native.copyArray xlkg
            let xvkgBuf = Native.copyArray xvkg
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
                herr = Native.decodeString herrBytes
            }

    let RDXHMXdll (ix: int) (icmp: int) (icmp2: int) (z: float[]) : RDXHMXdllResult =
        Native.requireLoaded ()
        match Native.tryGet<RDXHMXdllDelegate> "RDXHMXdll" with
        | None ->
            failwith "The function RDXHMXdll could not be loaded from the shared library."
        | Some native ->
            let mutable ixValue = ix
            let mutable icmpValue = icmp
            let mutable icmp2Value = icmp2
            let zBuf = Native.copyArray z
            let mutable TredValue = 0.0
            let mutable DredValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ixValue, &icmpValue, &icmp2Value, zBuf, &TredValue, &DredValue, &ierrValue, herrBytes, 255)
            {
                Tred = TredValue
                Dred = DredValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let REDXdll (z: float[]) : REDXdllResult =
        Native.requireLoaded ()
        match Native.tryGet<REDXdllDelegate> "REDXdll" with
        | None ->
            failwith "The function REDXdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = Native.copyArray z
            let mutable TredValue = 0.0
            let mutable DredValue = 0.0
            native.Invoke(zBuf, &TredValue, &DredValue)
            {
                Tred = TredValue
                Dred = DredValue
            }

    let REFPROP1dll (hIn: string) (hOut: string) (iUnits: int) (iMass: int) (a: float) (b: float) (z: float[]) : REFPROP1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<REFPROP1dllDelegate> "REFPROP1dll" with
        | None ->
            failwith "The function REFPROP1dll could not be loaded from the shared library."
        | Some native ->
            let hInBytes = Native.encodeString hIn 255
            let hOutBytes = Native.encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable iMassValue = iMass
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = Native.padDoubles z 20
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
                herr = Native.decodeString herrBytes
            }

    let REFPROP2dll (hFld: string) (hIn: string) (hOut: string) (iUnits: int) (iFlag: int) (a: float) (b: float) (z: float[]) : REFPROP2dllResult =
        Native.requireLoaded ()
        match Native.tryGet<REFPROP2dllDelegate> "REFPROP2dll" with
        | None ->
            failwith "The function REFPROP2dll could not be loaded from the shared library."
        | Some native ->
            let hFldBytes = Native.encodeString hFld 10000
            let hInBytes = Native.encodeString hIn 255
            let hOutBytes = Native.encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable iFlagValue = iFlag
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = Native.padDoubles z 20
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
                herr = Native.decodeString herrBytes
            }

    let REFPROPdll (hFld: string) (hIn: string) (hOut: string) (iUnits: int) (iMass: int) (iFlag: int) (a: float) (b: float) (z: float[]) : REFPROPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<REFPROPdllDelegate> "REFPROPdll" with
        | None ->
            failwith "The function REFPROPdll could not be loaded from the shared library."
        | Some native ->
            let hFldBytes = Native.encodeString hFld 10000
            let hInBytes = Native.encodeString hIn 255
            let hOutBytes = Native.encodeString hOut 255
            let mutable iUnitsValue = iUnits
            let mutable iMassValue = iMass
            let mutable iFlagValue = iFlag
            let mutable aValue = a
            let mutable bValue = b
            let zBuf = Native.padDoubles z 20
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
                hUnits = Native.decodeString hUnitsBytes
                iUCode = iUCodeValue
                x = xBuf
                y = yBuf
                x3 = x3Buf
                q = qValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let RESIDUALdll (T: float) (D: float) (z: float[]) : RESIDUALdllResult =
        Native.requireLoaded ()
        match Native.tryGet<RESIDUALdllDelegate> "RESIDUALdll" with
        | None ->
            failwith "The function RESIDUALdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<RIEMdllDelegate> "RIEMdll" with
        | None ->
            failwith "The function RIEMdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable riemcValue = 0.0
            native.Invoke(&TValue, &DValue, zBuf, &riemcValue)
            riemcValue

    let RMIX2dll (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<RMIX2dllDelegate> "RMIX2dll" with
        | None ->
            failwith "The function RMIX2dll could not be loaded from the shared library."
        | Some native ->
            let zBuf = Native.copyArray z
            let mutable RgasValue = 0.0
            native.Invoke(zBuf, &RgasValue)
            RgasValue

    let RPVersion () : string =
        Native.requireLoaded ()
        match Native.tryGet<RPVersionDelegate> "RPVersion" with
        | None ->
            failwith "The function RPVersion could not be loaded from the shared library."
        | Some native ->
            let hvBytes = Array.zeroCreate<byte> 255
            native.Invoke(hvBytes, 255)
            Native.decodeString hvBytes

    let SATDdll (D: float) (z: float[]) (kph: int) : SATDdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATDdllDelegate> "SATDdll" with
        | None ->
            failwith "The function SATDdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SATESTdll (iFlash: int) (T: float) (P: float) (z: float[]) : SATESTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATESTdllDelegate> "SATESTdll" with
        | None ->
            failwith "The function SATESTdll could not be loaded from the shared library."
        | Some native ->
            let mutable iFlashValue = iFlash
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SATEdll (e: float) (z: float[]) (kph: int) : SATEdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATEdllDelegate> "SATEdll" with
        | None ->
            failwith "The function SATEdll could not be loaded from the shared library."
        | Some native ->
            let mutable eValue = e
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SATGUESSdll (kph: int) (iprop: int) (x: float[]) (T: float) (P: float) (D: float) (h: float) (s: float) (Dy: float) (y: float[]) : SATGUESSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATGUESSdllDelegate> "SATGUESSdll" with
        | None ->
            failwith "The function SATGUESSdll could not be loaded from the shared library."
        | Some native ->
            let mutable kphValue = kph
            let mutable ipropValue = iprop
            let xBuf = Native.copyArray x
            let mutable TValue = T
            let mutable PValue = P
            let mutable DValue = D
            let mutable hValue = h
            let mutable sValue = s
            let mutable DyValue = Dy
            let yBuf = Native.padDoubles y 20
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
                herr = Native.decodeString herrBytes
            }

    let SATGVdll (T: float) (P: float) (z: float[]) (vf: float) (b: float) (ipv: int) (ityp: int) (isp: int) (Dx: float) (Dy: float) (x: float[]) (y: float[]) : SATGVdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATGVdllDelegate> "SATGVdll" with
        | None ->
            failwith "The function SATGVdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = Native.copyArray z
            let mutable vfValue = vf
            let mutable bValue = b
            let mutable ipvValue = ipv
            let mutable itypValue = ityp
            let mutable ispValue = isp
            let mutable DxValue = Dx
            let mutable DyValue = Dy
            let xBuf = Native.padDoubles x 20
            let yBuf = Native.padDoubles y 20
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
                herr = Native.decodeString herrBytes
            }

    let SATHdll (h: float) (z: float[]) (kph: int) : SATHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATHdllDelegate> "SATHdll" with
        | None ->
            failwith "The function SATHdll could not be loaded from the shared library."
        | Some native ->
            let mutable hValue = h
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SATPESTdll (P: float) (z: float[]) (kph: int) : SATPESTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATPESTdllDelegate> "SATPESTdll" with
        | None ->
            failwith "The function SATPESTdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SATPdll (P: float) (z: float[]) (kph: int) : SATPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATPdllDelegate> "SATPdll" with
        | None ->
            failwith "The function SATPdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SATSPLNdll (z: float[]) : SATSPLNdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATSPLNdllDelegate> "SATSPLNdll" with
        | None ->
            failwith "The function SATSPLNdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = Native.copyArray z
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(zBuf, &ierrValue, herrBytes, 255)
            {
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SATSdll (s: float) (z: float[]) (kph: int) : SATSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATSdllDelegate> "SATSdll" with
        | None ->
            failwith "The function SATSdll could not be loaded from the shared library."
        | Some native ->
            let mutable sValue = s
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SATTESTdll (T: float) (z: float[]) (kph: int) : SATTESTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATTESTdllDelegate> "SATTESTdll" with
        | None ->
            failwith "The function SATTESTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SATTPdll (T: float) (P: float) (z: float[]) (iFlsh: int) (iGuess: int) (D: float) (Dl: float) (Dv: float) (x: float[]) (y: float[]) : SATTPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATTPdllDelegate> "SATTPdll" with
        | None ->
            failwith "The function SATTPdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = Native.copyArray z
            let mutable iFlshValue = iFlsh
            let mutable iGuessValue = iGuess
            let mutable DValue = D
            let mutable DlValue = Dl
            let mutable DvValue = Dv
            let xBuf = Native.padDoubles x 20
            let yBuf = Native.padDoubles y 20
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
                herr = Native.decodeString herrBytes
            }

    let SATTdll (T: float) (z: float[]) (kph: int) : SATTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SATTdllDelegate> "SATTdll" with
        | None ->
            failwith "The function SATTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let SETAGAdll () : SETAGAdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SETAGAdllDelegate> "SETAGAdll" with
        | None ->
            failwith "The function SETAGAdll could not be loaded from the shared library."
        | Some native ->
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ierrValue, herrBytes, 255)
            {
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SETFLUIDSdll (hFld: string) : int =
        Native.requireLoaded ()
        match Native.tryGet<SETFLUIDSdllDelegate> "SETFLUIDSdll" with
        | None ->
            failwith "The function SETFLUIDSdll could not be loaded from the shared library."
        | Some native ->
            let hFldBytes = Native.encodeString hFld 10000
            let mutable ierrValue = 0
            native.Invoke(hFldBytes, &ierrValue, 10000)
            ierrValue

    let SETKTVdll (icomp: int) (jcomp: int) (hmodij: string) (fij: float[]) (hFmix: string) : SETKTVdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SETKTVdllDelegate> "SETKTVdll" with
        | None ->
            failwith "The function SETKTVdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable jcompValue = jcomp
            let hmodijBytes = Native.encodeString hmodij 3
            let fijBuf = Native.copyArray fij
            let hFmixBytes = Native.encodeString hFmix 255
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&icompValue, &jcompValue, hmodijBytes, fijBuf, hFmixBytes, &ierrValue, herrBytes, 3, 255, 255)
            {
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SETMIXTUREdll (hMixNme: string) : SETMIXTUREdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SETMIXTUREdllDelegate> "SETMIXTUREdll" with
        | None ->
            failwith "The function SETMIXTUREdll could not be loaded from the shared library."
        | Some native ->
            let hMixNmeBytes = Native.encodeString hMixNme 10000
            let zBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            native.Invoke(hMixNmeBytes, zBuf, &ierrValue, 10000)
            {
                z = zBuf
                ierr = ierrValue
            }

    let SETMIXdll (hMixNme: string) (hFmix: string) (hrf: string) : SETMIXdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SETMIXdllDelegate> "SETMIXdll" with
        | None ->
            failwith "The function SETMIXdll could not be loaded from the shared library."
        | Some native ->
            let hMixNmeBytes = Native.encodeString hMixNme 255
            let hFmixBytes = Native.encodeString hFmix 255
            let hrfBytes = Native.encodeString hrf 3
            let mutable nccValue = 0
            let hFilesBytes = Array.zeroCreate<byte> 10000
            let zBuf = Array.zeroCreate<float> 20
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hMixNmeBytes, hFmixBytes, hrfBytes, &nccValue, hFilesBytes, zBuf, &ierrValue, herrBytes, 255, 255, 3, 10000, 255)
            {
                ncc = nccValue
                hFiles = Native.decodeString hFilesBytes
                z = zBuf
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SETMODdll (ncomp: int) (htype: string) (hmix: string) (hcomp: string) : SETMODdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SETMODdllDelegate> "SETMODdll" with
        | None ->
            failwith "The function SETMODdll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            let htypeBytes = Native.encodeString htype 3
            let hmixBytes = Native.encodeString hmix 3
            let hcompBytes = Native.encodeString hcomp 60
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ncompValue, htypeBytes, hmixBytes, hcompBytes, &ierrValue, herrBytes, 3, 3, 60, 255)
            {
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SETNCdll (ncomp: int) : unit =
        Native.requireLoaded ()
        match Native.tryGet<SETNCdllDelegate> "SETNCdll" with
        | None ->
            failwith "The function SETNCdll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            native.Invoke(&ncompValue)
            ()

    let SETPATHdll (hpth: string) : unit =
        Native.requireLoaded ()
        match Native.tryGet<SETPATHdllDelegate> "SETPATHdll" with
        | None ->
            failwith "The function SETPATHdll could not be loaded from the shared library."
        | Some native ->
            let hpthBytes = Native.encodeString hpth 255
            native.Invoke(hpthBytes, 255)
            ()

    let SETREFDIRdll (hpth: string) : unit =
        Native.requireLoaded ()
        match Native.tryGet<SETREFDIRdllDelegate> "SETREFDIRdll" with
        | None ->
            failwith "The function SETREFDIRdll could not be loaded from the shared library."
        | Some native ->
            let hpthBytes = Native.encodeString hpth 255
            native.Invoke(hpthBytes, 255)
            ()

    let SETREFdll (hrf: string) (ixflag: int) (x0: float[]) (h0: float) (s0: float) (T0: float) (P0: float) : SETREFdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SETREFdllDelegate> "SETREFdll" with
        | None ->
            failwith "The function SETREFdll could not be loaded from the shared library."
        | Some native ->
            let hrfBytes = Native.encodeString hrf 3
            let mutable ixflagValue = ixflag
            let x0Buf = Native.copyArray x0
            let mutable h0Value = h0
            let mutable s0Value = s0
            let mutable T0Value = T0
            let mutable P0Value = P0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(hrfBytes, &ixflagValue, x0Buf, &h0Value, &s0Value, &T0Value, &P0Value, &ierrValue, herrBytes, 3, 255)
            {
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SETUPdll (ncomp: int) (hFiles: string) (hFmix: string) (hrf: string) : SETUPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SETUPdllDelegate> "SETUPdll" with
        | None ->
            failwith "The function SETUPdll could not be loaded from the shared library."
        | Some native ->
            let mutable ncompValue = ncomp
            let hFilesBytes = Native.encodeString hFiles 10000
            let hFmixBytes = Native.encodeString hFmix 255
            let hrfBytes = Native.encodeString hrf 3
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&ncompValue, hFilesBytes, hFmixBytes, hrfBytes, &ierrValue, herrBytes, 10000, 255, 3, 255)
            {
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SPLNROOTdll (isp: int) (iderv: int) (f: float) : SPLNROOTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SPLNROOTdllDelegate> "SPLNROOTdll" with
        | None ->
            failwith "The function SPLNROOTdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let SPLNVALdll (isp: int) (iderv: int) (a: float) : SPLNVALdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SPLNVALdllDelegate> "SPLNVALdll" with
        | None ->
            failwith "The function SPLNVALdll could not be loaded from the shared library."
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
                herr = Native.decodeString herrBytes
            }

    let STNdll (T: float) (Dl: float) (Dv: float) (x: float[]) (y: float[]) : STNdllResult =
        Native.requireLoaded ()
        match Native.tryGet<STNdllDelegate> "STNdll" with
        | None ->
            failwith "The function STNdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DlValue = Dl
            let mutable DvValue = Dv
            let xBuf = Native.copyArray x
            let yBuf = Native.copyArray y
            let mutable sigmaValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DlValue, &DvValue, xBuf, yBuf, &sigmaValue, &ierrValue, herrBytes, 255)
            {
                sigma = sigmaValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SUBLPdll (P: float) (z: float[]) : SUBLPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SUBLPdllDelegate> "SUBLPdll" with
        | None ->
            failwith "The function SUBLPdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = Native.copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SUBLTdll (T: float) (z: float[]) : SUBLTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SUBLTdllDelegate> "SUBLTdll" with
        | None ->
            failwith "The function SUBLTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable PValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &PValue, &ierrValue, herrBytes, 255)
            {
                P = PValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SURFTdll (T: float) (Dl: float) (z: float[]) : SURFTdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SURFTdllDelegate> "SURFTdll" with
        | None ->
            failwith "The function SURFTdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DlValue = Dl
            let zBuf = Native.copyArray z
            let mutable sigmaValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DlValue, zBuf, &sigmaValue, &ierrValue, herrBytes, 255)
            {
                sigma = sigmaValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let SURTENdll (T: float) (Dl: float) (Dv: float) (x: float[]) (y: float[]) : SURTENdllResult =
        Native.requireLoaded ()
        match Native.tryGet<SURTENdllDelegate> "SURTENdll" with
        | None ->
            failwith "The function SURTENdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DlValue = Dl
            let mutable DvValue = Dv
            let xBuf = Native.copyArray x
            let yBuf = Native.copyArray y
            let mutable sigmaValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DlValue, &DvValue, xBuf, yBuf, &sigmaValue, &ierrValue, herrBytes, 255)
            {
                sigma = sigmaValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let TDFLSHdll (T: float) (D: float) (z: float[]) : TDFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TDFLSHdllDelegate> "TDFLSHdll" with
        | None ->
            failwith "The function TDFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let TEFL1dll (T: float) (e: float) (z: float[]) (Dmin: float) (Dmax: float) : TEFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<TEFL1dllDelegate> "TEFL1dll" with
        | None ->
            failwith "The function TEFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable eValue = e
            let zBuf = Native.copyArray z
            let mutable DminValue = Dmin
            let mutable DmaxValue = Dmax
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &eValue, zBuf, &DminValue, &DmaxValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let TEFLSHdll (T: float) (e: float) (z: float[]) (kr: int) : TEFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TEFLSHdllDelegate> "TEFLSHdll" with
        | None ->
            failwith "The function TEFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable eValue = e
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let THERM0dll (T: float) (D: float) (z: float[]) : THERM0dllResult =
        Native.requireLoaded ()
        match Native.tryGet<THERM0dllDelegate> "THERM0dll" with
        | None ->
            failwith "The function THERM0dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<THERM2dllDelegate> "THERM2dll" with
        | None ->
            failwith "The function THERM2dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<THERM3dllDelegate> "THERM3dll" with
        | None ->
            failwith "The function THERM3dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<THERMdllDelegate> "THERMdll" with
        | None ->
            failwith "The function THERMdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<THFL1dllDelegate> "THFL1dll" with
        | None ->
            failwith "The function THFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable hValue = h
            let zBuf = Native.copyArray z
            let mutable DminValue = Dmin
            let mutable DmaxValue = Dmax
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &hValue, zBuf, &DminValue, &DmaxValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let THFLSHdll (T: float) (h: float) (z: float[]) (kr: int) : THFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<THFLSHdllDelegate> "THFLSHdll" with
        | None ->
            failwith "The function THFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable hValue = h
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let TPFL2dll (T: float) (P: float) (z: float[]) : TPFL2dllResult =
        Native.requireLoaded ()
        match Native.tryGet<TPFL2dllDelegate> "TPFL2dll" with
        | None ->
            failwith "The function TPFL2dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let TPFLSHdll (T: float) (P: float) (z: float[]) : TPFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TPFLSHdllDelegate> "TPFLSHdll" with
        | None ->
            failwith "The function TPFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let TPRHOPRdll (T: float) (P: float) (z: float[]) : TPRHOPRdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TPRHOPRdllDelegate> "TPRHOPRdll" with
        | None ->
            failwith "The function TPRHOPRdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = Native.copyArray z
            let mutable D1Value = 0.0
            let mutable D2Value = 0.0
            native.Invoke(&TValue, &PValue, zBuf, &D1Value, &D2Value)
            {
                D1 = D1Value
                D2 = D2Value
            }

    let TPRHOdll (T: float) (P: float) (z: float[]) (kph: int) (kguess: int) (D: float) : TPRHOdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TPRHOdllDelegate> "TPRHOdll" with
        | None ->
            failwith "The function TPRHOdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable PValue = P
            let zBuf = Native.copyArray z
            let mutable kphValue = kph
            let mutable kguessValue = kguess
            let mutable DValue = D
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &PValue, zBuf, &kphValue, &kguessValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let TQFLSHdll (T: float) (q: float) (z: float[]) (kq: int) : TQFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TQFLSHdllDelegate> "TQFLSHdll" with
        | None ->
            failwith "The function TQFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable qValue = q
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let TRNPRPdll (T: float) (D: float) (z: float[]) : TRNPRPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TRNPRPdllDelegate> "TRNPRPdll" with
        | None ->
            failwith "The function TRNPRPdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable etaValue = 0.0
            let mutable tcxValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &DValue, zBuf, &etaValue, &tcxValue, &ierrValue, herrBytes, 255)
            {
                eta = etaValue
                tcx = tcxValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let TSATDdll (D: float) (z: float[]) : TSATDdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TSATDdllDelegate> "TSATDdll" with
        | None ->
            failwith "The function TSATDdll could not be loaded from the shared library."
        | Some native ->
            let mutable DValue = D
            let zBuf = Native.copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&DValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let TSATPdll (P: float) (z: float[]) : TSATPdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TSATPdllDelegate> "TSATPdll" with
        | None ->
            failwith "The function TSATPdll could not be loaded from the shared library."
        | Some native ->
            let mutable PValue = P
            let zBuf = Native.copyArray z
            let mutable TValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&PValue, zBuf, &TValue, &ierrValue, herrBytes, 255)
            {
                T = TValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let TSFL1dll (T: float) (s: float) (z: float[]) (Dmin: float) (Dmax: float) : TSFL1dllResult =
        Native.requireLoaded ()
        match Native.tryGet<TSFL1dllDelegate> "TSFL1dll" with
        | None ->
            failwith "The function TSFL1dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable sValue = s
            let zBuf = Native.copyArray z
            let mutable DminValue = Dmin
            let mutable DmaxValue = Dmax
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, &sValue, zBuf, &DminValue, &DmaxValue, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let TSFLSHdll (T: float) (s: float) (z: float[]) (kr: int) : TSFLSHdllResult =
        Native.requireLoaded ()
        match Native.tryGet<TSFLSHdllDelegate> "TSFLSHdll" with
        | None ->
            failwith "The function TSFLSHdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let mutable sValue = s
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let UNSETAGAdll () : unit =
        Native.requireLoaded ()
        match Native.tryGet<UNSETAGAdllDelegate> "UNSETAGAdll" with
        | None ->
            failwith "The function UNSETAGAdll could not be loaded from the shared library."
        | Some native ->
            native.Invoke()
            ()

    let VAPSPNDLdll (T: float) (z: float[]) : VAPSPNDLdllResult =
        Native.requireLoaded ()
        match Native.tryGet<VAPSPNDLdllDelegate> "VAPSPNDLdll" with
        | None ->
            failwith "The function VAPSPNDLdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable DValue = 0.0
            let mutable ierrValue = 0
            let herrBytes = Array.zeroCreate<byte> 255
            native.Invoke(&TValue, zBuf, &DValue, &ierrValue, herrBytes, 255)
            {
                D = DValue
                ierr = ierrValue
                herr = Native.decodeString herrBytes
            }

    let VIRBAdll (T: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<VIRBAdllDelegate> "VIRBAdll" with
        | None ->
            failwith "The function VIRBAdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable BaValue = 0.0
            native.Invoke(&TValue, zBuf, &BaValue)
            BaValue

    let VIRBCD12dll (T: float) (z: float[]) (iFlag: int) : VIRBCD12dllResult =
        Native.requireLoaded ()
        match Native.tryGet<VIRBCD12dllDelegate> "VIRBCD12dll" with
        | None ->
            failwith "The function VIRBCD12dll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<VIRBCDdllDelegate> "VIRBCDdll" with
        | None ->
            failwith "The function VIRBCDdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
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
        Native.requireLoaded ()
        match Native.tryGet<VIRBdllDelegate> "VIRBdll" with
        | None ->
            failwith "The function VIRBdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable BValue = 0.0
            native.Invoke(&TValue, zBuf, &BValue)
            BValue

    let VIRCAdll (T: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<VIRCAdllDelegate> "VIRCAdll" with
        | None ->
            failwith "The function VIRCAdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable CaValue = 0.0
            native.Invoke(&TValue, zBuf, &CaValue)
            CaValue

    let VIRCdll (T: float) (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<VIRCdllDelegate> "VIRCdll" with
        | None ->
            failwith "The function VIRCdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
            let mutable CValue = 0.0
            native.Invoke(&TValue, zBuf, &CValue)
            CValue

    let VIRTAUdll (T: float) (z: float[]) (iFlag: int) : VIRTAUdllResult =
        Native.requireLoaded ()
        match Native.tryGet<VIRTAUdllDelegate> "VIRTAUdll" with
        | None ->
            failwith "The function VIRTAUdll could not be loaded from the shared library."
        | Some native ->
            let mutable TValue = T
            let zBuf = Native.copyArray z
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
                herr = Native.decodeString herrBytes
            }

    let WMOLIdll (icomp: int) : float =
        Native.requireLoaded ()
        match Native.tryGet<WMOLIdllDelegate> "WMOLIdll" with
        | None ->
            failwith "The function WMOLIdll could not be loaded from the shared library."
        | Some native ->
            let mutable icompValue = icomp
            let mutable wmmValue = 0.0
            native.Invoke(&icompValue, &wmmValue)
            wmmValue

    let WMOLdll (z: float[]) : float =
        Native.requireLoaded ()
        match Native.tryGet<WMOLdllDelegate> "WMOLdll" with
        | None ->
            failwith "The function WMOLdll could not be loaded from the shared library."
        | Some native ->
            let zBuf = Native.copyArray z
            let mutable wmmValue = 0.0
            native.Invoke(zBuf, &wmmValue)
            wmmValue

    let XMASSdll (xmol: float[]) : XMASSdllResult =
        Native.requireLoaded ()
        match Native.tryGet<XMASSdllDelegate> "XMASSdll" with
        | None ->
            failwith "The function XMASSdll could not be loaded from the shared library."
        | Some native ->
            let xmolBuf = Native.copyArray xmol
            let xkgBuf = Array.zeroCreate<float> 20
            let mutable wmixValue = 0.0
            native.Invoke(xmolBuf, xkgBuf, &wmixValue)
            {
                xkg = xkgBuf
                wmix = wmixValue
            }

    let XMOLEdll (xkg: float[]) : XMOLEdllResult =
        Native.requireLoaded ()
        match Native.tryGet<XMOLEdllDelegate> "XMOLEdll" with
        | None ->
            failwith "The function XMOLEdll could not be loaded from the shared library."
        | Some native ->
            let xkgBuf = Native.copyArray xkg
            let xmolBuf = Array.zeroCreate<float> 20
            let mutable wmixValue = 0.0
            native.Invoke(xkgBuf, xmolBuf, &wmixValue)
            {
                xmol = xmolBuf
                wmix = wmixValue
            }

    let loadedLibraryPath () = loadedPath

    let isLoaded () = libraryHandle <> IntPtr.Zero
