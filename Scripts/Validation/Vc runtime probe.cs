using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
class VcRuntimeProbe {
 static int Main(){try{
  const string url="https://download.visualstudio.microsoft.com/download/pr/a424e95b-20f6-4af6-844f-9d9a806080a7/3544badcbcf09e77c6ec32ed866aae59471a39d8a84611d9ae016861ff60a42f/Microsoft.VC.14.50.18.0.CRT.Redist.ARM64.base.vsix";
  const string expected="3544BADCBCF09E77C6EC32ED866AAE59471A39D8A84611D9AE016861FF60A42F";
  const string path="Scripts\\VcRuntime.vsix";
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  var req=(HttpWebRequest)WebRequest.Create(url);req.Timeout=30000;
  using(var response=req.GetResponse())using(var input=response.GetResponseStream())using(var f=new FileStream(path,FileMode.CreateNew)){byte[] b=new byte[65536];long total=0;int n;while((n=input.Read(b,0,b.Length))>0){total+=n;if(total>30000000)throw new Exception("Download exceeds size limit.");f.Write(b,0,n);}Console.WriteLine("Downloaded bytes: "+total);}
  string actual;using(var f=File.OpenRead(path))using(var sha=SHA256.Create())actual=BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");
  if(actual!=expected)throw new Exception("VSIX hash mismatch; no files extracted.");Console.WriteLine("VSIX SHA-256 matches published metadata.");
  const string prefix="Contents/VC/Redist/MSVC/14.50.35710/arm64/Microsoft.VC145.CRT/";
  string[] names={"msvcp140.dll","msvcp140_1.dll","vcruntime140.dll"};
  using(var zip=ZipFile.OpenRead(path)){
   foreach(string name in names)if(zip.GetEntry(prefix+name)==null)throw new Exception("Missing runtime entry: "+name);
   foreach(string name in names){var e=zip.GetEntry(prefix+name);using(var input=e.Open())using(var output=new FileStream(Path.Combine("Scripts\\Qnn",name),FileMode.CreateNew))input.CopyTo(output);Console.WriteLine("Extracted "+name+": "+e.Length+" bytes");}
  }
  return 0;
 }catch(Exception ex){Console.WriteLine("VC runtime probe failed: "+ex.GetType().Name+": "+ex.Message);return 1;}}
}
