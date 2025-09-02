// ---------------------------------------------
// Central Demo Entrypoint for Refactored Project
// ---------------------------------------------
using System;
using System.Threading.Tasks;
using RefactoredProject.Advanced;
using RefactoredProject.Collections;
using RefactoredProject.IO;
using RefactoredProject.Language;

namespace RefactoredProject
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("== Refactored C# Learning Project ==");

            // Call whichever demos you want to run
            LINQBasics.Demo();
            await AsyncAwaitBasics.Demo();
            EventsDemo.Demo();
            GenericsDemo.Demo();
            await FileIODemo.Demo();
            IndexersDemo.Demo();

            Console.WriteLine("== Done ==");
        }
    }
}
