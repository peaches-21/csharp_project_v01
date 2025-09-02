// ---------------------------------------------
// File: Interface.cs
// Moved to: 02-OOP
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;
namespace IntroductionToCsharpe
{
    /*
     Another way to achieve abstraction in C#, is with interfaces.
     Interfaces can contain properties and methods, but not fields.
     An interface is a completely "abstract class", which can only contain abstract methods and properties 
    */
    interface Animal2
    {
        void animalSound(); // interface method (does not have a body)
        void run(); // interface method (does not have a body)
    }

    interface IFirstInterface 
    {
        void myMethod(); // interface method
    }

    interface ISecondInterface 
    {
        void myOtherMethod(); // interface method
    }

    // Implement multiple interfaces
    class DemoClass : IFirstInterface, ISecondInterface 
    {
        public void myMethod() 
        {
            Console.WriteLine("Some text..");
        }
        public void myOtherMethod() 
        {
            Console.WriteLine("Some other text...");
        }
    }
}
