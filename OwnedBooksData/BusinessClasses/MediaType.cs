using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OwnedBooksData.BusinessClasses
{
    public class MediaType
    {
        private int mediaTypeID;
        private string mediaTypeName;
        
        public int MediaTypeID { get => mediaTypeID; set => mediaTypeID = value; }
        public string MediaTypeName { get => mediaTypeName; set => mediaTypeName = value; }

        public MediaType() { }

        public MediaType(int mediaTypeID, string mediaTypeName)
        {
            MediaTypeID = mediaTypeID;
            MediaTypeName = mediaTypeName;
        }

        public MediaType(string mediaTypeName)
        {
            MediaTypeName = mediaTypeName;
        }
    }
}
