using DAL;
using DTO;

namespace BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL dal = new();

        public void TaoCSDL() => dal.TaoCSDL();

        public List<NhanVienDTO> LayDanhSach() => dal.LayDanhSach();

        // Trả về chuỗi rỗng nếu thành công, ngược lại là thông báo lỗi
        public string Them(NhanVienDTO nv)
        {
            string loi = KiemTra(nv);
            if (loi != "") return loi;
            if (dal.TimTheoMa(nv.MSNV) != null) return "MSNV đã tồn tại!";
            dal.Them(nv);
            return "";
        }

        public string Sua(string msnvCu, NhanVienDTO nv)
        {
            string loi = KiemTra(nv);
            if (loi != "") return loi;
            NhanVienDTO? trung = dal.TimTheoMa(nv.MSNV);
            if (trung != null && trung.MSNV != msnvCu) return "MSNV đã tồn tại!";
            dal.Sua(msnvCu, nv);
            return "";
        }

        public void Xoa(string msnv) => dal.Xoa(msnv);

        private static string KiemTra(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.MSNV) || string.IsNullOrWhiteSpace(nv.TenNV))
                return "Vui lòng nhập đầy đủ MSNV và Tên nhân viên!";
            if (nv.MSNV.Length > 20 || nv.TenNV.Length > 100)
                return "MSNV tối đa 20 ký tự, tên tối đa 100 ký tự!";
            if (nv.LuongCB < 0) return "Lương căn bản không được âm!";
            return "";
        }
    }
}
