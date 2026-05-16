using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OwnedBooksData.BusinessClasses
{
    public class Publisher
    {
        private int publisherID;
        private string publisherName;
        
        public int PublisherID { get => publisherID; set => publisherID = value; }
        public string PublisherName { get => publisherName; set => publisherName = value; }

        public Publisher () { }

        public Publisher(int publisherID, string publisherName)
        {
            PublisherID = publisherID;
            PublisherName = publisherName;
        }

        public Publisher(string publisherName)
        {
            PublisherName = publisherName;
        }
    }
}
