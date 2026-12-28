using BToolbox.SNMP;
using Lextm.SharpSnmpLib.Pipeline;
using Lextm.SharpSnmpLib.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tuya2SNMP.WLed;

namespace Tuya2SNMP.SnmpAdapters
{
    public class WLedSegment : DeviceSnmpAdapter
    {

        public class Factory : IFactory, IDynamicLoad
        {
            public string Type { get; } = "wled_segment";
            public DeviceSnmpAdapter GetInstance(Device device, SnmpAgent snmpAgent) => new WLedSegment(device, snmpAgent);
        }

        public WLedSegment(Device device, SnmpAgent snmpAgent)
            : base(device, snmpAgent)
        { }

        public override int TypeNumber => 102;

        protected override DataProvider[] DataProviders => new DataProvider[]
        {
            new SimpleBoolDataProvider(WLedSegmentDps.DP_ON),
            new SimpleIntDataProvider(WLedSegmentDps.DP_BRI, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_START, -1, 0, 65535),
            new SimpleIntDataProvider(WLedSegmentDps.DP_STOP, -1, 0, 65535),
            new SimpleIntDataProvider(WLedSegmentDps.DP_LEN, -1, 0, 65535),
            new SimpleIntDataProvider(WLedSegmentDps.DP_GRP, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_SPC, -1, 0, 255),
            new SimpleBoolDataProvider(WLedSegmentDps.DP_REV),
            new SimpleBoolDataProvider(WLedSegmentDps.DP_MI),
            new SimpleIntDataProvider(WLedSegmentDps.DP_OF, -32768, -32767, 32767),
            new SimpleIntDataProvider(WLedSegmentDps.DP_FX, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_SX, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_IX, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_C1, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_C2, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_C3, -1, 0, 255),
            new SimpleBoolDataProvider(WLedSegmentDps.DP_O1),
            new SimpleBoolDataProvider(WLedSegmentDps.DP_O2),
            new SimpleBoolDataProvider(WLedSegmentDps.DP_O3),
            new SimpleIntDataProvider(WLedSegmentDps.DP_PAL, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_PRI_R, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_PRI_G, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_PRI_B, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_SEC_R, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_SEC_G, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_SEC_B, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_TER_R, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_TER_G, -1, 0, 255),
            new SimpleIntDataProvider(WLedSegmentDps.DP_COL_TER_B, -1, 0, 255)
        };

    }
}
