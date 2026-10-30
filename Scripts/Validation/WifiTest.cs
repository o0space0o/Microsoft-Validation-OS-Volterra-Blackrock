using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

// Uses a temporary WLAN profile and never writes the supplied credentials to a file.
class WifiTest {
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] struct InterfaceInfo {
        public Guid Id; [MarshalAs(UnmanagedType.ByValTStr, SizeConst=256)] public string Description; public int State;
    }
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] struct Connection {
        public int Mode; [MarshalAs(UnmanagedType.LPWStr)] public string Profile;
        public IntPtr Ssid, Bssid; public int BssType; public uint Flags;
    }
    [DllImport("wlanapi.dll")] static extern uint WlanOpenHandle(uint version, IntPtr reserved, out uint negotiated, out IntPtr client);
    [DllImport("wlanapi.dll")] static extern uint WlanCloseHandle(IntPtr client, IntPtr reserved);
    [DllImport("wlanapi.dll")] static extern uint WlanEnumInterfaces(IntPtr client, IntPtr reserved, out IntPtr list);
    [DllImport("wlanapi.dll")] static extern void WlanFreeMemory(IntPtr memory);
    [DllImport("wlanapi.dll", CharSet=CharSet.Unicode)] static extern uint WlanConnect(IntPtr client, ref Guid id, ref Connection connection, IntPtr reserved);
    [DllImport("wlanapi.dll")] static extern uint WlanQueryInterface(IntPtr client, ref Guid id, int opcode, IntPtr reserved, out uint size, out IntPtr data, out int valueType);
    static int State(IntPtr client, ref Guid id) {
        uint size; IntPtr data; int type; uint err = WlanQueryInterface(client, ref id, 6, IntPtr.Zero, out size, out data, out type);
        if (err != 0) throw new Exception("WlanQueryInterface error " + err);
        try { return Marshal.ReadInt32(data); } finally { WlanFreeMemory(data); }
    }
    static string Secret() {
        var b = new StringBuilder(); ConsoleKeyInfo k;
        while ((k = Console.ReadKey(true)).Key != ConsoleKey.Enter) {
            if (k.Key == ConsoleKey.Backspace) { if (b.Length > 0) b.Length--; }
            else if (!char.IsControl(k.KeyChar)) b.Append(k.KeyChar);
        }
        Console.WriteLine(); return b.ToString();
    }
    static int Verify(Guid id) {
        foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces()) {
            Guid nicId; if (!Guid.TryParse(nic.Id, out nicId) || nicId != id) continue;
            var props = nic.GetIPProperties(); var ipv4 = props.GetIPv4Properties();
            Console.WriteLine("Wi-Fi DHCP enabled: " + (ipv4 != null && ipv4.IsDhcpEnabled));
            foreach (var u in props.UnicastAddresses) {
                IPAddress local = u.Address; byte[] bytes = local.GetAddressBytes();
                if (local.AddressFamily != AddressFamily.InterNetwork || bytes[0] == 127 || (bytes[0] == 169 && bytes[1] == 254)) continue;
                Console.WriteLine("Wi-Fi has a non-link-local IPv4 address.");
                Console.WriteLine("IPv4 address prefix origin: " + u.PrefixOrigin);
                try {
                    IPAddress[] remote = Dns.GetHostAddresses("www.microsoft.com");
                    Console.WriteLine("System DNS resolved the test hostname; DNS may use another interface.");
                    foreach (var address in remote) {
                        if (address.AddressFamily != AddressFamily.InterNetwork) continue;
                        using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)) {
                            try {
                                socket.SetSocketOption(SocketOptionLevel.IP, (SocketOptionName)31, IPAddress.HostToNetworkOrder(ipv4.Index));
                                socket.Bind(new IPEndPoint(local, 0));
                                var result = socket.BeginConnect(new IPEndPoint(address, 443), null, null);
                                if (!result.AsyncWaitHandle.WaitOne(5000)) continue;
                                socket.EndConnect(result);
                                Console.WriteLine("TCP port 443 connection succeeded with the Wi-Fi source address and outgoing interface selected."); return 0;
                            } catch (SocketException) { }
                        }
                    }
                } catch (Exception e) { Console.WriteLine("DNS or connection check failed: " + e.GetType().Name); }
                Console.WriteLine("No Wi-Fi-bound TCP connection succeeded."); return 2;
            }
            Console.WriteLine("No non-link-local IPv4 address found on Wi-Fi."); return 2;
        }
        Console.WriteLine("Wi-Fi network interface properties unavailable."); return 2;
    }
    static int Main(string[] args) {
        IntPtr client = IntPtr.Zero, list = IntPtr.Zero;
        try {
            uint version; uint e = WlanOpenHandle(2, IntPtr.Zero, out version, out client);
            if (e != 0) throw new Exception("WlanOpenHandle error " + e);
            e = WlanEnumInterfaces(client, IntPtr.Zero, out list);
            if (e != 0) throw new Exception("WlanEnumInterfaces error " + e);
            int n = Marshal.ReadInt32(list); Guid id = Guid.Empty; int size = Marshal.SizeOf(typeof(InterfaceInfo));
            for (int i = 0; i < n; i++) {
                var info = (InterfaceInfo)Marshal.PtrToStructure(IntPtr.Add(list, 8 + i * size), typeof(InterfaceInfo));
                if (info.Description.IndexOf("WCN685", StringComparison.OrdinalIgnoreCase) >= 0) { id = info.Id; break; }
            }
            if (id == Guid.Empty) throw new Exception("Qualcomm Wi-Fi interface not found.");
            if (args.Length > 0 && args[0] == "--status") { Console.WriteLine("Qualcomm WLAN interface state code: " + State(client, ref id) + " (1 means connected)."); return 0; }
            if (args.Length > 0 && args[0] == "--verify") return Verify(id);
            bool open = args.Length == 2 && args[0] == "--open";
            string ssid, choice, key = null;
            if (open) { ssid = args[1]; choice = "open"; }
            else {
                if (Console.IsInputRedirected) throw new Exception("Run interactively at the local console.");
                Console.WriteLine("Temporary connection test for WPA2-Personal or WPA3-Personal; no saved profile is created.");
                Console.Write("Network name: "); ssid = Console.ReadLine();
                Console.Write("Security (2 for WPA2, 3 for WPA3): "); choice = Console.ReadLine();
                if (choice != "2" && choice != "3") throw new Exception("Security selection is invalid.");
                Console.Write("Wi-Fi password (not echoed): "); key = Secret();
                if (key.Length < 8 || key.Length > 63) throw new Exception("Password must be 8 to 63 characters.");
            }
            if (string.IsNullOrEmpty(ssid)) throw new Exception("Network name is invalid.");
            string name = SecurityElement.Escape(ssid), secret = open ? null : SecurityElement.Escape(key), auth = open ? "open" : choice == "2" ? "WPA2PSK" : "WPA3SAE";
            string security = "<authEncryption><authentication>" + auth + "</authentication><encryption>" + (open ? "none" : "AES") + "</encryption><useOneX>false</useOneX></authEncryption>";
            if (!open) security += "<sharedKey><keyType>passPhrase</keyType><protected>false</protected><keyMaterial>" + secret + "</keyMaterial></sharedKey>";
            string xml = "<WLANProfile xmlns=\"http://www.microsoft.com/networking/WLAN/profile/v1\"><name>Validation temporary test</name><SSIDConfig><SSID><name>" + name + "</name></SSID></SSIDConfig><connectionType>ESS</connectionType><connectionMode>manual</connectionMode><MSM><security>" + security + "</security></MSM></WLANProfile>";
            var c = new Connection { Mode = 1, Profile = xml, BssType = 1 };
            e = WlanConnect(client, ref id, ref c, IntPtr.Zero); key = secret = xml = null; c.Profile = null;
            if (e != 0) throw new Exception("WlanConnect error " + e);
            for (int i = 0; i < 30; i++) { Thread.Sleep(1000); if (State(client, ref id) == 1) { Console.WriteLine("Wi-Fi associated. DHCP and reachability still need verification."); return 0; } }
            Console.WriteLine("Connection was requested but association was not confirmed within 30 seconds."); return 2;
        } catch (Exception ex) { Console.WriteLine("Wi-Fi test: " + ex.Message); return 1; }
        finally { if (list != IntPtr.Zero) WlanFreeMemory(list); if (client != IntPtr.Zero) WlanCloseHandle(client, IntPtr.Zero); }
    }
}
