// ---------------------------------------------
// File: Abstract.cs
// Moved to: 02-OOP
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;
namespace IntroductionToCsharpe
{
    // Abstract class
    abstract class Animal1
    {
        // Abstract method (does not have a body)
        public abstract void animalSound();
        // Regular method
        public void sleep()
        {
            Console.WriteLine("Zzz");
        }
    }

    // Derived class (inherit from Animal)
    class Pig1 : Animal1
    {
        public override void animalSound()
        {
            // The body of animalSound() is provided here
            Console.WriteLine("The pig says: wee wee");
        }
    }
    class Abstract
    {
        /*
        Data abstraction is the process of hiding certain details 
        showing only essential information to the user.
        Abstraction can be achieved with either abstract classes or interfaces 

        The abstract keyword is used for classes and methods:

        Abstract class: is a restricted class that cannot be used to create objects 
        (to access it, it must be inherited from another class).
        Abstract method: can only be used in an abstract class, and it does not have a body.
        The body is provided by the derived class (inherited from).
        */

        static void Main(string[] args)
        {
            Pig1 myPig = new Pig1(); // Create a Pig object
            myPig.animalSound();  // Call the abstract method
            myPig.sleep();  // Call the regular method
        }
    }
}