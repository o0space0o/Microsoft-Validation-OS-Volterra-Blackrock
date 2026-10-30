using System;
using System.IO;
using System.Security.Cryptography;
class StorageCheck {
 static int Main() { string path=Path.Combine(Environment.CurrentDirectory,"storage-check-"+Guid.NewGuid().ToString("N")+".tmp"); bool created=false; try { byte[] expected=new byte[1048576]; using(var rng=RandomNumberGenerator.Create())rng.GetBytes(expected); using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){created=true;stream.Write(expected,0,expected.Length);stream.Flush(true);} byte[] actual=File.ReadAllBytes(path); bool same=actual.Length==expected.Length;for(int i=0;same && i<expected.Length;i++)same=actual[i]==expected[i];Console.WriteLine("Project volume 1 MiB write, flush and read compare: "+(same?"PASS":"FAIL")+"; cache may affect read");return same?0:1;} catch(Exception e){Console.WriteLine("Storage check failed: "+e.Message);return 1;}finally{if(created)try{File.Delete(path);}catch(Exception e){Console.WriteLine("Test file cleanup failed: "+e.Message+"; path: "+path);}} }
}
