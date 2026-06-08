using System;
using System.Collections.Generic;


class Program
{
    static void PrintManyBooks(List<Book> books)
    {//To print multiple books one by one.
        foreach (Book book in books)
        {
            Console.WriteLine(book.PrintOneBook());
        }
    }


    static List<Book> ReadBooks()
    {// The initial set of books used to seed the database on first run.
        Book book1 = new Book();
        book1.Authors.Add("Brian Jense");
        book1.Title = "Texts from Denmark";
        book1.Publisher = "Gyldendal";
        book1.PublicationYear = 2001;

        //2chi kitob
        Book book2 = new Book();
        book2.Authors.Add("Peter Jensen");
        book2.Authors.Add("Hans Andersen");
        book2.Title = "Stories from abroad";
        book2.Publisher = "Borgen";
        book2.PublicationYear = 2012;

        //3chi kitob
        Book book3 = new Book();
        book3.Authors.Add("Eshmat Toshmat");
        book3.Authors.Add("Ahmad Toga");
        book3.Title = "Interview from Uzb";
        book3.Publisher = "UzNashr";
        book3.PublicationYear = 1995;


        List<Book> books = new List<Book>();
        books.Add(book1);
        books.Add(book2);
        books.Add(book3);

        return books;
    }


    static List<Book> FindBooks(List<Book> books, string searchstring)
    {//Find books by a keyword (case-insensitive substring match on any field).
        List<Book> sorted_book = new List<Book>();
        foreach (Book book in books)
        {
            bool authorMatch = false;
            foreach (string author in book.Authors)
            {
                if (author.IndexOf(searchstring, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    authorMatch = true;
                    break;
                }
            }

            if (Contains(book.Title, searchstring)
                || authorMatch
                || Contains(book.Publisher, searchstring)
                || book.PublicationYear.ToString().Contains(searchstring))
            {
                sorted_book.Add(book);
            }
        }
        return sorted_book;
    }

    // Null-safe, case-insensitive substring helper.
    static bool Contains(string text, string search)
    {
        return text != null && text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static void Main(string[] args)
    {
        BookRepository repo = new BookRepository();

        // First run only: copy the starter books into the SQL database.
        if (repo.CountBooks() == 0)
        {
            Console.WriteLine("Database is empty. Seeding books into SQL...");
            foreach (Book book in ReadBooks())
            {
                repo.AddBook(book);
            }
        }

        // From now on, books are loaded FROM the SQL database.
        List<Book> newbooks = repo.GetAllBooks();

        Console.WriteLine("---- All Books (from SQL database) -----");
        PrintManyBooks(newbooks);

        // Find books whose any field contains the keyword.
        Console.WriteLine("\nEnter a keyword: ");
        string keyword = Console.ReadLine();
        List<Book> found_books = FindBooks(newbooks, searchstring: keyword);
        Console.WriteLine("---- Books Found -----");
        PrintManyBooks(found_books);

        if (!Console.IsInputRedirected)
        {
            Console.ReadKey();
        }
    }

}
