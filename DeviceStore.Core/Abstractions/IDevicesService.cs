using DeviceStore.Core.Models;

namespace DeviceStore.Application.Services
{
    public interface IDevicesService
    {
        Task<Guid> CreateDevice(Device device);
        Task<Guid> DeleteDevice(Guid id);
        Task<List<Device>> GetAllDevices();
        Task<Guid> UpdateDevice(Guid id, string userName, DateTime startTime, DateTime endTime, string version);
    }
}