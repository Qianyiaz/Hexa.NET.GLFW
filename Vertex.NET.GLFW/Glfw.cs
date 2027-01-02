using System.Reflection;
using System.Runtime.InteropServices;
using HexaGen.Runtime;

namespace Vertex.NET.GLFW;

public static partial class Glfw
{
    static Glfw() =>
        NativeLibrary.SetDllImportResolver(typeof(Glfw).Assembly, ResolveDllImport);

    private static nint ResolveDllImport(string libraryName, Assembly assembly, DllImportSearchPath? searchPath) =>
        LibraryLoader.LoadLibrary(OperatingSystem.IsWindows() ? libraryName + "3" : "lib" + libraryName, cache: true);
}