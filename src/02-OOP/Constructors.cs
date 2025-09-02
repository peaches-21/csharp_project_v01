// ---------------------------------------------
// File: Constructors.cs
// Moved to: 02-OOP
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

// Create a Car class
using System;
namespace IntroductionToCsharpe
{
  class Car
  {
    public string model;  // Create a field
                          // Create a class constructor for the Car class
    public Car()
    {
      model = "Mustang"; // Set the initial value for model
    }
    // Create a class constructor with a parameter
    public Car(string modelName)
    {
      model = modelName;
    }
    static void Main(string[] args)
    {
      Car Ford1 = new Car();  // Create an object of the Car Class (this will call the constructor)
      Car Ford2 = new Car("Tesla");
      Console.WriteLine(Ford1.model);  // Print the value of model // Outputs "Mustang" 
      Console.WriteLine(Ford2.model);  // Constructor Parameters // Outputs "Tesla"
    }
  }
}