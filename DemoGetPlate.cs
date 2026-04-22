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

namespace TestGetPlate
{
    public partial class DemoGetPlate : Form
    {
        string dahuaIp = "172.20.50.6"; // เปลี่ยนเป็น IP ของอุปกรณ์ Dahua
        string username = "admin";
        string password = "Admin1234";

        public string str = "";

        private string eventUrl;
        private HttpClient client;

        //private HttpListener httpListener;
        private Task eventTask;
        public DemoGetPlate()
        {
            InitializeComponent();
        }

        
        private async void GetPlate()
        {

            string url = $"http://{dahuaIp}/cgi-bin/snapManager.cgi?action=attachFileProc&channel=1&heartbeat=3&Flags%5B0%5D=Event&Events=%5BTrafficJunction%5D";

            Console.WriteLine(url);

            try
            {
                using (HttpClientHandler handler = new HttpClientHandler { Credentials = new NetworkCredential(username, password) })
                {
                    handler.PreAuthenticate = true;
                    handler.AllowAutoRedirect = true;

                    using (HttpClient client = new HttpClient(handler))
                    {
                        HttpResponseMessage response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

                        Console.WriteLine(response.StatusCode);

                        if (response.IsSuccessStatusCode)
                        {
                            txtEventLog.AppendText("เริ่มรับข้อมูล Event จากกล้อง...\r\n");
                            await ListenForEvents(response);
                        }
                        else
                        {
                            txtEventLog.AppendText($" ไม่สามารถเชื่อมต่อ API ได้: {response.StatusCode}\r\n");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                txtEventLog.AppendText($" เกิดข้อผิดพลาด: {ex.Message}\r\n");
            }
        }
        
        private async Task ListenForEvents(HttpResponseMessage response)
        {
            try
            {
                int i = 0;
               

                using (Stream stream = await response.Content.ReadAsStreamAsync())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    while (!reader.EndOfStream)
                    {
                        string line = await reader.ReadLineAsync();
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            i++;
                            Invoke(new Action(() =>
                            {
                                txtEventLog.AppendText(i+ $" Event:{line}\r\n");
                                Console.WriteLine(str += $"{line}\r\n");
                            }));

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Invoke(new Action(() =>
                {
                    txtEventLog.AppendText($" ขาดการเชื่อมต่อ: {ex.Message}\r\n");
                }));
            }
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            GetPlate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Console.WriteLine(str);
        }
    }
}
    
