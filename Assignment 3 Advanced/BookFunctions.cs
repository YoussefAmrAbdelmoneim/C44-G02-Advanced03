namespace Assignment_3_Advanced
{
    public delegate string BookFuncDelegate(Book B);
    public class BookFunctions
    {
        public static Func<Book,string> GetISBN = delegate (Book B) { return B?.ISBN??""; };
        public static Func<Book, DateTime> GetPublicationDate = (Book B) => B.PublicationDate;
        public static string GetTitle(Book B)
        {
            return B?.Title ??"";
        }
        public static string GetAuthors(Book B)
        {
            return string.Join(", ", B?.Authors ?? []);
        }
        public static string GetPrice(Book B)
         {
            return B.Price.ToString();
        }
    }
}
