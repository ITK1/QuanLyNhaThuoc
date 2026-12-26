using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace QuanLyNhaThuoc.DAL
{
    public static class DatabaseHelper
    {
        private static string _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                    _connectionString = ConfigurationManager.ConnectionStrings["NhaThuocDB"].ConnectionString;
                return _connectionString;
            }
            set { _connectionString = value; }
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
