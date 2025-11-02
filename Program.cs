using System;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");
            using (var window = new Window3D())
            {
                window.Run(60.0, 60.0); 
            }
        }
    }
}