using System;

namespace EnumRecordExample
{
    // Define enum DayType
    enum DayType
    {
        Weekday,
        Weekend
    }

    // Define record Book
    public record Book(string Title, string Author, double Price);

    class Program
    {
        static void Main(string[] args)
        {
            // --- Enum part ---
            Console.Write("Enter a day (e.g., Sunday): ");
            string inputDay = Console.ReadLine().Trim();

            DayType dayType;

            // Check if day is Friday or Saturday
            if (inputDay.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                inputDay.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
            {
                dayType = DayType.Weekend;
            }
            else
            {
                dayType = DayType.Weekday;
            }

            Console.WriteLine($"It is: {dayType}");

            // --- Record part ---
            // Create first book object
            Book book1 = new Book("C# Programming", "John Doe", 450.0);

            // Create second book object using 'with' expression
            Book book2 = book1 with { Title = "Advanced C#", Price = 550.0 };

            // Print first object
            Console.WriteLine($"\nFirst Book: {book1}");

            // Deconstruct second object
            var (title, author, price) = book2;
            Console.WriteLine($"Second Book Details (Deconstructed):");
            Console.WriteLine($"Title: {title}, Author: {author}, Price: {price}");
        }
    }
}
