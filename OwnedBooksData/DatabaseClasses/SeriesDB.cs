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
    public static class SeriesDB
    {
        public static List<Series> GetSeries()
        {
            List<Series> serials = new List<Series>();
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string selectStatement = "SELECT SeriesID, SeriesName, AuthorID FROM Series";
            SqlCommand selectCommand = new SqlCommand(selectStatement, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = selectCommand.ExecuteReader();
                while (reader.Read())
                {
                    Series serial = new Series
                    {
                        SeriesID = (int)reader["SeriesID"],
                        SeriesName = reader["SeriesName"].ToString(),
                        AuthorID = (int)reader["AuthorID"]                        
                    };
                    serials.Add(serial);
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
            return serials;
        }

        public static void AddSeries(Series serial)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string insertStatement = "INSERT INTO Series (SeriesName, AuthorID) " +
                "VALUES (@SeriesName, @AuthorID)";
            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@SeriesName", serial.SeriesName);
            insertCommand.Parameters.AddWithValue("@AuthorID", serial.AuthorID);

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

        public static int GetOrCreateSeries(string seriesName, int authorID, SqlConnection connection, SqlTransaction transaction)
        {
            string select = "SELECT SeriesID FROM Series WHERE SeriesName = @SeriesName";
            using (SqlCommand command = new SqlCommand(select, connection, transaction))
            {
                command.Parameters.AddWithValue("@SeriesName", seriesName);

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }                            
            }

            string insert = "INSERT INTO Series (SeriesName, AuthorID) VALUES (@SeriesName, @AuthorID); SELECT SCOPE_IDENTITY();";
            using (SqlCommand insertcommand = new SqlCommand(insert, connection, transaction))
            {
                insertcommand.Parameters.AddWithValue("@SeriesName", seriesName);
                insertcommand.Parameters.AddWithValue("@AuthorID", authorID);

                return Convert.ToInt32(insertcommand.ExecuteScalar());
            }
        }

        public static void RemoveSeries(Series serial)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string deleteStatement =
                "DELETE FROM Series " +
                "WHERE SeriesID = @SeriesID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@SeriesID", serial.SeriesID);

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

        public static bool IsPresentSeries(Series newSeries)
        {
            List<Series> serials = SeriesDB.GetSeries();
            foreach (Series serial in serials)
            {
                if ((newSeries.SeriesName.Equals(serial.SeriesName)) && (newSeries.AuthorID.Equals(serial.AuthorID)))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
