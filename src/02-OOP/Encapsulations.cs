// ---------------------------------------------
// File: Encapsulations.cs
// Moved to: 02-OOP
// Purpose: Part of refactored learning project. Added header and preserved original content.
// ---------------------------------------------

using System;

/*
The meaning of Encapsulation, is to make sure that "sensitive" data is hidden from users. 
To achieve this, you must:
declare fields/variables as private
provide public get and set methods, through properties, to access and update the value of a private field
*/
namespace IntroductionToCsharpe
{
    class Encapsulation
    {
        private string name; // field

        public string Name   // property
        {
            get { return name; }   // get method
            set { name = value; }  // set method
        }
    }
}