using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Cars
{
    public class ReadWrite
    {
        static string _filePath = @"..\..\Data\cars.txt";

        public static List<Car> ReadCars()
        {
            List <Car> cars = new List< Car >();
            string[] lines = File.ReadAllLines(_filePath); //ИЗИСКВА USING SYSTEM.IO;

            for (int i = 1; i < lines.Length; i++) //Прескачаме антетката която е i=0
            {
                string[] parts = lines[i].Split(',');

                string brand = parts[0];
                string model = parts[1];
                int year = int.Parse(parts[2]);
                int price = int.Parse(parts[3]);

                Car car = new Car(brand, model, year, price);
                cars.Add(car);

            }

            return cars;
        }

        public static void UpdateCarsFile()
        {
            string antetka = "Brand, Model, Year, Price, Owner";
            List <string> lines = new List<string> ();
            
            lines.Add(antetka);
            foreach (Car c in Car.MyCars) //обикаля
            {
                string info = c.ToString();//извлича като цсв текст
                lines.Add(info);
            }
            File.WriteAllLines(_filePath, lines);//Същински запис във файла
        }
    }
}
//zdrasti moniii