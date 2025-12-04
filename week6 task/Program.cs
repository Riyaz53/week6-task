using System;
using System.Collections.Generic;
using System.Linq;

namespace Week6_Workshop
{
    
    // TASK 1: Expression Bodied Members Classes
   
    public class Rectangle
    {
        private double length;
        private double breadth;

        // Expression-bodied properties
        public double Length
        {
            get => length;
            set => length = value;
        }

        public double Breadth
        {
            get => breadth;
            set => breadth = value;
        }

        // Expression-bodied methods
        public double GetArea() => length * breadth;
        public double GetPerimeter() => 2 * (length + breadth);
        public string ShowDetails() => $"Length: {length}, Breadth: {breadth}, Area: {GetArea()}, Perimeter: {GetPerimeter()}";
    }

    // TASK 2: Custom Delegates Definitions
    
    public delegate int Calculate(int x, int y);
    public delegate double DiscountStrategy(double price);

    
    // SUPPORTING CLASSES FOR LINQ TASKS (4, 5, 6)
    
    public class Book { public string Title { get; set; } public double Price { get; set; } }
    public class Student { public string Name { get; set; } }
    public class CashierSales { public double SalesAmount { get; set; } }
    public class Applicant { public string Name { get; set; } public int Age { get; set; } }
    public class Song { public string Title { get; set; } public double DurationSeconds { get; set; } }

