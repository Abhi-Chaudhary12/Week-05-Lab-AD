using System;
using System.Collections.Generic;

// All classes are contained within a single namespace to avoid conflicts.
// The namespace name 'CompleteOopLab' is an example.
namespace CompleteOopLab
{
    // === Task 1: Encapsulation (BankAccount) ===
    public class BankAccount
    {
        private string _accountNumber;
        private double _balance;
        public BankAccount(string accountNumber, double initialBalance = 0)
        { _accountNumber = accountNumber; _balance = initialBalance; }
        public string AccountNumber => _accountNumber;
        public double Balance
        {
            get => _balance;
            private set
            { if (value <= 0) throw new ArgumentException("Balance cannot be negative or zero."); _balance = value; }
        }
        public void Deposit(double amount)
        {
            if (amount <= 0) { Console.WriteLine($"Error: Deposit amount must be positive. Attempted: {amount:C}"); return; }
            _balance += amount;
            Console.WriteLine($"Deposited: {amount:C}. Current balance: {_balance:C}");
        }
        public void Withdraw(double amount)
        {
            if (amount <= 0) { Console.WriteLine($"Error: Withdrawal amount must be positive. Attempted: {amount:C}"); return; }
            if (amount > _balance) { Console.WriteLine($"Error: Insufficient funds for withdrawal of {amount:C}. Available: {_balance:C}"); return; }
            _balance -= amount;
            Console.WriteLine($"Withdrew: {amount:C}. Remaining balance: {_balance:C}");
        }
    }

