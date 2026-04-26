using Microsoft.Data.Sqlite;
using System;

namespace StudentManagementSystem.Database
{
    public class DbContext
    {
        private readonly string connectionString =
            "Data Source=student.db";

        public SqliteConnection GetConnection()
        {
            try
            {
                return new SqliteConnection(connectionString);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database Connection Error: " + ex.Message);
                throw;
            }
        }
    }
}