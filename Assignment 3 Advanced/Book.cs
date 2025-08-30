namespace Assignment_3_Advanced
{
    public class Book
    {
        public string? ISBN { get; set; }
        public string? Title { get; set; }
        public string[]? Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }
        public Book(string? iSBN, string? title, string[]? authors, DateTime publicationDate, decimal price)
        {
            ISBN = iSBN;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }
        public override string ToString()
        {
            string author = (Authors != null) ? string.Join(", ", Authors) : "Unknown";
            return $"ISBN = {ISBN} , Title={Title} , Authors = {author} , PublicationDate = {PublicationDate} , Price = {Price}";
        }
    }
}