    // === Task 2: Inheritance (Vehicle Hierarchy) ===
    public class Task2Vehicle // Renamed to avoid conflict with Task 4
    {
        public string Brand { get; set; }
        public double Speed { get; set; }
        public Task2Vehicle(string brand, double speed) { Brand = brand; Speed = speed; }
        public void Start() { Console.WriteLine($"{Brand} is starting the engine."); }
        public void Stop() { Console.WriteLine($"{Brand} is stopping."); Speed = 0; }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"\n--- Vehicle Information (Task 2) ---");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Speed: {Speed} km/h");
        }
    }

    public class Task2Car : Task2Vehicle // Renamed to avoid conflict with Task 4
    {
        public int Seats { get; set; }
        public Task2Car(string brand, double speed, int seats) : base(brand, speed) { Seats = seats; }
        public override void DisplayInfo()
        { base.DisplayInfo(); Console.WriteLine($"Type: Car"); Console.WriteLine($"Seats: {Seats}"); }
    }

    public class Task2Motorcycle : Task2Vehicle
    {
        public bool HasSideCar { get; set; }
        public Task2Motorcycle(string brand, double speed, bool hasSideCar) : base(brand, speed) { HasSideCar = hasSideCar; }
        public override void DisplayInfo()
        { base.DisplayInfo(); Console.WriteLine($"Type: Motorcycle"); Console.WriteLine($"Has Side Car: {HasSideCar}"); }
    }
    
    // === Task 3: Polymorphism (Printer & Teacher Hierarchy) ===
    public class Printer
    {
        public void Print(string message) { Console.WriteLine($"[String Printer]: {message}"); }
        public void Print(int number) { Console.WriteLine($"[Int Printer]: {number}"); }
        public void Print(string message, int count)
        {
            Console.WriteLine($"[Multi-Print Printer]: Repeating '{message}' {count} times:");
            for (int i = 0; i < count; i++) { Console.WriteLine($"- {message}"); }
        }
    }

    public class Teacher
    {
        public string Name { get; set; }
        public Teacher(string name) { Name = name; }
        public virtual void Teaching() { Console.WriteLine($"{Name} (Generic Teacher) teaches in English."); }
        public void SalaryInfo() 
        { Console.WriteLine($"{Name} accesses standard salary information. This method cannot be overridden."); }
    }

    public class NepaliTeacher : Teacher
    { public NepaliTeacher(string name) : base(name) {} public override void Teaching() { Console.WriteLine($"{Name} (Nepali Teacher) teaches primarily in Nepali."); } }

    public class EnglishTeacher : Teacher
    { public EnglishTeacher(string name) : base(name) {} }

    // === Task 4: Abstraction (Vehicle Hierarchy) ===
    public abstract class Task4Vehicle // Renamed to avoid conflict with Task 2
    {
        public abstract void StartEngine();
        public abstract void StopEngine();

        public void Display()
        { Console.WriteLine("This is a vehicle (Task 4)."); }
    }

    public class Task4Car : Task4Vehicle // Renamed to avoid conflict with Task 2
    {
        public override void StartEngine()
        { Console.WriteLine("Car Engine (Task 4): Turning ignition key to start."); }
        public override void StopEngine()
        { Console.WriteLine("Car Engine (Task 4): Turning ignition key off to stop."); }
    }

    public class Bike : Task4Vehicle
    {
        public override void StartEngine()
        { Console.WriteLine("Bike Engine: Pulling the choke and kicking the start pedal."); }
        public override void StopEngine()
        { Console.WriteLine("Bike Engine: Cutting the fuel supply to stop."); }
    }

    // === Task 5: OOP Integration (Store Sim) ===

    public abstract class ElectronicDevice
    {
        private string brand;
        private decimal price;
        public string Brand { get; private set; }
        public decimal Price
        {
            get => price;
            private set
            { if (value <= 0) throw new ArgumentException("Price must be positive."); price = value; }
        }
        public ElectronicDevice(string brand, decimal price) { Brand = brand; Price = price; }
        public abstract void ShowInfo();
    }

    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, decimal price) : base(brand, price) { }
        public void TurnOnBattery() { Console.WriteLine($"-> {Brand} Laptop battery initiated."); }
        public override void ShowInfo() { Console.WriteLine($"[Laptop] Brand: {Brand}, Price: {Price:C}"); }
    }

    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, decimal price) : base(brand, price) { }
        public void EnableCamera() { Console.WriteLine($"-> {Brand} Smartphone camera enabled."); }
        public override void ShowInfo() { Console.WriteLine($"[Smartphone] Brand: {Brand}, Price: {Price:C}"); }
    }

    public class ElectronicsStore
    {
        private List<ElectronicDevice> inventory = new List<ElectronicDevice>();
        public void AddDevice(ElectronicDevice device)
        {
            inventory.Add(device);
            Console.WriteLine($"Added {device.Brand} to the store inventory.");
        }
        public void RemoveDevice(ElectronicDevice device)
        {
            if (inventory.Remove(device)) { Console.WriteLine($"Removed {device.Brand} from inventory."); }
            else { Console.WriteLine("Device not found in inventory."); }
        }
        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("\n--- Current Store Inventory Details ---");
            foreach (var device in inventory)
            {
                device.ShowInfo();
                if (device is Laptop laptop) { laptop.TurnOnBattery(); }
                else if (device is Smartphone smartphone) { smartphone.EnableCamera(); }
            }
            Console.WriteLine("-------------------------------------");
        }
    }


    // === Main Program Execution ===
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine("TASK 1: ENCAPSULATION DEMONSTRATION");
            Console.WriteLine("=====================================");
            RunTask1();
            Console.WriteLine("\n\n");

            Console.WriteLine("=====================================");
            Console.WriteLine("TASK 2: INHERITANCE DEMONSTRATION");
            Console.WriteLine("=====================================");
            RunTask2();
            Console.WriteLine("\n\n");
            
            Console.WriteLine("=====================================");
            Console.WriteLine("TASK 3: POLYMORPHISM DEMONSTRATION");
            Console.WriteLine("=====================================");
            RunTask3();
            Console.WriteLine("\n\n");
            
            Console.WriteLine("=====================================");
            Console.WriteLine("TASK 4: ABSTRACTION DEMONSTRATION");
            Console.WriteLine("=====================================");
            RunTask4();
            Console.WriteLine("\n\n");
        
            Console.WriteLine("=====================================");
            Console.WriteLine("TASK 5: OOP INTEGRATION (STORE SIM)");
            Console.WriteLine("=====================================");
            RunTask5();
        }

        static void RunTask1()
        {
            BankAccount userAccount = new BankAccount("987654321", 50.00);
            Console.WriteLine($"Initial Balance for Account {userAccount.AccountNumber}: {userAccount.Balance:C}");
            userAccount.Deposit(150.25);
            userAccount.Withdraw(75.00);
            Console.WriteLine($"Final Balance: {userAccount.Balance:C}");
        }

        static void RunTask2()
        {
            Task2Car myCar = new Task2Car("Toyota Camry", 60, 5);
            Task2Motorcycle myBike = new Task2Motorcycle("Harley-Davidson", 80, false);

            myCar.Start();
            myCar.DisplayInfo(); 
            myCar.Stop();
            Console.WriteLine("-" .PadRight(30, '-'));

            myBike.Start();
            myBike.DisplayInfo(); 
            myBike.Stop();
        }

        static void RunTask3()
        {
            Printer printer = new Printer();
            printer.Print("Hello World!");           
            printer.Print(12345);                   
            printer.Print("C# is fun", 3);          

            NepaliTeacher nt = new NepaliTeacher("Mr. Sharma");
            EnglishTeacher et = new EnglishTeacher("Ms. Davis");
            
            nt.Teaching();      
            nt.SalaryInfo();    

            Console.WriteLine("-" .PadRight(30, '-'));

            et.Teaching();      
            et.SalaryInfo();    
        }

        static void RunTask4()
        {
            Task4Car myCar = new Task4Car(); 
            Bike myBike = new Bike();

            Console.WriteLine("\n--- Interacting with the Car object (Task 4) ---");
            myCar.Display();        
            myCar.StartEngine();    
            myCar.StopEngine();     

            Console.WriteLine("\n--- Interacting with the Bike object (Task 4) ---");
            myBike.Display();       
            myBike.StartEngine();   
            myBike.StopEngine();    
        }

        static void RunTask5()
        {
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop1 = new Laptop("Dell XPS 13", 1200.50m);
            Smartphone phone1 = new Smartphone("Samsung S21", 799.99m);
            Smartphone phone2 = new Smartphone("iPhone 13", 850.00m);

            store.AddDevice(laptop1);
            store.AddDevice(phone1);
            store.AddDevice(phone2);

            store.ShowAllDeviceDetails();
            
            store.RemoveDevice(phone2);
            store.ShowAllDeviceDetails();
        }
    }
}
