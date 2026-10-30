using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;
class TestDataInspect {
 static int Main(){try{
  const string url="https://media.githubusercontent.com/media/onnx/models/main/validated/vision/classification/mobilenet/model/mobilenetv2-12-qdq.tar.gz";
  const string expected="DD8CAFDA6FDF773A37BA09858482232ECA8E01997EC6F1BEBF1ACA11AEA0C1CE";
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;byte[] data;using(var c=new WebClient())data=c.DownloadData(url);if(data.Length!=3434401)throw new Exception("Unexpected archive length.");
  string hash;using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(data)).Replace("-","");if(hash!=expected)throw new Exception("Archive hash mismatch.");Console.WriteLine("Archive SHA-256 matches model repository LFS pointer.");
  using(var z=new GZipStream(new MemoryStream(data),CompressionMode.Decompress))using(var mem=new MemoryStream()){z.CopyTo(mem);if(mem.Length>30000000)throw new Exception("Uncompressed archive too large.");byte[] tar=mem.ToArray();int found=0;for(int p=0;p+512<=tar.Length;){string name=Encoding.ASCII.GetString(tar,p,100).TrimEnd('\0');if(name.Length==0)break;string sizeText=Encoding.ASCII.GetString(tar,p+124,12).Trim('\0',' ');long size=String.IsNullOrEmpty(sizeText)?0:Convert.ToInt64(sizeText,8);Console.WriteLine(name+" ("+size+" bytes)");string leaf=null;if(name=="mobilenetv2-12-qdq/test_data_set_0/input_0.pb" && size==602135)leaf="input_0.pb";if(name=="mobilenetv2-12-qdq/test_data_set_0/output_0.pb" && size==4018)leaf="output_0.pb";if(leaf!=null){Directory.CreateDirectory(@"Scripts\Qnn\ModelCheck\test_data_set_0");using(var output=new FileStream(Path.Combine(@"Scripts\Qnn\ModelCheck\test_data_set_0",leaf),FileMode.CreateNew))output.Write(tar,p+512,(int)size);found++;}p=checked(p+512+(int)((size+511)/512*512));}if(found!=2)throw new Exception("Expected two reference tensors, found "+found);}
  return 0;
 }catch(Exception ex){Console.WriteLine("Test-data inspection failed: "+ex.GetType().Name+": "+ex.Message);return 1;}}
}
