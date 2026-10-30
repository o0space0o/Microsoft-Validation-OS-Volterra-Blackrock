using System;
using System.IO;
using System.Text;
class SyntheticModel {
 static void V(Stream s,ulong v){while(v>=128){s.WriteByte((byte)(v|128));v>>=7;}s.WriteByte((byte)v);}
 static byte[] M(Action<Stream> a){using(var m=new MemoryStream()){a(m);return m.ToArray();}}
 static void N(Stream s,int n,ulong v){V(s,(ulong)(n*8));V(s,v);}
 static void B(Stream s,int n,byte[] b){V(s,(ulong)(n*8+2));V(s,(ulong)b.Length);s.Write(b,0,b.Length);}
 static void S(Stream s,int n,string v){B(s,n,Encoding.UTF8.GetBytes(v));}
 static byte[] Floats(float[] a){byte[] b=new byte[a.Length*4];for(int i=0;i<a.Length;i++)Buffer.BlockCopy(BitConverter.GetBytes(a[i]),0,b,i*4,4);return b;}
 static byte[] Tensor(string name,int type,long[] dims,byte[] data){return M(s=>{foreach(long d in dims)N(s,1,(ulong)d);N(s,2,(ulong)type);S(s,8,name);B(s,9,data);});}
 static byte[] Value(string name){return M(s=>{S(s,1,name);B(s,2,M(t=>B(t,1,M(tt=>{N(tt,1,1);B(tt,2,M(sh=>{foreach(int d in new[]{1,1,2,2})B(sh,1,M(dim=>N(dim,1,(ulong)d)));}));}))));});}
 static byte[] Node(string op,string[] inputs,string output){return M(s=>{foreach(string i in inputs)S(s,1,i);S(s,2,output);S(s,4,op);});}
 static int Main(){try{
  byte[] model=M(s=>{N(s,1,8);S(s,2,"Volterra validation");B(s,7,M(g=>{
   B(g,1,Node("QuantizeLinear",new[]{"input","scale","zero"},"q1"));B(g,1,Node("DequantizeLinear",new[]{"q1","scale","zero"},"d1"));B(g,1,Node("Relu",new[]{"d1"},"relu"));B(g,1,Node("QuantizeLinear",new[]{"relu","scale","zero"},"q2"));B(g,1,Node("DequantizeLinear",new[]{"q2","scale","zero"},"output"));
   S(g,2,"QDQ Relu");B(g,5,Tensor("scale",1,new long[0],Floats(new[]{0.25f})));B(g,5,Tensor("zero",2,new long[0],new byte[]{128}));B(g,11,Value("input"));B(g,12,Value("output"));}));B(s,8,M(o=>N(o,2,13)));});
  string root=@"Scripts\Qnn\SyntheticCheck", data=Path.Combine(root,"test_data_set_0");if(Directory.Exists(root))throw new Exception("Test directory exists");Directory.CreateDirectory(data);
  File.WriteAllBytes(Path.Combine(root,"model.onnx"),model);File.WriteAllBytes(Path.Combine(data,"input_0.pb"),Tensor("input",1,new long[]{1,1,2,2},Floats(new[]{-1f,-0.5f,0f,0.5f})));File.WriteAllBytes(Path.Combine(data,"output_0.pb"),Tensor("output",1,new long[]{1,1,2,2},Floats(new[]{0f,0f,0f,0.5f})));
  Console.WriteLine("Created fixed-shape quantized ReLU and analytically expected test tensors.");return 0;
 }catch(Exception e){Console.WriteLine("Synthetic model failed: "+e.Message);return 1;}}
}
