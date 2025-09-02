// ---------------------------------------------
// Topic: File IO - write/read text
// ---------------------------------------------
using System;
using System.IO;
using System.Threading.Tasks;

namespace RefactoredProject.IO
{
    public static class FileIODemo
    {
        public static async Task Demo()
        {
            var path = Path.Combine(Path.GetTempPath(), "demo.txt");
            await File.WriteAllTextAsync(path, "hello file");
            var text = await File.ReadAllTextAsync(path);
            Console.WriteLine($"File content at {path}: {text}");
        }
    }
}
