using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DivisionOfTwoNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1 = 0;
            int n2 = 0;
            int quotient = 0;
            int remainder = 0;

            Console.WriteLine("Program that performs division of two numbers");

            Console.WriteLine("Enter the first number:");
            n1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the second number:");
            n2 = Convert.ToInt32(Console.ReadLine());

            quotient = n1 / n2;
            remainder = n1 % n2;

            Console.WriteLine("\nDivision Result:");
            Console.WriteLine("{0} / {1} = {2}", n1, n2, quotient);
            Console.WriteLine("Remainder: " + remainder);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}