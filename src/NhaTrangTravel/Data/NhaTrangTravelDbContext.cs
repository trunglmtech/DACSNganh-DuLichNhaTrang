using System.Data.Entity;
using NhaTrangTravel.Models;

namespace NhaTrangTravel.Data
{
    /// <summary>
    /// DbContext Entity Framework 6 kết nối CSDL NhaTrangTravel_DACS (3 bảng chuẩn 3NF).
    /// </summary>
    public class NhaTrangTravelDbContext : DbContext
    {
        static NhaTrangTravelDbContext()
        {
            // Quản lý schema qua script SQL trong thư mục database/
            Database.SetInitializer<NhaTrangTravelDbContext>(null);
        }

        public NhaTrangTravelDbContext()
            : base("name=NhaTrangTravelDb")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Place> Places { get; set; }
    }
}
