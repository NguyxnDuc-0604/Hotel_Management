using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class DichVuBUS
    {
        private readonly DichVuDAO _dao = new();
        private List<DichVuDto> _ds = new();

        public void LoadData() => _ds = _dao.GetAll();
        public List<DichVuDto> GetAll() => _ds.ToList();

        public List<DichVuDto> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _ds.ToList();
            string k = keyword.Trim().ToLower();
            return _ds.Where(x =>
                x.MaDV.ToString().Contains(k) ||
                x.TenDV.ToLower().Contains(k) ||
                x.LoaiDV.ToLower().Contains(k) ||
                x.DonViTinh.ToLower().Contains(k)).ToList();
        }

        private string Validate(DichVuDto dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV)) return "Tên dịch vụ không được để trống.";
            if (string.IsNullOrWhiteSpace(dv.DonViTinh)) return "Đơn vị tính không được để trống.";
            if (dv.DonGia < 0) return "Đơn giá không được âm.";
            if (_ds.Any(x => x.MaDV != dv.MaDV &&
                x.TenDV.Equals(dv.TenDV.Trim(), StringComparison.OrdinalIgnoreCase)))
                return "Tên dịch vụ đã tồn tại.";
            return "";
        }

        public string ValidateForAdd(DichVuDto dv)
        {
            dv.TenDV = (dv.TenDV ?? "").Trim();
            dv.DonViTinh = (dv.DonViTinh ?? "").Trim();
            dv.LoaiDV = string.IsNullOrWhiteSpace(dv.LoaiDV) ? "DICH_VU" : dv.LoaiDV.Trim();
            if (dv.LoaiDV is not ("DICH_VU" or "MINIBAR"))
                return "Phân loại phải là DICH_VU hoặc MINIBAR.";
            return Validate(dv);
        }

        public string Add(DichVuDto dv)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            string err = ValidateForAdd(dv);
            if (err != "") return err;

            dv.MaDV = _dao.Insert(dv);
            dv.TrangThai = "DANG_KINH_DOANH";
            dv.NgayTao = DateTime.Now;
            _ds.Add(dv);
            return "";
        }

        public string Update(DichVuDto dv)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            dv.TenDV = dv.TenDV.Trim();
            dv.DonViTinh = dv.DonViTinh.Trim();
            string err = Validate(dv);
            if (err != "") return err;

            var cu = _ds.FirstOrDefault(x => x.MaDV == dv.MaDV);
            if (cu == null) return "Không tìm thấy dịch vụ.";

            _dao.Update(dv);
            cu.TenDV = dv.TenDV;
            cu.LoaiDV = dv.LoaiDV;
            cu.DonViTinh = dv.DonViTinh;
            cu.DonGia = dv.DonGia;
            cu.NgayCapNhat = DateTime.Now;
            return "";
        }

        public string ChangeStatus(int id, string current, string next)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (!_dao.ChangeStatus(id, current, next))
                return "Trạng thái đã thay đổi. Vui lòng chọn lại.";

            var cu = _ds.FirstOrDefault(x => x.MaDV == id);
            if (cu != null)
            {
                cu.TrangThai = next;
                cu.NgayCapNhat = DateTime.Now;
            }
            return "";
        }

        public string Delete(int id)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (_dao.HasReferences(id))
                return "Dịch vụ đã phát sinh hóa đơn, không thể xóa. Hãy ngừng kinh doanh.";

            _dao.Delete(id);
            _ds.RemoveAll(x => x.MaDV == id);
            return "";
        }
    }
}
