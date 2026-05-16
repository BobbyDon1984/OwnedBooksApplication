using OwnedBooksData.BusinessClasses;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OwnedBooksData.DatabaseClasses
{
    public static class GenresDB
    {
        public static List<Genre> GetGenres()
        {
            List<Genre> authors = new List<Genre>();
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string selectStatement = "SELECT GenreID, GenreName FROM Genres";
            SqlCommand selectCommand = new SqlCommand(selectStatement, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = selectCommand.ExecuteReader();
                while (reader.Read())
                {
                    Genre genre = new Genre
                    {
                        GenreID = (int)reader["GenreID"],
                        GenreName = reader["GenreName"].ToString()
                    };
                    authors.Add(genre);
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

        public static void AddGenre(Genre genre)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string insertStatement = "INSERT INTO Genres (GenreName) " +
                "VALUES (@GenreName)";
            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@GenreName", genre.GenreName);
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

        public static int GetOrCreateGenre(string genreName, SqlConnection connection, SqlTransaction transaction)
        {
            string select = "SELECT GenreID FROM Genres WHERE GenreName = @GenreName";
            using (SqlCommand command = new SqlCommand(select, connection, transaction))
            {
                command.Parameters.AddWithValue("@GenreName", genreName);


                object result = command.ExecuteScalar();

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }                                
            }

            string insert = "INSERT INTO Genres (GenreName) VALUES (@GenreName); SELECT SCOPE_IDENTITY();";
            using (SqlCommand insertcommand = new SqlCommand(insert, connection, transaction))
            {
                insertcommand.Parameters.AddWithValue("@GenreName", genreName);

                return Convert.ToInt32(insertcommand.ExecuteScalar());
            }
        }

        public static void RemoveGenre(Genre genre)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string deleteStatement =
                "DELETE FROM Genres " +
                "WHERE GenreID = @GenreID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@GenreID", genre.GenreID);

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

        public static bool IsPresentGenre(Genre newGenre)
        {
            List<Genre> genres = GenresDB.GetGenres();
            foreach (Genre genre in  genres)
            {
                if (newGenre.GenreName.Equals(genre.GenreName))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
