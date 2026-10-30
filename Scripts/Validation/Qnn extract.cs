using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Xml;

class QnnExtract {
    static int Main() {
        try {
            const string archivePath = "Scripts\\QnnCandidate.nupkg";
            const string target = "Scripts\\Qnn";
            const string prefix = "runtimes/win-arm64/native/";
            string[] names = { "onnxruntime.dll", "onnxruntime_perf_test.exe", "QnnHtp.dll", "QnnHtpPrepare.dll", "QnnHtpV68Stub.dll", "QnnSystem.dll", "libQnnHtpV68Skel.so" };
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string expected;
            string metadata;
            using (var client = new WebClient()) metadata = client.DownloadString("https://www.nuget.org/api/v2/Packages(Id='Microsoft.ML.OnnxRuntime.QNN',Version='1.18.0')");
            var xml = new XmlDocument(); xml.LoadXml(metadata);
            XmlNode hash = xml.SelectSingleNode("//*[local-name()='PackageHash']");
            XmlNode algorithm = xml.SelectSingleNode("//*[local-name()='PackageHashAlgorithm']");
            if (hash == null || algorithm == null || algorithm.InnerText != "SHA512") throw new Exception("NuGet metadata did not provide the expected SHA-512.");
            expected = hash.InnerText.Trim();
            string actual;
            using (var file = File.OpenRead(archivePath)) using (var sha = SHA512.Create()) actual = Convert.ToBase64String(sha.ComputeHash(file));
            if (actual != expected) throw new Exception("Package hash does not match NuGet SHA-512; nothing extracted.");
            Console.WriteLine("NuGet SHA-512 matches package.");
            if (Directory.Exists(target)) throw new Exception("Target already exists; nothing extracted.");
            using (ZipArchive zip = ZipFile.OpenRead(archivePath)) {
                foreach (string name in names) if (zip.GetEntry(prefix + name) == null) throw new Exception("Missing package entry: " + name);
                Directory.CreateDirectory(target);
                foreach (string name in names) {
                    var entry = zip.GetEntry(prefix + name);
                    using (var input = entry.Open()) using (var output = new FileStream(Path.Combine(target, name), FileMode.CreateNew)) input.CopyTo(output);
                    Console.WriteLine("Extracted " + name + ": " + entry.Length + " bytes");
                }
            }
            return 0;
        } catch (Exception ex) { Console.WriteLine("Extraction failed: " + ex.GetType().Name + ": " + ex.Message); return 1; }
    }
}
