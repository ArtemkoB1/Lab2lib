using System;

namespace Lab2Lib
{
    public class Car
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public double EngineVolume { get; set; }
        public double FuelConsumption { get; set; }
        public double TankVolume { get; set; }
        public bool IsElectric { get; set; }
        public bool HasAirConditioner { get; set; }
        public double Range
        {
            get { return GetRange(); }
        }

        private double GetRange()
        {
            if (IsElectric)
            {
                return TankVolume * 6;
            }
            else
            {
                return (TankVolume / FuelConsumption) * 100; 
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Дані про автомобіль:");
            Console.WriteLine($"Марка: {Brand}");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Рік випуску: {Year}");

            if (IsElectric)
            {
                Console.WriteLine("Тип: Електромобіль");
                Console.WriteLine($"Ємність батареї: {TankVolume} кВт·год");
            }
            else
            {
                Console.WriteLine("Тип: ДВЗ");
                Console.WriteLine($"Об'єм двигуна: {EngineVolume} л");
                Console.WriteLine($"Витрата пального: {FuelConsumption} л/100км");
                Console.WriteLine($"Об'єм бака: {TankVolume} л");
            }

            Console.WriteLine(HasAirConditioner ? "Є кондиціонер" : "Немає кондиціонера");
            Console.WriteLine($"Запас ходу: {Range:0.00} км");
            Console.WriteLine("-----------------------------");
        }
    }
}
