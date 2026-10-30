using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
class NvmeHealth {
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern SafeFileHandle CreateFile(string path,uint access,uint share,IntPtr security,uint creation,uint flags,IntPtr template);
 [DllImport("kernel32.dll",SetLastError=true)] static extern bool DeviceIoControl(SafeFileHandle device,uint code,byte[] input,uint inputSize,byte[] output,uint outputSize,out uint returned,IntPtr overlapped);
 static void Put(byte[] b,int at,int n){Array.Copy(BitConverter.GetBytes(n),0,b,at,4);}
 static int Get(byte[] b,int at){return BitConverter.ToInt32(b,at);}
 static int Main(){
  using(var vol=CreateFile(@"\\.\C:",0,3,IntPtr.Zero,3,0,IntPtr.Zero)) {
   if(vol.IsInvalid){Console.WriteLine("Volume open failed: "+Marshal.GetLastWin32Error());return 1;}byte[] ext=new byte[1024];uint got;
   if(!DeviceIoControl(vol,0x00560000,null,0,ext,(uint)ext.Length,out got,IntPtr.Zero)||got<32||Get(ext,0)!=1){Console.WriteLine("Could not resolve a single physical disk for C:; error "+Marshal.GetLastWin32Error());return 1;}
   int disk=Get(ext,8);Console.WriteLine("C: maps to physical disk "+disk+".");
   using(var drive=CreateFile(@"\\.\PhysicalDrive"+disk,0,3,IntPtr.Zero,3,0,IntPtr.Zero)){
    if(drive.IsInvalid){Console.WriteLine("Disk open failed: "+Marshal.GetLastWin32Error());return 1;}
    byte[] query=new byte[560], result=new byte[560];Put(query,0,50);Put(query,8,3);Put(query,12,2);Put(query,16,2);Put(query,24,40);Put(query,28,512);
    if(!DeviceIoControl(drive,0x002d1400,query,(uint)query.Length,result,(uint)result.Length,out got,IntPtr.Zero)){Console.WriteLine("NVMe health query failed: "+Marshal.GetLastWin32Error());return 1;}
    int offset=Get(result,24),length=Get(result,28),start=8+offset;if(got<48||offset<40||length<512||start<48||start+512>got){Console.WriteLine("Invalid or truncated NVMe health descriptor; returned="+got+" offset="+offset+" length="+length);return 1;}
    int kelvin=result[start+1]+256*result[start+2];Console.WriteLine("NVMe health log: critical warning=0x"+result[start].ToString("X2")+", temperature="+(kelvin==0?"not reported":(kelvin-273)+" C")+", spare="+result[start+3]+"%, spare threshold="+result[start+4]+"%, estimated life used="+result[start+5]+"%.");Console.WriteLine("A health log is not a full media or filesystem test.");return 0;
   }
  }
 }
}
