using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeatWork_1
{
    class Program
    {
        //Problem #1

        static bool PrimeComposite(int num)
        {
            if (num <= 1)
                return false;

            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if(num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        //Problem #2
        static (double peso, double yen) ConvertDollar(double dollar)
        {
            double pesoRate = 57.17;
            double yenRate = 146.67;

            return (dollar * pesoRate, dollar * yenRate);

        }
        static void Main(string[] args)
        {
            //Problem #1
            Console.Write("Enter String: ");
            string input = Console.ReadLine();
            String[] numbers = input.Split(' ');
            Console.WriteLine();

            int count = 1;

            foreach(var n in numbers)
            {
                int num = int.Parse(n);
                if (PrimeComposite(num))
                {
                    Console.WriteLine($"{count}. {num}     Prime");
                }
                else
                {
                    Console.WriteLine($"{count}. {num}     Composite");
                }
                count++;
            }
            Console.WriteLine();

            //Problem #2
            Console.Write("Enter Currency in ($): ");
            string currencyInput = Console.ReadLine();
            String[] dollars = currencyInput.Split(',');
            Console.WriteLine();

            Console.WriteLine("Dollar($)     Phil Peso(₱)     Jpn Yen(Y)");
            foreach(var d in dollars)
            {
                double dollarValue = double.Parse(d);
                var (peso, yen) = ConvertDollar(dollarValue);
                Console.WriteLine($"{dollarValue}              {peso:F2}        {yen:F2}");
            }

            Console.ReadKey();
        }
    }
}
