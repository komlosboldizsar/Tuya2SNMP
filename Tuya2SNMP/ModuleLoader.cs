using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BToolbox.Logger;
using Tuya2SNMP;
using Tuya2SNMP.SnmpAdapters;

namespace easyvlans.Modules
{
    internal class ModuleLoader
    {

        private const string DLL_EXTENSION = ".dll";
        private static readonly Type[] EMPTY_TYPE_ARRAY = [];
        private static readonly object[] EMPTY_OBJECT_ARRAY = [];

        public static void LoadModules()
        {
            DirectoryInfo moduleDirectory = new(Directory.GetCurrentDirectory());
            foreach (FileInfo fileInfo in moduleDirectory.GetFiles())
            {
                if (fileInfo.Extension != DLL_EXTENSION)
                    continue;
                try
                {
                    Assembly assembly = Assembly.LoadFrom(fileInfo.FullName);
                    find<DeviceSnmpAdapter.IDynamicLoad, DeviceSnmpAdapter.IFactory>(assembly, fileInfo, factory => $"SNMP adapter type [{factory.Type}]", DeviceSnmpAdapterTypeRegistry.Register);
                    find<DeviceDeserializer.IDynamicLoad, DeviceDeserializer>(assembly, fileInfo, deserializer => $"device deserializer [{deserializer.ElementName}]", ConfigDeserializer.DevicesDeserializer.Register);
                }
                catch
                {
                    LogDispatcher.E($"Couldn't open module file [{fileInfo.FullName}].");
                }
            }
        }

        private static void find<TSearchInterface, TInstance>(Assembly assembly, FileInfo fileInfo, Func<TInstance, string> stringify, Action<TInstance> register)
        {
            Type typeSearchInterface = typeof(TSearchInterface);
            IEnumerable<TypeInfo> moduleTypeInfos = assembly.DefinedTypes.Where(ti => ti.ImplementedInterfaces.Contains(typeSearchInterface) && !ti.IsAbstract);
            foreach (TypeInfo moduleTypeInfo in moduleTypeInfos)
            {
                ConstructorInfo constuctorInfo = moduleTypeInfo.GetConstructor(EMPTY_TYPE_ARRAY);
                if (constuctorInfo == null)
                    continue;
                if (constuctorInfo.Invoke(EMPTY_OBJECT_ARRAY) is not TInstance instance)
                    continue;
                LogDispatcher.V($"Found {stringify(instance)} in [{fileInfo.FullName}]");
                register(instance);
            }
        }

    }
}
