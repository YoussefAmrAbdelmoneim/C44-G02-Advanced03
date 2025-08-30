namespace Assignment_3_Advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("12345", "C#", ["Youssef", "Amr"], new DateTime(2025, 8, 30), 2500);
            Console.WriteLine(book);
        }

    }
}
