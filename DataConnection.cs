using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace ASM_template
{
    internal class DataConnection
    {
        private static string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;" +
                                          "Initial Catalog=Glocery;" +
                                          "Integrated Security=True;" +
                                          "Encrypt=True;" +
                                          "Trust Server Certificate=True";

        public static SqlConnection? GetConnection()
        {
            SqlConnection? connection = null;
            try
            {
                connection = new SqlConnection(_connectionString);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Error while connecting to the database",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            return connection;
        }
    }
}
