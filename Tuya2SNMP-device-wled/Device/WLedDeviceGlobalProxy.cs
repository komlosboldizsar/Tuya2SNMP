using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BToolbox.Helpers;
using Lextm.SharpSnmpLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tuya2SNMP.Helpers;
using Tuya2SNMP.WLed;

namespace Tuya2SNMP.Agent
{
    internal class WLedDeviceGlobalProxy : Device, IWLedAgentProxy
    {

        private readonly string _ip;
        private readonly WLedDevice _agent;
        private readonly WLedDeviceDebouncer _debouncer;

        public WLedDeviceGlobalProxy(int index, string name, string type, string ip)
            : base(index, name, type)
        {
            _debouncer = new(this);
            _ip = ip;
            _agent = WLedDevice.GetByIp(ip);
            _agent.AttachProxy(this);
        }

        public void AgentConnectionEstablished() => Connected = true;
        public void AgentConnectionLost() => Connected = false;
        public void AgentSegmentCountChange(int segmentCount) { }

        public override string ConnectionInfo => _ip;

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
        private static string JSON_TRANSITION = "transition";
        private static string JSON_PS = "ps";
        private static string JSON_PSAVE = "psave";
        private static string JSON_SB = "sb";
        private static string JSON_IB = "ib";
        private static string JSON_SC = "sc";
        private static string JSON_PDEL = "pdel";

        private int?[,] _segments;

        public void MessageReceived(JObject root)
        {

            if (!root.TryGetValue(WLedDeviceJsonHelpers.JSON_STATE, out JToken __stateRoot) || (__stateRoot is not JObject stateRoot))
                return;

            Dictionary<int, object> dps = new();
            WLedDeviceJsonHelpers.ReadBoolFromRoot(dps, stateRoot, WLedGlobalDps.DP_ON, JSON_ON);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, stateRoot, WLedGlobalDps.DP_BRI, JSON_BRI);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, stateRoot, WLedGlobalDps.DP_TRANSITION, JSON_TRANSITION);
            WLedDeviceJsonHelpers.ReadIntFromRoot(dps, stateRoot, WLedGlobalDps.DP_PS, JSON_PS);

            if (stateRoot.TryGetValue(WLedDeviceJsonHelpers.JSON_SEG, out JToken __segRoot) && (__segRoot is JArray segRoot))
            {

                int segCount = segRoot.Count;
                dps.Add(WLedGlobalDps.DP_SEGMENT_COUNT, segCount);

                _segments = new int?[segCount,2];
                for (int i = 0; i < segCount; i++)
                {
                    _segments[i, 0] = segRoot[i].Value<int?>("start");
                    _segments[i, 1] = segRoot[i].Value<int?>("stop");
                }

            }

            OnDpsUpdated( dps);

        }

        public string DpsToJson(Dictionary<int, object> dps)
        {

            JObject root = new();
            WLedDeviceJsonHelpers.WriteToRoot<bool>(dps, root, WLedGlobalDps.DP_ON, JSON_ON);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, root, WLedGlobalDps.DP_BRI, JSON_BRI);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, root, WLedGlobalDps.DP_TRANSITION, JSON_TRANSITION);

            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, root, WLedGlobalDps.DP_PS, JSON_PS);
            WLedDeviceJsonHelpers.WriteToRoot<int>(dps, root, WLedGlobalDps.DP_PDEL, JSON_PDEL);
            if (dps.TryGetValue(WLedGlobalDps.DP_PSAVE, out object __psave) && (__psave is int psave))
            {
                root.Add(new JProperty(JSON_PSAVE, psave));
                root.Add(new JProperty(JSON_SB, true));
                root.Add(new JProperty(JSON_IB, true));
                root.Add(new JProperty(JSON_SC, true));
            }


            if (dps.TryGetValue(WLedGlobalDps.DP_SEGMENT_COUNT, out object __newSegmentCount) && (__newSegmentCount is int newSegmentCount) && (_segments != null))
            {

                JArray segArray = new();
                int currentSegmentCount = _segments.GetLength(0);

                if (newSegmentCount > currentSegmentCount)
                {
                    int newSegStart = _segments[currentSegmentCount - 1, 1] ?? 0;
                    for (int i = currentSegmentCount; i < newSegmentCount; i++)
                    {
                        JObject thisSegRoot = new()
                        {
                            new JProperty(WLedDeviceJsonHelpers.JSON_SEG_ID, i),
                            new JProperty(WLedDeviceJsonHelpers.JSON_SEG_START, newSegStart),
                            new JProperty(WLedDeviceJsonHelpers.JSON_SEG_STOP, newSegStart + 1)
                        };
                        newSegStart++;
                        segArray.Add(thisSegRoot);
                    }
                }

                if (newSegmentCount < currentSegmentCount)
                {
                    for (int i = currentSegmentCount; i > newSegmentCount; i--)
                    {
                        JObject thisSegRoot = new()
                        {
                            new JProperty(WLedDeviceJsonHelpers.JSON_SEG_ID, i - 1),
                            new JProperty(WLedDeviceJsonHelpers.JSON_SEG_START, 1),
                            new JProperty(WLedDeviceJsonHelpers.JSON_SEG_STOP, 0)
                        };
                        segArray.Add(thisSegRoot);
                    }
                }

                if (segArray.Count > 0)
                    root.Add(new JProperty(WLedDeviceJsonHelpers.JSON_SEG, segArray));

            }

            return root.ToString(Formatting.None);

        }

    }
}
