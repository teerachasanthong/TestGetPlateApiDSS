using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TestGetPlate
{
    public partial class DemoGetApiDSS : Form
    {


        private string ipaddrss_dss = "172.20.X.X";
        private string apiauthorize => $"http://{ipaddrss_dss}/brms/api/v1.0/accounts/authorize";

        private string userDSS = "system";
        private string passDSS = "XXXX";
        private string token;
        private string temp4;

        private DataTable mainTable;
        private JArray pageDataArray;


        public DemoGetApiDSS()
        {
            InitializeComponent();
        }

        private  void btnStart_Click(object sender, EventArgs e)
        {
            LoginDSS();
        }

        private async void LoginDSS ()
        {
            try
            {
                var response = await SendPostRequest(apiauthorize, new { userName = userDSS, ipAddress = "", clientType = "WINPC_V2" });
                dynamic responseObj = JsonConvert.DeserializeObject(response);

                string signature = GenerateSignature(userDSS, passDSS, responseObj.realm.ToString(), responseObj.randomKey.ToString());

                var Second_Response = await SendPostRequest(apiauthorize, new
                {
                    //mac = "A0:48:1C:92:51:78",
                    signature,
                    userName = userDSS,
                    randomKey = responseObj.randomKey.ToString(),
                    publicKey = responseObj.publickey.ToString(),
                    encryptType = "MD5",
                    ipAddress = "",
                    clientType = "WINPC_V2",
                    userType = "0"
                });

                dynamic tokenResponse = JsonConvert.DeserializeObject(Second_Response);
                token = tokenResponse.token;

                txtToken.Text = token.ToString();

                txtResponse.AppendText($"Token: {tokenResponse}\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }

        }
        private async void btnGetAPI_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime SelectDtStart = new DateTime(dptStart.Value.Year, dptStart.Value.Month, dptStart.Value.Day, 00, 00,00);
                DateTime SelectDtStop = new DateTime(dptEnd.Value.Year, dptEnd.Value.Month, dptEnd.Value.Day,23,59,59);

                // แปลง DateTime เป็นวินาที (Unix Timestamp)
                long startTimestamp = new DateTimeOffset(SelectDtStart).ToUnixTimeSeconds();
                long endTimestamp = new DateTimeOffset(SelectDtStop).ToUnixTimeSeconds();

                // แสดงค่า
                Console.WriteLine($"Start Timestamp: {startTimestamp}");
                Console.WriteLine($"End Timestamp: {endTimestamp}");

                string apiEndpoint = txtAPI.Text.Trim();


                // ตำแหน่งที่ต้องการกรอง ดึงข้อมูลเฉพาะ Line เช่น 7 , 8
                List<string> channelIdsList = new List<string> {"1000049$1$0$0"};


                //Parameter ที่ต้องส่งให้ API แบบ Json
                var response = await SendPostRequestWithToken(apiEndpoint, new
                {
                    page = "1",
                    pageSize = "1000",
                    startTime = startTimestamp,
                    endTime = endTimestamp,
                    //channelIds = channelIdsList,  // <<<<< object, not array!
                    plateNoMatchMode = "0",
                    //status = "1",
                }, token);


            
                dynamic responseObj = JsonConvert.DeserializeObject(response);

                int code = responseObj.code;
                string desc = responseObj.desc;

                if (responseObj != null)
                {

                    if (code == 1000)
                    {
                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(JsonConvert.SerializeObject(responseObj.data.pageData));

                        //foreach (DataRow row in dt.Rows)
                        //{
                        //    if (long.TryParse(row["captureTime"]?.ToString(), out long ts))
                        //    {
                        //        DateTime dtTime = DateTimeOffset.FromUnixTimeSeconds(ts).LocalDateTime;
                        //        row["captureTime"] = dtTime.ToString("yyyy-MM-dd HH:mm:ss");
                        //    }
                        //    else
                        //    {
                        //        row["captureTime"] = "Invalid Timestamp";
                        //    }
                        //}


                        dgvShow.DataSource = dt;

                    }
                    else if(code == 7000)
                    {
                        MessageBox.Show($"Error Code : {code} {desc}");
                        dgvShow.DataSource = null;
                    }
                }
                else
                {
                    dgvShow.DataSource = null;
                }
                       
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                dgvShow.DataSource = null;
            }
        }


        private async Task<string> SendPostRequest(string url, object requestData)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                Console.WriteLine(JsonConvert.SerializeObject(requestData));

                var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                return await response.Content.ReadAsStringAsync();
            }
        }

        private async Task<string> SendPostRequestWithToken(string url, object requestData, string token)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Accept-Language", "en");
                client.DefaultRequestHeaders.Add("X-Subject-Token", token);

                string json = JsonConvert.SerializeObject(requestData);
                Console.WriteLine(json);

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(url, content);

                // ตรวจสอบเฉพาะ StatusCode == 200
                if (response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    //string errorMsg = $"Request failed with status: {response.StatusCode}, content: {await response.Content.ReadAsStringAsync()}";
                    //Console.WriteLine(errorMsg);
                    //return errorMsg;
                    return await response.Content.ReadAsStringAsync();
                    // หรือถ้าต้องการ throw error:
                    // throw new HttpRequestException(errorMsg);
                }
            }
        }

        private async Task<string> SendGetRequestWithTokenNotParam(string url, string token)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Accept-Language", "en");
                client.DefaultRequestHeaders.Add("X-Subject-Token", token);

                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    return $"Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                }
            }
        }

        private async Task<string> SendDeleteRequestWithToken(string url, string token)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Accept-Language", "en");
                client.DefaultRequestHeaders.Add("X-Subject-Token", token);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Delete,
                    RequestUri = new Uri(url)
                };

                var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    return await response.Content.ReadAsStringAsync();
                }
            }
        }

        private string GenerateSignature(string userName, string password, string realm, string randomKey)
        {
            string hashedPassword = GetMd5Hash(password);
            string temp2 = GetMd5Hash(userName + hashedPassword);
            string temp3 = GetMd5Hash(temp2);
            temp4 = GetMd5Hash($"{userName}:{realm}:{temp3}");
            return GetMd5Hash(temp4 + ":" + randomKey);
        }

        private string GenerateSignatureUpdateToken(string temp4, string token)
        {
            
            return  GetMd5Hash(temp4 + ":" + token);
             
        }

        private string GetMd5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
   
            try
            {
                string signature_update = GenerateSignatureUpdateToken(temp4, token);
                string url_update_token = "http://172.20.100.9/brms/api/v1.0/accounts/updateToken";

                var Update_Response = await SendPostRequestWithToken(url_update_token, new
                {
                    signature = signature_update

                }, token);

                dynamic tokenUpdateResponse = JsonConvert.DeserializeObject(Update_Response);
                int code = tokenUpdateResponse.code;

                Console.WriteLine(tokenUpdateResponse);

                token = tokenUpdateResponse.data.token;

                txtToken.Text = token.ToString();
                txtResponse.AppendText($"Token: {Update_Response}\r\n");
                   

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
               

        }

        private async void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                string url_update_token = "http://172.20.100.9/brms/api/v1.0/accounts/unauthorize";

                var Update_Response = await SendPostRequestWithToken(url_update_token, new
                {

                }, token);

                dynamic LogoutResponse = JsonConvert.DeserializeObject(Update_Response);
                Console.WriteLine(Update_Response);
                int code = LogoutResponse.code;

                if (LogoutResponse != null)
                {

                    if (code == 1000)
                    {
                        token = "";

                        txtToken.Text = "";
                        txtResponse.AppendText($"Response: {LogoutResponse}\r\n");
                    }
                    else 
                    {

                        token = "";

                        txtToken.Text = "";
                        txtResponse.AppendText($"Response: {LogoutResponse}\r\n");
                    }

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnCls_Click(object sender, EventArgs e)
        {
            dgvShow.DataSource = null;
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
               
                string apiEndpoint = txtAPI.Text.Trim();

                //Parameter ที่ต้องส่งให้ API แบบ Json
                var response = await SendGetRequestWithTokenNotParam(apiEndpoint,token);

                dynamic responseObj = JsonConvert.DeserializeObject(response);

                pageDataArray = (JArray)responseObj.data.pageData;

                int code = responseObj.code;
                string desc = responseObj.desc;

                Console.WriteLine($"{responseObj}");

                if (responseObj != null)
                {

                    if (code == 1000)
                    {
                        //var table = new DataTable();

                        var cleanedList = new List<Dictionary<string, object>>();

                        foreach (var item in responseObj.data.pageData)
                        {
                            var dict = new Dictionary<string, object>();

                            foreach (var prop in item)
                            {
                                // ไม่ดึงค่าที่เป็น object หรือ array (เช่น personInfo, orgInfos ฯลฯ)
                                if (prop.Value is Newtonsoft.Json.Linq.JValue)
                                {
                                    dict[prop.Name] = prop.Value.ToString();
                                }
                            }

                            cleanedList.Add(dict);
                        }

                        // แปลง List เป็น DataTable
                        string jsonCleaned = JsonConvert.SerializeObject(cleanedList);
                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(jsonCleaned);

                        // แสดงผลบน DataGridView
                        dgvShow.DataSource = dt;


                    }
                    else if (code == 7000)
                    {
                        MessageBox.Show($"Error Code : {code} - {desc}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dgvShow.DataSource = null;
                    }
                }
                else
                {
                    dgvShow.DataSource = null;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                dgvShow.DataSource = null;
            }
        }

        private async void btnGetAll_Click(object sender, EventArgs e)
        {
            try
            {

                string apiEndpoint = txtApiGetEntGro.Text.Trim();

                //Parameter ที่ต้องส่งให้ API แบบ Json
                var response = await SendGetRequestWithTokenNotParam(apiEndpoint, token);

                dynamic responseObj = JsonConvert.DeserializeObject(response);

                

                int code = responseObj.code;
                string desc = responseObj.desc;

                Console.WriteLine($"{responseObj}");

                if (responseObj != null)
                {

                    if (code == 1000)
                    {

                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(JsonConvert.SerializeObject(responseObj.data.results));

                        // แสดงผลบน DataGridView
                        dgvShow.DataSource = dt;


                    }
                    else if (code == 7000)
                    {
                        MessageBox.Show($"Error Code : {code} - {desc}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dgvShow.DataSource = null;
                    }
                }
                else
                {
                    dgvShow.DataSource = null;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                dgvShow.DataSource = null;
            }
        }

        private async void btnPost_Click(object sender, EventArgs e)
        {
            string url = txtApiPost.Text.Trim();
            string plateNo = txtplateNo.Text.Trim();

            var requestData = new
            {
                enableSurveyGroup = "0",
                enableEntranceGroup = "1",
                person = new
                {
                    personId = "",
                    remark = "",
                    companyName = "",
                    email = "",
                    enableParkingSpaceQuota = "0",
                    parkingSpaceQuota = "0",
                    tel = ""
                },
                vehicles = new[]
                {
                new {
                    id = "",
                    plateNo = plateNo, // เลขทะเบียน
                    vehicleColor = "100",
                    vehicleBrand = "-1",
                    remark = "เพิ่มจาก API",
                    entranceStartTime = "-1",
                    entranceEndTime = "-1",
                    entranceLongTerm = "1",
                    surveyStartTime = "-1",
                    surveyEndTime = "-1",
                    surveyLongTerm = "0",
                    orgCode = "001006", // ID ของ Group Customer
                    orgName = "Customer",
                    orgCodes = new[] { "001006" },
                    //entranceGroupIds = new[] { "40" }, // ID ของ Group ใน parkingLotId
                    entranceGroups = new[]
                        {
                            new {
                                plateNo = plateNo,
                                parkingLotId = "6",  // ID ของ parkingLotId
                                entranceLongTerm = "1",
                                entranceStartTime = "",
                                entranceEndTime = "",
                                entranceGroupIds = new[] { "40" } // ID ของ Group ใน parkingLotId ถ้ามีหลาย Group เพิ่มต่อไปได้
                                }                      
                        }
                     }
                }
            };

            try
            {
                string response = await SendPostRequestWithToken(url, requestData, token);

                dynamic responseObj = JsonConvert.DeserializeObject(response);

                int code = responseObj.code;
                string desc = responseObj.desc;

                if (code == 1000)
                {
                    MessageBox.Show(" สำเร็จ: " + desc, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Console.WriteLine(responseObj);
                }
                else
                {
                    MessageBox.Show($" ผิดพลาด Code: {code}\nรายละเอียด: {desc}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void bntApiDel_Click(object sender, EventArgs e)
        {
            
            string deleteUrl = txtApiDel.Text.Trim();
            var confirm = MessageBox.Show(
                    $"คุณแน่ใจหรือไม่ว่าต้องการลบรายการ ID: {deleteUrl} ?",
                    "ยืนยันการลบ",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    string result = await SendDeleteRequestWithToken(deleteUrl, token);
                    MessageBox.Show($"ผลลัพธ์:\n{result}", "ลบข้อมูลสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดพลาด: {ex.Message}", "ล้มเหลว", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvShow_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvShow.SelectedRows.Count > 0)
            {
                // สมมุติว่าคอลัมน์ชื่อ "id"
                var selectedRow = dgvShow.SelectedRows[0];
                string id = selectedRow.Cells["id"].Value?.ToString();

                txtApiDel.Text = "http://172.20.100.9/ipms/api/v1.1/vehicle?ids=" + id;   
            }
        }

        private async void btnByPlate_Click(object sender, EventArgs e)
        {
            try
            {

                string apiEndpoint = "http://172.20.100.9/ipms/api/v1.1/vehicle/fetch-by-plate-no";
                string plateNo = txtplateNo.Text.Trim();
                //Parameter ที่ต้องส่งให้ API แบบ Json
                var response = await SendPostRequestWithToken(apiEndpoint, new
                {
                    plateNo = plateNo,
                    filterAuthorityOrg = "0"
                }, token);

                dynamic responseObj = JsonConvert.DeserializeObject(response);
                

                int code = responseObj.code;
                string desc = responseObj.desc;

                Console.WriteLine($"{responseObj}");

                if (code == 1000)
                {
                    var data = responseObj.data;

                    // ตัด property ที่เป็น object/array ซ้อนออกก่อนแสดง
                    var flatData = new
                    {
                        id = data.id,
                        plateNo = data.plateNo,
                        vehicleBrand = data.vehicleBrand,
                        vehicleColor = data.vehicleColor,
                        remark = data.remark,
                        entranceStartTime = data.entranceStartTime,
                        entranceEndTime = data.entranceEndTime,
                        entranceLongTerm = data.entranceLongTerm,
                        surveyStartTime = data.surveyStartTime,
                        surveyEndTime = data.surveyEndTime,
                        surveyLongTerm = data.surveyLongTerm,
                        entranceRemaningTime = data.entranceRemaningTime,
                        entranceEffectiveStatus = data.entranceEffectiveStatus,
                        surveyRemaningTime = data.surveyRemaningTime,
                        surveyEffectiveStatus = data.surveyEffectiveStatus,
                        hasPermission = data.hasPermission
                    };

                    // แปลงเป็น DataTable แบบ list 1 แถว
                    DataTable dt = JsonConvert.DeserializeObject<DataTable>(
                        JsonConvert.SerializeObject(new[] { flatData })
                    );

                    dgvShow.DataSource = dt;

                }
                else if (code == 7000)
                {
                    MessageBox.Show($"Error Code : {code} - {desc}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dgvShow.DataSource = null;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                dgvShow.DataSource = null;
            }
        }

        private async void btnGetOrg_Click(object sender, EventArgs e)
        {
            try
            {

                string apiEndpoint = txtApiGetOrg.Text.Trim();

                //Parameter ที่ต้องส่งให้ API แบบ Json
                var response = await SendGetRequestWithTokenNotParam(apiEndpoint, token);

                dynamic responseObj = JsonConvert.DeserializeObject(response);

                //pageDataArray = (JArray)responseObj.data.results;

                int code = responseObj.code;
                string desc = responseObj.desc;

                Console.WriteLine($"{responseObj}");

                if (responseObj != null)
                {
                    if (code == 1000)
                    {

                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(JsonConvert.SerializeObject(responseObj.data.results));

                        // แสดงผลบน DataGridView
                        dgvShow.DataSource = dt;


                    }
                    else if (code == 7000)
                    {
                        MessageBox.Show($"Error Code : {code} - {desc}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dgvShow.DataSource = null;
                    }
                }
                else
                {
                    dgvShow.DataSource = null;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                dgvShow.DataSource = null;
            }
        }
    }
}