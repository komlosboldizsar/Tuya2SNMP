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

    internal abstract class TuyaDeviceDeserializer : DeviceDeserializer
    {

        protected override Device instantiateElement(XmlNode elementNode, DeserializationContext context, object parent, CommonParams commonParams)
        {
            TuyaCommonParams tuyaCommonParams = new() {
                IP = elementNode.AttributeAsString(ATTR_IP, context).Mandatory().NotEmpty().Get().Value,
                Key = elementNode.AttributeAsString(ATTR_KEY, context).Mandatory().NotEmpty().Get().Value
            };
            return instantiateTuyaElement(elementNode, context, parent, commonParams, tuyaCommonParams);
        }

        protected record TuyaCommonParams
        {
            public string IP;
            public string Key;
        }

        protected abstract Device instantiateTuyaElement(XmlNode elementNode, DeserializationContext context, object parent, CommonParams commonParams, TuyaCommonParams tuyaCommonParams);

        private const string ATTR_IP = "ip";
        private const string ATTR_KEY = "key";

    }

}
