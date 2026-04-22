using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Threading;

namespace TestGetPlate
{
    public partial class DemoGetPlateV2 : Form
    {
        string dahuaIp = "172.20.50.6"; // เปลี่ยนเป็น IP ของอุปกรณ์ Dahua
        string username = "admin";
        string password = "Admin1234";

        private string snapshotUrl;
        private string eventUrl;

        private int n=0;

        private HttpClient client;
        private CancellationTokenSource cts; // สำหรับหยุดการทำงาน

        public DemoGetPlateV2()
        {
            InitializeComponent();
            eventUrl = $"http://{dahuaIp}/cgi-bin/snapManager.cgi?action=attachFileProc&channel=1&heartbeat=1&Flags%5B0%5D=Event&Events=%5BTrafficJunction%5D";
            client = new HttpClient(new HttpClientHandler { Credentials = new NetworkCredential(username, password) });
        }

        // เรียก snapshot (ในที่นี้เป็นแค่ตัวอย่างการตั้งค่า URL)
        private void GetSnapshotAsync()
        {
            snapshotUrl = $"http://{dahuaIp}/cgi-bin/snapshot.cgi?channel=1&type=0";
            // คุณสามารถเพิ่มโค้ดสำหรับเรียก snapshot ตามที่ต้องการได้ที่นี่
        }

        // ฟังก์ชันฟัง event แบบ real-time รับ CancellationToken
        private async Task ListenForEventsAsync()
        {
            try
            {
                using (HttpResponseMessage response = await client.GetAsync(eventUrl, HttpCompletionOption.ResponseHeadersRead))
                using (Stream stream = await response.Content.ReadAsStreamAsync())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    txtPlate.Text = "";
                    string plateNumber = "";
                    int i = 0;
                    while (!reader.EndOfStream)
                    {

                        i++;
                        string line = await reader.ReadLineAsync();

                        if (string.IsNullOrWhiteSpace(line)) continue;

                        if (line.Contains("Content-Type: text/plain"))
                        {
                            StringBuilder eventData = new StringBuilder();
                            while (!reader.EndOfStream)
                            {
                                string eventLine = await reader.ReadLineAsync();
                                if (eventLine.StartsWith("--myboundary")) break;
                                eventData.AppendLine(eventLine);
                            }


                            plateNumber = ExtractPlateNumber(eventData.ToString());
                            txtPlate.Text = plateNumber;

                            GetSnapshotAsync();
                        }
                        else if (line.Contains("Content-Type: image/jpeg"))
                        {
                            txtInfo.Clear();

                            // Debug ค่าดู
                            Invoke(new Action(() =>
                            {
                                txtInfo.AppendText("หยุดการทำงาน");
                            }));

                            //อ่านได้แล้วสั่งให้หยุด
                            //break;
                        }

                        // Debug ค่าดู
                        Invoke(new Action(() =>
                        {
                            txtInfo.AppendText(i + $" Event: {line}\r\n");
                        }));
                    }
                }
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("การฟัง event ถูกหยุด", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ดึงค่าป้ายทะเบียนจากข้อมูล event โดยใช้ Regex
        private string ExtractPlateNumber(string data)
        {
            Match match = Regex.Match(data, @"Events\[0\]\.TrafficCar\.PlateNumber=(\w+)", RegexOptions.IgnoreCase);
            if (match.Success)  { n++; txtNo.Text = Convert.ToString(n); }
            return match.Success ? match.Groups[1].Value : "ไม่พบข้อมูลป้ายทะเบียน";
        }

        // ปุ่ม Stop เพื่อหยุดการฟัง event
        private void btnStop_Click(object sender, EventArgs e)
        {
        }

        // ปุ่ม Start Listening เรียกใช้การฟัง event แบบ real-time
        private async void btnStart_Click(object sender, EventArgs e)
        {
            // สร้าง CancellationTokenSource ใหม่ก่อนเริ่มฟัง
            await ListenForEventsAsync();
            
        }
    }
}