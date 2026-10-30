using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
class OnnxInputs {
 struct Field { public int n,w; public ulong v; public byte[] data; }
 static ulong Var(byte[] b,ref int p){ulong v=0;for(int s=0;s<64;s+=7){byte c=b[p++];v|=(ulong)(c&127)<<s;if((c&128)==0)return v;}throw new Exception("Invalid varint");}
 static IEnumerable<Field> Fields(byte[] b){int p=0;while(p<b.Length){ulong k=Var(b,ref p);Field f=new Field{n=(int)(k>>3),w=(int)(k&7)};if(f.w==0)f.v=Var(b,ref p);else if(f.w==2){int n=checked((int)Var(b,ref p));if(n>b.Length-p)throw new Exception("Invalid length");f.data=new byte[n];Buffer.BlockCopy(b,p,f.data,0,n);p+=n;}else if(f.w==5)p+=4;else if(f.w==1)p+=8;else throw new Exception("Unsupported protobuf wire type");yield return f;}}
 static byte[] Child(byte[] b,int n){foreach(var f in Fields(b))if(f.n==n&&f.w==2)return f.data;return null;}
 static void Print(byte[] v){byte[] name=Child(v,1),type=Child(v,2),tensor=type==null?null:Child(type,1),shape=tensor==null?null:Child(tensor,2);if(name==null||shape==null)return;Console.Write(Encoding.UTF8.GetString(name)+":");foreach(var d in Fields(shape)){if(d.n!=1||d.w!=2)continue;string val="?";foreach(var f in Fields(d.data)){if(f.n==1&&f.w==0)val=f.v.ToString();if(f.n==2&&f.w==2)val=Encoding.UTF8.GetString(f.data);}Console.Write(" "+val);}Console.WriteLine();}
 static int Main(string[] a){try{if(a.Length!=1)throw new Exception("Provide model path.");byte[] graph=Child(File.ReadAllBytes(a[0]),7);if(graph==null)throw new Exception("No graph");foreach(var f in Fields(graph))if(f.n==11&&f.w==2)Print(f.data);return 0;}catch(Exception ex){Console.WriteLine("Model input query failed: "+ex.Message);return 1;}}
}
