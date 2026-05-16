using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OwnedBooksData.BusinessClasses
{
    public class Book
    {

        private int bookID;
        private string title;
        private int authorID;
        private int publisherID;
        private int genreID;
        private int seriesID;
        private decimal bookInSeries;
        private int mediaTypeID;
        
        public int BookID { get => bookID; set => bookID = value; }
        public string Title { get => title; set => title = value; }
        public int AuthorID { get => authorID; set => authorID = value; }
        public int PublisherID { get => publisherID; set => publisherID = value; }
        public int GenreID { get => genreID; set => genreID = value; }
        public int SeriesID { get => seriesID; set => seriesID = (int)value; }
        public decimal BookInSeries { get => bookInSeries; set => bookInSeries = (decimal)value; }
        public int MediaTypeID { get => mediaTypeID; set => mediaTypeID = value; }

        public Book() { }

        public Book(string title, int authorID, int publisherID, int genreID, int seriesID, decimal bookInSeries, int mediaTypeID)
        {

            Title = title;
            AuthorID = authorID;
            PublisherID = publisherID;
            GenreID = genreID;
            if (seriesID != 0)
            {
                SeriesID = seriesID;
                BookInSeries = bookInSeries;
            }
            MediaTypeID = mediaTypeID;
        }
    }    
}
