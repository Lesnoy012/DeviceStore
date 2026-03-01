using Microsoft.EntityFrameworkCore;

namespace DeviceStore.DataAccess.Entities
{
    public class DeviceEntity
    {
        public Guid Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Version { get; set; } = string.Empty;

    }
}
