// ---------------------------------------------
// File: Polymorphism.cs
// Moved to: 02-OOP
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;

namespace IntroductionToCsharpe
{
    /*
     Polymorphism means "many forms", 
     it occurs when we have many classes that are related to each other by inheritance.
    */

    class Animal  // Base class (parent) 
    {
        public void animalSound()
        {
            Console.WriteLine("The animal makes a sound");
        }
    }

    class Pig : Animal  // Derived class (child) 
    {
        public void animalSound()
        {
            Console.WriteLine("The pig says: wee wee");
        }
    }

    class Dog : Animal  // Derived class (child) 
    {
        public void animalSound()
        {
            Console.WriteLine("The dog says: bow wow");
        }
    }
    class Polymorphism
    {
        static void Main(string[] args)
        {
            Animal myAnimal = new Animal();  // Create a Animal object
            Animal myPig = new Pig();  // Create a Pig object
            Animal myDog = new Dog();  // Create a Dog object

            myAnimal.animalSound();
            myPig.animalSound();
            myDog.animalSound();
            /*
            The animal makes a sound
            The animal makes a sound
            The animal makes a sound
            */

            /*
             but if we call virtual in base/parent class and override in derived/child class then it will print
             public virtual void animalSound() // from based
             public override void animalSound() // from child
             The animal makes a sound
             The pig says: wee wee
             The dog says: bow wow
            */
        }
    }
}
