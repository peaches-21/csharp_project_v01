// ---------------------------------------------
// File: Inheritance.cs
// Moved to: 02-OOP
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;

namespace IntroductionToCsharpe
{
    /*
     Derived Class (child) - the class that inherits from another class
     Base Class (parent) - the class being inherited from
    */

    class Vehicle  // base class (parent) 
    {
        public string brand = "Ford";  // Vehicle field
        public void honk()             // Vehicle method 
        {                    
            Console.WriteLine("Tuut, tuut!");
        }
    }

    class Car1 : Vehicle  // derived class (child)
    {
        public string modelName = "Mustang";  // Car field
    }
    class Inheritance
    {
        static void Main(string[] args)
        {
            // Create a myCar object
            Car1 myCar = new Car1();

            // Call the honk() method (From the Vehicle class) on the myCar object
            myCar.honk();

            // Display the value of the brand field (from the Vehicle class) and the value of the modelName from the Car class
            Console.WriteLine(myCar.brand + " " + myCar.modelName);
        }
    }
}
