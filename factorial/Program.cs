using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace factorial
{
    internal class Program
    {
        static long Factorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;
            else
                return n * Factorial(n - 1);
        }
        static void Main(string[] args)
        {
            int[] numbers = new int[6];

            Console.WriteLine("لطفاً 6 عدد وارد کنید:");

            for (int i = 0; i < 6; i++)
            {
                Console.Write($"عدد {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nنتیجه فاکتوریل هر عدد:");

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"فاکتوریل {numbers[i]} = {Factorial(numbers[i])}");
            }
            Console.ReadKey();
        }
    }
}
