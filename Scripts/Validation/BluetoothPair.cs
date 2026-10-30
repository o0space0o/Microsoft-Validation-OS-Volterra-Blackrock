using System;
using System.Runtime.InteropServices;

// Numeric comparison is displayed only in a local dialog and is never logged.
class BluetoothPair {
    [StructLayout(LayoutKind.Sequential)] struct Search { public int Size, Authenticated, Remembered, Unknown, Connected, Inquiry; public byte Timeout; public IntPtr Radio; }
    [StructLayout(LayoutKind.Sequential)] struct SystemTime { public ushort Year, Month, DayOfWeek, Day, Hour, Minute, Second, Milliseconds; }
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] struct Device {
        public int Size; public ulong Address; public uint Class; public int Connected, Remembered, Authenticated;
        public SystemTime LastSeen, LastUsed; [MarshalAs(UnmanagedType.ByValTStr, SizeConst=248)] public string Name;
    }
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] struct CallbackParams { public Device Device; public int Method, Io, Requirements; public uint Numeric; }
    [StructLayout(LayoutKind.Explicit, Size=48)] struct Response {
        [FieldOffset(0)] public ulong Address; [FieldOffset(8)] public int Method;
        [FieldOffset(12)] public uint Numeric; [FieldOffset(44)] public byte Negative;
    }
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate bool AuthCallback(IntPtr context, ref CallbackParams p);
    [DllImport("bthprops.cpl", CharSet=CharSet.Unicode, SetLastError=true)] static extern IntPtr BluetoothFindFirstDevice(ref Search p, ref Device d);
    [DllImport("bthprops.cpl", CharSet=CharSet.Unicode, SetLastError=true)] static extern bool BluetoothFindNextDevice(IntPtr find, ref Device d);
    [DllImport("bthprops.cpl")] static extern bool BluetoothFindDeviceClose(IntPtr find);
    [DllImport("bthprops.cpl")] static extern uint BluetoothRegisterForAuthenticationEx(ref Device d, out IntPtr registration, AuthCallback callback, IntPtr context);
    [DllImport("bthprops.cpl")] static extern bool BluetoothUnregisterAuthentication(IntPtr registration);
    [DllImport("bthprops.cpl")] static extern uint BluetoothAuthenticateDeviceEx(IntPtr window, IntPtr radio, ref Device d, IntPtr oob, int requirements);
    [DllImport("bthprops.cpl")] static extern uint BluetoothSendAuthenticationResponseEx(IntPtr radio, ref Response response);
    [DllImport("bthprops.cpl")] static extern uint BluetoothGetDeviceInfo(IntPtr radio, ref Device d);
    [DllImport("bthprops.cpl")] static extern uint BluetoothSetServiceState(IntPtr radio, ref Device d, ref Guid service, uint flags);
    [DllImport("bthprops.cpl")] static extern uint BluetoothEnumerateInstalledServices(IntPtr radio, ref Device d, ref uint count, [Out] Guid[] services);
    [DllImport("bthprops.cpl")] static extern uint BluetoothRemoveDevice(ref ulong address);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int MessageBoxW(IntPtr window, string text, string caption, uint type);
    static bool Authenticate(IntPtr context, ref CallbackParams p) {
        if (p.Method != 3) { Console.WriteLine("Unsupported Bluetooth authentication method: " + p.Method); return false; }
        int answer;
        if (p.Io == 3 && (p.Requirements == 0 || p.Requirements == 2 || p.Requirements == 4 || p.Requirements == 255)) {
            Console.WriteLine("Headset reports no input or output; accepting its unauthenticated Just Works pairing for the requested device.");
            answer = 6;
        } else {
            answer = MessageBoxW(IntPtr.Zero, "Compare this number with the device:\n\n" + p.Numeric.ToString("D6") + "\n\nSelect Yes only if the numbers match, then confirm on the device. Otherwise select No.", "Bluetooth pairing", 0x1004 | 0x20);
        }
        var r = new Response { Address=p.Device.Address, Method=p.Method, Numeric=p.Numeric, Negative=(byte)(answer == 6 ? 0 : 1) };
        uint result = BluetoothSendAuthenticationResponseEx(IntPtr.Zero, ref r);
        Console.WriteLine("Authentication response result: " + result); return result == 0;
    }
    static int Main(string[] args) {
        if (args.Length < 1 || args.Length > 2 || (args.Length == 2 && args[1] != "--enable-stereo" && args[1] != "--list-services" && args[1] != "--status" && args[1] != "--remove")) { Console.WriteLine("Provide one unique name prefix and an optional action."); return 1; }
        IntPtr find = IntPtr.Zero, registration = IntPtr.Zero;
        try {
            var p = new Search(); p.Size=Marshal.SizeOf(p); p.Authenticated=p.Remembered=p.Unknown=p.Connected=p.Inquiry=1; p.Timeout=8;
            var d = new Device(); d.Size=Marshal.SizeOf(d); find=BluetoothFindFirstDevice(ref p, ref d);
            if (find == IntPtr.Zero) { Console.WriteLine("Discovery failed, Win32 error: " + Marshal.GetLastWin32Error()); return 2; }
            int matches=0; Device target=new Device();
            do { if (d.Name != null && d.Name.StartsWith(args[0], StringComparison.OrdinalIgnoreCase)) { target=d; matches++; } } while (BluetoothFindNextDevice(find, ref d));
            BluetoothFindDeviceClose(find); find=IntPtr.Zero;
            if (matches != 1) { Console.WriteLine("Name prefix matches: " + matches + "; no action attempted."); return 2; }
            if (args.Length == 2 && args[1] == "--status") { uint result=BluetoothGetDeviceInfo(IntPtr.Zero, ref target); Console.WriteLine("Device information result: " + result + "; authenticated: " + (target.Authenticated != 0) + "; connected: " + (target.Connected != 0)); return result == 0 ? 0 : 2; }
            if (args.Length == 2 && args[1] == "--remove") {uint result=BluetoothRemoveDevice(ref target.Address);Console.WriteLine("Selected device pairing removal result: "+result);return result==0?0:2;}
            if (args.Length == 2 && args[1] == "--list-services") {
                uint count=32; Guid[] services=new Guid[count]; uint result=BluetoothEnumerateInstalledServices(IntPtr.Zero,ref target,ref count,services);
                Console.WriteLine("Installed headset service query result: "+result+"; count: "+count); if(result==0)for(int i=0;i<count;i++) Console.WriteLine("Service: "+services[i]); return result==0?0:2;
            }
            if (args.Length == 2) {
                if (target.Authenticated == 0) { Console.WriteLine("Device is not authenticated; service not enabled."); return 2; }
                Guid stereo = new Guid("0000110b-0000-1000-8000-00805f9b34fb");
                uint state = BluetoothSetServiceState(IntPtr.Zero, ref target, ref stereo, 1);
                Console.WriteLine("Remote Audio Sink service enable result: " + state + " (0x" + state.ToString("X8") + "); endpoint and playback must be checked separately."); return state == 0 ? 0 : 2;
            }
            if (target.Authenticated != 0) { Console.WriteLine("Device is already authenticated."); return 0; }
            AuthCallback callback=Authenticate;
            uint e=BluetoothRegisterForAuthenticationEx(ref target, out registration, callback, IntPtr.Zero);
            if (e != 0) { Console.WriteLine("Authentication callback registration failed: " + e); return 2; }
            e=BluetoothAuthenticateDeviceEx(IntPtr.Zero, IntPtr.Zero, ref target, IntPtr.Zero, 4);
            Console.WriteLine("Pairing request result: " + e);
            if (e != 0) return 2;
            e=BluetoothGetDeviceInfo(IntPtr.Zero, ref target);
            Console.WriteLine("Device information result: " + e + "; authenticated: " + (target.Authenticated != 0) + "; connected: " + (target.Connected != 0));
            GC.KeepAlive(callback); return e == 0 && target.Authenticated != 0 ? 0 : 2;
        } catch (Exception e) { Console.WriteLine("Bluetooth pairing failed: " + e.GetType().Name + ": " + e.Message); return 1; }
        finally { if (find != IntPtr.Zero) BluetoothFindDeviceClose(find); if (registration != IntPtr.Zero) BluetoothUnregisterAuthentication(registration); }
    }
}
