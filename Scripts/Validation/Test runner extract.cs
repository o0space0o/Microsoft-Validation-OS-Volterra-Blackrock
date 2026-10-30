using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
class TestRunnerExtract {
 static int Main(){try{
  const string file="Scripts\\QnnCandidate.nupkg", expected="41A00A74A2970D48C2177378E4BF8CE092C79A5E2248B59446A5A13E000DCD07";
  string hash;using(var f=File.OpenRead(file))using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");if(hash!=expected)throw new Exception("Package hash differs from the verified download.");
  using(var zip=ZipFile.OpenRead(file)){var entry=zip.GetEntry("runtimes/win-arm64/native/onnx_test_runner.exe");if(entry==null)throw new Exception("Runner missing from package.");using(var input=entry.Open())using(var output=new FileStream("Scripts\\Qnn\\onnx_test_runner.exe",FileMode.CreateNew))input.CopyTo(output);Console.WriteLine("Extracted test runner: "+entry.Length+" bytes");}return 0;
 }catch(Exception ex){Console.WriteLine("Runner extraction failed: "+ex.Message);return 1;}}
}
