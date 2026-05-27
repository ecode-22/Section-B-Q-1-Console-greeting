// Using statements - imports functionality
using System;

// Welcome message
Console.WriteLine("Welcome to the structure of a C# program");

// Ask for the user's name
Console.Write("What is your name? ");
string name = Console.ReadLine();

// Greet the user
Greetings(name);

// Display program structure
Console.WriteLine("\nProgram Structure Demonstrated:");
Console.WriteLine("1. using System; - imports functionality");
Console.WriteLine("2. namespace - organises code");
Console.WriteLine("3. class - container for code");
Console.WriteLine("4. Main() - entry point of the program");
Console.WriteLine("5. comments - explain code");

// Method to greet the user
void Greetings(string name)
{
    Console.WriteLine($"Hello, {name}! Nice to meet you.");
}