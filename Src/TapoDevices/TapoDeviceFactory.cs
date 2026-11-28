using System;

namespace TapoDevices
{
    public class TapoDeviceFactory
    {
        private readonly string username;

        private readonly string password;

        public TapoDeviceFactory(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        public TapoBulb CreateBulb(string ipAddress) =>
            new(ipAddress, username, password);

        public TapoBulb CreateBulb(string ipAddress, TimeSpan defaultTimeout) =>
            new(ipAddress, username, password, defaultTimeout);

        public TapoPlug CreatePlug(string ipAddress) =>
            new(ipAddress, username, password);

        public TapoPlug CreatePlug(string ipAddress, TimeSpan defaultTimeout) =>
            new(ipAddress, username, password, defaultTimeout);
    }
}
