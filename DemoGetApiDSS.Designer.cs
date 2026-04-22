namespace TestGetPlate
{
    partial class DemoGetApiDSS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtResponse = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnGetAPI = new System.Windows.Forms.Button();
            this.dgvShow = new System.Windows.Forms.DataGridView();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btnByPlate = new System.Windows.Forms.Button();
            this.bntApiDel = new System.Windows.Forms.Button();
            this.labelplateNo = new System.Windows.Forms.Label();
            this.txtplateNo = new System.Windows.Forms.TextBox();
            this.txtApiGetEntGro = new System.Windows.Forms.TextBox();
            this.btnGetAll = new System.Windows.Forms.Button();
            this.btnPost = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnCls = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dptEnd = new System.Windows.Forms.DateTimePicker();
            this.dptStart = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtApiDel = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtApiPost = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtAPI = new System.Windows.Forms.TextBox();
            this.btnGetOrg = new System.Windows.Forms.Button();
            this.txtApiGetOrg = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtResponse
            // 
            this.txtResponse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtResponse.Location = new System.Drawing.Point(0, 0);
            this.txtResponse.Multiline = true;
            this.txtResponse.Name = "txtResponse";
            this.txtResponse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResponse.Size = new System.Drawing.Size(367, 408);
            this.txtResponse.TabIndex = 30;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(14, 162);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(86, 45);
            this.btnStart.TabIndex = 35;
            this.btnStart.Text = "Login  to DSS";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnGetAPI
            // 
            this.btnGetAPI.Location = new System.Drawing.Point(596, 12);
            this.btnGetAPI.Name = "btnGetAPI";
            this.btnGetAPI.Size = new System.Drawing.Size(90, 45);
            this.btnGetAPI.TabIndex = 36;
            this.btnGetAPI.Text = "GET REST API";
            this.btnGetAPI.UseVisualStyleBackColor = true;
            this.btnGetAPI.Click += new System.EventHandler(this.btnGetAPI_Click);
            // 
            // dgvShow
            // 
            this.dgvShow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvShow.Location = new System.Drawing.Point(0, 0);
            this.dgvShow.Name = "dgvShow";
            this.dgvShow.Size = new System.Drawing.Size(1065, 101);
            this.dgvShow.TabIndex = 37;
            this.dgvShow.SelectionChanged += new System.EventHandler(this.dgvShow_SelectionChanged);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvShow);
            this.splitContainer1.Size = new System.Drawing.Size(1065, 513);
            this.splitContainer1.SplitterDistance = 408;
            this.splitContainer1.TabIndex = 38;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.txtApiGetOrg);
            this.splitContainer2.Panel1.Controls.Add(this.btnGetOrg);
            this.splitContainer2.Panel1.Controls.Add(this.btnByPlate);
            this.splitContainer2.Panel1.Controls.Add(this.bntApiDel);
            this.splitContainer2.Panel1.Controls.Add(this.labelplateNo);
            this.splitContainer2.Panel1.Controls.Add(this.txtplateNo);
            this.splitContainer2.Panel1.Controls.Add(this.txtApiGetEntGro);
            this.splitContainer2.Panel1.Controls.Add(this.btnGetAll);
            this.splitContainer2.Panel1.Controls.Add(this.btnPost);
            this.splitContainer2.Panel1.Controls.Add(this.btnTest);
            this.splitContainer2.Panel1.Controls.Add(this.btnCls);
            this.splitContainer2.Panel1.Controls.Add(this.btnLogout);
            this.splitContainer2.Panel1.Controls.Add(this.label1);
            this.splitContainer2.Panel1.Controls.Add(this.txtToken);
            this.splitContainer2.Panel1.Controls.Add(this.btnUpdate);
            this.splitContainer2.Panel1.Controls.Add(this.dptEnd);
            this.splitContainer2.Panel1.Controls.Add(this.dptStart);
            this.splitContainer2.Panel1.Controls.Add(this.panel1);
            this.splitContainer2.Panel1.Controls.Add(this.btnStart);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.txtResponse);
            this.splitContainer2.Size = new System.Drawing.Size(1065, 408);
            this.splitContainer2.SplitterDistance = 694;
            this.splitContainer2.TabIndex = 37;
            // 
            // btnByPlate
            // 
            this.btnByPlate.Location = new System.Drawing.Point(502, 228);
            this.btnByPlate.Name = "btnByPlate";
            this.btnByPlate.Size = new System.Drawing.Size(90, 45);
            this.btnByPlate.TabIndex = 54;
            this.btnByPlate.Text = "Get Vehicle No.";
            this.btnByPlate.UseVisualStyleBackColor = true;
            this.btnByPlate.Click += new System.EventHandler(this.btnByPlate_Click);
            // 
            // bntApiDel
            // 
            this.bntApiDel.Location = new System.Drawing.Point(596, 308);
            this.bntApiDel.Name = "bntApiDel";
            this.bntApiDel.Size = new System.Drawing.Size(90, 45);
            this.bntApiDel.TabIndex = 53;
            this.bntApiDel.Text = "Delete Test";
            this.bntApiDel.UseVisualStyleBackColor = true;
            this.bntApiDel.Click += new System.EventHandler(this.bntApiDel_Click);
            // 
            // labelplateNo
            // 
            this.labelplateNo.AutoSize = true;
            this.labelplateNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.labelplateNo.Location = new System.Drawing.Point(247, 316);
            this.labelplateNo.Name = "labelplateNo";
            this.labelplateNo.Size = new System.Drawing.Size(90, 25);
            this.labelplateNo.TabIndex = 52;
            this.labelplateNo.Text = "plateNo :";
            // 
            // txtplateNo
            // 
            this.txtplateNo.Location = new System.Drawing.Point(343, 321);
            this.txtplateNo.Name = "txtplateNo";
            this.txtplateNo.Size = new System.Drawing.Size(151, 20);
            this.txtplateNo.TabIndex = 51;
            this.txtplateNo.Text = "456789";
            // 
            // txtApiGetEntGro
            // 
            this.txtApiGetEntGro.Location = new System.Drawing.Point(12, 282);
            this.txtApiGetEntGro.Name = "txtApiGetEntGro";
            this.txtApiGetEntGro.Size = new System.Drawing.Size(578, 20);
            this.txtApiGetEntGro.TabIndex = 50;
            this.txtApiGetEntGro.Text = "http://172.20.100.9/ipms/api/v1.1/entrance-group/list?parkingLotId=&keyword=";
            // 
            // btnGetAll
            // 
            this.btnGetAll.Location = new System.Drawing.Point(12, 308);
            this.btnGetAll.Name = "btnGetAll";
            this.btnGetAll.Size = new System.Drawing.Size(201, 45);
            this.btnGetAll.TabIndex = 49;
            this.btnGetAll.Text = "GET Entrance-group";
            this.btnGetAll.UseVisualStyleBackColor = true;
            this.btnGetAll.Click += new System.EventHandler(this.btnGetAll_Click);
            // 
            // btnPost
            // 
            this.btnPost.Location = new System.Drawing.Point(500, 308);
            this.btnPost.Name = "btnPost";
            this.btnPost.Size = new System.Drawing.Size(90, 45);
            this.btnPost.TabIndex = 48;
            this.btnPost.Text = "Post Test";
            this.btnPost.UseVisualStyleBackColor = true;
            this.btnPost.Click += new System.EventHandler(this.btnPost_Click);
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(310, 228);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(90, 45);
            this.btnTest.TabIndex = 47;
            this.btnTest.Text = "Get Vehicle Information";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnCls
            // 
            this.btnCls.Location = new System.Drawing.Point(406, 228);
            this.btnCls.Name = "btnCls";
            this.btnCls.Size = new System.Drawing.Size(90, 45);
            this.btnCls.TabIndex = 46;
            this.btnCls.Text = "Cls Data";
            this.btnCls.UseVisualStyleBackColor = true;
            this.btnCls.Click += new System.EventHandler(this.btnCls_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(106, 162);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(98, 45);
            this.btnLogout.TabIndex = 45;
            this.btnLogout.Text = "Logout  to DSS";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 221);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 13);
            this.label1.TabIndex = 44;
            this.label1.Text = "Token Connect to API";
            // 
            // txtToken
            // 
            this.txtToken.Location = new System.Drawing.Point(14, 239);
            this.txtToken.Name = "txtToken";
            this.txtToken.Size = new System.Drawing.Size(282, 20);
            this.txtToken.TabIndex = 43;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(210, 162);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(86, 45);
            this.btnUpdate.TabIndex = 42;
            this.btnUpdate.Text = "Update Token";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // dptEnd
            // 
            this.dptEnd.CustomFormat = "yyyy/MM/dd 23:59:59";
            this.dptEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.dptEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dptEnd.Location = new System.Drawing.Point(312, 193);
            this.dptEnd.Name = "dptEnd";
            this.dptEnd.Size = new System.Drawing.Size(217, 29);
            this.dptEnd.TabIndex = 41;
            // 
            // dptStart
            // 
            this.dptStart.CustomFormat = "yyyy/MM/dd 00:00:00";
            this.dptStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.dptStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dptStart.Location = new System.Drawing.Point(312, 158);
            this.dptStart.Name = "dptStart";
            this.dptStart.Size = new System.Drawing.Size(217, 29);
            this.dptStart.TabIndex = 40;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox3);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.btnGetAPI);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(694, 156);
            this.panel1.TabIndex = 39;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtApiDel);
            this.groupBox3.Location = new System.Drawing.Point(13, 105);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(577, 47);
            this.groupBox3.TabIndex = 33;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "API-DELETE";
            // 
            // txtApiDel
            // 
            this.txtApiDel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApiDel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.txtApiDel.Location = new System.Drawing.Point(3, 16);
            this.txtApiDel.Name = "txtApiDel";
            this.txtApiDel.Size = new System.Drawing.Size(571, 23);
            this.txtApiDel.TabIndex = 37;
            this.txtApiDel.Text = "http://172.20.100.9/ipms/api/v1.1/vehicle?ids={ids}";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtApiPost);
            this.groupBox2.Location = new System.Drawing.Point(13, 53);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(577, 47);
            this.groupBox2.TabIndex = 32;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "API-POST";
            // 
            // txtApiPost
            // 
            this.txtApiPost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApiPost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.txtApiPost.Location = new System.Drawing.Point(3, 16);
            this.txtApiPost.Name = "txtApiPost";
            this.txtApiPost.Size = new System.Drawing.Size(571, 23);
            this.txtApiPost.TabIndex = 37;
            this.txtApiPost.Text = "http://172.20.100.9/ipms/api/v1.1/vehicle/save/batch";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtAPI);
            this.groupBox1.Location = new System.Drawing.Point(13, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(577, 47);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "API-GET";
            // 
            // txtAPI
            // 
            this.txtAPI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAPI.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.txtAPI.Location = new System.Drawing.Point(3, 16);
            this.txtAPI.Name = "txtAPI";
            this.txtAPI.Size = new System.Drawing.Size(571, 23);
            this.txtAPI.TabIndex = 37;
            this.txtAPI.Text = "http://172.20.100.9/ipms/api/v1.1/vehicle/page?page=1&pageSize=100&orgCode=001006" +
    "";
            // 
            // btnGetOrg
            // 
            this.btnGetOrg.Location = new System.Drawing.Point(596, 359);
            this.btnGetOrg.Name = "btnGetOrg";
            this.btnGetOrg.Size = new System.Drawing.Size(90, 45);
            this.btnGetOrg.TabIndex = 55;
            this.btnGetOrg.Text = "Get Org Code";
            this.btnGetOrg.UseVisualStyleBackColor = true;
            this.btnGetOrg.Click += new System.EventHandler(this.btnGetOrg_Click);
            // 
            // txtApiGetOrg
            // 
            this.txtApiGetOrg.Location = new System.Drawing.Point(252, 372);
            this.txtApiGetOrg.Name = "txtApiGetOrg";
            this.txtApiGetOrg.Size = new System.Drawing.Size(335, 20);
            this.txtApiGetOrg.TabIndex = 56;
            this.txtApiGetOrg.Text = "http://172.20.100.9/obms/api/v1.1/acs/person-group/list";
            // 
            // DemoGetApiDSS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1065, 513);
            this.Controls.Add(this.splitContainer1);
            this.Name = "DemoGetApiDSS";
            this.Text = "DemoGetApiDSS";
            ((System.ComponentModel.ISupportInitialize)(this.dgvShow)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtResponse;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnGetAPI;
        private System.Windows.Forms.DataGridView dgvShow;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.TextBox txtAPI;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dptStart;
        private System.Windows.Forms.DateTimePicker dptEnd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox txtToken;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnCls;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnPost;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtApiPost;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtApiDel;
        private System.Windows.Forms.Button btnGetAll;
        private System.Windows.Forms.TextBox txtApiGetEntGro;
        private System.Windows.Forms.TextBox txtplateNo;
        private System.Windows.Forms.Label labelplateNo;
        private System.Windows.Forms.Button bntApiDel;
        private System.Windows.Forms.Button btnByPlate;
        private System.Windows.Forms.Button btnGetOrg;
        private System.Windows.Forms.TextBox txtApiGetOrg;
    }
}