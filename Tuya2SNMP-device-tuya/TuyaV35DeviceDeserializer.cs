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

    public class TuyaV35DeviceDeserializer : TuyaDeviceDeserializer, DeviceDeserializer.IDynamicLoad
    {

        public const string ELEMENT_NAME = "tuya_v35";
        public override string ElementName => ELEMENT_NAME;

        protected override Device instantiateTuyaElement(XmlNode elementNode, DeserializationContext context, object parent, CommonParams commonParams, TuyaCommonParams tuyaCommonParams)
            => new TuyaDeviceV35(commonParams.Index, commonParams.Name, commonParams.Type, tuyaCommonParams.IP, tuyaCommonParams.Key);

    }

}
