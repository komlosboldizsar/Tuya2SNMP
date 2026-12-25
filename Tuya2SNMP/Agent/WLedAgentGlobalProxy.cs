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
    internal class WLedAgentGlobalProxy : IAgent, IWLedAgentProxy
    {

        private readonly WLedAgent _agent;
        private readonly WLedAgentDebouncer _debouncer;

        public WLedAgentGlobalProxy(string ip)
        {
            _debouncer = new(this);
            _agent = WLedAgent.GetByIp(ip);
            _agent.AttachProxy(this);
        }

        public bool PermanentConnection => true;

        public bool Connected => _agent.Connected;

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
        private static string JSON_TRANSITION = "transition";

        public void MessageReceived(JObject root)
        {
            if (!root.TryGetValue(WLedAgentJsonHelpers.JSON_STATE, out JToken __stateRoot) || (__stateRoot is not JObject stateRoot))
                return;
            Dictionary<int, object> dps = new();
            WLedAgentJsonHelpers.ReadBoolFromRoot(dps, stateRoot, WLedGlobalDps.DP_ON, JSON_ON);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, stateRoot, WLedGlobalDps.DP_BRI, JSON_BRI);
            WLedAgentJsonHelpers.ReadIntFromRoot(dps, stateRoot, WLedGlobalDps.DP_TRANSITION, JSON_TRANSITION);
            if (stateRoot.TryGetValue(WLedAgentJsonHelpers.JSON_SEG, out JToken __segRoot) && (__segRoot is JArray segRoot))
                dps.Add(WLedGlobalDps.DP_SEGMENT_COUNT, segRoot.Count);
            DpsUpdated?.Invoke(this, dps);
        }

        public string DpsToJson(Dictionary<int, object> dps)
        {
            JObject root = new();
            WLedAgentJsonHelpers.WriteToRoot<bool>(dps, root, WLedGlobalDps.DP_ON, JSON_ON);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, root, WLedGlobalDps.DP_BRI, JSON_BRI);
            WLedAgentJsonHelpers.WriteToRoot<int>(dps, root, WLedGlobalDps.DP_TRANSITION, JSON_TRANSITION);
            return root.ToString(Formatting.None);
        }

    }
}
