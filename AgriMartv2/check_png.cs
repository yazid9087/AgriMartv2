using System;
using System.IO;

class Program {
    static void Main() {
        var dir = @"C:\Code\Visual Studio\AgriMartv2\AgriMartv2\Resources";
        foreach (var file in Directory.GetFiles(dir, "*.png")) {
            var bytes = File.ReadAllBytes(file);
            if (bytes.Length >= 8) {
                var header = BitConverter.ToString(bytes, 0, 8);
                if (header == "89-50-4E-47-0D-0A-1A-0A") {
                    Console.WriteLine("OK: " + Path.GetFileName(file) + " (" + bytes.Length + " bytes)");
                } else {
                    Console.WriteLine("BAD HEADER: " + Path.GetFileName(file) + " (" + header + ")");
                }
            } else {
                Console.WriteLine("TOO SMALL: " + Path.GetFileName(file) + " (" + bytes.Length + " bytes)");
            }
        }
    }
}