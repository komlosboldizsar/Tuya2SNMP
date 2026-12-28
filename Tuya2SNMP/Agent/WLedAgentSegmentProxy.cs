using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Lextm.SharpSnmpLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tuya2SNMP.Helpers;
using Tuya2SNMP.WLed;

namespace Tuya2SNMP.Agent
{
    internal class WLedAgentSegmentProxy : IAgent, IWLedAgentProxy
    {

        private readonly string _ip;
        private readonly int _segment;
        private readonly WLedAgent _agent;
        private readonly WLedAgentDebouncer _debouncer;

        public WLedAgentSegmentProxy(string ip, int segment)
        {
            _debouncer = new(this);
            _ip = ip;
            _segment = segment;
            _agent = WLedAgent.GetByIp(ip);
            _agent.AttachProxy(this);
        }

        public bool Connected => _agent.Connected;

        public string ConnectionInfo => $"{_ip}/{_segment}";

        public event TuyaDeviceConnectionStateChangedHandler ConnectionEstablished;
        public event TuyaDeviceConnectionStateChangedHandler ConnectionLost;

        public void AgentConnectionEstablished() => ConnectionEstablished?.Invoke(this, true);
        public void AgentConnectionList() => ConnectionLost?.Invoke(this, false);

        public event TuyaDeviceDpsUpdatedHandler DpsUpdated;

        public Task ConnectAsync(CancellationToken cancellationToken = default)
            => _agent.ConnectAsync(cancellationToken);

        public Task EnsureConnectionAsync(CancellationToken cancellationToken = default)
            => _agent.EnsureConnectionAsync(cancellationToken);

        public Task QueryDpsAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task SetDpAsync(int dp, object value, CancellationToken cancellationToken = default)
            => SetDpsAsync(new Dictionary<int, object> { { dp, value } }, cancellationToken);

        public Task SetDpsAsync(Dictionary<int, object> dps, CancellationToken cancellationToken = default)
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

            if (root.SelectToken($"{WLedAgentJsonHelpers.JSON_STATE}.{WLedAgentJsonHelpers.JSON_SEG}[{_segment}]") is not JObject rootThisSeg)
                return;
            Dictionary<int, object> dps = new();

            WLedAgentJsonHelpers.ReadBoolFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_ON, JSON_ON);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_BRI, JSON_BRI);

            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_START, WLedAgentJsonHelpers.JSON_SEG_START);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_STOP, WLedAgentJsonHelpers.JSON_SEG_STOP);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_LEN, JSON_LEN);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_GRP, JSON_GRP);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_SPC, JSON_SPC);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_REV, JSON_REV);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_MI, JSON_MI);

            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_OF, JSON_OF);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_FX, JSON_FX);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_SX, JSON_SX);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_IX, JSON_IX);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_C1, JSON_C1);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_C2, JSON_C2);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_C3, JSON_C3);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_O1, JSON_O1);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_O2, JSON_O2);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_O3, JSON_O3);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_PAL, JSON_PAL);

            WLedAgentJsonHelpers.ReadColorFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_COL_PRI_R, WLedSegmentDps.DP_COL_PRI_G, WLedSegmentDps.DP_COL_PRI_B, JSON_COL, 0, ref _cacheColorPri);
            WLedAgentJsonHelpers.ReadColorFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_COL_SEC_R, WLedSegmentDps.DP_COL_SEC_G, WLedSegmentDps.DP_COL_SEC_B, JSON_COL, 1, ref _cacheColorSec);
            WLedAgentJsonHelpers.ReadColorFromRoot(dps, rootThisSeg, WLedSegmentDps.DP_COL_TER_R, WLedSegmentDps.DP_COL_TER_G, WLedSegmentDps.DP_COL_TER_B, JSON_COL, 2, ref _cacheColorTer);

            DpsUpdated?.Invoke(this, dps);
        }

        public string DpsToJson(Dictionary<int, object> dps)
        {

            JObject rootThisSeg = new()
            {
                new JProperty(WLedAgentJsonHelpers.JSON_SEG_ID, _segment)
            };

            WLedAgentJsonHelpers.WriteToRoot<bool>(dps, rootThisSeg, WLedSegmentDps.DP_ON, JSON_ON);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_BRI, JSON_BRI);

            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_START, WLedAgentJsonHelpers.JSON_SEG_START);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_STOP, WLedAgentJsonHelpers.JSON_SEG_STOP);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_LEN, JSON_LEN);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_GRP, JSON_GRP);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_SPC, JSON_SPC);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_REV, JSON_REV);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_MI, JSON_MI);

            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_OF, JSON_OF);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_FX, JSON_FX);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_SX, JSON_SX);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_IX, JSON_IX);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_C1, JSON_C1);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_C2, JSON_C2);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_C3, JSON_C3);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_O1, JSON_O1);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_O2, JSON_O2);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, rootThisSeg, WLedSegmentDps.DP_O3, JSON_O3);

            JArray colorsArray = new();
            WLedAgentJsonHelpers.WriteColorToArray(dps, colorsArray, WLedSegmentDps.DP_COL_PRI_R, WLedSegmentDps.DP_COL_PRI_G, WLedSegmentDps.DP_COL_PRI_B, ref _cacheColorPri);
            WLedAgentJsonHelpers.WriteColorToArray(dps, colorsArray, WLedSegmentDps.DP_COL_SEC_R, WLedSegmentDps.DP_COL_SEC_G, WLedSegmentDps.DP_COL_SEC_B, ref _cacheColorSec);
            WLedAgentJsonHelpers.WriteColorToArray(dps, colorsArray, WLedSegmentDps.DP_COL_TER_R, WLedSegmentDps.DP_COL_TER_G, WLedSegmentDps.DP_COL_TER_B, ref _cacheColorTer);
            rootThisSeg.Add(JSON_COL, colorsArray);

            JObject root = new()
            {
                { WLedAgentJsonHelpers.JSON_SEG, new JArray()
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
