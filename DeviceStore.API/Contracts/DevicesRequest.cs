namespace DeviceStore.API.Contracts
{
    public record DevicesRequest(
        DateTime StartTime,
        DateTime EndTime,
        string UserName,
        string Version);
}
