using DeviceStore.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeviceStore.DataAccess
{
    public class DeviceStoreDbContext : DbContext
    {
        public DeviceStoreDbContext(DbContextOptions<DeviceStoreDbContext> options) : base(options) {}

        public DbSet<DeviceEntity> Devices { get; set; }

    }
}
