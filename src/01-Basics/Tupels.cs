// ---------------------------------------------
// File: Tupels.cs
// Moved to: 01-Basics
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;

namespace IntroductionToCsharpe
{
    class Tupels
    {
        /*
         It allows us to represent multiple data into a single data set.
         It allows us to create, manipulate, and access data sets.
         It returns multiple values from a method without using out parameter.
         It can also store duplicate elements.
         It allows us to pass multiple values to a method with the help of single parameters.
        */

        static public void Main()
        {
            // Creating a Tuple
            var tuple = (123, "Hello", true);
            // Accessing the Elements
            Console.WriteLine(tuple.Item1);
            Console.WriteLine(tuple.Item2);
            Console.WriteLine(tuple.Item3);
            // Tuple with one element
		Tuple<string> t1 = new Tuple<string>("GeeksforGeeks");

		// Tuple with three elements
		Tuple<string, string, int> t2 = new Tuple<string, string, int>("C#", "Python", 29);

		// Tuple with eight elements
		Tuple<int, int, int, int, int, int, int, Tuple<int>> t3 =
		new Tuple<int, int, int, int, int, int, int, Tuple<int>>(1, 2, 3, 4, 5, 6, 7, new Tuple<int>(8));

        }
    }
}