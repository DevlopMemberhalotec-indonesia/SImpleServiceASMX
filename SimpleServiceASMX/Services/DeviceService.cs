using SimpleServiceASMX.Models;
using SimpleServiceASMX.Repositories;
using System.Collections.Generic;
using System.Web.Services.Description;

namespace SimpleServiceASMX.Services
{
    public class DeviceService
    {
        private readonly DeviceRepository repository;

        public DeviceService()
        {
            repository = new DeviceRepository();
        }

        public List<Devices> GetAllDevices()
        {
            return repository.GetAll();
        }

        public Devices GetDeviceById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            return repository.GetById(id);
        }
        public Devices AddDevices(Devices device) {
            if (device == null ||
               string.IsNullOrWhiteSpace(device.Id) ||
               string.IsNullOrWhiteSpace(device.Type) ||
               string.IsNullOrWhiteSpace(device.Name) ||
               string.IsNullOrWhiteSpace(device.Protocol) ||
               string.IsNullOrWhiteSpace(device.Status))
            {
                return null;
            }

            device.Id = device.Id.Trim();
            device.Type = device.Type.Trim();
            device.Name = device.Name.Trim();
            device.Protocol = device.Protocol.Trim();
            device.Status = device.Status.Trim();

            return repository.Add(device);
        }

    }
}