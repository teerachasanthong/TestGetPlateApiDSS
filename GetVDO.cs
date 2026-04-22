using System;
using System.IO;
using System.Windows.Forms;
using Vlc.DotNet.Forms;

namespace TestGetPlate
{
    public partial class GetVDO: Form
    {
        private VlcControl vlcControl;

        public GetVDO()
        {
            InitializeComponent();
            InitializeVlc();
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

        private void btnStart_Click(object sender, EventArgs e)
        {
            string rtspUrl = "rtsp://admin:Admin1234@172.20.50.10:554/cam/realmonitor?channel=1&subtype=0";

            vlcControl.SetMedia(new Uri(rtspUrl));
            vlcControl.Play();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            vlcControl.Stop();
        }
    }
}
