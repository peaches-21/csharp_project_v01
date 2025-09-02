// ---------------------------------------------
// File: Methods.cs
// Moved to: 02-OOP
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

/*
A method is a block of code which only runs when it is called.
You can pass data, known as parameters, into a method.
Methods are used to perform certain actions, and they are also known as functions.
Why use methods? To reuse code: define the code once, and use it many times.
*/
using System;
namespace IntroductionToCsharpe
{
    class Methods
    {
        static void myMethod()
        {
            Console.WriteLine("I just got executed!");
        }
        //Information can be passed to methods as parameter. Parameters act as variables inside the method.
        static void myName(string vorName)
        {
            Console.WriteLine("Meine vor name ist : {0}", vorName);
        }
        //Default Parameter
        static void myCountry(string country = "Norway")
        {
            Console.WriteLine(country);
        }
        /* If you want the method to return a value, 
        you can use a primitive data type (such as int or double) instead of void, 
        and use the return keyword inside the method */
        static int add(int x, int y)
        {
            return x + y;
        }
        /* named argument It is also possible to send arguments with the key: value syntax*/
        static void myChild(string child1, string child2, string child3)
        {
            Console.WriteLine("The youngest child is: " + child3);
        }
        static void Main(string[] args)
        {
            myMethod();
            myName("Priyanka");
            myCountry("Germany");
            myCountry();
            int z = add(1, 2);
            myChild(child3: "John", child1: "Liam", child2: "Liam"); //The youngest child is: John
        }
        /* With method overloading, multiple methods can have the same name with different parameters
        int MyMethod(int x)
        float MyMethod(float x)
        double MyMethod(double x, double y)
        */
    }
}