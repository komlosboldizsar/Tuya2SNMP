using Newtonsoft.Json.Linq;

namespace Tuya2SNMP.Agent
{
    internal interface IWLedAgentProxy
    {
        void AgentConnectionEstablished();
        void AgentConnectionList();
        void MessageReceived(JObject root);
        void SetDpsImmediate(Dictionary<int, object> dps);
    }
}