using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

// Handles all communication with the SQL Server (LocalDB) Library database.
public class BookRepository
{
    private readonly string _connectionString;

    public BookRepository()
    {
        // Reads the "LibraryDb" entry from App.config.
        _connectionString = ConfigurationManager.ConnectionStrings["LibraryDb"].ConnectionString;
    }

    // Returns how many books are currently stored, so we only seed once.
    public int CountBooks()
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Books;", conn))
        {
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }

    // Inserts one book and its authors. Sets book.Id to the new database id.
    public void AddBook(Book book)
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            conn.Open();
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                // Insert the book and get back its generated Id.
                int newId;
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO dbo.Books (Title, Publisher, PublicationYear) " +
                    "OUTPUT INSERTED.Id VALUES (@title, @publisher, @year);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@title", (object)book.Title ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@publisher", (object)book.Publisher ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@year", book.PublicationYear);
                    newId = (int)cmd.ExecuteScalar();
                }

                // Insert each author linked to that book.
                foreach (string author in book.Authors)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO dbo.Authors (BookId, Name) VALUES (@bookId, @name);", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@bookId", newId);
                        cmd.Parameters.AddWithValue("@name", author);
                        cmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                book.Id = newId;
            }
        }
    }

    // Loads every book (with its authors) from the database.
    public List<Book> GetAllBooks()
    {
        // Use a dictionary so we can attach multiple author rows to the same book.
        Dictionary<int, Book> byId = new Dictionary<int, Book>();
        List<Book> ordered = new List<Book>();

        const string sql =
            "SELECT b.Id, b.Title, b.Publisher, b.PublicationYear, a.Name " +
            "FROM dbo.Books b " +
            "LEFT JOIN dbo.Authors a ON a.BookId = b.Id " +
            "ORDER BY b.Id;";

        using (SqlConnection conn = new SqlConnection(_connectionString))
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            conn.Open();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    Book book;
                    if (!byId.TryGetValue(id, out book))
                    {
                        book = new Book
                        {
                            Id = id,
                            Title = reader.IsDBNull(1) ? null : reader.GetString(1),
                            Publisher = reader.IsDBNull(2) ? null : reader.GetString(2),
                            PublicationYear = reader.IsDBNull(3) ? 0 : reader.GetInt32(3)
                        };
                        byId[id] = book;
                        ordered.Add(book);
                    }

                    if (!reader.IsDBNull(4))
                    {
                        book.Authors.Add(reader.GetString(4));
                    }
                }
            }
        }

        return ordered;
    }
}
