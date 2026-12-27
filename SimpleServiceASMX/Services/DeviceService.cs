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
    }
}