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

    internal abstract class TuyaDeviceDeserializer<TAgentCreator> : DeviceDeserializer
        where TAgentCreator : TuyaDeviceDeserializer<TAgentCreator>.AgentCreatorBase, new()
    {

        protected override Device instantiateElement(XmlNode elementNode, DeserializationContext context, object parent, CommonParams commonParams)
        {
            TAgentCreator agentCreator = new()
            {
                IP = elementNode.AttributeAsString(ATTR_IP, context).Mandatory().NotEmpty().Get().Value,
                Key = elementNode.AttributeAsString(ATTR_KEY, context).Mandatory().NotEmpty().Get().Value
            };
            return new(commonParams.Index, commonParams.Name, commonParams.Type, agentCreator);
        }

        public abstract class AgentCreatorBase : Device.IAgentCreator
        {
            public string IP { get; init; }
            public string Key { get; init; }
            public abstract IAgent Create();
        }

        private const string ATTR_IP = "ip";
        private const string ATTR_KEY = "key";

    }

}
