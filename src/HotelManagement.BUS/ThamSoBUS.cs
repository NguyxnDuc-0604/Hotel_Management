using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class ThamSoBUS
    {
        private readonly ThamSoDAO _dao = new();
        private static List<ThamSoDto> _ds = new();

        public void LoadData() => _ds = _dao.GetAll();
        public List<ThamSoDto> GetAll() => _ds;

        public static decimal GetValue(string ten, decimal macDinh = 0)
        {
            var ts = _ds.FirstOrDefault(x => x.TenThamSo == ten);
            return ts?.GiaTri ?? macDinh;
        }

        public string Update(string ten, decimal giaTri)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.ADMIN) is string authErr)
                return authErr;

            if (string.IsNullOrWhiteSpace(ten)) return "Hãy chọn một tham số.";
            if (giaTri < 0) return "Giá trị không được âm.";
            if (ten == "TY_LE_VAT" && giaTri > 100) return "Thuế VAT không được vượt quá 100%.";

            _dao.UpdateGiaTri(ten, giaTri);

            var cu = _ds.FirstOrDefault(x => x.TenThamSo == ten);
            if (cu != null) cu.GiaTri = giaTri;
            return "";
        }
    }
}
