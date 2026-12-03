using System;
using System.Linq;

namespace Lab05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Шаг 1. Несколько значений в одном case:");

            int dayNumber = 5;
            switch (dayNumber)
            {
                case 5 or 6 or 7:
                    Console.WriteLine("Выходной");
                    break;
                default:
                    Console.WriteLine("Рабочий день");
                    break;
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 2. Диапазоны через and:");

            int score = 85;
            switch (score)
            {
                case >= 80 and <= 100:
                    Console.WriteLine("Отлично");
                    break;
                case >= 60 and <= 79:
                    Console.WriteLine("Хорошо");
                    break;
                case >= 40 and <= 59:
                    Console.WriteLine("Удовлетворительно");
                    break;
                case >= 0 and <= 39:
                    Console.WriteLine("Неудовлетворительно");
                    break;
                default:
                    Console.WriteLine("Неверное значение");
                    break;
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 3. switch expression:");

            int temperature = 22;
            string temperatureCategory = temperature switch
            {
                < 0 => "Мороз",
                >= 0 and <= 14 => "Прохладно",
                >= 15 and <= 24 => "Комфортно",
                >= 25 and <= 34 => "Жарко",
                _ => "Очень жарко"
            };
            Console.WriteLine($"Температура {temperature}: {temperatureCategory}");
            Console.WriteLine();
        }
    }
}
