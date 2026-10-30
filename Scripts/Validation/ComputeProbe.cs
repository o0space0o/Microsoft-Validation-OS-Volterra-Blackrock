using System;
using System.Runtime.InteropServices;
class ComputeProbe {
 [DllImport("d3d12.dll",CallingConvention=CallingConvention.StdCall)] static extern int D3D12CreateDevice(IntPtr adapter,int level,ref Guid iid,out IntPtr device);
 [DllImport("directml.dll",CallingConvention=CallingConvention.StdCall)] static extern int DMLCreateDevice(IntPtr d3d12,uint flags,ref Guid iid,out IntPtr device);
 static int Main(){IntPtr d=IntPtr.Zero,m=IntPtr.Zero;try{Guid d3d=new Guid("189819f1-1db6-4b57-be54-1821339b85f7");int hr=D3D12CreateDevice(IntPtr.Zero,0xb000,ref d3d,out d);Console.WriteLine("D3D12 hardware device create: 0x"+hr.ToString("X8"));if(hr<0)return 1;Guid ml=new Guid("6dbd6437-96fd-423f-a98c-ae5e7c2a573f");hr=DMLCreateDevice(d,0,ref ml,out m);Console.WriteLine("DirectML device create: 0x"+hr.ToString("X8"));Console.WriteLine("No model inference was performed; this is not a Qualcomm NPU test.");return hr<0?1:0;}catch(Exception e){Console.WriteLine(e.GetType().Name+": "+e.Message);return 1;}finally{if(m!=IntPtr.Zero)Marshal.Release(m);if(d!=IntPtr.Zero)Marshal.Release(d);}}
}
