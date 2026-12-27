using SimpleServiceASMX.Models;
using SimpleServiceASMX.Services;
using System.Web.Services;
using System.Web.Services.Description;

namespace SimpleServiceASMX
{
    [WebService(
        Namespace = "http://tempuri.org/"
    )]
    [WebServiceBinding(
        ConformsTo = WsiProfiles.BasicProfile1_1
    )]
    public class DeviceServiceEndpoint : WebService
    {
        private readonly DeviceService service =
            new DeviceService();

        [WebMethod]
        public Devices[] GetDevices()
        {
            return service.GetAllDevices().ToArray();
        }

        [WebMethod]
        public Devices GetDeviceById(string id)
        {
            return service.GetDeviceById(id);
        }
        [WebMethod]
        public Devices AddDevice(Devices device)
        {
            return service.AddDevices(device);
        }
    }
}