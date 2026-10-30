using System;
using System.Runtime.InteropServices;
class CameraSampleTest {
 [DllImport("ole32.dll")] static extern int CoInitializeEx(IntPtr p,uint flags);
 [DllImport("ole32.dll")] static extern void CoUninitialize();
 [DllImport("mfplat.dll")] static extern int MFStartup(int version,int flags);
 [DllImport("mfplat.dll")] static extern int MFShutdown();
 [DllImport("mfplat.dll")] static extern int MFCreateAttributes(out IntPtr p,int count);
 [DllImport("mf.dll")] static extern int MFEnumDeviceSources(IntPtr attrs,out IntPtr devices,out int count);
 [DllImport("mfreadwrite.dll")] static extern int MFCreateSourceReaderFromMediaSource(IntPtr source,IntPtr attrs,out IntPtr reader);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int SetGuid(IntPtr self,ref Guid key,ref Guid value);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Activate(IntPtr self,ref Guid iid,out IntPtr source);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Shutdown(IntPtr self);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Read(IntPtr self,uint stream,uint flags,out uint actual,out uint status,out long time,out IntPtr sample);
 static T Method<T>(IntPtr obj,int index) where T:class {IntPtr table=Marshal.ReadIntPtr(obj);return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(table,index*IntPtr.Size),typeof(T));}
 static void Check(int h,string step){Console.WriteLine(step+": 0x"+h.ToString("X8"));if(h<0)Marshal.ThrowExceptionForHR(h);}
 static int Main(){IntPtr attrs=IntPtr.Zero,array=IntPtr.Zero,device=IntPtr.Zero,source=IntPtr.Zero,reader=IntPtr.Zero;int count=0;bool com=false,mf=false;
  try {Check(CoInitializeEx(IntPtr.Zero,0),"COM initialization");com=true;Check(MFStartup(0x20070,0),"Media Foundation startup");mf=true;
   Check(MFCreateAttributes(out attrs,1),"Create attributes");Guid key=new Guid("c60ac5fe-252a-478f-a0ef-bc8fa5f7cad3"), value=new Guid("8ac3587a-4ae7-42d8-99e0-0a6013eef90f");Check(Method<SetGuid>(attrs,24)(attrs,ref key,ref value),"Set video source type");
   Check(MFEnumDeviceSources(attrs,out array,out count),"Enumerate video sources");Console.WriteLine("Video sources: "+count);if(count!=1){Console.WriteLine("Expected exactly one source; no camera activated.");return 2;}
   device=Marshal.ReadIntPtr(array);Guid iid=new Guid("279a808d-aec7-40c8-9c6b-a6b492c78a66");Check(Method<Activate>(device,33)(device,ref iid,out source),"Activate source");Check(MFCreateSourceReaderFromMediaSource(source,IntPtr.Zero,out reader),"Create source reader");
   for(int i=0;i<5;i++){uint stream,status;long time;IntPtr sample;Check(Method<Read>(reader,9)(reader,0xfffffffc,0,out stream,out status,out time,out sample),"Read sample");Console.WriteLine("Flags: 0x"+status.ToString("X8")+"; sample returned: "+(sample!=IntPtr.Zero));if(sample!=IntPtr.Zero){Marshal.Release(sample);Console.WriteLine("One sample discarded without inspecting or saving image content.");return 0;}if((status&3)!=0)break;}
   Console.WriteLine("No sample returned.");return 2;
  }catch(Exception e){Console.WriteLine("Camera test stopped: "+e.GetType().Name+" HRESULT=0x"+e.HResult.ToString("X8"));return 1;}
  finally {if(reader!=IntPtr.Zero)Marshal.Release(reader);if(device!=IntPtr.Zero&&source!=IntPtr.Zero)try{Method<Shutdown>(device,34)(device);}catch{} if(source!=IntPtr.Zero)Marshal.Release(source);if(array!=IntPtr.Zero){for(int i=0;i<count;i++){IntPtr x=Marshal.ReadIntPtr(array,i*IntPtr.Size);if(x!=IntPtr.Zero)Marshal.Release(x);}Marshal.FreeCoTaskMem(array);}if(attrs!=IntPtr.Zero)Marshal.Release(attrs);if(mf)MFShutdown();if(com)CoUninitialize();}
 }
}
