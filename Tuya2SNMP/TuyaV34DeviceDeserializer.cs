using System.Windows.Input;
using System.Xml;
using BToolbox.SNMP;
using BToolbox.XmlDeserializer;
using BToolbox.XmlDeserializer.Attributes;
using BToolbox.XmlDeserializer.Context;
using BToolbox.XmlDeserializer.Exceptions;
using BToolbox.XmlDeserializer.Relations;
using Lextm.SharpSnmpLib;
using Tuya2SNMP.Agent;

namespace Tuya2SNMP
{

    internal class TuyaV34DeviceDeserializer : TuyaDeviceDeserializer<TuyaV34DeviceDeserializer.AgentCreator>
    {

        public const string ELEMENT_NAME = "tuya_v34";
        public override string ElementName => ELEMENT_NAME;

        public class AgentCreator : AgentCreatorBase
        {
            public override IAgent Create() => new TuyaAgentV34(IP, Key) { PermanentConnection = true };
        }

    }

}
