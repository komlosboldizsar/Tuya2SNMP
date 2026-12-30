using System.Text.Json.Nodes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tuya2SNMP.WLed;

namespace Tuya2SNMP.Agent
{
    internal static class WLedDeviceJsonHelpers
    {

        public const string JSON_STATE = "state";
        public const string JSON_SEG = "seg";
        public const string JSON_SEG_ID = "id";
        public const string JSON_SEG_START = "start";
        public const string JSON_SEG_STOP = "stop";

        public static void WriteToRoot<T>(Dictionary<int, object> dps, JObject root, int dp, string propertyName)
        {
            if (dps.TryGetValue(dp, out object value) && (value is T))
                root.Add(new JProperty(propertyName, value));
        }

        public static void WriteColorToArray(Dictionary<int, object> dps, JArray colorsArray, int dpR, int dpG, int dpB, ref int[] cache)
        {
            JArray colorArray = new();
            int[] dpsArray = new int[] { dpR, dpG, dpB };
            int found = 0;
            for (int i = 0; i < 3; i++)
            {
                if (dps.TryGetValue(dpsArray[i], out object value) && (value is int intValue))
                {
                    cache[i] = intValue;
                    found++;
                }
                colorArray.Add(new JValue(cache[i]));
            }
            colorsArray.Add((found > 0) ? colorArray : new JArray());
        }

        public static void ReadBoolFromRoot(Dictionary<int, object> dps, JObject root, int dp, string propertyName)
        {
            if (root.TryGetValue(propertyName, out JToken property) && (property.Type == JTokenType.Boolean))
                dps.Add(dp, property.Value<bool>());
        }

        public static void ReadIntFromRoot(Dictionary<int, object> dps, JObject root, int dp, string propertyName)
        {
            if (root.TryGetValue(propertyName, out JToken property) && (property.Type == JTokenType.Integer))
                dps.Add(dp, property.Value<int>());
        }

        public static void ReadColorFromRoot(Dictionary<int, object> dps, JObject root, int dpR, int dpG, int dpB, string propertyName, int subIndex, ref int[] cache)
        {
            if (!root.TryGetValue(propertyName, out JToken property))
                return;
            if (property is not JArray propertyArray)
                return;
            if (subIndex >= propertyArray.Count)
                return;
            JToken color = propertyArray[subIndex];
            if (color is not JArray colorArray)
                return;
            if (colorArray.Count != 3)
                return;
            for (int i = 0; i < 3; i++)
                if (colorArray[i].Type != JTokenType.Integer)
                    return;
            for (int i = 0; i < 3; i++)
                cache[i] = colorArray[i].Value<int>();
            dps.Add(dpR, cache[0]);
            dps.Add(dpG, cache[1]);
            dps.Add(dpB, cache[2]);
        }

        private static string JSON_PSAVE = "psave";
        private static string JSON_SB = "sb";
        private static string JSON_IB = "ib";
        private static string JSON_SC = "sc";

        public static void SaveToPreset(JObject root, int preset)
        {
            root.Add(new JProperty(JSON_PSAVE, preset));
            root.Add(new JProperty(JSON_SB, true));
            root.Add(new JProperty(JSON_IB, true));
            root.Add(new JProperty(JSON_SC, true));
        }

    }
}