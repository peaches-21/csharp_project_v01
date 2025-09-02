// ---------------------------------------------
// File: Statements.cs
// Moved to: 01-Basics
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;
namespace IntroductionToCsharpe
{
    class Statements
    {
        static void Main(string[] args)
        {
            /* 
            if statement to specify a block of C# code to be executed if a condition is True
            else statement to specify a block of code to be executed if the condition is False
            else if statement to specify a new condition if the first condition is False
            short-hand if else, which is known as the ternary operator
            variable = (condition) ? expressionTrue :  expressionFalse;

            int time = 20;
            if (time < 18) {
                Console.WriteLine("Good day.");
            } else {
                Console.WriteLine("Good evening.");
            }

            int time = 20;
            string result = (time < 18) ? "Good day." : "Good evening.";
            Console.WriteLine(result);
            */

            //Use the switch statement to select one of many code blocks to be executed.

            /*while loop loops through a block of code as long as a specified condition is True
            initialize
            while (condition) {
                // code block to be executed
                increment
            }
            */

            /* do/while loop is a variant of the while loop. This loop will execute the code block once, 
              before checking if the condition is true, then it will repeat the loop as long as the condition is true 
            initialize
            do {
                // code block to be executed
                increment
            } while (condition);  
            */

            /* for(initialize; condition; increment/decrement) {}
            foreach (type variableName in arrayName) {
                // code block to be executed
            }
            string[] cars = {"Volvo", "BMW", "Ford", "Mazda"};
            Array.Sort(cars);
            int[] myNumbers = {5, 1, 8, 9};
            Console.WriteLine(myNumbers.Max());  // returns the largest value
            Console.WriteLine(myNumbers.Min());  // returns the smallest value
            Console.WriteLine(myNumbers.Sum());  // returns the sum of elements
            */

            /*
            Switch(case) {
                case "" :

                break;
                default :
                break;
            }
            */

            /*
            break statement can also be used to jump out of a loop
            continue statement breaks one iteration (in the loop), if a specified condition occurs, and continues with the next iteration in the loop 
            */
        }
    }
}