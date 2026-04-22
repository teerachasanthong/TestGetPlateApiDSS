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
    public partial class Form1 : Form
    {
        string dahuaIp = "172.20.50.10"; // เปลี่ยนเป็น IP ของอุปกรณ์ Dahua
        string username = "admin";
        string password = "Admin1234";

        //private HttpListener httpListener;
        //private Task eventTask;

        public string str = "";

        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string url = $"http://{dahuaIp}/cgi-bin/eventManager.cgi?action=attach&codes=%5BTrafficJunction%5D&keepalive=5&heartbeat=3";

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
                            //eventTask = Task.Run(() => ListenForEvents(response));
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
                using (Stream stream = await response.Content.ReadAsStreamAsync())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    //while (!reader.EndOfStream)
                    //{
                    //    string line = await reader.ReadLineAsync();
                    //    if (!string.IsNullOrWhiteSpace(line))
                    //    {
                    //        Invoke(new Action(() =>
                    //        {
                    //            txtEventLog.AppendText($" Event: {line}\r\n");
                    //            str += $"{line}\r\n";
                    //        }));
                    //    }
                    //}
                    str += "@";
                    while (!reader.EndOfStream)
                    {
                        string line = await reader.ReadLineAsync();
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            //ProcessEventData(line);
     
                            Invoke(new Action(() =>
                            {
                                txtEventLog.AppendText($"{line}\r\n");
                                
                            }));

                            str += $"{line}\r\n";
                        }
                    }

                    ConverttoJson(str);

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

        /*
        private void ProcessEventData(string jsonData)
        {
            try
            {
                JObject eventObject = JObject.Parse(jsonData);

                string eventType = eventObject["Code"]?.ToString();
                string plateNumber = eventObject["Data"]?["PlateNumber"]?.ToString();
                string plateColor = eventObject["Data"]?["PlateColor"]?.ToString();
                string vehicleType = eventObject["Data"]?["VehicleType"]?.ToString();
                string timestamp = eventObject["Data"]?["Timestamp"]?.ToString();
                string imageUrl = eventObject["Data"]?["ImageURL"]?.ToString();

                string formattedText = $"📌 **{eventType}**\r\n" +
                                       $"🚗 ป้ายทะเบียน: {plateNumber}\r\n" +
                                       $"🎨 สีรถ: {plateColor}\r\n" +
                                       $"🚙 ประเภท: {vehicleType}\r\n" +
                                       $"⏰ เวลา: {timestamp}\r\n" +
                                       $"📷 รูปภาพ: {imageUrl}\r\n" +
                                       $"-------------------------\r\n";

                Invoke(new Action(() =>
                {
                    txtEventLog.AppendText(formattedText);
                }));
            }
            catch (Exception ex)
            {
                Invoke(new Action(() =>
                {
                    txtEventLog.AppendText($"⚠️ ไม่สามารถแปลงข้อมูล JSON ได้: {ex.Message}\r\n");
                }));
            }
        }
        */

        
        private void ConverttoJson(string str)
        {
            // ดึง JSON จาก `data=...` โดยใช้ Regex
            string pattern = @"data=(\{.*\})";
            Match match = Regex.Match(str, pattern, RegexOptions.Singleline);

            if (match.Success)
            {
                string jsonString = match.Groups[1].Value;

                // แปลงเป็น JSON Object
                var jsonObject = JsonConvert.DeserializeObject<dynamic>(jsonString);

                // แสดงผลลัพธ์
                Console.WriteLine("Extracted JSON:");
                Console.WriteLine(JsonConvert.SerializeObject(jsonObject, Formatting.Indented));

                // ทดลองเข้าถึงค่า JSON
                Console.WriteLine("\nPlate Number: " + jsonObject["TrafficCar"]["PlateNumber"]);
                Console.WriteLine("Vehicle Color: " + jsonObject["TrafficCar"]["VehicleColor"]);
            }
            else
            {
                Console.WriteLine("ไม่พบข้อมูล JSON ในข้อความที่ให้มา!");
            }
        }
        
        private void ProcessEventData(string jsonData)
        {
            try
            {
                var eventData = JsonConvert.DeserializeObject<DahuaEvent>(jsonData);

                //if (eventData != null && eventData.Code == "TrafficJunction")
                //{
                    Invoke(new Action(() =>
                    {
                        txtEventLog.AppendText(eventData.Code);
                        //txtEventLog.AppendText($"📷 ตรวจจับทะเบียน: {eventData.Data.PlateNumber}\r\n");
                        //txtEventLog.AppendText($"🕒 เวลา: {eventData.Data.Timestamp}\r\n");
                        //txtEventLog.AppendText($"🖼 รูปภาพ: {eventData.Data.ImageURL}\r\n");
                        //txtEventLog.AppendText("-----------------------------------\r\n");
                    }));
               // }
            }
            catch (Exception ex)
            {
                Invoke(new Action(() =>
                {
                    txtEventLog.AppendText($" --- JSON Error: {ex.Message}\r\n");
                }));
            }
        }
    
        private void button2_Click(object sender, EventArgs e)
        {
            Console.WriteLine(str);
            Console.WriteLine("----------------------********************");
            ConverttoJson(str);
        }
    }

    public class DahuaEvent
    {
        public string Code { get; set; }
        public string Action { get; set; }
        public EventData Data { get; set; }
    }

    public class EventData
    {
        public string PlateNumber { get; set; }
        public string PlateColor { get; set; }
        public string VehicleType { get; set; }
        public string Timestamp { get; set; }
        public string ImageURL { get; set; }
    }
    /*
    // ✅ สร้าง C# Class สำหรับ Mapping JSON
    public class TrafficEvent
    {
        public string Action { get; set; }
        public string Code { get; set; }
        public CommInfo CommInfo { get; set; }
        public TrafficCar TrafficCar { get; set; }
    }

    public class CommInfo
    {
        public string Country { get; set; }
        public string Province { get; set; }
        public string SnapCategory { get; set; }
    }

    public class TrafficCar
    {
        public string PlateColor { get; set; }
        public string PlateNumber { get; set; }
        public string VehicleColor { get; set; }
        public string VehicleSize { get; set; }
    }
    */
}
