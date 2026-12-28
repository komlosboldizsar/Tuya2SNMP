using BToolbox.Logger;
using BToolbox.Model;
using BToolbox.OneInstance;
using BToolbox.SNMP;
using BToolbox.XmlDeserializer.Exceptions;
using CommandLine;
using Lextm.SharpSnmpLib.Pipeline;
using Tuya2SNMP.SnmpAdapters;

namespace Tuya2SNMP
{
    internal static class Program
    {

        [STAThread]
        static void Main(string[] args)
        {

            // TODO
            _factoriesToRegister.ToList().ForEach(DeviceSnmpAdapterTypeRegistry.Register);
            _deviceDeserializersToRegister.ToList().ForEach(ConfigDeserializer.DevicesDeserializer.Register);

            Arguments parsedArguments = Parser.Default.ParseArguments<Arguments>(args).Value;

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            _ = new FileLogger()
            {
                MaxSeverity = parsedArguments.VeryVerbose ? null : LogMessageSeverity.Verbose
            };
            LogDispatcher.I("Program started.");

            Config config = null;
            string parsingError = null;
            bool start = true;
            OneInstanceData oneInstanceData = null;

            try
            {
                LogDispatcher.I("Loading configuration...");
                ConfigDeserializer.Deserializer.Register(new OneInstanceDataDeserializer(), (config, oneInstDta) =>
                {
                    oneInstanceData = oneInstDta;
                    OneInstanceGuard.Set("tuya2snmp", oneInstanceData.ID);
                });
                config = (new ConfigDeserializer()).LoadConfig(parsedArguments.ConfigFile ?? DEFAULT_CONFIG_FILE);

            }
            catch (DeserializationException e)
            {
                parsingError = e.Message;
                LogDispatcher.E("XML configuration parsing error: " + e.Message);
                Exception innerEx = e.InnerException;
                while (innerEx != null)
                {
                    parsingError += $"\r\n--------\r\n{innerEx.Message}";
                    LogDispatcher.E("Inner exception: " + e.InnerException.Message);
                }
            }

            if (start = OneInstanceGuard.InitAnyway())
            {
                MySnmpAgent snmpAgent = new(config.SnmpConfig);
                foreach (Device device in config.Devices)
                {
                    device.SetSnmpAgent(snmpAgent);
                    device.Start();
                }
                snmpAgent.ObjectStore.Add(new EndScalarObject());
                snmpAgent.Start();
                bool hideOnStartup = (oneInstanceData?.StartVisible == false);
                if (parsedArguments.Hidden)
                    hideOnStartup = true;
                if (parsedArguments.NotHidden)
                    hideOnStartup = false;
                LogDispatcher.I("Starting GUI...");
                MainForm mainForm = new(config, parsingError, (oneInstanceData != null), parsedArguments.Hidden);
                Application.Run(mainForm);
            }

        }

        private const string DEFAULT_CONFIG_FILE = "config.xml";


        private static readonly DeviceSnmpAdapter.IFactory[] _factoriesToRegister =
        [
            new SimpleRGB.Factory(),
            new SimpleRGBWW.Factory(),
            new WLedGlobal.Factory(),
            new WLedSegment.Factory()
        ];

        private static readonly DeviceDeserializer[] _deviceDeserializersToRegister = [
            new TuyaV34DeviceDeserializer(),
            new TuyaV35DeviceDeserializer(),
            new WLedGlobalDeviceDeserializer(),
            new WLedSegmentDeviceDeserializer()
        ];

    }
}