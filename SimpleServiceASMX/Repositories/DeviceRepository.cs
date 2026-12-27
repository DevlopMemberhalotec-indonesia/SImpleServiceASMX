using SimpleServiceASMX.Models;
using System;
using System.Collections.Generic;
using System.Linq;


namespace SimpleServiceASMX.Repositories
{
    public class DeviceRepository
    {
        protected static List<Devices> devices = new List<Devices>
        {
            new Devices
            {
                Id = "DEV001",
                Type = "gateway",
                Name = "Raspberry Pi 4",
                Protocol = "MQTT",
                Status = "active"
            },

            new Devices
            {
                Id = "DEV002",
                Type = "industrial-gateway",
                Name = "Siemens IOT2050",
                Protocol = "MQTT",
                Status = "active"
            }
        };

        public List<Devices> GetAll()
        {
            return devices.ToList();
        }
        public Devices GetById(string id)
        {
            return devices.FirstOrDefault(d => d.Id == id);
        }
    }
}