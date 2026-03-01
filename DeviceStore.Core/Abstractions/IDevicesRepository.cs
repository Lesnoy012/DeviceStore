using DeviceStore.Core.Models;

namespace DeviceStore.DataAccess.Repositories
{
    public interface IDevicesRepository
    {
        Task<Guid> Create(Device device);
        Task<Guid> Delete(Guid id);
        Task<List<Device>> Get();
        Task<Guid> Update(Guid id, string userName, DateTime startTime, DateTime endTime, string version);
    }
}