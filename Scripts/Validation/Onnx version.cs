using System;
using System.Runtime.InteropServices;

class OnnxVersion {
    [DllImport("onnxruntime.dll", CallingConvention=CallingConvention.Cdecl)]
    static extern IntPtr OrtGetApiBase();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    delegate IntPtr GetVersionString();
    static int Main() {
        try {
            IntPtr api = OrtGetApiBase();
            if (api == IntPtr.Zero) { Console.WriteLine("ONNX Runtime API base is null."); return 1; }
            IntPtr fn = Marshal.ReadIntPtr(api, IntPtr.Size);
            if (fn == IntPtr.Zero) { Console.WriteLine("ONNX Runtime version function is null."); return 1; }
            GetVersionString version = (GetVersionString)Marshal.GetDelegateForFunctionPointer(fn, typeof(GetVersionString));
            Console.WriteLine("ONNX Runtime version: " + Marshal.PtrToStringAnsi(version()));
            return 0;
        } catch (Exception ex) { Console.WriteLine("ONNX Runtime version query failed: " + ex.GetType().Name + ": " + ex.Message); return 1; }
    }
}
