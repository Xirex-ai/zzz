using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zzz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите целое число x:");
            int x = int.Parse(Console.ReadLine());

            // Формула y = 5x + 20
            int y = (5 * x + 20) * 2;

            Console.WriteLine($"Результат y = {y}");
        }
    }
}
