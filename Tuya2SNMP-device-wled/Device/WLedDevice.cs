using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BToolbox.Helpers;
using BToolbox.Model;
using Lextm.SharpSnmpLib;
using Microsoft.VisualStudio.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tuya2SNMP.Helpers;
using Websocket.Client;
using static Tuya2SNMP.Agent.WLedDeviceGlobalProxy;

namespace Tuya2SNMP.Agent
{

    public class WLedDevice : IDisposable
    {

        private static Dictionary<string, WLedDevice> _agentsByIp = new();
        public static WLedDevice GetByIp(string ip) => _agentsByIp.GetAnyway(ip, (ip) => new(ip));

        public string IP { get; private set; }

        public int ConnectionTimeout { get; set; } = 5000;
        public int HeartbeatInterval { get; set; } = 5000;
        public int SecondsBeforeDisconnect { get; set; } = 15;

        public WLedDevice(string ip)
        {
            IP = ip;
            _ = Task.Run(HeartbeatTaskAsync);
        }

        private WebsocketClient client = null;

        public async Task ConnectAsync(CancellationToken cancellationToken = default)
        {
            if (client == null)
            {
                _connectedMRS.Reset();
                _waitingForFirstMessage = true;
                Uri uri = new($"ws://{IP}/ws");
                client = new WebsocketClient(uri)
                {
                    ConnectTimeout = TimeSpan.FromMilliseconds(ConnectionTimeout),
                    ReconnectTimeout = null //TimeSpan.FromSeconds(SecondsBeforeDisconnect)
                };
                client.MessageReceived.Subscribe(WebsocketMessageReceived);
                await client.StartOrFail();
                client.DisconnectionHappened.Subscribe(async (info) => await DisconnectAsync());
                SendAllQuery();
            }
        }

        public async Task EnsureConnectionAsync(CancellationToken cancellationToken = default)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (!_connectedMRS.IsSet)
                    await ConnectAsync(cancellationToken);
                await Task.Delay(5000, cancellationToken);
            }
        }

        public async Task DisconnectAsync()
        {
            if (!Connected)
                return;
            Connected = false;
            _connectedMRS.Reset();
            _waitingForFirstMessage = false;
            try
            {
                await client?.Stop(System.Net.WebSockets.WebSocketCloseStatus.NormalClosure, "disconnect");
            }
            catch { }
            client?.Dispose();
            client = null;
        }

        private async Task HeartbeatTaskAsync()
        {
            while (true)
            {
                if ((DateTime.Now - _lastSeen).TotalSeconds > SecondsBeforeDisconnect)
                    await DisconnectAsync();
                if (_connectedMRS.IsSet)
                    SendAllQuery();
                await Task.Delay(HeartbeatInterval);
            }
        }

        private DateTime _lastSeen;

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
                    _connectedMRS.Set();
                    _attachedProxies.Foreach(p => p.AgentConnectionEstablished());
                }
                else
                {
                    _connectedMRS.Reset();
                    _attachedProxies.Foreach(p => p.AgentConnectionLost());
                }
            }
        }

        private readonly AsyncManualResetEvent _connectedMRS = new(false);
        private bool _waitingForFirstMessage = false;

        public void SendAllQuery() => client.Send("{\"v\":true}");

        public void WebsocketMessageReceived(ResponseMessage message)
        {
            _lastSeen = DateTime.Now;
            if (_waitingForFirstMessage)
            {
                _waitingForFirstMessage = false;
                Connected = true;
            }
            if (message.MessageType != System.Net.WebSockets.WebSocketMessageType.Text)
                return;
            JObject root = JObject.Parse(message.Text);
            int segmentCount = (root.SelectToken($"{WLedDeviceJsonHelpers.JSON_STATE}.{WLedDeviceJsonHelpers.JSON_SEG}") is JArray rootSeg) ? rootSeg.Count : 0;
            _attachedProxies.Foreach(p => p.AgentSegmentCountChange(segmentCount));
            _attachedProxies.Foreach(p => p.MessageReceived(root));
        }

        public void WebsocketMessageSend(string message)
        {
            client.Send(message);
            resetAutosaveTimer();
        }

        public void WebsocketMessageSendNoAutosave(string message) => client.Send(message);

        public void Dispose()
        {
            client?.Stop(System.Net.WebSockets.WebSocketCloseStatus.NormalClosure, "dispose");
            client?.Dispose();
            client = null;
        }

        private readonly List<IWLedAgentProxy> _attachedProxies = new();

        internal void AttachProxy(IWLedAgentProxy proxy)
        {
            if (_attachedProxies.Contains(proxy))
                return;
            _attachedProxies.Add(proxy);
        }

        #region Autosave
        private AutosaveData _autosaveData;

        internal void SetAutosave(AutosaveData autosaveData)
        {
            if (_autosaveData != null)
                return;
            _autosaveData = autosaveData;
            initAutosaveTimer();
        }

        private void initAutosaveTimer()
        {
            if (_autosaveData == null)
                return;
            _autosaveTimer = new(_autosaveData.Delay) { AutoReset = false };
            _autosaveTimer.Elapsed += autosaveTimerElapsed;
        }

        private void resetAutosaveTimer()
        {
            if (_autosaveData == null)
                return;
            _autosaveTimer.Start();
        }

        private void autosaveTimerElapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            JObject root = new();
            WLedDeviceJsonHelpers.SaveToPreset(root, _autosaveData.Preset);
            WebsocketMessageSendNoAutosave(root.ToString(Formatting.None));
        }

        private System.Timers.Timer _autosaveTimer;
        #endregion

    }
}
