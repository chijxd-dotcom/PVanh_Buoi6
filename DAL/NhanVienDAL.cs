using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class NhanVienDAL
    {
        public void TaoCSDL()
        {
            using var db = new QLNhanVienContext();
            db.Database.EnsureCreated();
        }

        public List<NhanVienDTO> LayDanhSach()
        {
            using var db = new QLNhanVienContext();
            return db.NhanVien.AsNoTracking().ToList();
        }

        public NhanVienDTO? TimTheoMa(string msnv)
        {
            using var db = new QLNhanVienContext();
            return db.NhanVien.AsNoTracking().FirstOrDefault(x => x.MSNV == msnv);
        }

        public void Them(NhanVienDTO nv)
        {
            using var db = new QLNhanVienContext();
            db.NhanVien.Add(nv);
            db.SaveChanges();
        }

        public void Sua(string msnvCu, NhanVienDTO nv)
        {
            using var db = new QLNhanVienContext();
            var cu = db.NhanVien.Find(msnvCu);
            if (cu == null) return;

            if (string.Equals(cu.MSNV, nv.MSNV, StringComparison.OrdinalIgnoreCase))
            {
                cu.TenNV = nv.TenNV;
                cu.LuongCB = nv.LuongCB;
            }
            else
            {
                // Không sửa được khóa chính nên xóa dòng cũ rồi thêm dòng mới
                db.NhanVien.Remove(cu);
                db.NhanVien.Add(nv);
            }
            db.SaveChanges();
        }

        public void Xoa(string msnv)
        {
            using var db = new QLNhanVienContext();
            var nv = db.NhanVien.Find(msnv);
            if (nv == null) return;
            db.NhanVien.Remove(nv);
            db.SaveChanges();
        }
    }
}
