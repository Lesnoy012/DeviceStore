using DeviceStore.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceStore.DataAccess.Configurations
{
    public class DeviceConfiguration : IEntityTypeConfiguration<DeviceEntity>
    {
        public void Configure(EntityTypeBuilder<DeviceEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(d => d.UserName)
                .IsRequired();

            builder.Property(d => d.StartTime)
                .IsRequired();

            builder.Property(d => d.EndTime)
                .IsRequired();

            builder.Property(d => d.Version)
                .IsRequired();
        }
    }
}
