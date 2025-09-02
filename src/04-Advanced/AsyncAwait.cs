// ---------------------------------------------
// Topic: Async/Await Basics with Task
// ---------------------------------------------
using System;
using System.Threading.Tasks;

namespace RefactoredProject.Advanced
{
    public static class AsyncAwaitBasics
    {
        public static async Task Demo()
        {
            Console.WriteLine("Starting async demo...");
            var result = await SimulateWorkAsync();
            Console.WriteLine($"Async result: {result}");
        }

        private static async Task<int> SimulateWorkAsync()
        {
            await Task.Delay(200); // simulate IO
            return 42;
        }
    }
}
