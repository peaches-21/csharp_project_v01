// ---------------------------------------------
// File: BuiltInDataType.cs
// Moved to: 01-Basics
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;
namespace IntroductionToCsharpe
{
    class BuiltInDataType
    {
        static void Main(string[] args)
        {
            /* Built-in types in C#
            1. Boolean type -- Only true or false
            2. Integral Types - sbyte, byte, short, ushort, int, uint, long, ulong, char
            3. Floating Types -- float and double 
            4. Decimal Types 
            5. String Type   
            int x = 5, y = 6, z = 50; Multiple Variables
            type variableName = value;
            int myNum = 5;               // Integer (whole number)
            double myDoubleNum = 5.99D;  // Floating point number
            char myLetter = 'D';         // Character
            bool myBool = true;          // Boolean
            string myText = "Hello";
            float myNum = 5.75F;
            long myNum = 15000000000L; */

            /*Constants
            If you don't want others (or yourself) to overwrite existing values, you can add the const keyword in front of the variable type.
            This will declare the variable as "constant", which means unchangeable and read-only:*/

            /* Implicit Casting (automatically) - converting a smaller type to a larger type size
               char -> int -> long -> float -> double
               int myInt = 9;
               double myDouble = myInt;

               Explicit Casting (manually) - converting a larger type to a smaller size type
               double -> float -> long -> int -> char
               double myDouble = 9.78;
               int myInt = (int) myDouble; 
               Console.WriteLine(Convert.ToString(myInt));    // convert int to string
               Console.WriteLine(Convert.ToDouble(myInt));    // convert int to double
               Console.WriteLine(Convert.ToInt32(myDouble));  // convert double to int
               Console.WriteLine(Convert.ToString(myBool));   // convert bool to string
            */

            /* Cannot implicitly convert type 'string' to 'int'
               Console.WriteLine("Enter your age:");
               int age = Console.ReadLine();
               Console.WriteLine("Your age is: " + age);
            */
        }
    }
}