using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars
{
    public class Car
    {
        public static List<Car> MyCars = new List<Car>();
        //STATE => Индивидуалните характеристики на всяка инстанция/кола

        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Price { get; set; }
        public string Owner { get; set; }

        public Car(string brand, string model, int year, int price)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Price = price;
            Owner = "---";
        }

        public static void AddNewCar()
        {
            Console.Write($"Бранд: ");
            string brand = Console.ReadLine();

            Console.Write($"Модел: ");
            string model = Console.ReadLine();

            Console.Write($"Година на производство: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write($"Цена: ");
            int price = int.Parse(Console.ReadLine());

            Car newCar = new Car(brand, model, year, price);

            MyCars.Add(newCar);

            ReadWrite.UpdateCarsFile();
        }
        public static void ShowCars()
        {
            Console.WriteLine("=== Списък на колите в склада ===");

            foreach( Car car in MyCars )
            {
                string info = $"{car.Brand.PadRight(12)} {car.Model.PadRight(10)} {car.Year}" +
                    $"{car.Price.ToString().PadLeft(10)} owner:{car.Owner}";

                Console.WriteLine(info);
            }

        }
        public static void SellCar()
        {
            ShowCars();
            Console.WriteLine("Моля изберете кола от списъка");

            int choose = int.Parse(Console.ReadLine());//число

            if (choose < 1 || choose > MyCars.Count - 1)
            {
                Console.WriteLine("некоректен избор, моля опитайте пак");
                return;
            }

            Car chosenCar = MyCars[choose-1];
            Console.WriteLine("Въведете име на собственика ѝ");
            string ownerName = Console.ReadLine();

            chosenCar.Owner = ownerName;
            ReadWrite.UpdateCarsFile();//zapisva se po tozi nachin
        }
        public string CarInfoAsCSV()
        {
            string info = $"{Brand},{Model},{Year},{Price},{Owner}";
            return info;
        }
    }
}
