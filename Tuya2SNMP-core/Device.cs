using BToolbox.Helpers;
using BToolbox.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tuya2SNMP.SnmpAdapters;

namespace Tuya2SNMP
{
    public abstract class Device : INotifyPropertyChanged
    {

        public Config Config { get; set; }

        public Device(int index, string name, string type)
        {
            Index = index;
            Name = name;
            Type = type;
        }

        public void Start() => _ = Task.Run(() => EnsureConnectionAsync());

        #region Base data
        public int Index { get; init; }
        public string Name { get; init; }
        public string Type { get; init; }
        #endregion

        #region Connection
        private volatile bool _connected;
        public bool Connected
        {
            get => _connected;
            set
            {
                if (value == _connected)
                    return;
                _connected = value;
                if (_connected)
                {
                    _ = QueryDpsAsync();
                    ConnectionEstablished?.Invoke(this, true);
                }
                else
                {
                    ConnectionLost?.Invoke(this, false);
                }
                RaisePropertyChanged(nameof(Connected));
                UpdateExtendedConnectionStatus();
            }
        }

        public delegate void DeviceConnectionStateChangedHandler(Device device, bool connected);

        public event DeviceConnectionStateChangedHandler ConnectionEstablished;
        public event DeviceConnectionStateChangedHandler ConnectionLost;

        protected virtual void UpdateExtendedConnectionStatus()
        {
            if (Connected)
            {
                ExtendedConnectionStatus = DeviceExtendedConnectionStatus.OK;
                ExtendedConnectionStatusString = EXTENDED_CONNECTION_STATUS_STRING_CONNECTED;
            }
            else
            {
                ExtendedConnectionStatus = DeviceExtendedConnectionStatus.Error;
                ExtendedConnectionStatusString = EXTENDED_CONNECTION_STATUS_STRING_DISCONNECTED;
            }
        }

        private DeviceExtendedConnectionStatus _extendedConnectionStatus = DeviceExtendedConnectionStatus.Unknown;

        public DeviceExtendedConnectionStatus ExtendedConnectionStatus
        {
            get => _extendedConnectionStatus;
            set
            {
                if (value == _extendedConnectionStatus)
                    return;
                _extendedConnectionStatus = value;
                RaisePropertyChanged(nameof(ExtendedConnectionStatus));
            }
        }

        private string _extendedConnectionStatusString = EXTENDED_CONNECTION_STATUS_STRING_UNKNOWN;

        public string ExtendedConnectionStatusString
        {
            get => _extendedConnectionStatusString;
            set
            {
                if (value == _extendedConnectionStatusString)
                    return;
                _extendedConnectionStatusString = value;
                RaisePropertyChanged(nameof(ExtendedConnectionStatusString));
            }
        }

        protected const string EXTENDED_CONNECTION_STATUS_STRING_UNKNOWN = "unknown";
        protected const string EXTENDED_CONNECTION_STATUS_STRING_CONNECTED = "connected";
        protected const string EXTENDED_CONNECTION_STATUS_STRING_DISCONNECTED = "disconnected";

        public abstract string ConnectionInfo { get; }

        public abstract Task ConnectAsync(CancellationToken cancellationToken = default);
        public abstract Task EnsureConnectionAsync(CancellationToken cancellationToken = default);
        #endregion

        #region DPs
        private readonly Dictionary<int, object> _dps = [];

        public void SetDP(int dp, object value) => _ = SetDpAsync(dp, value);
        public bool GetDP(int dp, out object value) => _dps.TryGetValue(dp, out value);

        public bool? GetDPbool(int dp)
            => (GetDP(dp, out object value) && (value is bool boolValue)) ? boolValue : null;

        public int? GetDPinteger(int dp)
            => (GetDP(dp, out object value) && (value is int intValue)) ? intValue : null;

        public string GetDPstring(int dp)
            => (GetDP(dp, out object value) && (value is string strValue)) ? strValue : null;

        public abstract Task QueryDpsAsync(CancellationToken cancellationToken = default);
        public abstract Task SetDpAsync(int dp, object value, CancellationToken cancellationToken = default);
        public abstract Task SetDpsAsync(Dictionary<int, object> dps, CancellationToken cancellationToken = default);

        public delegate void DeviceDpsUpdatedHandler(Device device, Dictionary<int, object> dps);

        public event DeviceDpsUpdatedHandler DpsUpdated;

        protected void OnDpsUpdated(Dictionary<int, object> dps)
        {
            lock (_dps)
            {
                foreach (KeyValuePair<int, object> dp in dps) // replace and recast
                {
                    object newValue = dp.Value.IsNumericType() ? Convert.ToInt32(dp.Value) : dp.Value;
                    dps[dp.Key] = newValue;
                    _dps[dp.Key] = newValue;
                }
            }
            dps.Foreach(kvp => NotifyDpWatchers(kvp.Key, kvp.Value));
            DpsUpdated?.Invoke(this, dps);
        }
        #endregion

        #region DP watchers
        private readonly List<IDpWatcher> _dpWatchers = [];

        internal void SubscribeDpWatcher(IDpWatcher dpWatcher)
            => _dpWatchers.Add(dpWatcher);

        private void NotifyDpWatchers(int dp, object value)
            => _dpWatchers.ForEach(dpw => dpw.DpChanged(this, dp, value));

        public interface IDpWatcher
        {
            void DpChanged(Device device, int dp, object value);
        }
        #endregion

        #region SNMP
        private MySnmpAgent _snmpAgent;
        public DeviceSnmpAdapter Adapter { get; private set; }

        public void SetSnmpAgent(MySnmpAgent snmpAgent)
        {
            if (_snmpAgent != null)
                throw new Exception("SNMP agent already set for this device.");
            _snmpAgent = snmpAgent;
            Adapter = DeviceSnmpAdapterTypeRegistry.GetInstance(Type, this, _snmpAgent);
        }
        #endregion

        #region INotifyPropertyChanged implementation
        public event PropertyChangedDelegate PropertyChanged;

        public void RaisePropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(propertyName);
        #endregion

    }
}
