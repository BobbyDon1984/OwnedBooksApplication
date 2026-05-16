using OwnedBooksData.BusinessClasses;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OwnedBooksData.DatabaseClasses
{
    public static class BooksDB
    {
        public static List<Book> GetBooks()
        {
            List<Book> books = new List<Book>();
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string selectStatement = "SELECT BookID, Title, AuthorID, PublisherID, GenreID, SeriesID, BookInSeries, MediaTypeID FROM Books";
            SqlCommand selectCommand = new SqlCommand(selectStatement, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = selectCommand.ExecuteReader();
                while (reader.Read())
                {
                    Book book = new Book
                    {
                        BookID = (int)reader["BookID"],
                        Title = (string)reader["Title"],
                        AuthorID = (int)reader["AuthorID"],
                        PublisherID = (int)reader["PublisherID"],
                        GenreID = (int)reader["GenreID"],
                        MediaTypeID = (int)reader["MediaTypeID"]
                    };
                    if (reader["SeriesID"].ToString().Equals(""))
                    {
                        book.SeriesID = 0;
                        book.BookInSeries = 0;
                    }
                    else
                    {
                        book.SeriesID = (int)reader["SeriesID"];
                        book.BookInSeries = (decimal)reader["BookInSeries"];
                    }                        

                    books.Add(book);
                }
                reader.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
            finally
            {
                connection.Close();
            }
            return books;
        }

        public static void AddBook(Book book, SqlConnection connection, SqlTransaction transaction)
        {
            string insertStatement = "INSERT INTO Books (Title, AuthorID, PublisherID, GenreID, SeriesID, BookInSeries, MediaTypeID) " +
            "VALUES (@Title, @AuthorID, @PublisherID, @GenreID, @SeriesID, @BookInSeries, @MediaTypeID)";
            using (SqlCommand insertCommand = new SqlCommand(insertStatement, connection, transaction))
            {
                insertCommand.Parameters.AddWithValue("@Title", book.Title);
                insertCommand.Parameters.AddWithValue("@AuthorID", book.AuthorID);
                insertCommand.Parameters.AddWithValue("@PublisherID", book.PublisherID);
                insertCommand.Parameters.AddWithValue("@GenreID", book.GenreID);
                if(book.SeriesID == 0)
                {
                    insertCommand.Parameters.AddWithValue("@SeriesID", DBNull.Value);
                }
                else
                {
                    insertCommand.Parameters.AddWithValue("@SeriesID", book.SeriesID);
                }
                if(book.BookInSeries == 0)
                {
                    insertCommand.Parameters.AddWithValue("@BookInSeries", DBNull.Value);
                }
                else
                {
                    insertCommand.Parameters.AddWithValue("@BookInSeries", book.BookInSeries);
                }
                insertCommand.Parameters.AddWithValue("@MediaTypeID", book.MediaTypeID);
                
                insertCommand.ExecuteNonQuery();
            }
        }

        public static void RemoveBook(Book book)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string deleteStatement =
                "DELETE FROM Books " +
                "WHERE BookID = @BookID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@BookID", book.BookID);

            try
            {
                connection.Open();
                deleteCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
