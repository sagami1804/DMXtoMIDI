using Haukcode.ArtNet;
using Haukcode.ArtNet.Internal;
using Haukcode.ArtNet.Packets;
using NextMidi.DataElement;
using NextMidi.MidiPort.Output;
using NextMidi.MidiPort.Output.Core;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Channels;

namespace DMXtoMIDI
{
    public partial class Form1 : Form
    {
        private Channel<ReceiveDataPacket>? channel;
        private ArtNetClient? client;
        private CancellationTokenSource? artnetCts;
        private CancellationTokenSource? midiCts;

        private Task? artnetTask;
        private Task? midiTask;

        private IPAddress? localIp;
        private IPAddress? subnetMask;

        private readonly int[] dmxData = new int[512];
        private readonly int[] preDmxData = new int[512];

        private MidiOutPort? midiPort;
        private readonly DataTable dmxTable = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeTable();
            GetLocalIpAndSubnetMask();
            EnumOutput();

            if (localIp != null && subnetMask != null)
                StartArtNet(localIp, subnetMask);
        }

        private void InitializeTable()
        {
            dmxTable.Columns.Add("Channel", typeof(int));
            dmxTable.Columns.Add("Value", typeof(int));

            for (int i = 0; i < 512; i++)
                dmxTable.Rows.Add(i + 1, 0);

            dmxDataGridView.DataSource = dmxTable;
        }

        private void GetLocalIpAndSubnetMask()
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up)
                    continue;

                foreach (var ip in ni.GetIPProperties().UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        localIp = ip.Address;
                        subnetMask = ip.IPv4Mask;

                        ipTextBox.Text = localIp.ToString();
                        subnetTextBox.Text = subnetMask?.ToString();
                        return;
                    }
                }
            }
        }

        private void StartArtNet(IPAddress ip, IPAddress mask)
        {
            _ = StopArtNetAsync();

            channel = Channel.CreateUnbounded<ReceiveDataPacket>();
            artnetCts = new CancellationTokenSource();

            client = new ArtNetClient(
                ip,
                mask,
                channelWriter: async p => await channel.Writer.WriteAsync(p)
            );

            artnetTask = ReceiveDmx(artnetCts.Token);
        }

        private async Task StopArtNetAsync()
        {
            if (artnetCts != null)
            {
                artnetCts.Cancel();

                if (artnetTask != null)
                    await artnetTask;

                artnetCts.Dispose();
                artnetCts = null;
                artnetTask = null;
            }

            client?.Dispose();
            client = null;
        }

        private async Task ReceiveDmx(CancellationToken token)
        {
            if (channel == null) return;

            try
            {
                await foreach (var packet in channel.Reader.ReadAllAsync(token))
                {
                    if (packet.Packet is ArtNetDmxPacket dmx)
                    {
                        BeginInvoke((Action)(() =>
                        {
                            for (int i = 0; i < 512; i++)
                            {
                                int value = dmx.DmxData[i] / 2;
                                dmxData[i] = value;
                                dmxTable.Rows[i][1] = value;
                            }
                        }));
                    }
                }
            }
            catch (OperationCanceledException) { }
        }

        private void EnumOutput()
        {
            MidiDeviceComboBox.Items.Clear();

            int count = MidiOutPort.PortCount;

            for (int i = 0; i < count; i++)
            {
                var name = MidiOutPortHandle.GetPortInformation(i).szPname;
                MidiDeviceComboBox.Items.Add(name);
            }

            if (count > 0)
                MidiDeviceComboBox.SelectedIndex = 0;
        }

        private void MidiPortOpen()
        {
            if (MidiDeviceComboBox.SelectedIndex < 0)
                return;

            if (midiPort != null)
            {
                if (midiPort.IsOpen)
                    midiPort.Close();

                midiPort.Close();
                midiPort = null;
            }

            midiPort = new MidiOutPort(MidiDeviceComboBox.SelectedIndex);
            midiPort.Open();
        }

        private async Task SendMidiLoop(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (midiPort != null && midiPort.IsOpen)
                    {
                        for (int i = 0; i < 512; i++)
                        {
                            if (dmxData[i] != preDmxData[i])
                            {
                                byte channel = (byte)(i / 128);
                                byte number = (byte)(i % 128);
                                byte value = (byte)dmxData[i];

                                midiPort.Send(new ControlEvent
                                {
                                    Channel = channel,
                                    Number = number,
                                    Value = value
                                });

                                preDmxData[i] = dmxData[i];
                            }
                        }
                    }

                    await Task.Delay(22, token);
                }
            }
            catch (OperationCanceledException) { }
        }

        private void IpButton_Click(object sender, EventArgs e)
        {
            try
            {
                var newIp = IPAddress.Parse(ipTextBox.Text);
                var newMask = IPAddress.Parse(subnetTextBox.Text);

                localIp = newIp;
                subnetMask = newMask;

                StartArtNet(localIp, subnetMask);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"IPÝ’èƒGƒ‰[: {ex.Message}");
            }
        }

        private void MidiStartButton_Click(object sender, EventArgs e)
        {
            MidiPortOpen();

            midiCts?.Cancel();

            midiCts = new CancellationTokenSource();
            midiTask = SendMidiLoop(midiCts.Token);
        }

        private void MidiLoadButton_Click(object sender, EventArgs e)
        {
            EnumOutput();
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (midiCts != null)
                {
                    midiCts.Cancel();

                    if (midiTask != null)
                        await midiTask;

                    midiCts.Dispose();
                    midiCts = null;
                    midiTask = null;
                }

                if (midiPort != null)
                {
                    if (midiPort.IsOpen)
                        midiPort.Close();

                    midiPort.Close();
                    midiPort = null;
                }

                if (artnetCts != null)
                {
                    artnetCts?.Cancel();
                    artnetCts?.Dispose();
                    artnetCts = null;

                    client?.Dispose();
                    client = null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Shutdown error: " + ex.Message);
            }
            base.OnFormClosing(e);
        }

        private void ipLabel_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 512; i++)
            {
                dmxData[i] = 0;
            }
        }
    }
}
