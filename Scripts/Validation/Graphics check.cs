using System;
using System.Runtime.InteropServices;
class GraphicsCheck {
 [DllImport("d3d11.dll", CallingConvention=CallingConvention.StdCall)] static extern int D3D11CreateDevice(IntPtr adapter,int driver,IntPtr software,uint flags,IntPtr levels,uint count,uint sdk,out IntPtr device,out uint level,out IntPtr context);
 [StructLayout(LayoutKind.Sequential)] struct Desc { public uint Width,Height,MipLevels,ArraySize,Format,SampleCount,SampleQuality,Usage,BindFlags,CPUAccessFlags,MiscFlags; }
 [StructLayout(LayoutKind.Sequential)] struct Mapped { public IntPtr Data; public uint RowPitch,DepthPitch; }
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int CreateTexture(IntPtr self,ref Desc desc,IntPtr initial,out IntPtr texture);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int CreateView(IntPtr self,IntPtr resource,IntPtr desc,out IntPtr view);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void ClearView(IntPtr self,IntPtr view,[MarshalAs(UnmanagedType.LPArray,SizeConst=4)] float[] colour);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void CopyResource(IntPtr self,IntPtr dst,IntPtr src);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int MapResource(IntPtr self,IntPtr resource,uint subresource,uint map,uint flags,out Mapped mapped);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void UnmapResource(IntPtr self,IntPtr resource,uint subresource);
 static T Method<T>(IntPtr o,int i) where T:class { return Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(o),i*IntPtr.Size),typeof(T)) as T; }
 static void Check(int hr) { if(hr<0)Marshal.ThrowExceptionForHR(hr); }
 static int Main(){ IntPtr d=IntPtr.Zero,c=IntPtr.Zero,t=IntPtr.Zero,s=IntPtr.Zero,v=IntPtr.Zero; bool mapped=false; try { uint level; Check(D3D11CreateDevice(IntPtr.Zero,1,IntPtr.Zero,0,IntPtr.Zero,0,7,out d,out level,out c)); Console.WriteLine("D3D11 hardware device feature level: 0x"+level.ToString("X")); var create=Method<CreateTexture>(d,5); var desc=new Desc{Width=16,Height=16,MipLevels=1,ArraySize=1,Format=28,SampleCount=1,BindFlags=0x20}; Check(create(d,ref desc,IntPtr.Zero,out t)); Check(Method<CreateView>(d,9)(d,t,IntPtr.Zero,out v)); desc.Usage=3;desc.BindFlags=0;desc.CPUAccessFlags=0x20000;Check(create(d,ref desc,IntPtr.Zero,out s)); Method<ClearView>(c,50)(c,v,new float[]{0.25f,0.5f,0.75f,1});Method<CopyResource>(c,47)(c,s,t); Mapped data;Check(Method<MapResource>(c,14)(c,s,0,1,0,out data));mapped=true;int r=Marshal.ReadByte(data.Data,0),g=Marshal.ReadByte(data.Data,1),b=Marshal.ReadByte(data.Data,2),a=Marshal.ReadByte(data.Data,3); bool pass=Math.Abs(r-64)<=1&&Math.Abs(g-128)<=1&&Math.Abs(b-191)<=1&&a==255;Console.WriteLine("Offscreen clear/copy/readback RGBA: "+r+","+g+","+b+","+a+"; "+(pass?"PASS":"FAIL"));return pass?0:1; }catch(Exception e){Console.WriteLine("Graphics check failed: "+e.Message);return 1;}finally{if(mapped)Method<UnmapResource>(c,15)(c,s,0);if(v!=IntPtr.Zero)Marshal.Release(v);if(s!=IntPtr.Zero)Marshal.Release(s);if(t!=IntPtr.Zero)Marshal.Release(t);if(c!=IntPtr.Zero)Marshal.Release(c);if(d!=IntPtr.Zero)Marshal.Release(d);} }
}
