// ---------------------------------------------
// File: ErrorHandling.cs
// Moved to: 05-ErrorHandling
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;
/*
Errors are unexpected issues that may arise during computer program execution. 
Errors cannot be handled by the Program.
All Errors are exceptions.

Exceptions are unexpected events that may arise during run-time.
Exceptions can be handled using try-catch mechanisms.
All exceptions are not errors.
*/
namespace IntroductionToCsharpe
{
    class ErrorHandlings
    {
        static void Main()
        {
            try
            {
                int A = 10;
                int B = 0;

                // Attempting to divide by zero
                int res = A / B;
                Console.WriteLine("Result: " + res);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Execution completed.");
            }
        }
    }
}
/*
Error: Attempted to divide by zero.
Execution completed.
*/