// ---------------------------------------------
// Topic: Generics - List<T>, Dictionary<TKey,TValue>
// ---------------------------------------------
using System;
using System.Collections.Generic;

namespace RefactoredProject.Collections
{
    public static class GenericsDemo
    {
        public static void Demo()
        {
            var list = new List<string> { "alpha", "beta", "gamma" };
            var map = new Dictionary<string, int> { ["alpha"] = 1, ["beta"] = 2 };

            Console.WriteLine("List count: " + list.Count);
            Console.WriteLine("Map beta -> " + map["beta"]);
        }
    }
}
