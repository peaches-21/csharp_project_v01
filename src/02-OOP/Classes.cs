// ---------------------------------------------
// File: Classes.cs
// Moved to: 02-OOP
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;
/*
classes and objects, along with its attributes and methods. 
For example: in real life, a car is an object. 
The car has attributes, such as weight and color, and methods, such as drive and brake.
An object is created from a class
className objectName = new contructor;
Cars c = new Cars();
can we store multiple objects yes we can
Fields and methods inside classes are often referred to as "Class Members"
*/
namespace IntroductionToCsharpe
{
    class Classes
    {
        // Class members
        string color = "red";        // field
        int maxSpeed = 200;          // field
        public void fullThrottle()   // method
        {
            Console.WriteLine("The car is going as fast as it can!");
        }
        static void Main(string[] args)
        {
            Classes o = new Classes();
            Console.WriteLine(o.color);
            o.fullThrottle();
        }
    }
}