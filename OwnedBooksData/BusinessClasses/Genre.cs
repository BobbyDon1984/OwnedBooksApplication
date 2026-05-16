using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OwnedBooksData.BusinessClasses
{
    public class Genre
    {
        private int genreID;
        private string genreName;
        
        public int GenreID { get => genreID; set => genreID = value; }
        public string GenreName { get => genreName; set => genreName = value; }

        public Genre() { }

        public Genre(int genreID, string genreName)
        {
            GenreID = genreID;
            GenreName = genreName;
        }

        public Genre(string genreName) 
        { 
            GenreName = genreName; 
        }
    }
}
