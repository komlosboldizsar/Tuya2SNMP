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
using Microsoft.VisualStudio.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tuya2SNMP.Helpers;
using Websocket.Client;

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
                _connectedMRS.Set();
                client.Send("{\"v\":true}");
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
            Debug.WriteLine("Disconnect");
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
                    _attachedProxies.Foreach(p => p.AgentConnectionEstablished());
                else
                    _attachedProxies.Foreach(p => p.AgentConnectionList());
            }
        }

        private readonly AsyncManualResetEvent _connectedMRS = new(false);
        private bool _waitingForFirstMessage = false;

        public void WebsocketMessageReceived(ResponseMessage message)
        {
            if (_waitingForFirstMessage)
            {
                _waitingForFirstMessage = false;
                Connected = true;
            }
            if (message.MessageType != System.Net.WebSockets.WebSocketMessageType.Text)
                return;
            JObject root = JObject.Parse(message.Text);
            _attachedProxies.Foreach(p => p.MessageReceived(root));
        }

        public void WebsocketMessageSend(string message)
            => client.Send(message);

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

    }
}
