using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практична1_Зд6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Гамай");

            Console.Write("Введіть кількість хвилин (N): ");
            if (long.TryParse(Console.ReadLine(), out long n))
            {

                long totalMinutesInDay = 24 * 60;
                long minutesWithinDay = n % totalMinutesInDay;


                long hours = minutesWithinDay / 60;
                long minutes = minutesWithinDay % 60;


                Console.WriteLine($"Результат: {hours}:{minutes:D2}");
            }
        }
    }
}
