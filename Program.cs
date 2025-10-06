using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Security;

namespace MyAwesomeProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            //Change the Appearance

            Console.Title = "FoodHub";
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WindowHeight = 40;

            //Get a Conversation Going 

            Console.WriteLine("Hello, what's your name?");
            Console.ReadLine();

            Console.WriteLine("Hello, my name is Kimochi.\nI am an AI created to cook and serve delicious food.");
            Console.WriteLine("What's your Favourite Food?");

            Console.ReadLine();
            Console.WriteLine("Cool, Mine is Biryani!");

            Console.ReadKey();
        }
    }
}