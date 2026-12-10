using System;

namespace Defement.ConsoleApp
{
    /// <summary>The program start point static class.</summary>
    public class Program
    {
        /// <summary>The program start point static method.</summary>
        /// <param name="args">Program launch arguments.</param>
        public static void Main(string[] args)
        {
            new MenuShell(null).Run();
            Console.ReadKey();
        }
    }
}