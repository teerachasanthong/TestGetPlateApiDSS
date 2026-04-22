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

namespace TestGetPlate
{
    public partial class DemoGetPlateV4 : Form
    {
        string dahuaIp = "172.20.50.6"; // เปลี่ยนเป็น IP ของอุปกรณ์ Dahua
        string username = "admin";
        string password = "Admin1234";

        private string plateNumber;
        private string eventUrl;
        private HttpClient client;
        private CancellationTokenSource cts; // สำหรับหยุดการทำงาน

        public DemoGetPlateV4()
        {
            InitializeComponent();
            InitializeComponent();
            // URL ของ API ส่งข้อมูลแบบ streaming
            eventUrl = $"http://{dahuaIp}/cgi-bin/snapManager.cgi?action=attachFileProc&channel=1&heartbeat=1&Flags%5B0%5D=Event&Events=%5BTrafficJunction%5D";
            client = new HttpClient(new HttpClientHandler { Credentials = new NetworkCredential(username, password) });

        }


        private string ExtractPlateNumber(string data)
        {
            Match match = Regex.Match(data, @"Events\[0\]\.TrafficCar\.PlateNumber=(\w+)", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : "ไม่พบข้อมูลป้ายทะเบียน";
        }


    }
}
