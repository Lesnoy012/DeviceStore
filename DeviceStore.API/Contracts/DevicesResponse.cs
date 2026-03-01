namespace DeviceStore.API.Contracts
{
    public record DevicesResponse(
        Guid Id, 
        string UserName, 
        string Version);
}
