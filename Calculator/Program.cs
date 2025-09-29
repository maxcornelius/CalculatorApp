// See https://aka.ms/new-console-template for more information
using System.Diagnostics;

Console.WriteLine("Hello, World!");

Console.WriteLine("First number");

//this is a string
int firstNumber = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Second number");

int secondNumber = Convert.ToInt32(Console.ReadLine());

int result = firstNumber + secondNumber;

Console.WriteLine("addition of both numbers is {0}", result);