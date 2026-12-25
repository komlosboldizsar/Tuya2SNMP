using BToolbox.Helpers;
using BToolbox.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tuya2SNMP.SnmpAdapters;
using Tuya2SNMP.Agent;

namespace Tuya2SNMP
{
    internal class Device
    {

        public Config Config { get; set; }

        #region Base data
        public int Index { get; init; }
        public string Name { get; init; }
        public string Type { get; init; }
        public AgentTypeKind AgentType { get; init; }
        public string IP { get; init; }
        public string Key { get; init; }
        #endregion

        #region DPs, DP watching
        private readonly List<IDpWatcher> _dpWatchers = new();

        internal void SubscribeDpWatcher(IDpWatcher dpWatcher)
            => _dpWatchers.Add(dpWatcher);

        private void NotifyDpWatchers(int dp, object value)
            => _dpWatchers.ForEach(dpw => dpw.DpChanged(this, dp, value));

        public interface IDpWatcher
        {
            void DpChanged(Device device, int dp, object value);
        }

        private void dpsUpdatedHandler(IAgent tuyaDevice, Dictionary<int, object> dps)
        {
            foreach (KeyValuePair<int, object> dp in dps) // replace and recast
            {
                object newValue = dp.Value.IsNumericType() ? Convert.ToInt32(dp.Value) : dp.Value;
                dps[dp.Key] = newValue;
                _dps[dp.Key] = newValue;
            }
            dps.Foreach(kvp => NotifyDpWatchers(kvp.Key, kvp.Value));
        }

        public void SetDP(int dp, object value) => _ = Agent.SetDpAsync(dp, value);
        public bool GetDP(int dp, out object value) => _dps.TryGetValue(dp, out value);

        public bool? GetDPbool(int dp)
            => (GetDP(dp, out object value) && (value is bool boolValue)) ? boolValue : null;

        public int? GetDPinteger(int dp)
            => (GetDP(dp, out object value) && (value is int intValue)) ? intValue : null;

        public string GetDPstring(int dp)
            => (GetDP(dp, out object value) && (value is string strValue)) ? strValue : null;
        #endregion

        #region SNMP
        private MySnmpAgent _snmpAgent;
        public DeviceSnmpAdapter Adapter { get; private set; }

        public void SetSnmpAgent(MySnmpAgent snmpAgent)
        {
            if (_snmpAgent != null)
                throw new Exception("SNMP agent already set for this device.");
            _snmpAgent = snmpAgent;
            Adapter = DeviceSnmpAdapterTypeRegistry.GetInstance(Type, this, _snmpAgent);
        }
        #endregion

        #region Agent
        public IAgent Agent { get; private set; }
        private readonly Dictionary<int, object> _dps = new();

        public void CreateAgent()
        {
            switch (AgentType)
            {
                case AgentTypeKind.TuyaV34:
                    Agent = new TuyaAgentV34(IP, Key)
                    {
                        PermanentConnection = true
                    };
                    break;
                case AgentTypeKind.TuyaV35:
                    Agent = new TuyaAgentV35(IP, Key)
                    {
                        PermanentConnection = true
                    };
                    break;
                case AgentTypeKind.WLedGlobal:
                    Agent = new WLedAgentGlobalProxy(IP);
                    break;
                case AgentTypeKind.WLedSegment:
                    Agent = new WLedAgentSegmentProxy(IP);
                    break;
            }
            if (Agent != null)
            {
                Agent.ConnectionEstablished += _agent_ConnectionEstablished;
                Agent.DpsUpdated += dpsUpdatedHandler;
            }
        }

        private void _agent_ConnectionEstablished(IAgent tuyaDevice, bool connected)
        {
            _ = tuyaDevice.QueryDpsAsync();
        }

        public void StartAgent()
        {
            if (Agent == null)
                return;
            _ = Task.Run(() => Agent.EnsureConnectionAsync());
        }
        #endregion

    }
}
