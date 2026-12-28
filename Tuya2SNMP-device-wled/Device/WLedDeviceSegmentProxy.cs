using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using Lextm.SharpSnmpLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tuya2SNMP.Helpers;
using Tuya2SNMP.WLed;

namespace Tuya2SNMP.Agent
{
    internal class WLedDeviceSegmentProxy : Device, IWLedAgentProxy
    {

        private readonly string _ip;
        private readonly int _segment;
        private readonly WLedDevice _agent;
        private readonly WLedDeviceDebouncer _debouncer;

        public WLedDeviceSegmentProxy(int index, string name, string type, string ip, int segment)
            : base(index, name, type)
        {
            _debouncer = new(this);
            _ip = ip;
            _segment = segment;
            _agent = WLedDevice.GetByIp(ip);
            _agent.AttachProxy(this);
        }

        public override string ConnectionInfo => $"{_ip}/{_segment}";

        public void AgentConnectionEstablished() => Connected = true;
        public void AgentConnectionLost() => Connected = false;

        private bool _exists = false;

        private bool Exists
        {
            get => _exists;
            set
            {
                _exists = value;
                UpdateConnectionStatus();
            }
        }

        private void UpdateConnectionStatus()
        {
            if (Connected)
            {
                if (Exists)
                {
                    ExtendedConnectionStatus = DeviceExtendedConnectionStatus.OK;
                    ExtendedConnectionStatusString = EXTENDED_CONNECTION_STATUS_STRING_CONNECTED;
                }
                else
                {
                    ExtendedConnectionStatus = DeviceExtendedConnectionStatus.Warning;
                    ExtendedConnectionStatusString = EXTENDED_CONNECTION_STATUS_STRING_SEGMENTNOTEXISTS;
                }
            }
            else
            {
                ExtendedConnectionStatus = DeviceExtendedConnectionStatus.OK;
                ExtendedConnectionStatusString = EXTENDED_CONNECTION_STATUS_STRING_DISCONNECTED;
            }
        }

        protected const string EXTENDED_CONNECTION_STATUS_STRING_SEGMENTNOTEXISTS = "segment not exists";

        public void AgentSegmentCountChange(int segmentCount) => Exists = (_segment <= segmentCount);

        public override Task ConnectAsync(CancellationToken cancellationToken = default)
            => _agent.ConnectAsync(cancellationToken);

        public override Task EnsureConnectionAsync(CancellationToken cancellationToken = default)
            => _agent.EnsureConnectionAsync(cancellationToken);

        public override Task QueryDpsAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public override Task SetDpAsync(int dp, object value, CancellationToken cancellationToken = default)
            => SetDpsAsync(new Dictionary<int, object> { { dp, value } }, cancellationToken);

        public override Task SetDpsAsync(Dictionary<int, object> dps, CancellationToken cancellationToken = default)
        {
            _debouncer.Prepare(dps);
            return Task.CompletedTask;
        }

        public void SetDpsImmediate(Dictionary<int, object> dps)
            => _agent.WebsocketMessageSend(DpsToJson(dps));

        private static string JSON_ON = "on";
        private static string JSON_BRI = "bri";

        private static string JSON_START = "start";
        private static string JSON_STOP = "stop";
        private static string JSON_LEN = "len";
        private static string JSON_GRP = "grp";
        private static string JSON_SPC = "spc";
        private static string JSON_REV = "rev";
        private static string JSON_MI = "mi";

        private static string JSON_OF = "of";
        private static string JSON_FX = "fx";
        private static string JSON_SX = "sx";
        private static string JSON_IX = "ix";
        private static string JSON_C1 = "c1";
        private static string JSON_C2 = "c2";
        private static string JSON_C3 = "c3";
        private static string JSON_O1 = "o1";
        private static string JSON_O2 = "o2";
        private static string JSON_O3 = "o3";
        private static string JSON_PAL = "pal";

        private static string JSON_COL = "col";

