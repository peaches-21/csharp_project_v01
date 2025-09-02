// ---------------------------------------------
// File: ArrayLists.cs
// Moved to: 01-Basics
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;
using System.Collections;

namespace IntroductionToCsharpe
{
    class ArrayLists
    {
        /*
        ArrayList represents an ordered collection of an object that can be indexed individually.
        In ArrayList, you can store elements of the same type and of the different types.
        It belongs to the non-generic collection
        */
        static public void Main()
        {
            ArrayList My_array = new ArrayList();
            My_array.Add(12.56);
            My_array.Add(null);
            My_array.Add('G');
            My_array.Add(1234);
            
            foreach(var elements in My_array)
            {
                Console.WriteLine(elements);
            }
        }
    }
}