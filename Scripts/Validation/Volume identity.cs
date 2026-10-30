using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
class VolumeIdentity {
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern SafeFileHandle CreateFile(string path,uint access,uint share,IntPtr security,uint creation,uint flags,IntPtr template);
 [DllImport("kernel32.dll",SetLastError=true)] static extern bool DeviceIoControl(SafeFileHandle h,uint code,IntPtr input,uint inputSize,byte[] output,uint outputSize,out uint returned,IntPtr overlapped);
 static int Main(){using(var h=CreateFile(@"\\.\C:",0,3,IntPtr.Zero,3,0,IntPtr.Zero)){if(h.IsInvalid){Console.WriteLine("Volume open failed: "+Marshal.GetLastWin32Error());return 1;}byte[] b=new byte[256];uint n;if(!DeviceIoControl(h,0x00070048,IntPtr.Zero,0,b,(uint)b.Length,out n,IntPtr.Zero)){Console.WriteLine("Partition query failed: "+Marshal.GetLastWin32Error());return 1;}if(n<64||BitConverter.ToInt32(b,0)!=1){Console.WriteLine("Partition result is not a complete GPT record.");return 1;} byte[] g=new byte[16];Array.Copy(b,48,g,0,16);Console.WriteLine("C: GPT partition number: "+BitConverter.ToInt32(b,24)+"; partition GUID: "+new Guid(g));return 0;}}
}