    public class TourBooking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDays { get; set; }
        public bool IsInternational { get; set; }
    }

    // MAIN PROGRAM
    class Program
    {
        // This static Main method fixes the CS5001 error
        static void Main(string[] args)
        {
            Console.WriteLine("=== WEEK 6 WORKSHOP TASKS ===\n");

            RunTask1();
            RunTask2();
            RunTask3();
            RunTask4();
            RunTask5();
            RunTask6();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        
        // TASK 1 RUNNER
        
        static void RunTask1()
        {
            Console.WriteLine("--- TASK 1: Expression Bodied Members ---");
            Rectangle rect = new Rectangle { Length = 10, Breadth = 5 };
            Console.WriteLine(rect.ShowDetails());
            Console.WriteLine();
        }

        
        // TASK 2 RUNNER: Custom Delegates
        // Methods for Calculate Delegate
        public static int Add(int x, int y) => x + y;
        public static int Subtract(int x, int y) => x - y;

        // Methods for DiscountStrategy Delegate
        public static double FestivalDiscount(double price) => price * 0.80; // 20% off
        public static double SeasonalDiscount(double price) => price * 0.90; // 10% off
        public static double NoDiscount(double price) => price;

        // Method accepting Delegate
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);
        }

        static void RunTask2()
        {
            Console.WriteLine("--- TASK 2: Custom Delegates ---");

            // 2.1 Use Calculate Delegate
            Calculate calc = Add;
            Console.WriteLine($"Delegate Add (10, 5): {calc(10, 5)}");
            calc = Subtract;
            Console.WriteLine($"Delegate Subtract (10, 5): {calc(10, 5)}");

            // 2.2 Call CalculateFinalPrice with methods
            double price = 1000;
            Console.WriteLine($"Original Price: {price}");
            Console.WriteLine($"Festival Discount (20%): {CalculateFinalPrice(price, FestivalDiscount)}");
            Console.WriteLine($"Seasonal Discount (10%): {CalculateFinalPrice(price, SeasonalDiscount)}");

            // 2.3 Call with Lambda
            Console.WriteLine($"Lambda Discount (30%): {CalculateFinalPrice(price, p => p * 0.70)}");
            Console.WriteLine();
        }

        
        // TASK 3 RUNNER: Built-in Delegate (Func)
        
        // Method taking Func delegate
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var num in numbers)
            {
                if (condition(num)) Console.Write(num + " ");
            }
            Console.WriteLine();
        }

        static void RunTask3()
        {
            Console.WriteLine("--- TASK 3: Built-in Delegates ---");
            int[] nums = { 2, 5, 8, 12, 15, 20, 1 };

            Console.Write("Even Numbers: ");
            ProcessNumbers(nums, n => n % 2 == 0);

            Console.Write("Numbers > 10: ");
            ProcessNumbers(nums, n => n > 10);
            Console.WriteLine();
        }

        
        // TASK 4 RUNNER: LINQ Basics
        static void RunTask4()
        {
            Console.WriteLine("--- TASK 4: LINQ Basics ---");

            // 1. Projection
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squared = numbers.Select(n => n * n);
            Console.WriteLine($"Squared: {string.Join(", ", squared)}");

            // 2. Filtering
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Guide", Price = 500 },
                new Book { Title = "Pro ASP.NET", Price = 1200 },
                new Book { Title = "Azure Cloud", Price = 1500 }
            };
            var expensiveBooks = books.Where(b => b.Price > 1000);
            Console.WriteLine("Books > 1000: " + string.Join(", ", expensiveBooks.Select(b => b.Title)));

            // 3. Sorting
            List<Student> students = new List<Student>
            {
                new Student { Name = "Zack" },
                new Student { Name = "Alice" },
                new Student { Name = "Bob" }
            };
            var sortedStudents = students.OrderBy(s => s.Name);
            Console.WriteLine("Sorted Students: " + string.Join(", ", sortedStudents.Select(s => s.Name)));
            Console.WriteLine();
        }

        // TASK 5 RUNNER: LINQ Aggregation & Operators
        
        static void RunTask5()
        {
            Console.WriteLine("--- TASK 5: LINQ Aggregation ---");

            // 1. Aggregation
            List<CashierSales> sales = new List<CashierSales>
            {
                new CashierSales { SalesAmount = 100 },
                new CashierSales { SalesAmount = 200 },
                new CashierSales { SalesAmount = 300 }
            };
            Console.WriteLine($"Total Cashiers: {sales.Count()}");
            Console.WriteLine($"Total Sales: {sales.Sum(s => s.SalesAmount)}");
            Console.WriteLine($"Average Sales: {sales.Average(s => s.SalesAmount)}");

            // 2. Quantifiers
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name="A", Age = 17 },
                new Applicant { Name="B", Age = 20 }
            };
            Console.WriteLine($"Any applicant under 18? {applicants.Any(a => a.Age < 18)}");
            Console.WriteLine($"All applicants above 16? {applicants.All(a => a.Age > 16)}");

            // 3. Element Operators
            List<Song> playlist = new List<Song>
            {
                new Song { Title = "Intro", DurationSeconds = 60 },
                new Song { Title = "Song A", DurationSeconds = 250 }, // 4m 10s
                new Song { Title = "Epic", DurationSeconds = 500 }
            };
            Console.WriteLine($"First Song: {playlist.First().Title}");
            Console.WriteLine($"Last Song: {playlist.Last().Title}");
            Console.WriteLine($"First > 4 mins: {playlist.First(s => s.DurationSeconds > 240).Title}");

            // FirstOrDefault prevents crashing if no match found
            var longSong = playlist.FirstOrDefault(s => s.DurationSeconds > 600);
            Console.WriteLine($"First > 10 mins (Safe): {(longSong != null ? longSong.Title : "None")}");
            Console.WriteLine();
        }

        
        // TASK 6 RUNNER: Complex LINQ
        static void RunTask6()
        {
            Console.WriteLine("--- TASK 6: Complex LINQ Scenario ---");

            List<TourBooking> bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "John", Destination = "Pokhara", Price = 15000, DurationInDays = 5, IsInternational = false },
                new TourBooking { CustomerName = "Sarah", Destination = "Bali", Price = 80000, DurationInDays = 7, IsInternational = true },
                new TourBooking { CustomerName = "Mike", Destination = "Chitwan", Price = 8000, DurationInDays = 3, IsInternational = false },
                new TourBooking { CustomerName = "Emma", Destination = "Paris", Price = 150000, DurationInDays = 10, IsInternational = true }
            };

            // Process the data
            var report = bookings
                // Filter: Price > 10k AND Duration > 4 days
                .Where(b => b.Price > 10000 && b.DurationInDays > 4)

                // Project into anonymous type with "Category"
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Price = b.Price,
                    Category = b.IsInternational ? "International" : "Domestic"
                })

                // Sort: Category (Domestic first = alphabetical 'D' before 'I')
                .OrderBy(b => b.Category)
                // Then Sort by Price
                .ThenBy(b => b.Price);

            // Display
            Console.WriteLine($"{"Name",-10} | {"Dest",-10} | {"Category",-15} | {"Price",-10}");
            Console.WriteLine(new string('-', 55));

            foreach (var item in report)
            {
                Console.WriteLine($"{item.CustomerName,-10} | {item.Destination,-10} | {item.Category,-15} | {item.Price,-10}");
            }
        }
    }
}