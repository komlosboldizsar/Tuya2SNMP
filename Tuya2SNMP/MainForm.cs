using BToolbox.GUI.Forms;
using BToolbox.GUI.Helpers;
using BToolbox.GUI.Tables;
using BToolbox.Logger;
using BToolbox.Model;
using Tuya2SNMP.Tuya;

namespace Tuya2SNMP
{
    internal partial class MainForm : OneInstanceForm
    {

        private readonly Config _config;
        private readonly string _startupError;

        public MainForm() : base() => InitializeComponent();

        public MainForm(Config config, string startupError, bool oneInstanceMode, bool hideOnStartup)
            : base(oneInstanceMode, hideOnStartup)
        {
            _config = config;
            _startupError = startupError;
            InitializeComponent();
            _logRTBManager = new(logTextBox);
        }

        private LogRichTextBoxManager _logRTBManager;

        private void MainForm_Load(object sender, EventArgs e)
        {
            _logRTBManager.Init();
            _logRTBManager.ShowVerboseLogChanged += _logRTBManager_ShowVerboseLogChanged;
            string errorToShow = _startupError;
            if ((errorToShow == null) && (_config == null))
                errorToShow = "Couldn't load configuration, reason unknown.";
            if (errorToShow != null)
            {
                MessageBox.Show(errorToShow, "Initialization error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            initDevicesTable();
        }

        #region Devices table
        private void initDevicesTable()
        {
            Padding devicesTableMargin = devicesTable.Margin;
            mainTableLayoutPanel.Controls.Remove(devicesTable);
            if (!devicesTable.IsDisposed)
                devicesTable.Dispose();

            CustomDataGridView<Device> devicesTableT = new();
            devicesTable = devicesTableT;
            mainTableLayoutPanel.Controls.Add(devicesTable, 0, 0);
            devicesTable.Dock = DockStyle.Fill;
            devicesTable.Margin = devicesTableMargin;
            devicesTableT.InvokeSafe = true;

            CustomDataGridViewColumnDescriptorBuilder<Device> builder;

            builder = new();
            builder.Type(DataGridViewColumnType.TextBox);
            builder.Header("Index");
            builder.Width(100);
            builder.UpdaterMethod((item, cell) => { cell.Value = item.Index; });
            builder.BuildAndAdd(devicesTableT);

            builder = new();
            builder.Type(DataGridViewColumnType.TextBox);
            builder.Header("Name");
            builder.Width(150);
            builder.UpdaterMethod((item, cell) => { cell.Value = item.Name; });
            builder.BuildAndAdd(devicesTableT);

            builder = new();
            builder.Type(DataGridViewColumnType.TextBox);
            builder.Header("Type");
            builder.Width(250);
            builder.UpdaterMethod((item, cell) =>
            {
                cell.Value = $"{item.Type} ({item.Adapter?.TypeNumber.ToString() ?? "unknw."})";
                if (item.Adapter == null)
                    cell.Style.BackColor = Color.Red;
            });
            builder.BuildAndAdd(devicesTableT);

            builder = new();
            builder.Type(DataGridViewColumnType.TextBox);
            builder.Header("IP address");
            builder.Width(150);
            builder.UpdaterMethod((item, cell) => { cell.Value = item.IP; });
            builder.BuildAndAdd(devicesTableT);

            builder = new();
            builder.Type(DataGridViewColumnType.TextBox);
            builder.Header("Connection");
            builder.Width(150);
            builder.UpdaterMethod((item, cell) =>
            {
                if (item.TuyaDevice != null)
                {
                    if (item.TuyaDevice.Connected)
                    {
                        cell.Value = "connected";
                        cell.Style.BackColor = Color.LightGreen;
                    }
                    else
                    {
                        cell.Value = "disconnected";
                        cell.Style.BackColor = Color.LightPink;
                    }
                }
                else
                {
                    cell.Value = "unknwn.";
                    cell.Style.BackColor = Color.Red;
                }

            });
            builder.ExternalUpdateEventSubscriberMethod((item, updater) =>
            {
                if (item.TuyaDevice != null)
                {
                    void subsciber(ITuyaDevice tuyaDevice, bool connected) => updater();
                    item.TuyaDevice.ConnectionEstablished += subsciber;
                    item.TuyaDevice.ConnectionLost += subsciber;
                }
            });
            builder.BuildAndAdd(devicesTableT);

            devicesTableT.BoundCollection = _config.Devices;

        }
        #endregion

        #region Statusbar
        private static void openUrl(string url)
            => System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });

        private void githubLink_Click(object sender, EventArgs e) => openUrl(URL_GITHUB);
        private void toolStripStatusLabel1_Click(object sender, EventArgs e) => openUrl(URL_GITHUB_ISSUEREPORT);

        private const string URL_GITHUB = @"http://github.com/komlosboldizsar/Tuya2SNMP";
        private const string URL_GITHUB_ISSUEREPORT = @"http://github.com/komlosboldizsar/Tuya2SNMP/issues/new";

        private void verboseLogSwitchLabel_Click(object sender, EventArgs e)
            => _logRTBManager.ShowVerboseLog = !_logRTBManager.ShowVerboseLog;

        private void _logRTBManager_ShowVerboseLogChanged(bool show)
            => verboseLogSwitchLabel.Text = "verbose log: " + (show ? "on" : "off");
        #endregion

    }
}