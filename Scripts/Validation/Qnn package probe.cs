using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;

class QnnPackageProbe {
    static int Main(string[] args) {
        if (args.Length != 1) { Console.WriteLine("Provide a new project-local package path."); return 1; }
        try {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var request = (HttpWebRequest)WebRequest.Create("https://api.nuget.org/v3-flatcontainer/microsoft.ml.onnxruntime.qnn/1.18.0/microsoft.ml.onnxruntime.qnn.1.18.0.nupkg");
            request.Timeout = 30000;
            using (var response = (HttpWebResponse)request.GetResponse())
            using (var input = response.GetResponseStream())
            using (var file = new FileStream(args[0], FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                byte[] buffer = new byte[65536]; long total = 0; int n;
                while ((n = input.Read(buffer, 0, buffer.Length)) > 0) {
                    total += n;
                    if (total > 100000000) throw new Exception("Package exceeded 100 MB limit.");
                    file.Write(buffer, 0, n);
                }
                Console.WriteLine("Downloaded bytes: " + total);
            }
            using (var file = File.OpenRead(args[0])) using (var sha = SHA256.Create())
                Console.WriteLine("SHA-256: " + BitConverter.ToString(sha.ComputeHash(file)).Replace("-", ""));
            using (ZipArchive archive = ZipFile.OpenRead(args[0]))
                foreach (ZipArchiveEntry entry in archive.Entries)
                    if (entry.FullName.IndexOf("arm64", StringComparison.OrdinalIgnoreCase) >= 0)
                        Console.WriteLine(entry.FullName + " (" + entry.Length + " bytes)");
            return 0;
        } catch (Exception ex) { Console.WriteLine("Package probe failed: " + ex.GetType().Name + ": " + ex.Message); return 1; }
    }
}
