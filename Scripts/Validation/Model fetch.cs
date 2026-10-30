using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
class ModelFetch {
 static int Main(){try{
  const string url="https://media.githubusercontent.com/media/onnx/models/main/validated/vision/classification/mobilenet/model/mobilenetv2-12-qdq.onnx";
  const string expected="41A36090DAFE98F4AD8F9B7FE0B218C56AC3C031E547F0367C30655D2702BFFE";
  const string path="Scripts\\Qnn\\mobilenetv2-12-qdq.onnx";
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  var req=(HttpWebRequest)WebRequest.Create(url);req.Timeout=30000;
  using(var response=req.GetResponse())using(var input=response.GetResponseStream())using(var f=new FileStream(path,FileMode.CreateNew)){byte[] b=new byte[65536];long total=0;int n;while((n=input.Read(b,0,b.Length))>0){total+=n;if(total>5000000)throw new Exception("Model exceeds size limit.");f.Write(b,0,n);}Console.WriteLine("Downloaded bytes: "+total);}
  string hash;using(var f=File.OpenRead(path))using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");
  if(hash!=expected)throw new Exception("Model hash mismatch.");Console.WriteLine("Model SHA-256 matches ONNX model repository LFS pointer.");return 0;
 }catch(Exception ex){Console.WriteLine("Model fetch failed: "+ex.GetType().Name+": "+ex.Message);return 1;}}
}
