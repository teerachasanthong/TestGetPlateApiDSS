using System;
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

namespace TestGetPlate
{
    public partial class DemoGetPlateV3 : Form
    {
        string dahuaIp = "172.20.50.6"; // เปลี่ยนเป็น IP ของอุปกรณ์ Dahua
        string username = "admin";
        string password = "Admin1234";

        private VlcControl vlcControl;
        string rtspUrl;

        private string plateNumber;
        private string snapshotUrl;
        private string eventUrl;

        private int check = 0;
        private int Number = 0;
        private int i = 0;
        private HttpClient client;
        private CancellationTokenSource cts; // สำหรับหยุดการทำงาน

        public DemoGetPlateV3()
        {
            InitializeComponent();
            InitializeVlc();

            eventUrl = $"http://{dahuaIp}/cgi-bin/snapManager.cgi?action=attachFileProc&channel=1&heartbeat=1&Flags%5B0%5D=Event&Events=%5BTrafficJunction%5D";
            client = new HttpClient(new HttpClientHandler { Credentials = new NetworkCredential(username, password) });
        }

        // // InitializeVlc VLC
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

        // ฟังก์ชันสำหรับตั้งค่า snapshot (ในที่นี้เป็นเพียงตัวอย่าง)
        private void GetSnapshotAsync()
        {
            snapshotUrl = $"http://{dahuaIp}/cgi-bin/snapshot.cgi?channel=1&type=0";
            // เพิ่มโค้ดสำหรับเรียก snapshot หากต้องการ
        }

        // ปุ่ม Start Listening เรียกใช้ ListenForEventsAsync พร้อม CancellationToken
        private async void btnStart_Click(object sender, EventArgs e)
        {
            cts = new CancellationTokenSource();
            try
            {
                await ListenForEventsAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                //MessageBox.Show("การฟัง event ถูกหยุด", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Console.WriteLine("Stop");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ฟังก์ชันฟัง event แบบ real‑time โดยรองรับ CancellationToken
        private async Task ListenForEventsAsync(CancellationToken token)
        {
            using (HttpResponseMessage response = await client.GetAsync(eventUrl, HttpCompletionOption.ResponseHeadersRead, token))
            using (Stream stream = await response.Content.ReadAsStreamAsync())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                txtPlate.Text = "";
                int partIndex = 0;
                while (true)
                {
                    // ใช้ helper สำหรับอ่านบรรทัดที่รองรับ token
                    string line = await ReadLineWithCancellationAsync(reader, token);

                    if (line == null)
                        break; // หมด stream

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    partIndex++;
                    i++;

                    if (line.Contains("Content-Type: text/plain"))
                    {
                        // อ่านข้อมูล event text จนเจอ boundary
                        StringBuilder eventData = new StringBuilder();
                        while (true)
                        {
                            string eventLine = await ReadLineWithCancellationAsync(reader, token);
                            if (eventLine == null || eventLine.StartsWith("--myboundary"))
                                break;
                            eventData.AppendLine(eventLine);
                        }

                        Invoke(new Action(() =>
                        {
                            txtInfo.AppendText(i + $" Event: {line}\r\n");
                        }));

                        plateNumber = ExtractPlateNumber(eventData.ToString());

                        if (check == 1)
                        {
                            txtPlate.Text = plateNumber;
                            Number++;
                            txtNo.Text = Convert.ToString(Number);

                        }

                        //GetSnapshotAsync();
                    }
                    else if (line.Contains("Content-Type: image/jpeg"))
                    {

                        txtInfo.Clear();

                    }
                    
                    Console.WriteLine(line);

                }
            }
        }

        // Helper สำหรับอ่านบรรทัดจาก StreamReader ที่รองรับ CancellationToken
        private async Task<string> ReadLineWithCancellationAsync(StreamReader reader, CancellationToken token)
        {
            var readTask = reader.ReadLineAsync();
            var delayTask = Task.Delay(Timeout.Infinite, token);
            var completedTask = await Task.WhenAny(readTask, delayTask);
            if (completedTask == delayTask)
            {
                // ถ้า token ถูกยกเลิก จะขว้าง OperationCanceledException
                token.ThrowIfCancellationRequested();
            }
            return await readTask;
        }

        // ดึงค่าป้ายทะเบียนจากข้อมูล event โดยใช้ Regular Expression
        private string ExtractPlateNumber(string data)
        {
            Match match = Regex.Match(data, @"Events\[0\]\.TrafficCar\.PlateNumber=(\w+)", RegexOptions.IgnoreCase);
            if (match.Success) 
            {  check = 1;} 
            else 
            {  check = 0;}
            return match.Success ? match.Groups[1].Value : "ไม่พบข้อมูลป้ายทะเบียน";
        }

        private string ExtractVehicleColor(string data)
        {
            Match match = Regex.Match(data, @"Events\[0\]\.TrafficCar\.VehicleColor=(\w+)", RegexOptions.IgnoreCase);
            if (match.Success)
            { check = 1; }
            else
            { check = 0; }
            return match.Success ? match.Groups[1].Value : "ไม่พบข้อมูลป้ายทะเบียน";
        }

        private string ExtractVehicleSignr(string data)
        {
            Match match = Regex.Match(data, @"Events\[0\]\.TrafficCar\.VehicleSign=(\w+)", RegexOptions.IgnoreCase);
            if (match.Success)
            { check = 1; }
            else
            { check = 0; }
            return match.Success ? match.Groups[1].Value : "ไม่พบข้อมูลป้ายทะเบียน";
        }

        // ปุ่ม Stop เรียกใช้เมธอดนี้เพื่อยกเลิกการฟัง event
        private void btnStop_Click_1(object sender, EventArgs e)
        {
            cts?.Cancel();
            txtInfo.Clear();
        }

        private void DemoGetPlateV3_Load(object sender, EventArgs e)
        {
            rtspUrl = "rtsp://" + username + ":" + password + "@" + dahuaIp + ":554/cam/realmonitor?channel=1&subtype=0";
            vlcControl.SetMedia(new Uri(rtspUrl));
            vlcControl.Play();
        }
    }
}