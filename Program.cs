using System;
using Lab2Lib;

namespace Lab2App
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть кількість автомобілів: ");
            int cntCars = int.Parse(Console.ReadLine());

            Car[] cars = new Car[cntCars];

            for (int i = 0; i < cntCars; i++)
            {
                Console.WriteLine($"\nВведіть дані для автомобіля #{i + 1}");

                Console.Write("Марка: ");
                string brand = Console.ReadLine();

                Console.Write("Модель: ");
                string model = Console.ReadLine();

                Console.Write("Рік випуску: ");
                int year = int.Parse(Console.ReadLine());

                Console.Write("Чи це електромобіль? (a - так, b - ні): ");
                ConsoleKeyInfo keyElectric = Console.ReadKey();
                bool isElectric = keyElectric.Key == ConsoleKey.A;
                Console.WriteLine();

                double engineVolume = 0;
                double fuelConsumption = 0;
                double tankVolume;

                if (isElectric)
                {
                    Console.Write("Введіть ємність батареї (кВт·год): ");
                    tankVolume = double.Parse(Console.ReadLine());
                }
                else
                {
                    Console.Write("Введіть об'єм двигуна (л): ");
                     engineVolume = double.Parse(Console.ReadLine());

                    Console.Write("Введіть витрату пального (л/100 км): ");
                    fuelConsumption = double.Parse(Console.ReadLine());

                    Console.Write("Введіть об'єм бака (л): ");
                    tankVolume = double.Parse(Console.ReadLine());
                }

                Console.Write("Чи є кондиціонер? (a - так, b - ні): ");
                ConsoleKeyInfo keyAC = Console.ReadKey();
                bool hasAC = keyAC.Key == ConsoleKey.A;
                Console.WriteLine();

                cars[i] = new Car
                {
                    Brand = brand,
                    Model = model,
                    Year = year,
                    EngineVolume = engineVolume,
                    FuelConsumption = fuelConsumption,
                    TankVolume = tankVolume,
                    IsElectric = isElectric,
                    HasAirConditioner = hasAC
                };
            }

            Console.WriteLine("===== Дані про всі автомобілі =====");
            foreach (Car car in cars)
            {
                car.PrintInfo();
            }

            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
