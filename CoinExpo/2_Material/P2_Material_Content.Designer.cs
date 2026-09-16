
namespace CoinExpo
{
    partial class P2_Material_Content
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
            this.flowPanel_Title21 = new System.Windows.Forms.FlowLayoutPanel();
            this.TitleImg21 = new System.Windows.Forms.PictureBox();
            this.label_Title21 = new System.Windows.Forms.Label();
            this.Btn_Delete = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_Add = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_DeleteAll = new DevExpress.XtraEditors.SimpleButton();
            this.Panel_Sub = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label_NoContents = new System.Windows.Forms.Label();
            this.flowPanel_Btn21 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowPanel_Title21.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TitleImg21)).BeginInit();
            this.Panel_Sub.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.flowPanel_Btn21.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowPanel_Title21
            // 
            this.flowPanel_Title21.Controls.Add(this.TitleImg21);
            this.flowPanel_Title21.Controls.Add(this.label_Title21);
            this.flowPanel_Title21.Location = new System.Drawing.Point(10, 5);
            this.flowPanel_Title21.Name = "flowPanel_Title21";
            this.flowPanel_Title21.Size = new System.Drawing.Size(200, 19);
            this.flowPanel_Title21.TabIndex = 23;
            // 
            // TitleImg21
            // 
            this.TitleImg21.Image = global::CoinExpo.Properties.Resources.bul_img02;
            this.TitleImg21.Location = new System.Drawing.Point(0, 0);
            this.TitleImg21.Margin = new System.Windows.Forms.Padding(0);
            this.TitleImg21.Name = "TitleImg21";
            this.TitleImg21.Size = new System.Drawing.Size(19, 19);
            this.TitleImg21.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.TitleImg21.TabIndex = 22;
            this.TitleImg21.TabStop = false;
            // 
            // label_Title21
            // 
            this.label_Title21.AutoSize = true;
            this.label_Title21.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Title21.Location = new System.Drawing.Point(19, 0);
            this.label_Title21.Margin = new System.Windows.Forms.Padding(0);
            this.label_Title21.Name = "label_Title21";
            this.label_Title21.Size = new System.Drawing.Size(125, 19);
            this.label_Title21.TabIndex = 5;
            this.label_Title21.Text = "물질번호 및 함량정보";
            // 
            // Btn_Delete
            // 
            this.Btn_Delete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Delete.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Delete.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Delete.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Delete.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Delete.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Delete.Appearance.Options.UseBackColor = true;
            this.Btn_Delete.Appearance.Options.UseFont = true;
            this.Btn_Delete.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Delete.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Delete.AppearanceHovered.Options.UseFont = true;
            this.Btn_Delete.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Delete.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Delete.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Delete.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Delete.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Delete.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Delete.AppearancePressed.Options.UseFont = true;
            this.Btn_Delete.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Delete.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Delete.Location = new System.Drawing.Point(135, 0);
            this.Btn_Delete.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Delete.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Delete.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.Btn_Delete.Name = "Btn_Delete";
            this.Btn_Delete.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Delete.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Delete.Size = new System.Drawing.Size(80, 26);
            this.Btn_Delete.TabIndex = 1127;
            this.Btn_Delete.TabStop = false;
            this.Btn_Delete.Text = "선택삭제";
            // 
            // Btn_Add
            // 
            this.Btn_Add.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Add.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_Add.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_Add.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Add.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_Add.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Add.Appearance.Options.UseBackColor = true;
            this.Btn_Add.Appearance.Options.UseFont = true;
            this.Btn_Add.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Add.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Add.AppearanceHovered.Options.UseFont = true;
            this.Btn_Add.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_Add.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_Add.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Add.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_Add.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_Add.AppearancePressed.Options.UseBackColor = true;
            this.Btn_Add.AppearancePressed.Options.UseFont = true;
            this.Btn_Add.AppearancePressed.Options.UseForeColor = true;
            this.Btn_Add.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_Add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Add.Location = new System.Drawing.Point(50, 0);
            this.Btn_Add.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_Add.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_Add.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.Btn_Add.Name = "Btn_Add";
            this.Btn_Add.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_Add.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Add.Size = new System.Drawing.Size(80, 26);
            this.Btn_Add.TabIndex = 1128;
            this.Btn_Add.TabStop = false;
            this.Btn_Add.Text = "추가";
            // 
            // Btn_DeleteAll
            // 
            this.Btn_DeleteAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_DeleteAll.Appearance.BackColor = System.Drawing.Color.White;
            this.Btn_DeleteAll.Appearance.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(234)))));
            this.Btn_DeleteAll.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_DeleteAll.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            this.Btn_DeleteAll.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_DeleteAll.Appearance.Options.UseBackColor = true;
            this.Btn_DeleteAll.Appearance.Options.UseFont = true;
            this.Btn_DeleteAll.AppearanceHovered.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_DeleteAll.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_DeleteAll.AppearanceHovered.Options.UseFont = true;
            this.Btn_DeleteAll.AppearancePressed.BackColor = System.Drawing.Color.White;
            this.Btn_DeleteAll.AppearancePressed.BackColor2 = System.Drawing.Color.White;
            this.Btn_DeleteAll.AppearancePressed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_DeleteAll.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            this.Btn_DeleteAll.AppearancePressed.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.Btn_DeleteAll.AppearancePressed.Options.UseBackColor = true;
            this.Btn_DeleteAll.AppearancePressed.Options.UseFont = true;
            this.Btn_DeleteAll.AppearancePressed.Options.UseForeColor = true;
            this.Btn_DeleteAll.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.Btn_DeleteAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_DeleteAll.Location = new System.Drawing.Point(220, 0);
            this.Btn_DeleteAll.LookAndFeel.SkinName = "Office 2016 Colorful";
            this.Btn_DeleteAll.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Btn_DeleteAll.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.Btn_DeleteAll.Name = "Btn_DeleteAll";
            this.Btn_DeleteAll.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Btn_DeleteAll.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_DeleteAll.Size = new System.Drawing.Size(80, 26);
            this.Btn_DeleteAll.TabIndex = 1129;
            this.Btn_DeleteAll.TabStop = false;
            this.Btn_DeleteAll.Text = "전체삭제";
            // 
            // Panel_Sub
            // 
            this.Panel_Sub.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Panel_Sub.Controls.Add(this.flowLayoutPanel1);
            this.Panel_Sub.Location = new System.Drawing.Point(0, 35);
            this.Panel_Sub.Margin = new System.Windows.Forms.Padding(0);
            this.Panel_Sub.Name = "Panel_Sub";
            this.Panel_Sub.Size = new System.Drawing.Size(1000, 455);
            this.Panel_Sub.TabIndex = 1130;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.Controls.Add(this.label_NoContents);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(10, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(980, 30);
            this.flowLayoutPanel1.TabIndex = 1132;
            // 
            // label_NoContents
            // 
            this.label_NoContents.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_NoContents.Location = new System.Drawing.Point(0, 0);
            this.label_NoContents.Margin = new System.Windows.Forms.Padding(0);
            this.label_NoContents.Name = "label_NoContents";
            this.label_NoContents.Size = new System.Drawing.Size(980, 30);
            this.label_NoContents.TabIndex = 1138;
            this.label_NoContents.Text = "등록된 정보가 없습니다";
            this.label_NoContents.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label_NoContents.Visible = false;
            // 
            // flowPanel_Btn21
            // 
            this.flowPanel_Btn21.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flowPanel_Btn21.Controls.Add(this.Btn_DeleteAll);
            this.flowPanel_Btn21.Controls.Add(this.Btn_Delete);
            this.flowPanel_Btn21.Controls.Add(this.Btn_Add);
            this.flowPanel_Btn21.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowPanel_Btn21.Location = new System.Drawing.Point(690, 5);
            this.flowPanel_Btn21.Name = "flowPanel_Btn21";
            this.flowPanel_Btn21.Size = new System.Drawing.Size(300, 26);
            this.flowPanel_Btn21.TabIndex = 1131;
            // 
            // P2_Material_Content
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Panel_Sub);
            this.Controls.Add(this.flowPanel_Btn21);
            this.Controls.Add(this.flowPanel_Title21);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "P2_Material_Content";
            this.Size = new System.Drawing.Size(1000, 500);
            this.Load += new System.EventHandler(this.P2_Material_Content_Load);
            this.flowPanel_Title21.ResumeLayout(false);
            this.flowPanel_Title21.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TitleImg21)).EndInit();
            this.Panel_Sub.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowPanel_Btn21.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowPanel_Title21;
        private System.Windows.Forms.PictureBox TitleImg21;
        private System.Windows.Forms.Label label_Title21;
        private DevExpress.XtraEditors.SimpleButton Btn_Delete;
        private DevExpress.XtraEditors.SimpleButton Btn_Add;
        private DevExpress.XtraEditors.SimpleButton Btn_DeleteAll;
        private System.Windows.Forms.FlowLayoutPanel flowPanel_Btn21;
        private System.Windows.Forms.Label label_NoContents;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel Panel_Sub;
    }
}
