using DeviceStore.Core.Models;
using DeviceStore.DataAccess.Repositories;

namespace DeviceStore.Application.Services
{
    public class DevicesService : IDevicesService
    {
        private readonly IDevicesRepository _devicesRepository;

        public DevicesService(IDevicesRepository devicesRepository)
        {
            _devicesRepository = devicesRepository;
        }

        public async Task<List<Device>> GetAllDevices()
        {
            return await _devicesRepository.Get();
        }

        public async Task<Guid> CreateDevice(Device device)
        {
            return await _devicesRepository.Create(device);
        }

        public async Task<Guid> UpdateDevice(Guid id, string userName, DateTime startTime, DateTime endTime, string version)
        {
            return await _devicesRepository.Update(id, userName, startTime, endTime, version);
        }

        public async Task<Guid> DeleteDevice(Guid id)
        {
            return await _devicesRepository.Delete(id);
        }
    }
}
