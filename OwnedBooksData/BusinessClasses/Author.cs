using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OwnedBooksData.BusinessClasses
{
    public class Author
    {
        private int authorID;
        private string firstName;
        private string lastName;
        public int AuthorID { get => authorID; set => authorID = value; }
        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }

        public Author() { }
        
        public Author(int authorID, string firstName, string lastName)
        {
            AuthorID = authorID;
            FirstName = firstName;
            LastName = lastName;
        }

        public Author(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public string ToText()
        {
            return this.FirstName + " " + this.LastName;
        }
    }
}
