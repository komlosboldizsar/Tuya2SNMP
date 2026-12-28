using BToolbox.SNMP;
using Lextm.SharpSnmpLib.Pipeline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tuya2SNMP.SnmpAdapters
{
    public class DeviceSnmpAdapterTypeRegistry
    {

        private static readonly Dictionary<string, DeviceSnmpAdapter.IFactory> _registeredFactories = [];

        public static DeviceSnmpAdapter GetInstance(string type, Device device, SnmpAgent snmpAgent)
        {
            if (!_registeredFactories.TryGetValue(type, out DeviceSnmpAdapter.IFactory adapterFactory))
                return null;
            return adapterFactory.GetInstance(device, snmpAgent);
        }

        public static void Register(DeviceSnmpAdapter.IFactory factory)
        {
            if (!_registeredFactories.ContainsKey(factory.Type))
                _registeredFactories.Add(factory.Type, factory);
        }

    }
}