        public void MessageReceived(JObject root)
        {

            if (root.SelectToken($"{WLedDeviceJsonHelpers.JSON_STATE}.{WLedDeviceJsonHelpers.JSON_SEG}[{_segment}]") is not JObject rootThisSeg)
                return;
            Dictionary<int, object> dps = new();

            WLedDeviceJsonHelpers.ReadBoolFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_ON, JSON_ON);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_BRI, JSON_BRI);

            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_START, WLedDeviceJsonHelpers.JSON_SEG_START);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_STOP, WLedDeviceJsonHelpers.JSON_SEG_STOP);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_LEN, JSON_LEN);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_GRP, JSON_GRP);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_SPC, JSON_SPC);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_REV, JSON_REV);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_MI, JSON_MI);

            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_OF, JSON_OF);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_FX, JSON_FX);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_SX, JSON_SX);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_IX, JSON_IX);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_C1, JSON_C1);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_C2, JSON_C2);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_C3, JSON_C3);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_O1, JSON_O1);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_O2, JSON_O2);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_O3, JSON_O3);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_PAL, JSON_PAL);

            WLedDeviceJsonHelpers.ReadColorFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_COL_PRI_R, WLedSegmentDps.DP_COL_PRI_G, WLedSegmentDps.DP_COL_PRI_B, JSON_COL, 0, ref _cacheColorPri);
            WLedDeviceJsonHelpers.ReadColorFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_COL_SEC_R, WLedSegmentDps.DP_COL_SEC_G, WLedSegmentDps.DP_COL_SEC_B, JSON_COL, 1, ref _cacheColorSec);
            WLedDeviceJsonHelpers.ReadColorFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_COL_TER_R, WLedSegmentDps.DP_COL_TER_G, WLedSegmentDps.DP_COL_TER_B, JSON_COL, 2, ref _cacheColorTer);

            OnDpsUpdated(dps);

        }

        public string DpsToJson(Dictionary<int, object> dps)
        {

            JObject rootThisSeg = new()
            {
                new JProperty(WLedDeviceJsonHelpers.JSON_SEG_ID, _segment)
            };

            WLedDeviceJsonHelpers.WriteToRoot<bool>(dps, rootThisSeg, WLedSegmentDps.DP_ON, JSON_ON);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_BRI, JSON_BRI);

            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_START, WLedDeviceJsonHelpers.JSON_SEG_START);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_STOP, WLedDeviceJsonHelpers.JSON_SEG_STOP);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_LEN, JSON_LEN);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_GRP, JSON_GRP);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_SPC, JSON_SPC);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_REV, JSON_REV);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_MI, JSON_MI);

            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_OF, JSON_OF);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_FX, JSON_FX);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_SX, JSON_SX);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_IX, JSON_IX);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_C1, JSON_C1);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_C2, JSON_C2);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_C3, JSON_C3);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_O1, JSON_O1);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_O2, JSON_O2);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_O3, JSON_O3);

            JArray colorsArray = new();
            WLedDeviceJsonHelpers.WriteColorToArray(dps, colorsArray, WLedSegmentDps.DP_COL_PRI_R, WLedSegmentDps.DP_COL_PRI_G, WLedSegmentDps.DP_COL_PRI_B, ref _cacheColorPri);
            WLedDeviceJsonHelpers.WriteColorToArray(dps, colorsArray, WLedSegmentDps.DP_COL_SEC_R, WLedSegmentDps.DP_COL_SEC_G, WLedSegmentDps.DP_COL_SEC_B, ref _cacheColorSec);
            WLedDeviceJsonHelpers.WriteColorToArray(dps, colorsArray, WLedSegmentDps.DP_COL_TER_R, WLedSegmentDps.DP_COL_TER_G, WLedSegmentDps.DP_COL_TER_B, ref _cacheColorTer);
            rootThisSeg.Add(JSON_COL, colorsArray);

            JObject root = new()
            {
                { WLedDeviceJsonHelpers.JSON_SEG, new JArray()
                    {
                        rootThisSeg
                    }
                }
            };

            return root.ToString(Formatting.None);

        }

        private int[] _cacheColorPri = new int[3];
        private int[] _cacheColorSec = new int[3];
        private int[] _cacheColorTer = new int[3];

    }
}
