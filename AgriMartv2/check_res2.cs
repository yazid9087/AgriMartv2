using System;
using System.Reflection;
using System.Resources;

class Program {
    static void Main() {
        var asm = Assembly.LoadFrom(@"C:\Code\Visual Studio\AgriMartv2\AgriMartv2\bin\Debug\AgriMartv2.exe");
        var stream = asm.GetManifestResourceStream("AgriMartv2.Resources.resources");
        using (var reader = new ResXResourceReader(stream)) {
            foreach (System.Collections.DictionaryEntry entry in reader) {
                if (entry.Key.ToString().Contains("search") || entry.Key.ToString().StartsWith("ic_")) {
                    Console.WriteLine(entry.Key + " = " + entry.Value.GetType().Name);
                }
            }
        }
    }
}