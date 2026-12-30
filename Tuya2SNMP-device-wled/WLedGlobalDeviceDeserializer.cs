using System.Windows.Input;
using System.Xml;
using BToolbox.SNMP;
using BToolbox.XmlDeserializer;
using BToolbox.XmlDeserializer.Attributes;
using BToolbox.XmlDeserializer.Context;
using BToolbox.XmlDeserializer.Exceptions;
using BToolbox.XmlDeserializer.Helpers;
using BToolbox.XmlDeserializer.Relations;
using Lextm.SharpSnmpLib;
using Tuya2SNMP.Agent;

namespace Tuya2SNMP
{

    public class WLedGlobalDeviceDeserializer : DeviceDeserializer, DeviceDeserializer.IDynamicLoad
    {

        public const string ELEMENT_NAME = "wled_global";
        public override string ElementName => ELEMENT_NAME;

        protected override Device instantiateElement(XmlNode elementNode, DeserializationContext context, object parent, CommonParams commonParams)
        {

            string ip = elementNode.AttributeAsString(ATTR_IP, context).Mandatory().NotEmpty().Get().Value;

            WLedDeviceGlobalProxy.AutosaveData autosaveData = null;
            XmlNode autosaveNode = elementNode[NODE_AUTOSAVE];
            if (autosaveNode != null)
            {
                autosaveData = new(
                    /* Preset = */ (int)autosaveNode.AttributeAsInt(ATTR_AUTOSAVE_PRESET, context).Mandatory().Min(0).Max(250).Get().Value,
                    /* Delay = */ (int)autosaveNode.AttributeAsInt(NODE_AUTOSAVE_DELAY, context).Mandatory().Min(0).Get().Value
                );
            }
            
            return new WLedDeviceGlobalProxy(commonParams.Index, commonParams.Name, commonParams.Type, ip, autosaveData);

        }

        private const string ATTR_IP = "ip";
        private const string NODE_AUTOSAVE = "autosave";
        private const string ATTR_AUTOSAVE_PRESET = "preset";
        private const string NODE_AUTOSAVE_DELAY = "delay";

    }

}
