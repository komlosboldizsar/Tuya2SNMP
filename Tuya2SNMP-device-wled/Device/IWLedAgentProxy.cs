using Newtonsoft.Json.Linq;

namespace Tuya2SNMP.Agent
{
    internal interface IWLedAgentProxy
    {
        void AgentConnectionEstablished();
        void AgentConnectionLost();
        void AgentSegmentCountChange(int segmentCount);
        void MessageReceived(JObject root);
        void SetDpsImmediate(Dictionary<int, object> dps);
    }
}