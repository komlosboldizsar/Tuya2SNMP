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

    internal class WLedSegmentDeviceDeserializer : DeviceDeserializer
    {

        public const string ELEMENT_NAME = "wled_segment";
        public override string ElementName => ELEMENT_NAME;

        protected override Device instantiateElement(XmlNode elementNode, DeserializationContext context, object parent, CommonParams commonParams)
        {
            AgentCreator agentCreator = new()
            {
                IP = elementNode.AttributeAsString(ATTR_IP, context).Mandatory().NotEmpty().Get().Value,
                Segment = (int)elementNode.AttributeAsInt(ATTR_SEGMENT, context).Mandatory().Min(1).Get().Value
            };
            return new(commonParams.Index, commonParams.Name, commonParams.Type, agentCreator);
        }

        public class AgentCreator : Device.IAgentCreator
        {
            public string IP { get; init; }
            public int Segment { get; init; }
            public IAgent Create() => new WLedAgentSegmentProxy(IP, Segment);
        }

        private const string ATTR_IP = "ip";
        private const string ATTR_SEGMENT = "segment";

    }

}
