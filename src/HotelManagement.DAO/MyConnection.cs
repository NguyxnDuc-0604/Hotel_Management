using Microsoft.Data.SqlClient;
using System;

namespace HotelManagement.DAO
{
    public static class MyConnection
    {
        private static readonly string _connectionString =
            "Server=localhost;Database=HotelManagement;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using SqlConnection conn = CreateConnection();
                conn.Open();
                message = "Kết nối database HotelManagement thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = "Lỗi kết nối database: " + ex.Message;
                return false;
            }
        }
    }
}
