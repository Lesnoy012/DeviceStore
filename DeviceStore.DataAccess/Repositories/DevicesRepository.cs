using DeviceStore.Core.Models;
using DeviceStore.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeviceStore.DataAccess.Repositories
{
    public class DevicesRepository: IDevicesRepository
    {
        private readonly DeviceStoreDbContext _context;

        public DevicesRepository(DeviceStoreDbContext context)
        {
            _context = context;
        }

        public async Task<List<Device>> Get()
        {
            var deviceEntities = await _context.Devices
                .AsNoTracking()
                .ToListAsync();

            var devices = deviceEntities
                .Select(d => Device.Create(d.Id, d.UserName, d.StartTime, d.EndTime, d.Version).Device)
                .ToList();

            return devices;
        }

        public async Task<Guid> Create(Device device)
        {
            var deviceEntity = new DeviceEntity
            {
                Id = device.Id, 
                UserName = device.UserName, 
                StartTime = device.StartTime, 
                EndTime = device.EndTime, 
                Version = device.Version
            };

            await _context.Devices.AddAsync(deviceEntity);
            await _context.SaveChangesAsync();

            return deviceEntity.Id;
        }

        public async Task<Guid> Update(Guid id, string userName, DateTime startTime, DateTime endTime, string version)
        {
            await _context.Devices
                .Where(d => d.Id == id)
                .ExecuteUpdateAsync(d => d
                    .SetProperty(d => d.Id, id)
                    .SetProperty(d => d.UserName, d => userName)
                    .SetProperty(d => d.StartTime, d => startTime)
                    .SetProperty(d => d.EndTime, d => endTime)
                    .SetProperty(d => d.Version, d => version));

            return id;
        }

        public async Task<Guid> Delete(Guid id)
        {
            await _context.Devices
                .Where(d => d.Id == id)
                .ExecuteDeleteAsync();

            return id;
        }
    }
}
