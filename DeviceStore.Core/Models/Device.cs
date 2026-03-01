namespace DeviceStore.Core.Models
{
    public class Device
    {
        public const int MAX_LENGTH_USERNAME = 100;
        private Device(Guid id, string userName, DateTime startTime, DateTime endTime, string version)
        {
            Id = id;
            UserName = userName;
            StartTime = startTime;
            EndTime = endTime;
            Version = version;
        }

        public Guid Id { get; }

        public string UserName { get; } = string.Empty;

        public DateTime StartTime { get; }

        public DateTime EndTime { get; }

        public string Version { get; } = string.Empty;

        public static (Device Device, string Error) Create(Guid id, string userName, DateTime startTime, DateTime endTime, string version) { 
            var error = string.Empty;

            if (string.IsNullOrEmpty(userName) || userName.Length > MAX_LENGTH_USERNAME) {
                error = "Имя не может быть пустым или больше 100 символов";
            }

            var device = new Device(id, userName, startTime, endTime, version);
            return (device, error);
        }
    }
}
