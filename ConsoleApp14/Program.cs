namespace ConsoleApp14
{
    class Book
    {

        public Book(string title, string iSBN, string author, bool availability = true)
        {
            Title = title;
            ISBN = iSBN;
            Availability = availability;
            Author = author;
        }

        public string Title { get; private set; }
        public string Author { get; set; }
        public bool Availability { get; set; }
        public string ISBN { get; private set; }
    }
    class Library
    {
        List<Book> books = new List<Book>();


        public void AddBook(string title, string isbn, string author)
        {
            books.Add(new Book(title, isbn, author, true));
        }

        public string SearchBook(string title)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title == title)
                {
                    string show = $"Title: {books[i].Title}, Author: {books[i].Author}, ISBN: {books[i].ISBN}, Available: {(books[i].Availability ? "Yes" : "No")}";
                    return show;
                }
            }
            return "Book not found";
        }


        public string BorrowBook(string isbn)
        {
            Book book = null;

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].ISBN == isbn)
                {
                    book = books[i];
                    break;
                }
            }

            if (book == null)
                return "Book not found";
            if (!book.Availability)
                return "Book already borrowed";

            book.Availability = false;
            return "Book borrowed successfully";
        }

        public string ReturnBook(string isbn)
        {
            Book book = null;

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].ISBN == isbn)
                {
                    book = books[i];
                    break;
                }
            }

            if (book == null)
                return "Book not found";
            if (book.Availability)
                return "Book already here";

            book.Availability = true;
            return "Book returned successfully";
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Slibrary");
            Library SLibrary = new Library();
            SLibrary.AddBook("Tamim Hamed" , "4324983" , "Spider Man");
            SLibrary.AddBook("Shady" , "312304" , "Bat man");
            SLibrary.AddBook("Ahmed" , "211322" , "Super Man");
            SLibrary.AddBook("Hany" , "211221" , "Harry");


            Console.WriteLine(SLibrary.SearchBook(""));


            Console.WriteLine(SLibrary.BorrowBook("4324983"));
            Console.WriteLine(SLibrary.SearchBook("Spider Man"));
            Console.WriteLine(SLibrary.ReturnBook("211322"));
            Console.WriteLine(SLibrary.SearchBook("Super Man"));


        }
    }
}
