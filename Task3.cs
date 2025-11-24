using System;

namespace Task3Namespace // Added namespace
{
    public class Printer
    {
        // ... (rest of the Printer code remains the same) ...
        public void Print(string message)
        {
            Console.WriteLine($"[String Printer]: {message}");
        }
        public void Print(int number)
        {
            Console.WriteLine($"[Int Printer]: {number}");
        }
        public void Print(string message, int count)
        {
            Console.WriteLine($"[Multi-Print Printer]: Repeating '{message}' {count} times:");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"- {message}");
            }
        }
    }

    public class Teacher
    {
        // ... (rest of the Teacher code remains the same) ...
        public string Name { get; set; }
        public Teacher(string name)
        {
            Name = name;
        }
        public virtual void Teaching()
        {
            Console.WriteLine($"{Name} (Generic Teacher) teaches in English.");
        }
        public void SalaryInfo() 
        {
            Console.WriteLine($"{Name} accesses standard salary information. This method cannot be overridden.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public NepaliTeacher(string name) : base(name) {}
        public override void Teaching()
        {
            Console.WriteLine($"{Name} (Nepali Teacher) teaches primarily in Nepali.");
        }
    }

    public class EnglishTeacher : Teacher
    {
        public EnglishTeacher(string name) : base(name) {}
    }
}