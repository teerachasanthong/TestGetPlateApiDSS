using System;
using System.Globalization;
using System.IO.Ports;
using System.Windows.Forms;

namespace TestGetPlate
{
    public partial class ReadQRCODE: Form
    {
        private SerialPort serialPort;

        public ReadQRCODE()
        {
            InitializeComponent();
            LoadSerialPorts();
        }

        

        private void LoadSerialPorts()
        {
            // ดึงรายชื่อพอร์ตที่ใช้งานได้
            string[] ports = SerialPort.GetPortNames();
            comboBoxPorts.Items.AddRange(ports);
            if (ports.Length > 0)
            {
                comboBoxPorts.SelectedIndex = 0;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (serialPort == null || !serialPort.IsOpen)
                {
                    string portName = comboBoxPorts.SelectedItem.ToString();
                    serialPort = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One);
                    //serialPort = new SerialPort(portName, 115200, Parity.None, 8, StopBits.One);
                    serialPort.Encoding = System.Text.Encoding.ASCII; // CM80QR มักส่ง ASCII
                    serialPort.DtrEnable = true;
                    serialPort.RtsEnable = true;
                    serialPort.DataReceived += SerialPort_DataReceived;
                    serialPort.Open();

                    lblStatus.Text = "Connected to " + portName;
                    btnConnect.Enabled = false;
                    btnDisconnect.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //int bytesToRead = serialPort.BytesToRead;
            //byte[] buffer = new byte[bytesToRead];
            //serialPort.Read(buffer, 0, bytesToRead);

            //// แปลง byte เป็น string แบบ ASCII (หรือ UTF8 ถ้าใช้)
            //string ascii = System.Text.Encoding.ASCII.GetString(buffer);

            //// หรือ แสดงค่าแบบ HEX
            //string hex = BitConverter.ToString(buffer).Replace("-", " ");

            //this.Invoke(new Action(() =>
            //{
            //    textBoxOutput.AppendText($"[ASCII] {ascii}\r\n");
            //    textBoxOutput.AppendText($"[HEX] {hex}\r\n");
            //}));
            string data = serialPort.ReadExisting();
            // ต้องใช้ Invoke เพราะ UI รันบน thread หลัก
            this.Invoke(new Action(() =>
            {
                textBoxOutput.AppendText(data.Trim() + Environment.NewLine);
            }));
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
                lblStatus.Text = "Disconnected";
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxOutput.Text))
            {
                textBoxOutput.Text = "";
                
            }
        }
    }
}
