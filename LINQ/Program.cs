using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var evenNumbers = from n in numbers
                              where n % 2 == 0
                              select n;
            var oddNumbers = from n in numbers
                             where n % 2 != 0
                             select n;
            var factorialNumbers = from n in numbers
                                   where n > 1
                                   select Factorial(n);
            foreach (var n in evenNumbers)
            {
                Console.WriteLine("\nEven: " );
                Console.WriteLine(n);
            }
            foreach (var n in oddNumbers)
            {
                Console.WriteLine("\nOdd: ");
                Console.WriteLine(n);
            }
            foreach (var n in factorialNumbers)
            {
                Console.WriteLine("\nFactorial: ");
                Console.WriteLine(n);
            }
        }
            static int Factorial(int num)
            {
                int fact = 1;

                for (int i = 1; i <= num; i++)
                {
                    fact *= i;
                }

                return fact;
            }

    }
}
