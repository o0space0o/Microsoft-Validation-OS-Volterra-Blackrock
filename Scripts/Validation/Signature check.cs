using System;
using System.Runtime.InteropServices;

class SignatureCheck {
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
    struct FileInfo { public uint size; public string file; public IntPtr handle; public IntPtr subject; }
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
    struct TrustData { public uint size; public IntPtr policy; public IntPtr sip; public uint ui; public uint revocation; public uint choice; public IntPtr file; public uint action; public IntPtr state; public string url; public uint flags; public uint context; public IntPtr signature; }
    [DllImport("wintrust.dll", ExactSpelling=true, CharSet=CharSet.Unicode)]
    static extern int WinVerifyTrust(IntPtr hwnd, ref Guid action, ref TrustData data);
    static int Main(string[] args) {
        if(args.Length == 0) return 1;
        foreach(string name in args) {
            var info = new FileInfo { size=(uint)Marshal.SizeOf(typeof(FileInfo)), file=name };
            IntPtr p=Marshal.AllocHGlobal(Marshal.SizeOf(typeof(FileInfo)));
            try {
                Marshal.StructureToPtr(info,p,false);
                var data = new TrustData { size=(uint)Marshal.SizeOf(typeof(TrustData)), ui=2, revocation=0, choice=1, file=p, flags=0x1000 };
                var action = new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");
                int result=WinVerifyTrust(new IntPtr(-1), ref action, ref data);
                Console.WriteLine(name + ": 0x" + result.ToString("X8"));
            } finally { Marshal.DestroyStructure(p,typeof(FileInfo)); Marshal.FreeHGlobal(p); }
        }
        return 0;
    }
}
