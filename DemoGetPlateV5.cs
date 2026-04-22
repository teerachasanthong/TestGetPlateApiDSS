using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vlc.DotNet.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace TestGetPlate
{
    public partial class DemoGetPlateV5 : Form
    {
        string dahuaIp = "172.20.50.10"; // เปลี่ยนเป็น IP ของอุปกรณ์ Dahua
        string username = "admin";
        string password = "Admin1234";

        private VlcControl vlcControl;
        string rtspUrl;

        private int check = 0;
        private int Number = 0;
        private int i = 0;

        private string plateNumber;
        private string eventUrl;
        private HttpClient client;
        private CancellationTokenSource cts; // สำหรับหยุดการทำงาน

        public DemoGetPlateV5()
        {
            InitializeComponent();
            InitializeVlc();
            // URL ของ API ส่งข้อมูลแบบ streaming
            eventUrl = $"http://{dahuaIp}/cgi-bin/snapManager.cgi?action=attachFileProc&channel=1&heartbeat=1&Flags%5B0%5D=Event&Events=%5BTrafficJunction%5D";
            client = new HttpClient(new HttpClientHandler { Credentials = new NetworkCredential(username, password) });
        }

        private void InitializeVlc()
        {
            // ระบุที่อยู่ไลบรารี VLC
            var vlcLibDirectory = new DirectoryInfo(@"C:\Program Files (x86)\VideoLAN\VLC");

            if (!vlcLibDirectory.Exists)
            {
                MessageBox.Show("VLC ไม่ได้ติดตั้ง กรุณาติดตั้ง VLC ก่อน", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // สร้าง VlcControl
            vlcControl = new VlcControl();
            vlcControl.Dock = DockStyle.Fill;  // ปรับให้เต็มพื้นที่ Panel
            panel1.Controls.Add(vlcControl);  // เพิ่มเข้าไปใน Panel

            vlcControl.VlcLibDirectory = vlcLibDirectory;
            vlcControl.EndInit();
        }
        // ฟังก์ชันฟัง event
        private async Task ListenForEventsAsync(CancellationToken token)
        {
            try
            {
                using (HttpResponseMessage response = await client.GetAsync(eventUrl, HttpCompletionOption.ResponseHeadersRead, token))
                using (Stream stream = await response.Content.ReadAsStreamAsync())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    txtPlate.Text = "";
                    while (!token.IsCancellationRequested)
                    {
                        string line = await ReadLineWithCancellationAsync(reader, token);
                        if (line == null) break; // Stream ปิด
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        i++;

                        if (line.Contains("Content-Type: text/plain"))
                        {
                            StringBuilder eventData = new StringBuilder();
                            while (true)
                            {
                                string eventLine = await ReadLineWithCancellationAsync(reader, token);
                                if (eventLine == null || eventLine.StartsWith("--myboundary"))
                                    break;
                                eventData.AppendLine(eventLine);
                            }

                            plateNumber = ExtractPlateNumber(eventData.ToString());

                            if (check == 1)
                            {
                                txtPlate.Text = plateNumber;
                                Number++;
                                txtNo.Text = Number.ToString();
                            }
                        }

                        // แสดง event log บน UI
                        txtInfo.Invoke((MethodInvoker)(() => txtInfo.AppendText($"{i} Event: {line}\r\n")));
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error listening to events: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // อ่านบรรทัดจาก StreamReader แบบรองรับ CancellationToken
        private async Task<string> ReadLineWithCancellationAsync(StreamReader reader, CancellationToken token)
        {
            Task<string> readTask = reader.ReadLineAsync();
            Task cancelTask = Task.Delay(Timeout.Infinite, token);

            Task completedTask = await Task.WhenAny(readTask, cancelTask);

            if (completedTask == cancelTask)
            {
                // ถ้า token ถูกยกเลิกก่อน อ่านไม่เสร็จ ให้โยน Exception
                token.ThrowIfCancellationRequested();
            }

            return await readTask;
        }

        // ดึงค่าป้ายทะเบียนจากข้อมูล event
        private string ExtractPlateNumber(string data)
        {
            Match match = Regex.Match(data, @"Events\[0\]\.TrafficCar\.PlateNumber=(\w+)", RegexOptions.IgnoreCase);
            check = match.Success ? 1 : 0;
            return match.Success ? match.Groups[1].Value.Trim() : "ไม่พบข้อมูลป้ายทะเบียน";
        }


        // ปุ่ม Start Listening
        private async void btnStart_Click(object sender, EventArgs e)
        {
            cts = new CancellationTokenSource();
            try
            {
                await ListenForEventsAsync(cts.Token);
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

        // ปุ่ม Stop
        private void btnStop_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            txtInfo.Clear();
        }

        private void DemoGetPlateV5_Load(object sender, EventArgs e)
        {
            rtspUrl = "rtsp://" + username + ":" + password + "@" + dahuaIp + ":554/cam/realmonitor?channel=1&subtype=0";
            vlcControl.SetMedia(new Uri(rtspUrl));
            vlcControl.Play();
        }
    }
}
