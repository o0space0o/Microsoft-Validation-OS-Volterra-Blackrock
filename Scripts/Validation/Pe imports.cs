using System;
using System.IO;
using System.Text;
class PeImports {
    static int U16(byte[] b,int p){return BitConverter.ToUInt16(b,p);}
    static uint U32(byte[] b,int p){return BitConverter.ToUInt32(b,p);}
    static int Offset(byte[] b,int section,int count,uint rva){
        for(int i=0;i<count;i++){int p=section+40*i;uint size=Math.Max(U32(b,p+8),U32(b,p+16)), va=U32(b,p+12);if(rva>=va && (ulong)rva<((ulong)va+size))return checked((int)(U32(b,p+20)+rva-va));}
        throw new Exception("RVA outside sections");
    }
    static int Main(string[] args){try{
        if(args.Length!=1)throw new Exception("Provide one PE file.");
        byte[] b=File.ReadAllBytes(args[0]);int pe=checked((int)U32(b,0x3c));if(U32(b,pe)!=0x4550)throw new Exception("Not a PE file");
        int count=U16(b,pe+6),opt=pe+24,magic=U16(b,opt),section=opt+U16(b,pe+20);int dirs=magic==0x20b?112:magic==0x10b?96:0;if(dirs==0)throw new Exception("Unknown optional header");
        uint imports=U32(b,opt+dirs+8);if(imports==0){Console.WriteLine("No import table.");return 0;}
        int p=Offset(b,section,count,imports);string local=Path.GetDirectoryName(Path.GetFullPath(args[0]));string sys=Environment.SystemDirectory;
        for(int i=0;i<512;i++,p+=20){uint name=U32(b,p+12);if(name==0)break;int q=Offset(b,section,count,name),end=q;while(end<b.Length && b[end]!=0)end++;string dll=Encoding.ASCII.GetString(b,q,end-q);Console.WriteLine(dll+"; local="+File.Exists(Path.Combine(local,dll))+"; system32="+File.Exists(Path.Combine(sys,dll)));}
        Console.WriteLine("Only direct imports and file existence were checked; loader compatibility and transitive dependencies are not verified.");return 0;
    }catch(Exception ex){Console.WriteLine("PE import query failed: "+ex.Message);return 1;}}
}
