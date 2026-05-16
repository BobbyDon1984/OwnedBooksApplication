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
    public static class PublishersDB
    {
        public static List<Publisher> GetPublishers()
        {
            List<Publisher> publishers = new List<Publisher>();
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string selectStatement = "SELECT PublisherID, PublisherName FROM Publishers";
            SqlCommand selectCommand = new SqlCommand(selectStatement, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = selectCommand.ExecuteReader();
                while (reader.Read())
                {
                    Publisher publisher = new Publisher
                    {
                        PublisherID = (int)reader["PublisherID"],
                        PublisherName = reader["PublisherName"].ToString(),
                    };
                    publishers.Add(publisher);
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
            return publishers;
        }

        public static int GetOrCreatePublisher(string publisherName, SqlConnection connection, SqlTransaction transaction)
        {
            string select = "SELECT PublisherID FROM Publishers WHERE PublisherName = @PublisherName";
            using (SqlCommand command = new SqlCommand(select, connection, transaction))
            {
                command.Parameters.AddWithValue("@PublisherName", publisherName);


                object result = command.ExecuteScalar();

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
            }
            

            string insert = "INSERT INTO Publishers (PublisherName) VALUES (@PublisherName); SELECT SCOPE_IDENTITY();";
            using (SqlCommand insertcommand = new SqlCommand(insert, connection, transaction))
            {
                insertcommand.Parameters.AddWithValue("@PublisherName", publisherName);

                return Convert.ToInt32(insertcommand.ExecuteScalar());
            }
        }

        public static void AddPublisher(Publisher publisher)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string insertStatement = "INSERT INTO Publishers (PublisherName) " +
                "VALUES (@PublisherName)";
            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@PublisherName", publisher.PublisherName);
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

        public static void RemovePublisher(Publisher publisher)
        {
            SqlConnection connection = OwnedBooksDB.GetConnection();
            string deleteStatement =
                "DELETE FROM Publishers " +
                "WHERE PublisherID = @PublisherID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@PublisherID", publisher.PublisherID);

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

        public static bool IsPresentPubisher(Publisher newPublisher)
        {
            List<Publisher> publishers = PublishersDB.GetPublishers();
            foreach (Publisher publisher in publishers)
            {
                if (newPublisher.PublisherName.Equals(publisher.PublisherName))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
