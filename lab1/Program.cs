using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class transport
    {
        protected string Model { get; set; }
        protected string Proizvoditel { get; set; }
        protected int Year { get; set; }

        public transport(string model, string proizvoditel, int year)
        {
            Model = model;
            Proizvoditel = proizvoditel;
            Year = year;
        }

        public void Start() { Console.WriteLine("Транспорт отправляется."); }
        public void Stop()
        {
            Console.WriteLine("Остановлено.");
        }
        public void DisplayInfo()
        {
            Console.WriteLine("Модель:" + Model + " производитель:" + Proizvoditel + " год:" + Year);
        }
    }

    class Car : transport
    {
        int CountOfmest { get; set; }
        public Car(string model, string proizvoditel, int year, int countOfmest)
            : base(model, proizvoditel, year)
        {
            CountOfmest = countOfmest;
        }

        public void Start()
        {
            Console.WriteLine("\nЗаводим авто.");
        }

        // Скрываем метод DisplayInfo базового класса с помощью new
        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Количество мест:" + CountOfmest);
        }
    }

    class Train : transport
    {
        protected int NumberOfWagons { get; set; }

        public Train(string model, string proizvoditel, int year, int numberOfWagons)
            : base(model, proizvoditel, year)
        {
            NumberOfWagons = numberOfWagons;
        }
        public void Start()
        {
            Console.WriteLine("\nПоезд отправляется.");
        }
        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Вагоны:" + NumberOfWagons);
        }
    }

    class Express : Train
    {
        public string Route { get; set; }
        public Express(string model, string manufacturer, int year, int numberOfWagons, string route)
            : base(model, manufacturer, year, numberOfWagons)
        {
            Route = route;
        }
        public void Start()
        {
            Console.WriteLine("Экспресс по маршруту " + Route + " отправляется!");
        }

        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Маршрут:" + Route);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Camry", "Toyota", 2023, 4);
            Train train = new Train("Sapsan", "Siemens", 2020, 10);
            Express express = new Express("Allegro", "Alstom", 2022, 6, "Москва - Санкт-Петербург");

            car.DisplayInfo();
            car.Start();
            car.Stop();
            Console.WriteLine();

            train.DisplayInfo();
            train.Start();
            train.Stop();
            Console.WriteLine();

            express.DisplayInfo();
            express.Start();
            express.Stop();
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}