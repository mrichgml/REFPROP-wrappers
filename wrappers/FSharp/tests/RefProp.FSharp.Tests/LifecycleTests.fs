namespace RefProp.FSharp.Tests

open System.Reflection
open Microsoft.VisualStudio.TestTools.UnitTesting
open NIST.REFPROP

[<TestClass>]
[<DoNotParallelize>]
type LifecycleTests () =

    [<ClassInitialize>]
    static member Init (_: TestContext) =
        LibrarySetup.initialize ()

    [<TestMethod>]
    member _.load_matches_native_RPVersion () =
        LibrarySetup.requireNativeComparison ()
        RefProp.load LibrarySetup.libraryPath
        let nativeVersion = NativeDirect.RPVersion ()
        let wrapperVersion = RefProp.RPVersion ()
        Compare.equal nativeVersion wrapperVersion

    [<TestMethod>]
    member _.loadedLibraryPath_reports_the_loaded_native_library () =
        LibrarySetup.requireNativeComparison ()
        RefProp.load LibrarySetup.libraryPath
        Assert.AreEqual<string>(LibrarySetup.libraryPath, RefProp.loadedLibraryPath ())
        Assert.IsTrue(RefProp.isLoaded ())
        let nativeVersion = NativeDirect.RPVersion ()
        let wrapperVersion = RefProp.RPVersion ()
        Compare.equal nativeVersion wrapperVersion

    [<TestMethod>]
    member _.isLoaded_is_true_while_the_native_library_is_loaded () =
        LibrarySetup.requireNativeComparison ()
        Assert.IsTrue(NativeDirect.isLoaded ())
        Assert.IsTrue(RefProp.isLoaded ())
        Compare.equal (NativeDirect.RPVersion ()) (RefProp.RPVersion ())

    [<TestMethod>]
    member _.unload_releases_the_wrapper_handle () =
        LibrarySetup.requireNativeComparison ()
        RefProp.unload ()
        Assert.IsFalse(RefProp.isLoaded ())
        // NativeDirect keeps its own handle, so the native export can still be called.
        let nativeVersion = NativeDirect.RPVersion ()
        Assert.IsFalse(isNull nativeVersion)
        RefProp.load LibrarySetup.libraryPath
        Compare.equal nativeVersion (RefProp.RPVersion ())

    [<TestMethod>]
    member _.every_public_refprop_function_has_a_native_comparison_test () =
        let wrapperFunctions =
            typeof<RefProp.ABFL1dllResult>.DeclaringType.GetMethods(BindingFlags.Public ||| BindingFlags.Static)
            |> Array.map (fun method -> method.Name)
            |> Array.filter (fun name -> name.EndsWith("dll") || name = "RPVersion")
            |> Set.ofArray
        let tested =
            typeof<ComparisonTests>.GetMethods()
            |> Array.choose (fun method ->
                if method.Name.EndsWith("_matches_native") then
                    Some(method.Name.Replace("_matches_native", ""))
                else
                    None)
            |> Set.ofArray
        let missing = Set.difference wrapperFunctions tested
        if missing.Count <> 0 then
            Assert.Fail(sprintf "Missing native comparison tests: %s" (String.concat ", " missing))
