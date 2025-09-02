// ---------------------------------------------
// Topic: Indexers & Properties
// ---------------------------------------------
using System;
using System.Collections.Generic;

namespace RefactoredProject.Language
{
    public class Bag
    {
        private readonly Dictionary<string, int> _store = new();

        public int this[string key]
        {
            get => _store.ContainsKey(key) ? _store[key] : 0;
            set => _store[key] = value;
        }
    }

    public static class IndexersDemo
    {
        public static void Demo()
        {
            var bag = new Bag();
            bag["apples"] = 3;
            Console.WriteLine("Apples: " + bag["apples"]);
        }
    }
}
