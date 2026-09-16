
namespace CoinExpo
{
    partial class P_StartImage
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Login = new System.Windows.Forms.PictureBox();
            this.btn_Logout = new System.Windows.Forms.PictureBox();
            this.btn_Exposure = new System.Windows.Forms.PictureBox();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Login)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Logout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Exposure)).BeginInit();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel1.Controls.Add(this.btn_Login);
            this.flowLayoutPanel1.Controls.Add(this.btn_Logout);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(760, 662);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(237, 35);
            this.flowLayoutPanel1.TabIndex = 1130;
            // 
            // btn_Login
            // 
            this.btn_Login.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Login.BackColor = System.Drawing.Color.Transparent;
            this.btn_Login.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Login.Image = global::CoinExpo.Properties.Resources.login;
            this.btn_Login.Location = new System.Drawing.Point(112, 0);
            this.btn_Login.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btn_Login.Name = "btn_Login";
            this.btn_Login.Size = new System.Drawing.Size(125, 34);
            this.btn_Login.TabIndex = 1140;
            this.btn_Login.TabStop = false;
            this.btn_Login.Click += new System.EventHandler(this.lb_Login_Click);
            // 
            // btn_Logout
            // 
            this.btn_Logout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Logout.BackColor = System.Drawing.Color.Transparent;
            this.btn_Logout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Logout.Image = global::CoinExpo.Properties.Resources.logout;
            this.btn_Logout.Location = new System.Drawing.Point(11, 0);
            this.btn_Logout.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btn_Logout.Name = "btn_Logout";
            this.btn_Logout.Size = new System.Drawing.Size(91, 34);
            this.btn_Logout.TabIndex = 1139;
            this.btn_Logout.TabStop = false;
            this.btn_Logout.Click += new System.EventHandler(this.lb_Logout_Click);
            // 
            // btn_Exposure
            // 
            this.btn_Exposure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Exposure.BackColor = System.Drawing.Color.Transparent;
            this.btn_Exposure.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Exposure.Image = global::CoinExpo.Properties.Resources.exposure;
            this.btn_Exposure.Location = new System.Drawing.Point(84, 370);
            this.btn_Exposure.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btn_Exposure.Name = "btn_Exposure";
            this.btn_Exposure.Size = new System.Drawing.Size(199, 73);
            this.btn_Exposure.TabIndex = 1138;
            this.btn_Exposure.TabStop = false;
            this.btn_Exposure.Click += new System.EventHandler(this.btn_Exposure_Click);
            // 
            // P_StartImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundImage = global::CoinExpo.Properties.Resources.main01;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.btn_Exposure);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "P_StartImage";
            this.Size = new System.Drawing.Size(1000, 700);
            this.Resize += new System.EventHandler(this.Main_Resize);
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btn_Login)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Logout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Exposure)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        internal System.Windows.Forms.PictureBox btn_Exposure;
        internal System.Windows.Forms.PictureBox btn_Logout;
        internal System.Windows.Forms.PictureBox btn_Login;
    }
}
