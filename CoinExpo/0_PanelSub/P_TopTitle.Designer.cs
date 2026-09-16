
namespace CoinExpo
{
    partial class P_TopTitle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P_TopTitle));
            this.flowPanel_Title = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox_Title = new System.Windows.Forms.PictureBox();
            this.label_Title = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label_Path = new System.Windows.Forms.Label();
            this.pictureBox_Path = new System.Windows.Forms.PictureBox();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.Btn_List = new System.Windows.Forms.PictureBox();
            this.Btn_Save = new System.Windows.Forms.PictureBox();
            this.Btn_Edit = new System.Windows.Forms.PictureBox();
            this.Btn_Next = new System.Windows.Forms.PictureBox();
            this.Btn_Complete = new System.Windows.Forms.PictureBox();
            this.Btn_Back = new System.Windows.Forms.PictureBox();
            this.flowPanel_Title.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Title)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Path)).BeginInit();
            this.flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_List)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Save)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Edit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Next)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Complete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Back)).BeginInit();
            this.SuspendLayout();
            // 
            // flowPanel_Title
            // 
            this.flowPanel_Title.Controls.Add(this.pictureBox_Title);
            this.flowPanel_Title.Controls.Add(this.label_Title);
            this.flowPanel_Title.Location = new System.Drawing.Point(12, 10);
            this.flowPanel_Title.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flowPanel_Title.Name = "flowPanel_Title";
            this.flowPanel_Title.Size = new System.Drawing.Size(500, 30);
            this.flowPanel_Title.TabIndex = 3;
            // 
            // pictureBox_Title
            // 
            this.pictureBox_Title.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox_Title.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Title.Image")));
            this.pictureBox_Title.Location = new System.Drawing.Point(0, 5);
            this.pictureBox_Title.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.pictureBox_Title.Name = "pictureBox_Title";
            this.pictureBox_Title.Size = new System.Drawing.Size(22, 22);
            this.pictureBox_Title.TabIndex = 1;
            this.pictureBox_Title.TabStop = false;
            // 
            // label_Title
            // 
            this.label_Title.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label_Title.AutoSize = true;
            this.label_Title.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Title.Location = new System.Drawing.Point(27, 0);
            this.label_Title.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(81, 32);
            this.label_Title.TabIndex = 0;
            this.label_Title.Text = "타이틀";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.Controls.Add(this.label_Path);
            this.flowLayoutPanel1.Controls.Add(this.pictureBox_Path);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(640, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(350, 18);
            this.flowLayoutPanel1.TabIndex = 4;
            // 
            // label_Path
            // 
            this.label_Path.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label_Path.AutoSize = true;
            this.label_Path.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Path.Location = new System.Drawing.Point(320, 0);
            this.label_Path.Margin = new System.Windows.Forms.Padding(0);
            this.label_Path.Name = "label_Path";
            this.label_Path.Size = new System.Drawing.Size(30, 18);
            this.label_Path.TabIndex = 5;
            this.label_Path.Text = "경로";
            // 
            // pictureBox_Path
            // 
            this.pictureBox_Path.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBox_Path.Image = global::CoinExpo.Properties.Resources.Home_16x16;
            this.pictureBox_Path.Location = new System.Drawing.Point(304, 1);
            this.pictureBox_Path.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox_Path.Name = "pictureBox_Path";
            this.pictureBox_Path.Size = new System.Drawing.Size(16, 16);
            this.pictureBox_Path.TabIndex = 1;
            this.pictureBox_Path.TabStop = false;
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel2.Controls.Add(this.Btn_List);
            this.flowLayoutPanel2.Controls.Add(this.Btn_Save);
            this.flowLayoutPanel2.Controls.Add(this.Btn_Edit);
            this.flowLayoutPanel2.Controls.Add(this.Btn_Next);
            this.flowLayoutPanel2.Controls.Add(this.Btn_Complete);
            this.flowLayoutPanel2.Controls.Add(this.Btn_Back);
            this.flowLayoutPanel2.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(362, 20);
            this.flowLayoutPanel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(628, 28);
            this.flowLayoutPanel2.TabIndex = 1136;
            // 
            // Btn_List
            // 
            this.Btn_List.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_List.Image = global::CoinExpo.Properties.Resources.list;
            this.Btn_List.Location = new System.Drawing.Point(538, 0);
            this.Btn_List.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Btn_List.Name = "Btn_List";
            this.Btn_List.Size = new System.Drawing.Size(90, 28);
            this.Btn_List.TabIndex = 1134;
            this.Btn_List.TabStop = false;
            this.Btn_List.Visible = false;
            // 
            // Btn_Save
            // 
            this.Btn_Save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Save.Image = global::CoinExpo.Properties.Resources.save;
            this.Btn_Save.Location = new System.Drawing.Point(438, 0);
            this.Btn_Save.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Btn_Save.Name = "Btn_Save";
            this.Btn_Save.Size = new System.Drawing.Size(90, 28);
            this.Btn_Save.TabIndex = 1137;
            this.Btn_Save.TabStop = false;
            this.Btn_Save.Visible = false;
            // 
            // Btn_Edit
            // 
            this.Btn_Edit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Edit.Image = global::CoinExpo.Properties.Resources.edit;
            this.Btn_Edit.Location = new System.Drawing.Point(338, 0);
            this.Btn_Edit.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Btn_Edit.Name = "Btn_Edit";
            this.Btn_Edit.Size = new System.Drawing.Size(90, 28);
            this.Btn_Edit.TabIndex = 1135;
            this.Btn_Edit.TabStop = false;
            this.Btn_Edit.Visible = false;
            // 
            // Btn_Next
            // 
            this.Btn_Next.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Next.BackColor = System.Drawing.SystemColors.Control;
            this.Btn_Next.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Btn_Next.Image = global::CoinExpo.Properties.Resources.next;
            this.Btn_Next.Location = new System.Drawing.Point(238, 0);
            this.Btn_Next.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Btn_Next.Name = "Btn_Next";
            this.Btn_Next.Size = new System.Drawing.Size(90, 28);
            this.Btn_Next.TabIndex = 1137;
            this.Btn_Next.TabStop = false;
            this.Btn_Next.Visible = false;
            // 
            // Btn_Complete
            // 
            this.Btn_Complete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Complete.BackColor = System.Drawing.SystemColors.Control;
            this.Btn_Complete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Btn_Complete.Image = global::CoinExpo.Properties.Resources.complete;
            this.Btn_Complete.Location = new System.Drawing.Point(138, 0);
            this.Btn_Complete.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Btn_Complete.Name = "Btn_Complete";
            this.Btn_Complete.Size = new System.Drawing.Size(90, 28);
            this.Btn_Complete.TabIndex = 1138;
            this.Btn_Complete.TabStop = false;
            this.Btn_Complete.Visible = false;
            // 
            // Btn_Back
            // 
            this.Btn_Back.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Back.BackColor = System.Drawing.Color.Black;
            this.Btn_Back.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Btn_Back.Image = global::CoinExpo.Properties.Resources.back;
            this.Btn_Back.Location = new System.Drawing.Point(38, 0);
            this.Btn_Back.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Btn_Back.Name = "Btn_Back";
            this.Btn_Back.Size = new System.Drawing.Size(90, 28);
            this.Btn_Back.TabIndex = 1137;
            this.Btn_Back.TabStop = false;
            this.Btn_Back.Visible = false;
            // 
            // P_TopTitle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flowPanel_Title);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "P_TopTitle";
            this.Size = new System.Drawing.Size(1000, 50);
            this.Load += new System.EventHandler(this.P_TopTitle_Load);
            this.flowPanel_Title.ResumeLayout(false);
            this.flowPanel_Title.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Title)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Path)).EndInit();
            this.flowLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Btn_List)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Save)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Edit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Next)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Complete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Back)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowPanel_Title;
        private System.Windows.Forms.PictureBox pictureBox_Title;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.PictureBox pictureBox_Path;
        internal System.Windows.Forms.Label label_Title;
        internal System.Windows.Forms.Label label_Path;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        internal System.Windows.Forms.PictureBox Btn_Edit;
        internal System.Windows.Forms.PictureBox Btn_List;
        internal System.Windows.Forms.PictureBox Btn_Save;
        internal System.Windows.Forms.PictureBox Btn_Next;
        internal System.Windows.Forms.PictureBox Btn_Back;
        internal System.Windows.Forms.PictureBox Btn_Complete;
    }
}
