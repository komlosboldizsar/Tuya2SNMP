using BToolbox.SNMP;

namespace Tuya2SNMP
{
    public class Config
    {
        public IList<Device> Devices { get; set; }
        public SnmpConfig SnmpConfig { get; set; }
    }
}
