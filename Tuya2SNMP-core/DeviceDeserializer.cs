using BToolbox.SNMP;
using BToolbox.XmlDeserializer;
using BToolbox.XmlDeserializer.Attributes;
using BToolbox.XmlDeserializer.Context;
using BToolbox.XmlDeserializer.Exceptions;
using BToolbox.XmlDeserializer.Relations;
using System.Xml;

namespace Tuya2SNMP
{

    public abstract class DeviceDeserializer : ElementDeserializer<Device, Config>
    {

        public interface IDynamicLoad { }

        protected override Device createElement(XmlNode elementNode, DeserializationContext context, object parent)
        {
            CommonParams commonParams = new()
            {
                Index = (int)elementNode.AttributeAsInt(ATTR_INDEX, context).Mandatory().Min(1).Get().Value,
                Name = elementNode.AttributeAsString(ATTR_NAME, context).Mandatory().NotEmpty().Get().Value,
                Type = elementNode.AttributeAsString(ATTR_TYPE, context).Mandatory().NotEmpty().Get().Value
            };
            return instantiateElement(elementNode, context, parent, commonParams);
        }

        protected record CommonParams
        {
            public required int Index;
            public required string Name;
            public required string Type;
        }

        protected abstract Device instantiateElement(XmlNode elementNode, DeserializationContext context, object parent, CommonParams commonParams);

        private const string ATTR_INDEX = "index";
        private const string ATTR_NAME = "name";
        private const string ATTR_TYPE = "type";

    }

}
