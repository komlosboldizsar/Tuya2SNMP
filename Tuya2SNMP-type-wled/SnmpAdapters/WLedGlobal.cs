using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BToolbox.SNMP;
using Lextm.SharpSnmpLib.Pipeline;
using Tuya2SNMP.WLed;

namespace Tuya2SNMP.SnmpAdapters
{
    public class WLedGlobal : DeviceSnmpAdapter
    {

        public class Factory : IFactory, IDynamicLoad
        {
            public string Type { get; } = "wled_global";
            public DeviceSnmpAdapter GetInstance(Device device, SnmpAgent snmpAgent) => new WLedGlobal(device, snmpAgent);
        }

        public WLedGlobal(Device device, SnmpAgent snmpAgent)
            : base(device, snmpAgent)
        { }

        public override int TypeNumber => 101;

        protected override DataProvider[] DataProviders => new DataProvider[]
        {
            new SimpleBoolDataProvider(WLedGlobalDps.DP_ON),
            new SimpleIntDataProvider(WLedGlobalDps.DP_BRI, -1, 0, 255),
            new SimpleIntDataProvider(WLedGlobalDps.DP_TRANSITION, -1, 0, 65535),
            new SimpleIntDataProvider(WLedGlobalDps.DP_SEGMENT_COUNT, 1, 0, 16),
            new SimpleIntDataProvider(WLedGlobalDps.DP_PS, -1, -1, 250),
            new ReadonlyIntDataProvider(WLedGlobalDps.DP_PSAVE, -1, 0, 250),
            new ReadonlyIntDataProvider(WLedGlobalDps.DP_PDEL, -1, 0, 250),
        };

    }
}
