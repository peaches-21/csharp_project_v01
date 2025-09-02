// ---------------------------------------------
// Topic: LINQ Basics - Where, Select, OrderBy
// ---------------------------------------------
using System;
using System.Linq;
using System.Collections.Generic;

namespace RefactoredProject.Advanced
{
    public static class LINQBasics
    {
        public static void Demo()
        {
            var nums = new List<int> { 5, 1, 8, 3, 2 };
            var evensSquared = nums
                .Where(n => n % 2 == 0)
                .OrderBy(n => n)
                .Select(n => n * n)
                .ToList();
            Console.WriteLine("LINQ evens squared: " + string.Join(", ", evensSquared));
        }
    }
}
