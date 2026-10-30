using System;
using System.Diagnostics;
using System.IO;
class QnnTest {
 static void Report(string line){if(line==null)return;string s=line.ToLowerInvariant();if(s.Contains("qnnhtp.dll interface") || s.Contains("session successfully initialized") || s.Contains("node(s) placed") || s.Contains("all nodes placed") || s.Contains("nodes assigned") || s.Contains("qnngraph_execute") || s.Contains("inference time") || s.Contains("inference requests") || s.Contains("runs:") || s.Contains("session creation time") || s.Contains("default cpu execution provider") || s.Contains("unsupported nodes in qnn ep") || s.Contains("fallback to cpu ep") || s.Contains("failed to load") || s.Contains("error: ") || s.Contains("test cases:") || s.Contains("succeeded:") || s.Contains("failed:") || s.Contains("models:") || s.Contains("mismatch") || s.Contains("expected") || s.Contains("actual") || s.Contains("difference") || s.Contains("tolerance")) Console.WriteLine(line);}
 static int Main(string[] args){try{
  if(args.Length>1 || (args.Length==1 && args[0]!="partial" && args[0]!="reference" && args[0]!="synthetic")){Console.WriteLine("Use no argument for strict QNN, partial for CPU fallback, reference for MobileNet output, or synthetic for ReLU output.");return 1;}
  string[] rpc=Directory.GetFiles(@"C:\Windows\System32\DriverStore\FileRepository", "libcdsprpc.dll", SearchOption.AllDirectories);
  if(rpc.Length!=1){Console.WriteLine("FastRPC user library matches: "+rpc.Length+"; no test started.");return 1;}
  string folder=Path.GetFullPath(@"Scripts\Qnn");
  bool reference=args.Length==1 && (args[0]=="reference" || args[0]=="synthetic");
  var psi=new ProcessStartInfo(Path.Combine(folder,reference?"onnx_test_runner.exe":"onnxruntime_perf_test.exe"));
  psi.WorkingDirectory=folder;psi.UseShellExecute=false;psi.CreateNoWindow=true;psi.RedirectStandardOutput=true;psi.RedirectStandardError=true;
  psi.Arguments=reference?"-v -e qnn -i \"backend_path|QnnHtp.dll\" .\\"+(args[0]=="synthetic"?"SyntheticCheck":"ModelCheck"):"-m times -r 1 -I -v -e qnn -f batch_size:1 "+(args.Length==0?"-C \"session.disable_cpu_ep_fallback|1\" ":"")+"-i \"backend_path|QnnHtp.dll\" .\\mobilenetv2-12-qdq.onnx";
  psi.EnvironmentVariables["PATH"]=Path.GetDirectoryName(rpc[0])+";"+psi.EnvironmentVariables["PATH"];
  using(var p=Process.Start(psi)){p.OutputDataReceived+=(s,e)=>Report(e.Data);p.ErrorDataReceived+=(s,e)=>Report(e.Data);p.BeginOutputReadLine();p.BeginErrorReadLine();if(!p.WaitForExit(45000)){p.Kill();Console.WriteLine("QNN test timed out after 45 seconds.");return 1;}p.WaitForExit();Console.WriteLine("QNN test process exit code: "+p.ExitCode);return p.ExitCode==0?0:1;}
 }catch(Exception ex){Console.WriteLine("QNN test failed: "+ex.GetType().Name+": "+ex.Message);return 1;}}
}
