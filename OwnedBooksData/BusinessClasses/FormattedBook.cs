using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OwnedBooksData.BusinessClasses
{
    public class FormattedBook
    {
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string BookGenre { get; set; }
        public string BookMediaType { get; set; }
        public string BookPublisher { get; set; }
        public string BookSeries { get; set; }
        public decimal BookNumber { get; set; }

        public FormattedBook() { }

        public FormattedBook(string bookTitle, string bookAuthor, string bookGenre, string bookMediaType, string bookPublisher, string bookSeries, decimal bookNumber)
        {
            BookTitle = bookTitle;
            BookAuthor = bookAuthor;
            BookGenre = bookGenre;
            BookMediaType = bookMediaType;
            BookPublisher = bookPublisher;
            BookSeries = bookSeries;
            BookNumber = bookNumber;
        }
    }
}
