using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars
{
    internal class Display
    {
        public static void Menu()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n=== Моля изберете ===");
            Console.ResetColor();

            Console.WriteLine("1) Добави нова кола");
            Console.WriteLine("2) Покажи информацията за колите");
            Console.WriteLine("3) Продай кола на собстеник");

            Console.WriteLine("4) Изход");

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.Write("Вашият избор:");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Magenta;
            int choose = int.Parse(Console.ReadLine()); //запомня избора
            Console.ResetColor();

            switch (choose)
            {
                case 1: Car.AddNewCar(); break;
                case 2: Car.ShowCars(); break;
                case 3: Car.SellCar(); break;
                default: Environment.Exit(0); break;
            }

            Menu();
        }
    }
}
