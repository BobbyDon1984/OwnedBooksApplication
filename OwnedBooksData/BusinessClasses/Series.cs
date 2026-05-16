using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OwnedBooksData.BusinessClasses
{
    public class Series
    {
        private int seriesID;
        private string seriesName;
        private int authorID;

        public int SeriesID { get => seriesID; set => seriesID = value; }
        public string SeriesName { get => seriesName; set => seriesName = value; }
        public int AuthorID { get => authorID; set => authorID = value; }

        public Series() { }

        public Series(int  seriesID, string seriesName, int authorID)
        {
            SeriesID = seriesID;
            SeriesName = seriesName;
            AuthorID = authorID;
        }

        public Series(string seriesName, int authorID)
        {
            SeriesName = seriesName;
            AuthorID = authorID;
        }
    }
}
