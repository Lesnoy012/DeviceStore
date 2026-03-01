using DeviceStore.API.Contracts;
using DeviceStore.Application.Services;
using DeviceStore.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeviceStore.API.Controllers
{
    [ApiController]
    [Route("devices")]
    public class DevicesController : ControllerBase
    {
        private readonly IDevicesService _devicesService;

        public DevicesController(IDevicesService devicesService)
        {
            _devicesService = devicesService;
        }

        [HttpGet]
        public async Task<ActionResult<List<DevicesResponse>>> GetDevices()
        {
            var devices = await _devicesService.GetAllDevices();

            var response = devices.Select(d => new DevicesResponse(d.Id, d.UserName, d.Version));

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateDevice([FromBody] DevicesRequest request)
        {
            var (device, error) = Device.Create(
                Guid.NewGuid(),
                request.UserName,
                request.StartTime,
                request.EndTime,
                request.Version);
        
            if(!string.IsNullOrEmpty(error))
            {
                return BadRequest(error);
            }

            var deviceId = await _devicesService.CreateDevice(device);

            return Ok(deviceId);
        }

        [HttpPut]
        public async Task<ActionResult<Guid>> UpdateDevice(Guid id, [FromBody] DevicesRequest request)
        {
            var deviceId = await _devicesService.UpdateDevice(id, request.UserName, request.StartTime, request.EndTime, request.Version);
            return Ok(deviceId);
        }

        [HttpDelete]
        public async Task<ActionResult<Guid>> DeleteDevice(Guid id)
        {
            var deviceId = await _devicesService.DeleteDevice(id);
            return Ok(deviceId);
        }
    }
}

