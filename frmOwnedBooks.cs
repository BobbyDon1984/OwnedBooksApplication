using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OwnedBooksData;
using OwnedBooksData.BusinessClasses;
using OwnedBooksData.DatabaseClasses;
using ValidationLibrary;




namespace OwnedBooks
{
    public partial class frmOwnedBooks : Form
    {
        public frmOwnedBooks()
        {
            InitializeComponent();
        }

        private void frmOwnedBooks_Load(object sender, EventArgs e)
        {
            FillDataGrid();
        }
       

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpDateBookTotal(int number)
        {
            lblTotalBooks.Text = "Number of Books: " + number;
        }

        private void FillDataGrid()
        {
            dgvBooks.Rows.Clear();
            
            try
            {
                List<FormattedBook> formattedBooks = FormattedBooksDB.GetFormattedBooks();
                if (formattedBooks.Count > 0)
                {
                    foreach (FormattedBook book in formattedBooks)
                    {
                        dgvBooks.Rows.Add(
                            book.BookTitle,
                            book.BookAuthor,
                            book.BookPublisher,
                            book.BookGenre,
                            book.BookMediaType,
                            book.BookSeries,
                            book.BookNumber.ToString("0.##")
                        );                        
                    }
                    UpDateBookTotal(formattedBooks.Count);
                }                
                else
                {
                    MessageBox.Show("There are currently no books in database.", "No Books Found");
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
            
        }

        private List<FormattedBook> GetFilteredList(string filterType, string filterDetails)
        {
            List<FormattedBook> formattedBooks = FormattedBooksDB.GetFormattedBooks();
            List<FormattedBook> filteredlist = new List<FormattedBook>();
            foreach (FormattedBook book in formattedBooks)
            {
                if (filterType.Equals("Author"))
                {
                    if (filterDetails.Equals(book.BookAuthor))
                    {
                        filteredlist.Add(book);
                    }
                }
                else if (filterType.Equals("Publisher"))
                {
                    if (filterDetails.Equals(book.BookPublisher))
                    {
                        filteredlist.Add(book);
                    }
                }
                else if (filterType.Equals("Genre"))
                {
                    if (filterDetails.Equals(book.BookGenre))
                    {
                        filteredlist.Add(book);
                    }
                }
                else if (filterType.Equals("Series"))
                {
                    if (filterDetails.Equals(book.BookSeries))
                    {
                        filteredlist.Add(book);                        
                    }
                }
                else if (filterType.Equals("Media Type"))
                {
                    if (filterDetails.Equals(book.BookMediaType))
                    {
                        filteredlist.Add(book);
                    }
                }
            }
            List<FormattedBook> sortedList = new List<FormattedBook>();
            if (filterType == "Series")
            {
                sortedList = filteredlist.OrderBy(f => f.BookNumber).ToList();
            }
            else if (filterType == "Author")
            {
                sortedList = filteredlist.OrderBy(f => f.BookSeries).ThenBy(f => f.BookNumber).ToList();
            }
            else
            {
                sortedList = filteredlist.OrderBy(f => f.BookTitle).ToList();
            }
            UpDateBookTotal(sortedList.Count);
            return sortedList;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddBook frmAddBook = new frmAddBook();
            var result = frmAddBook.ShowDialog();
            if (result == DialogResult.Yes)
            {
                FillDataGrid();
            }
        }

        private void cboFIlterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cboFilterType.Text == "Author")
            {
                cboFilterDetails.DataSource = null;
                cboFilterDetails.Items.Clear();
                List<Author> authors = AuthorsDB.GetAuthors().OrderBy(s => s.LastName).ToList();                
                foreach (Author author in authors)
                {
                    cboFilterDetails.Items.Add(author.ToText());
                }
                cboFilterDetails.SelectedIndex = 0;
            }
            else if (cboFilterType.Text == "Publisher")
            {
                cboFilterDetails.DataSource = null; 
                cboFilterDetails.Items.Clear();
                cboFilterDetails.DataSource = PublishersDB.GetPublishers().OrderBy(s => s.PublisherName).ToList();
                cboFilterDetails.DisplayMember = "PublisherName";
            }
            else if (cboFilterType.Text == "Genre")
            {
                cboFilterDetails.DataSource = null; 
                cboFilterDetails.Items.Clear();
                cboFilterDetails.DataSource = GenresDB.GetGenres().OrderBy(s => s.GenreName).ToList();
                cboFilterDetails.DisplayMember = "GenreName";
            }
            else if (cboFilterType.Text == "Series")
            {
                cboFilterDetails.DataSource = null;
                cboFilterDetails.Items.Clear();
                cboFilterDetails.DataSource = SeriesDB.GetSeries().OrderBy(s => s.SeriesName).ToList();
                cboFilterDetails.DisplayMember = "SeriesName";
            }
            else if (cboFilterType.Text == "Media Type")
            {
                cboFilterDetails.DataSource = null;
                cboFilterDetails.Items.Clear();
                cboFilterDetails.DataSource = MediaTypesDB.GetMediaTypes().OrderBy(s => s.MediaTypeName).ToList();
                cboFilterDetails.DisplayMember = "MediaTypeName";
            }
            else
            {
                cboFilterDetails.DataSource = null;
                cboFilterDetails.Items.Clear();
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            FillDataGrid();
            cboFilterType.SelectedIndex = -1;
            cboFilterDetails.SelectedIndex = -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is still under constructions.", "Feature Under Construction");
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            dgvBooks.Rows.Clear();
            if (Validator.IsPresent(cboFilterType) && Validator.IsPresent(cboFilterDetails)) 
            {
                List<FormattedBook> books = GetFilteredList(cboFilterType.Text, cboFilterDetails.Text);
                foreach (FormattedBook book in books)
                {
                    dgvBooks.Rows.Add(
                            book.BookTitle,
                            book.BookAuthor,
                            book.BookPublisher,
                            book.BookGenre,
                            book.BookMediaType,
                            book.BookSeries,
                            book.BookNumber.ToString("0.##")
                    );                    
                }                
            }
        }
    }
}
