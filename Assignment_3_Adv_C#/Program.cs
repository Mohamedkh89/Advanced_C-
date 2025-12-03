namespace Adv_C_
{
    public delegate string processBook(Book B);
    internal class Program
    {

        static void Main()
        {
            List<Book> books = new List<Book>()
            {
                new Book("1", "C#", new[] { "Mohamed", "Khaled", "Ali" }, DateTime.Now, 25),
                new Book("2", "DataBase", new[] { "Mohamed", "Khaled", "Ali" }, DateTime.Now, 30),
                new Book("3", "Java", new[] { "Mohamed", "Khaled", "Ali" }, DateTime.Now, 35),
            };

            BookDelegate Title = BookFunctions.GetTitle;
            BookDelegate Author = BookFunctions.GetAuthors;
            BookDelegate Price = BookFunctions.GetPrice;

            #region a) Create User Defined Delegate 

            LibraryEngine.ProcessBooks(books, Title);
            LibraryEngine.ProcessBooks(books, Author);
            LibraryEngine.ProcessBooks(books, Price);

            #endregion

            #region b) Use the Proper build in delegate

            Func<Book, string> func = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks2(books, func);

            #endregion

            #region c) Anonymous Method (GetISBN)

             func = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks2(books, delegate (Book book) { return book.ISBN; });

            #endregion

            #region d) Lambda Expression

           func = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks2(books, b => $"PublicationDate : {b.PublicationDate}");

            #endregion

        }
    }
}