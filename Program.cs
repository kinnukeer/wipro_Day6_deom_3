using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// here we discusss about lamba expression which is introduced in c# 3.0 version
// lambda expression is an anonymous function which can contain expressions and statements
//example of lambda expression


namespace Day6_deom_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // lambda expression to find the square of a number
            Func<int, int> square = x => x * x;
            Console.WriteLine("Square of 5 is: " + square(5));
            // lambda expression to find the sum of two numbers
            Func<int, int, int> sum = (x, y) => x + y;
            Console.WriteLine("Sum of 5 and 10 is: " + sum(5, 10));
            // lambda expression to check if a number is even or odd
            Func<int, bool> isEven = x => x % 2 == 0;
            Console.WriteLine("Is 5 even? " + isEven(5));
            Console.WriteLine("Is 10 even? " + isEven(10));
            Console.ReadLine();
            
           
        }
    }
}
