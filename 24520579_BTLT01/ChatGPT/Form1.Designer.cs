namespace ChatGPT
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.sizebar = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.CloseSideBar = new System.Windows.Forms.Button();
            this.OpenSideBar = new System.Windows.Forms.Button();
            this.ExpandSideBar = new System.Windows.Forms.Timer(this.components);
            this.DepandSideBar = new System.Windows.Forms.Timer(this.components);
            this.CloseSideBarTip = new System.Windows.Forms.ToolTip(this.components);
            this.OpenSideBarTip = new System.Windows.Forms.ToolTip(this.components);
            this.sizebar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // sizebar
            // 
            this.sizebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.sizebar.Controls.Add(this.panel1);
            this.sizebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sizebar.Location = new System.Drawing.Point(0, 0);
            this.sizebar.Name = "sizebar";
            this.sizebar.Size = new System.Drawing.Size(333, 680);
            this.sizebar.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.CloseSideBar);
            this.panel1.Controls.Add(this.OpenSideBar);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(330, 63);
            this.panel1.TabIndex = 1;
            // 
            // CloseSideBar
            // 
            this.CloseSideBar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("CloseSideBar.BackgroundImage")));
            this.CloseSideBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.CloseSideBar.Cursor = System.Windows.Forms.Cursors.SizeWE;
            this.CloseSideBar.FlatAppearance.BorderSize = 0;
            this.CloseSideBar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CloseSideBar.Location = new System.Drawing.Point(271, 12);
            this.CloseSideBar.Name = "CloseSideBar";
            this.CloseSideBar.Size = new System.Drawing.Size(37, 39);
            this.CloseSideBar.TabIndex = 4;
            this.CloseSideBarTip.SetToolTip(this.CloseSideBar, "Đóng sidebar");
            this.CloseSideBar.UseVisualStyleBackColor = true;
            this.CloseSideBar.Click += new System.EventHandler(this.CloseSideBar_Click);
            // 
            // OpenSideBar
            // 
            this.OpenSideBar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("OpenSideBar.BackgroundImage")));
            this.OpenSideBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.OpenSideBar.Cursor = System.Windows.Forms.Cursors.SizeWE;
            this.OpenSideBar.FlatAppearance.BorderSize = 0;
            this.OpenSideBar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OpenSideBar.Location = new System.Drawing.Point(9, 12);
            this.OpenSideBar.Name = "OpenSideBar";
            this.OpenSideBar.Size = new System.Drawing.Size(44, 39);
            this.OpenSideBar.TabIndex = 3;
            this.OpenSideBarTip.SetToolTip(this.OpenSideBar, "Mở sidebar");
            this.OpenSideBar.UseVisualStyleBackColor = true;
            this.OpenSideBar.Click += new System.EventHandler(this.button2_Click);
            // 
            // ExpandSideBar
            // 
            this.ExpandSideBar.Interval = 10;
            this.ExpandSideBar.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // DepandSideBar
            // 
            this.DepandSideBar.Interval = 5;
            this.DepandSideBar.Tick += new System.EventHandler(this.DepandSideBar_Tick);
            // 
            // CloseSideBarTip
            // 
            this.CloseSideBarTip.Popup += new System.Windows.Forms.PopupEventHandler(this.toolTip1_Popup);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.ClientSize = new System.Drawing.Size(1227, 680);
            this.Controls.Add(this.sizebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "ChatGPT";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.sizebar.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel sizebar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button OpenSideBar;
        private System.Windows.Forms.Timer ExpandSideBar;
        private System.Windows.Forms.Button CloseSideBar;
        private System.Windows.Forms.Timer DepandSideBar;
        private System.Windows.Forms.ToolTip CloseSideBarTip;
        private System.Windows.Forms.ToolTip OpenSideBarTip;
    }
}

