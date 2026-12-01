using System;
using System.Reflection;
using System.Resources;
using System.IO;

class Program {
    static void Main() {
        var asm = Assembly.LoadFrom(@"C:\Code\Visual Studio\AgriMartv2\AgriMartv2\bin\Debug\AgriMartv2.exe");
        var stream = asm.GetManifestResourceStream("AgriMartv2.Resources.resources");
        Console.WriteLine("Stream: " + stream);
        if (stream != null) {
            using (var reader = new ResourceReader(stream)) {
                foreach (System.Collections.DictionaryEntry entry in reader) {
                    string key = entry.Key.ToString();
                    if (key.StartsWith("ic_") || key.Contains("search") || key.Contains("logo")) {
                        Console.WriteLine(key + " = " + entry.Value.GetType().Name);
                    }
                }
            }
        }
    }
}