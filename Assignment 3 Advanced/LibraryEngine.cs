namespace Assignment_3_Advanced
{
    public class LibraryEngine
    {
        public static void ProcessBook(List<Book> bList,BookFuncDelegate fPtr )
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }
        public static void ProcessBook(List<Book> bList, Func<Book,string> fPtr)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }
}
