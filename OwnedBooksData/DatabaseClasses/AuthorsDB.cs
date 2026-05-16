using OwnedBooksData.BusinessClasses;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OwnedBooksData.DatabaseClasses
{
    public static class AuthorsDB
    {
        public static List<Author> GetAuthors()
        {
            List<Author> authors = new List<Author>();
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string selectStatement = "SELECT AuthorID, FirstName, LastName FROM Authors";
            SqlCommand selectCommand = new SqlCommand(selectStatement, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = selectCommand.ExecuteReader();
                while (reader.Read())
                {
                    Author author = new Author
                    {
                        AuthorID = (int)reader["AuthorID"],
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString()
                    };
                    authors.Add(author);
                }
                reader.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
            finally
            {
                connection.Close();
            }
            return authors;
        }

        public static void AddAuthor(Author author)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string insertStatement = "INSERT INTO Authors (FirstName, LastName) " +
                "VALUES (@FirstName, @LastName)";
            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);            
            insertCommand.Parameters.AddWithValue("@FirstName", author.FirstName);
            insertCommand.Parameters.AddWithValue("@LastName", author.LastName);
            try
            {
                connection.Open();
                insertCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
            finally
            {
                connection.Close();
            }
        }

        public static int GetOrCreateAuthor(string authorFirstName, string authorLastName, SqlConnection connection, SqlTransaction transaction)
        {
            string select = "SELECT AuthorID FROM Authors WHERE FirstName = @FirstName AND LastName = @LastName";
            using (SqlCommand command = new SqlCommand(select, connection, transaction))
            {
                command.Parameters.AddWithValue("@FirstName", authorFirstName);
                command.Parameters.AddWithValue("@LastName", authorLastName);

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }                                
            }

            string insert = "INSERT INTO Authors (FirstName, LastName) VALUES (@FirstName, @LastName); SELECT SCOPE_IDENTITY();";
            using (SqlCommand insertcommand = new SqlCommand(insert, connection, transaction))
            {
                insertcommand.Parameters.AddWithValue("@FirstName", authorFirstName);
                insertcommand.Parameters.AddWithValue("@LastName", authorLastName);

                return Convert.ToInt32(insertcommand.ExecuteScalar());
            }
        }

        public static void RemoveAuthor(Author author)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string deleteStatement =
                "DELETE FROM Authors " +
                "WHERE AuthorID = @AuthorID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@AuthorID", author.AuthorID);

            try
            {
                connection.Open();
                deleteCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
            finally
            {
                connection.Close();
            }
        }

        public static bool IsPresentAuthor(Author newAuthor)
        {
            List<Author> authors = GetAuthors();
            foreach(Author author in  authors)
            {
                if (author.FirstName.Equals(newAuthor.FirstName) && author.LastName.Equals(newAuthor.LastName))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
