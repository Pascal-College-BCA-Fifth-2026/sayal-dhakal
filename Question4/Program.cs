using System;

namespace VehicleManagement
{
    abstract class Vehicle
    {
        public string Brand { get; set; }

        public Vehicle(string brand)
        {
            Brand = brand;
        }

        public abstract void DisplayInfo();
    }

    class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car(string brand, int numberOfDoors)
            : base(brand)
        {
            NumberOfDoors = numberOfDoors;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Car Details");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Doors: {NumberOfDoors}");
        }
    }

    sealed class ElectricCar : Car
    {
        public int BatteryCapacity { get; set; }

        public ElectricCar(string brand, int numberOfDoors, int batteryCapacity)
            : base(brand, numberOfDoors)
        {
            BatteryCapacity = batteryCapacity;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Electric Car Details");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Doors: {NumberOfDoors}");
            Console.WriteLine($"Battery: {BatteryCapacity} kWh");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Toyota", 4);
            car.DisplayInfo();

            Console.WriteLine();

            ElectricCar electricCar = new ElectricCar("Tesla", 4, 75);
            electricCar.DisplayInfo();

        }
    }
}