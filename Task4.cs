using System;

namespace Task4Namespace // Added namespace
{
    public abstract class Vehicle
    {
        public abstract void StartEngine();
        public abstract void StopEngine();

        public void Display()
        {
            Console.WriteLine("This is a vehicle.");
        }
    }

    public class Car : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Car Engine: Turning ignition key to start.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Car Engine: Turning ignition key off to stop.");
        }
    }

    public class Bike : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Bike Engine: Pulling the choke and kicking the start pedal.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Bike Engine: Cutting the fuel supply to stop.");
        }
    }
}