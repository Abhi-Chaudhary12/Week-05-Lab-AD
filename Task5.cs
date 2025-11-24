using System;
using System.Collections.Generic;

namespace Task5Namespace
{
    // 1. Abstract Class: ElectronicDevice (Abstraction & Encapsulation)
    public abstract class ElectronicDevice
    {
        // Private fields (Encapsulation)
        private string brand;
        private decimal price;

        // Public properties with encapsulation
        public string Brand
        {
            get { return brand; }
            private set { brand = value; } // Private set ensures controlled modification
        }

        public decimal Price
        {
            get { return price; }
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Price must be positive.");
                }
                price = value;
            }
        }

        // Constructor to initialize Brand and Price
        public ElectronicDevice(string brand, decimal price)
        {
            Brand = brand;
            Price = price;
        }

        // Abstract method ShowInfo() (Abstraction/Polymorphism)
        public abstract void ShowInfo();
    }

    // 2. Derived Class: Laptop (Inheritance & Polymorphism)
    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, decimal price) : base(brand, price) { }

        // Extra method for Laptop
        public void TurnOnBattery()
        {
            Console.WriteLine($"-> {Brand} Laptop battery initiated.");
        }

        // Override the ShowInfo() method
        public override void ShowInfo()
        {
            Console.WriteLine($"[Laptop] Brand: {Brand}, Price: {Price:C}");
        }
    }

    // 2. Derived Class: Smartphone (Inheritance & Polymorphism)
    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, decimal price) : base(brand, price) { }

        // Extra method for Smartphone
        public void EnableCamera()
        {
            Console.WriteLine($"-> {Brand} Smartphone camera enabled.");
        }

        // Override the ShowInfo() method
        public override void ShowInfo()
        {
            Console.WriteLine($"[Smartphone] Brand: {Brand}, Price: {Price:C}");
        }
    }

    // 3. Create Store Class: ElectronicsStore
    public class ElectronicsStore
    {
        // Maintain a list of ElectronicDevice objects (Polymorphism)
        private List<ElectronicDevice> inventory = new List<ElectronicDevice>();

        // AddDevice(ElectronicDevice device)
        public void AddDevice(ElectronicDevice device)
        {
            inventory.Add(device);
            Console.WriteLine($"Added {device.Brand} to the store inventory.");
        }

        // RemoveDevice(ElectronicDevice device)
        public void RemoveDevice(ElectronicDevice device)
        {
            if (inventory.Remove(device))
            {
                Console.WriteLine($"Removed {device.Brand} from inventory.");
            }
            else
            {
                Console.WriteLine("Device not found in inventory.");
            }
        }

        // ShowAllDeviceDetails()
        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("\n--- Current Store Inventory Details ---");
            foreach (var device in inventory)
            {
                // Call ShowInfo() for each device (Runtime Polymorphism)
                device.ShowInfo();
                
                // Downcast and call child specific methods too.
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone smartphone)
                {
                    smartphone.EnableCamera();
                }
            }
            Console.WriteLine("-------------------------------------");
        }
    }
}
