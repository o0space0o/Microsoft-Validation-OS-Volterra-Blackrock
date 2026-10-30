using System;
using System.Runtime.InteropServices;
using System.Threading;

// Short test signals only. Captured microphone samples remain in memory.
class AudioCheck {
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] struct Caps { public ushort mid, pid; public uint version; [MarshalAs(UnmanagedType.ByValTStr, SizeConst=32)] public string name; public uint formats; public ushort channels, reserved; public uint support; }
    [StructLayout(LayoutKind.Sequential, Pack=2)] struct Format { public ushort tag, channels; public uint rate, bytesPerSecond; public ushort blockAlign, bits, extra; }
    [StructLayout(LayoutKind.Sequential)] struct Header { public IntPtr data; public uint length, recorded; public UIntPtr user; public uint flags, loops; public IntPtr next; public UIntPtr reserved; }
    [DllImport("winmm.dll")] static extern uint waveOutGetNumDevs();
    [DllImport("winmm.dll")] static extern uint waveInGetNumDevs();
    [DllImport("winmm.dll", CharSet=CharSet.Unicode)] static extern uint waveOutGetDevCapsW(UIntPtr id, out Caps caps, uint size);
    [DllImport("winmm.dll", CharSet=CharSet.Unicode)] static extern uint waveInGetDevCapsW(UIntPtr id, out Caps caps, uint size);
    [DllImport("winmm.dll")] static extern uint waveOutOpen(out IntPtr h, uint id, ref Format f, IntPtr cb, IntPtr instance, uint flags);
    [DllImport("winmm.dll")] static extern uint waveOutPrepareHeader(IntPtr h, IntPtr header, uint size);
    [DllImport("winmm.dll")] static extern uint waveOutWrite(IntPtr h, IntPtr header, uint size);
    [DllImport("winmm.dll")] static extern uint waveOutReset(IntPtr h);
    [DllImport("winmm.dll")] static extern uint waveOutUnprepareHeader(IntPtr h, IntPtr header, uint size);
    [DllImport("winmm.dll")] static extern uint waveOutClose(IntPtr h);
    [DllImport("winmm.dll")] static extern uint waveInOpen(out IntPtr h, uint id, ref Format f, IntPtr cb, IntPtr instance, uint flags);
    [DllImport("winmm.dll")] static extern uint waveInPrepareHeader(IntPtr h, IntPtr header, uint size);
    [DllImport("winmm.dll")] static extern uint waveInAddBuffer(IntPtr h, IntPtr header, uint size);
    [DllImport("winmm.dll")] static extern uint waveInStart(IntPtr h);
    [DllImport("winmm.dll")] static extern uint waveInReset(IntPtr h);
    [DllImport("winmm.dll")] static extern uint waveInUnprepareHeader(IntPtr h, IntPtr header, uint size);
    [DllImport("winmm.dll")] static extern uint waveInClose(IntPtr h);
    static void Check(string step, uint code) { Console.WriteLine(step + ": " + code); if(code != 0) throw new Exception(step + " failed"); }
    static void Replay(byte[] data, int bytes, Format f, bool headset) {
        IntPtr h=IntPtr.Zero, mem=IntPtr.Zero, hp=IntPtr.Zero; bool prepared=false;
        uint target=0;
        if(headset) { uint matches=0; Caps caps; for(uint i=0;i<waveOutGetNumDevs();i++) if(waveOutGetDevCapsW((UIntPtr)i,out caps,(uint)Marshal.SizeOf(typeof(Caps)))==0 && caps.name=="Headphones (MAJOR IV)"){target=i;matches++;} if(matches!=1) throw new Exception("Headset render endpoint not uniquely available; sample was not replayed."); }
        try { Check("replay open",waveOutOpen(out h,target,ref f,IntPtr.Zero,IntPtr.Zero,0)); mem=Marshal.AllocHGlobal(bytes); Marshal.Copy(data,0,mem,bytes); Header header=new Header { data=mem, length=(uint)bytes }; hp=Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Header))); Marshal.StructureToPtr(header,hp,false); uint size=(uint)Marshal.SizeOf(typeof(Header)); Check("replay prepare",waveOutPrepareHeader(h,hp,size)); prepared=true; Check("replay write",waveOutWrite(h,hp,size)); bool done=false; for(int i=0;i<100;i++){Thread.Sleep(100); header=(Header)Marshal.PtrToStructure(hp,typeof(Header)); if((header.flags&1)!=0){done=true;break;}} Console.WriteLine("replay completed: " + done); if(!done)throw new Exception("replay timed out"); }
        finally { if(h!=IntPtr.Zero){waveOutReset(h); if(prepared)waveOutUnprepareHeader(h,hp,(uint)Marshal.SizeOf(typeof(Header))); waveOutClose(h);} if(hp!=IntPtr.Zero)Marshal.FreeHGlobal(hp); if(mem!=IntPtr.Zero)Marshal.FreeHGlobal(mem); }
    }
    static void Main(string[] args) { try { Run(args); } catch(Exception e) { Console.WriteLine(e.Message); Environment.ExitCode=1; } }
    static void Run(string[] a) {
        uint sz=(uint)Marshal.SizeOf(typeof(Caps)); Caps c;
        if(a.Length==0 || a[0]=="list") { for(uint i=0;i<waveOutGetNumDevs();i++){ uint r=waveOutGetDevCapsW((UIntPtr)i,out c,sz); Console.WriteLine("render " + i + ": " + (r==0?c.name:"error " + r)); } for(uint i=0;i<waveInGetNumDevs();i++){ uint r=waveInGetDevCapsW((UIntPtr)i,out c,sz); Console.WriteLine("capture " + i + ": " + (r==0?c.name:"error " + r)); } return; }
        if(a.Length!=2 || (a[0]!="tone" && a[0]!="capture" && a[0]!="replay" && a[0]!="headset-replay")) throw new Exception("Use list, tone <device number>, capture <device number>, replay <device number> (render device 0), or headset-replay <device number>.");
        bool output=a[0]=="tone"; uint id=uint.Parse(a[1]); uint count=output?waveOutGetNumDevs():waveInGetNumDevs(); if(id>=count) throw new Exception("Device number out of range.");
        Format f=new Format { tag=1, channels=(ushort)(output?2:1), rate=48000, bits=16 }; f.blockAlign=(ushort)(f.channels*2); f.bytesPerSecond=f.rate*f.blockAlign;
        int samples=output?48000*2:48000*3; byte[] data=new byte[samples*2];
        if(output) for(int i=0;i<48000;i++){ double fade=Math.Min(1.0,Math.Min(i/480.0,(47999-i)/480.0)); short v=(short)(1310*fade*Math.Sin(2*Math.PI*440*i/48000)); for(int ch=0;ch<2;ch++){int j=(i*2+ch)*2; data[j]=(byte)v; data[j+1]=(byte)(v>>8);} }
        IntPtr h=IntPtr.Zero, mem=IntPtr.Zero, hp=IntPtr.Zero; bool prepared=false;
        try { Check("open",output?waveOutOpen(out h,id,ref f,IntPtr.Zero,IntPtr.Zero,0):waveInOpen(out h,id,ref f,IntPtr.Zero,IntPtr.Zero,0)); mem=Marshal.AllocHGlobal(data.Length); Marshal.Copy(data,0,mem,data.Length); Header header=new Header { data=mem, length=(uint)data.Length }; hp=Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Header))); Marshal.StructureToPtr(header,hp,false); uint hs=(uint)Marshal.SizeOf(typeof(Header)); Check("prepare",output?waveOutPrepareHeader(h,hp,hs):waveInPrepareHeader(h,hp,hs)); prepared=true; Check(output?"write":"add buffer",output?waveOutWrite(h,hp,hs):waveInAddBuffer(h,hp,hs)); if(!output) Check("start",waveInStart(h));
            bool done=false; for(int i=0;i<100;i++){Thread.Sleep(100); header=(Header)Marshal.PtrToStructure(hp,typeof(Header)); if((header.flags&1)!=0){done=true;break;}} Console.WriteLine("buffer completed: " + done); if(!done) throw new Exception("Timed out");
            if(!output){ int bytes=(int)Math.Min(header.recorded,(uint)data.Length); Marshal.Copy(mem,data,0,bytes); long sum=0; int peak=0, n=bytes/2; for(int i=0;i<n;i++){short v=(short)(data[2*i]|(data[2*i+1]<<8)); int x=Math.Abs((int)v); peak=Math.Max(peak,x); sum+=(long)v*v;} Console.WriteLine("bytes captured: " + bytes + "; peak: " + peak + "; RMS: " + (n==0?0:Math.Sqrt((double)sum/n)).ToString("F1") + " of 32768"); if((a[0]=="replay" || a[0]=="headset-replay") && bytes>0) Replay(data,bytes,f,a[0]=="headset-replay"); }
        } finally { if(h!=IntPtr.Zero){ if(output) waveOutReset(h); else waveInReset(h); if(prepared){if(output) waveOutUnprepareHeader(h,hp,(uint)Marshal.SizeOf(typeof(Header))); else waveInUnprepareHeader(h,hp,(uint)Marshal.SizeOf(typeof(Header)));} if(output) waveOutClose(h); else waveInClose(h); } if(hp!=IntPtr.Zero) Marshal.FreeHGlobal(hp); if(mem!=IntPtr.Zero) Marshal.FreeHGlobal(mem); }
    }
}
