using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine();
            string first = Console.ReadLine();
            int firstNum = Convert.ToInt32(first);

            if (firstNum >= 1 && firstNum <= 12)
            {
                Console.WriteLine("Є місяцем!");
                Console.WriteLine();

            }

            string second = Console.ReadLine();
            int secondNum = Convert.ToInt32(second);
            switch (firstNum)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    if (secondNum >= 1 && secondNum <= 31)
                    {
                        Console.WriteLine("Є днем!");
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Немає дня!");
                        Console.WriteLine();
                    }
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    if (secondNum >= 1 && secondNum <= 30)
                    {
                        Console.WriteLine("Є днем!");
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Немає дня!");
                        Console.WriteLine();
                    }
                    break;
                case 2:
                    if (secondNum >= 1 && secondNum <= 29)
                    {
                        Console.WriteLine("Є днем!");
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Немає дня!");
                        Console.WriteLine();
                    }
                    break;
                        }


            
        }
    }
}
