using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
class FixModelBatch {
 static int changes=0;
 static ulong Read(byte[] b,ref int p){ulong v=0;for(int s=0;s<64;s+=7){byte c=b[p++];v|=(ulong)(c&127)<<s;if((c&128)==0)return v;}throw new Exception("Invalid varint");}
 static void Write(Stream s,ulong v){while(v>=128){s.WriteByte((byte)(v|128));v>>=7;}s.WriteByte((byte)v);}
 static byte[] Rewrite(byte[] b,int level){
  int[] path={7,11,2,1,2,1};
  if(level==path.Length){int p=0;ulong key=Read(b,ref p);if(key==18){int len=checked((int)Read(b,ref p));if(p+len==b.Length&&Encoding.UTF8.GetString(b,p,len)=="batch_size"){changes++;return new byte[]{8,1};}}return b;}
  using(var m=new MemoryStream()){int p=0;while(p<b.Length){int start=p;ulong key=Read(b,ref p);int wire=(int)(key&7),field=(int)(key>>3);if(wire==2){int length=checked((int)Read(b,ref p));if(length>b.Length-p)throw new Exception("Invalid field length");if(field==path[level]){byte[] child=new byte[length];Buffer.BlockCopy(b,p,child,0,length);byte[] output=Rewrite(child,level+1);Write(m,key);Write(m,(ulong)output.Length);m.Write(output,0,output.Length);}else m.Write(b,start,p-start+length);p+=length;}else {if(wire==0)Read(b,ref p);else if(wire==1)p+=8;else if(wire==5)p+=4;else throw new Exception("Unsupported protobuf wire type");m.Write(b,start,p-start);}}return m.ToArray();}
 }
 static int Main(){try{byte[] model=File.ReadAllBytes(@"Scripts\Qnn\mobilenetv2-12-qdq.onnx");string h;using(var s=SHA256.Create())h=BitConverter.ToString(s.ComputeHash(model)).Replace("-","");if(h!="41A36090DAFE98F4AD8F9B7FE0B218C56AC3C031E547F0367C30655D2702BFFE")throw new Exception("Source model hash mismatch");byte[] fixedModel=Rewrite(model,0);if(changes!=1)throw new Exception("Expected one batch-size substitution, found "+changes);using(var f=new FileStream(@"Scripts\Qnn\ModelCheck\model.onnx",FileMode.CreateNew))f.Write(fixedModel,0,fixedModel.Length);using(var s=SHA256.Create())Console.WriteLine("Fixed model SHA-256: "+BitConverter.ToString(s.ComputeHash(fixedModel)).Replace("-",""));Console.WriteLine("Replaced exactly one input batch_size symbol with 1.");return 0;}catch(Exception e){Console.WriteLine("Model adjustment failed: "+e.Message);return 1;}}
}
