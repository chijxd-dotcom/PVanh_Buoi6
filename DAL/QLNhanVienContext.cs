using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class QLNhanVienContext : DbContext
    {
        public DbSet<NhanVienDTO> NhanVien => Set<NhanVienDTO>();

        // Đổi Server cho đúng với máy đang chạy
        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseSqlServer(@"Server=.\SQLEXPRESS;Database=QLNhanVien_Buoi6;Trusted_Connection=True;TrustServerCertificate=True");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NhanVienDTO>(e =>
            {
                e.HasKey(x => x.MSNV);
                e.Property(x => x.MSNV).HasMaxLength(20);
                e.Property(x => x.TenNV).HasMaxLength(100);
                e.Property(x => x.LuongCB).HasPrecision(18, 2);
            });
        }
    }
}
