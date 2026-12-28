using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BToolbox.Helpers;

namespace Tuya2SNMP.Agent
{
    internal class WLedDeviceDebouncer
    {

        private static int DEBOUNCE_INTERVAL_MS = 200;

        private readonly IWLedAgentProxy _proxy;
        private readonly Dictionary<int, object> _dpsCache = new();
        private readonly System.Timers.Timer _timer = new(DEBOUNCE_INTERVAL_MS) { AutoReset = false };

        public WLedDeviceDebouncer(IWLedAgentProxy proxy)
        {
            _proxy = proxy;
            _timer.Elapsed += _timer_Elapsed;
        }

        private void _timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            lock (_dpsCache)
            {
                _proxy.SetDpsImmediate(_dpsCache);
                _dpsCache.Clear();
            }
        }

        public void Prepare(Dictionary<int, object> dps)
        {
            lock (_dpsCache)
            {
                _dpsCache.AddOrReplaceValues(dps);
                _timer.Start();
            }
        }

    }
}
