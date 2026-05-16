using OwnedBooksData.BusinessClasses;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OwnedBooksData.DatabaseClasses
{
    public static class FormattedBooksDB
    {
        public static List<FormattedBook> GetFormattedBooks()
        {
            List<FormattedBook> formattedBooks = new List<FormattedBook>();
            List<Book> books = BooksDB.GetBooks();
            List<Author> authors = AuthorsDB.GetAuthors();
            List<Genre> genres = GenresDB.GetGenres();
            List<MediaType> mediaTypes = MediaTypesDB.GetMediaTypes();
            List<Publisher> publishers = PublishersDB.GetPublishers();
            List<Series> series = SeriesDB.GetSeries();
            foreach (Book book in books)
            {
                FormattedBook formattedBook = new FormattedBook();
                formattedBook.BookTitle = book.Title;
                foreach (Author author in authors)
                {
                    if (book.AuthorID == author.AuthorID)
                    {
                        formattedBook.BookAuthor = author.ToText();
                    }
                }
                foreach (Genre genre in genres)
                {
                    if (book.GenreID == genre.GenreID)
                    {
                        formattedBook.BookGenre = genre.GenreName;
                    }
                }
                foreach (MediaType mediaType in mediaTypes)
                {
                    if (book.MediaTypeID == mediaType.MediaTypeID)
                    {
                        formattedBook.BookMediaType = mediaType.MediaTypeName;
                    }
                }
                foreach (Publisher publisher in publishers)
                {
                    if (book.PublisherID == publisher.PublisherID)
                    {
                        formattedBook.BookPublisher = publisher.PublisherName;
                    }
                }                
                if (book.SeriesID != 0)
                {
                    foreach (Series serial in series)
                    {
                        if (book.SeriesID == serial.SeriesID)
                        {
                            formattedBook.BookSeries = serial.SeriesName;
                        }
                    }
                }
                else
                {
                    formattedBook.BookSeries = "";
                }

                formattedBook.BookNumber = book.BookInSeries;
                formattedBooks.Add(formattedBook);
            }
            List<FormattedBook> sortedList = formattedBooks.OrderBy(f => f.BookTitle).ToList();

            return sortedList;
        }        

        public static void AddFormattedBook(FormattedBook formattedBook)
        {
            using (SqlConnection connection = OwnedBooksDB.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string[] names = formattedBook.BookAuthor.Split(' ');
                        string firstName = "";
                        string lastName = "";
                        if (names.Length == 3)
                        {
                            firstName = names[0] + " " + names[1];
                            lastName = names[2];
                        }
                        else
                        {
                            firstName = names[0];
                            lastName = names[1];
                        }
                        string savepoint = "";

                        decimal bookNumber = formattedBook.BookNumber;
                        int publisherIndex = PublishersDB.GetOrCreatePublisher(formattedBook.BookPublisher, connection, transaction);
                        savepoint = "Publisher";
                        transaction.Save(savepoint);
                        int mediaTypeIndex = MediaTypesDB.GetOrCreateMediaType(formattedBook.BookMediaType, connection, transaction);
                        savepoint = "MediaType";
                        transaction.Save(savepoint);
                        int genreIndex = GenresDB.GetOrCreateGenre(formattedBook.BookGenre, connection, transaction);
                        savepoint = "Genre";
                        transaction.Save(savepoint);
                        int authorIndex = AuthorsDB.GetOrCreateAuthor(firstName, lastName, connection, transaction);
                        savepoint = "Author";
                        transaction.Save(savepoint);
                        int seriesIndex = 0;
                        if(formattedBook.BookSeries != "")
                        {
                            seriesIndex = SeriesDB.GetOrCreateSeries(formattedBook.BookSeries, authorIndex, connection, transaction);
                        }
                        
                        savepoint = "Series";
                        transaction.Save(savepoint);

                        Book book = new Book(formattedBook.BookTitle, authorIndex, publisherIndex, genreIndex, seriesIndex, bookNumber, mediaTypeIndex);
                        BooksDB.AddBook(book, connection, transaction);

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    }
                    finally
                    {
                        connection.Close();
                        transaction.Dispose();
                    }
                }                
            }            
        }
    }
}
