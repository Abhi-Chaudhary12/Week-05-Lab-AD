using System;

namespace Task2Namespace // Added namespace
{
    public class Vehicle
    {
        // ... (rest of the Vehicle code remains the same) ...
        public string Brand { get; set; }
        public double Speed { get; set; }
        public Vehicle(string brand, double speed)
        {
            Brand = brand;
            Speed = speed;
        }
        public void Start()
        {
            Console.WriteLine($"{Brand} is starting the engine.");
        }
        public void Stop()
        {
            Console.WriteLine($"{Brand} is stopping.");
            Speed = 0;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"\n--- Vehicle Information ---");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Speed: {Speed} km/h");
        }
    }

    public class Car : Vehicle
    {
        // ... (rest of the Car code remains the same) ...
        public int Seats { get; set; }
        public Car(string brand, double speed, int seats) : base(brand, speed)
        {
            Seats = seats;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Car");
            Console.WriteLine($"Seats: {Seats}");
        }
    }

    public class Motorcycle : Vehicle
    {
        // ... (rest of the Motorcycle code remains the same) ...
        public bool HasSideCar { get; set; }
        public Motorcycle(string brand, double speed, bool hasSideCar) : base(brand, speed)
        {
            HasSideCar = hasSideCar;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Motorcycle");
            Console.WriteLine($"Has Side Car: {HasSideCar}");
        }
    }
}