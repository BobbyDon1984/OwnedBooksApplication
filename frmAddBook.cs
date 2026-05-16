using OwnedBooksData.BusinessClasses;
using OwnedBooksData.DatabaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ValidationLibrary;


namespace OwnedBooks
{
    public partial class frmAddBook : Form
    {
        public frmAddBook()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Validator.IsPresent(txtTitle)) return;
            if (!Validator.IsPresent(cboFirstName)) return;
            if (!Validator.IsPresent(cboLastName)) return;
            if (!Validator.IsPresent(cboMediaType)) return;
            if (!Validator.IsPresent(cboGenre)) return;
            if (!Validator.IsPresent(cboPublisher)) return;

            try
            {
                string title = txtTitle.Text;
                string mediaType =cboMediaType.Text;
                string genre = cboGenre.Text;
                string publisher = cboPublisher.Text;
                string authorFull = cboFirstName.Text.ToString() + " " + cboLastName.Text.ToString();
                string seriesName = "";
                decimal bookNumber = 0;
                if (cboSeriesName.Text != "")
                {
                    seriesName = cboSeriesName.Text;
                }
                if (txtBookNumber.Text != "")
                {
                    bookNumber = Convert.ToDecimal(txtBookNumber.Text);
                }               
                FormattedBook newBook = new FormattedBook(title, authorFull, 
                    genre, mediaType, publisher, seriesName, bookNumber);                
                FormattedBooksDB.AddFormattedBook(newBook);
                this.DialogResult = DialogResult.Yes;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
            
        }

        private void frmAddBook_Load(object sender, EventArgs e)
        {
            List<Author> authorsByFirstName = AuthorsDB.GetAuthors().OrderBy(s => s.FirstName).ToList();
            List<Author> authorsByLastName = AuthorsDB.GetAuthors().OrderBy(s => s.LastName).ToList();
            List<Publisher> publishers = PublishersDB.GetPublishers().OrderBy(s => s.PublisherName).ToList();
            List<Genre> genres = GenresDB.GetGenres().OrderBy(s => s.GenreName).ToList();
            List<MediaType> mediaTypes = MediaTypesDB.GetMediaTypes().OrderBy(s => s.MediaTypeName).ToList();
            List<Series> series = SeriesDB.GetSeries().OrderBy(s => s.SeriesName).ToList();

            foreach (Author author in authorsByFirstName)
            {
                cboFirstName.Items.Add(author.FirstName);
            }

            foreach (Author author in authorsByLastName)
            {
                cboLastName.Items.Add(author.LastName);
            }
            foreach (Publisher publisher in publishers)
            {
                cboPublisher.Items.Add(publisher.PublisherName);
            }
            foreach (Genre genre in genres)
            {
                cboGenre.Items.Add(genre.GenreName);
            }
            foreach (MediaType mediatype in mediaTypes)
            {
                cboMediaType.Items.Add(mediatype.MediaTypeName);
            }
            foreach (Series serial in series)
            {
                cboSeriesName.Items.Add(serial.SeriesName);
            }
        }

        
    }
}
