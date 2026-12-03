using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class ThamSoDAO
    {
        public List<ThamSoDto> GetAll()
        {
            var list = new List<ThamSoDto>();
            const string query = "SELECT TenThamSo, GiaTri, MoTa FROM ThamSo ORDER BY TenThamSo";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ThamSoDto
                {
                    TenThamSo = r.GetString(0),
                    GiaTri = r.GetDecimal(1),
                    MoTa = r.IsDBNull(2) ? null : r.GetString(2)
                });
            }
            return list;
        }

        public void UpdateGiaTri(string tenThamSo, decimal giaTri)
        {
            const string query = "UPDATE ThamSo SET GiaTri = @GiaTri WHERE TenThamSo = @TenThamSo";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@GiaTri", giaTri);
            cmd.Parameters.AddWithValue("@TenThamSo", tenThamSo);
            cmd.ExecuteNonQuery();
        }
    }
}
