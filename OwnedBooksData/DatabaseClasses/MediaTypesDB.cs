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
    public static class MediaTypesDB
    {
        public static List<MediaType> GetMediaTypes()
        {
            List<MediaType> mediaTypes = new List<MediaType>();
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string selectStatement = "SELECT MediaTypeID, MediaTypeName FROM MediaTypes";
            SqlCommand selectCommand = new SqlCommand(selectStatement, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = selectCommand.ExecuteReader();
                while (reader.Read())
                {
                    MediaType mediaType = new MediaType
                    {
                        MediaTypeID = (int)reader["MediaTypeID"],
                        MediaTypeName = reader["MediaTypeName"].ToString(),                        
                    };
                    mediaTypes.Add(mediaType);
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
            return mediaTypes;
        }

        public static void AddMediaType(MediaType mediaType)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string insertStatement = "INSERT INTO MediaTypes (MediaTypeName) " +
                "VALUES (@MediaTypeName)";
            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@MediaTypeName", mediaType.MediaTypeName);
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

        public static int GetOrCreateMediaType(string mediaTypeName, SqlConnection connection, SqlTransaction transaction)
        {
            string select = "SELECT MediaTypeID FROM MediaTypes WHERE MediaTypeName = @MediaTypeName";
            using (SqlCommand command = new SqlCommand(select, connection, transaction))
            {
                command.Parameters.AddWithValue("@MediaTypeName", mediaTypeName);


                object result = command.ExecuteScalar();

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }                                
            }

            string insert = "INSERT INTO MediaTypes (MediaTypeName) VALUES (@MediaTypeName); SELECT SCOPE_IDENTITY();";
            using (SqlCommand insertcommand = new SqlCommand(insert, connection, transaction))
            {
                insertcommand.Parameters.AddWithValue("@MediaTypeName", mediaTypeName);

                return Convert.ToInt32(insertcommand.ExecuteScalar());
            }
        }

        public static void RemoveMediaType(MediaType mediaType)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string deleteStatement =
                "DELETE FROM MediaTypes " +
                "WHERE MediaTypeID = @MediaTypeID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@MediaTypeID", mediaType.MediaTypeID);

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

        public static bool IsPresentMediaType(MediaType newMediaType)
        {
            List<MediaType> mediaTypes = MediaTypesDB.GetMediaTypes();
            foreach (MediaType mediaType in mediaTypes)
            {
                if (newMediaType.MediaTypeName.Equals(mediaType.MediaTypeName))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
