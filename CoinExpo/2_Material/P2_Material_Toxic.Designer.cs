
namespace CoinExpo
{
    partial class P2_Material_Toxic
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
            this.flowPanel_Title51 = new System.Windows.Forms.FlowLayoutPanel();
            this.label_Title51 = new System.Windows.Forms.Label();
            this.tablePanel51 = new System.Windows.Forms.TableLayoutPanel();
            this.label_T51C01 = new System.Windows.Forms.Label();
            this.label_T51C02 = new System.Windows.Forms.Label();
            this.flowPanel_Btn51 = new System.Windows.Forms.FlowLayoutPanel();
            this.Btn_DeleteAll = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_Delete = new DevExpress.XtraEditors.SimpleButton();
            this.Btn_Add = new DevExpress.XtraEditors.SimpleButton();
            this.label_NoContents = new System.Windows.Forms.Label();
            this.Panel_Sub51 = new System.Windows.Forms.Panel();
            this.pictureBox_TableLine51 = new System.Windows.Forms.PictureBox();
            this.TitleImg51 = new System.Windows.Forms.PictureBox();
            this.flowPanel_Title51.SuspendLayout();
            this.tablePanel51.SuspendLayout();
            this.flowPanel_Btn51.SuspendLayout();
            this.Panel_Sub51.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_TableLine51)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TitleImg51)).BeginInit();
            this.SuspendLayout();
            // 
            // flowPanel_Title51
            // 
            this.flowPanel_Title51.Controls.Add(this.TitleImg51);
            this.flowPanel_Title51.Controls.Add(this.label_Title51);
            this.flowPanel_Title51.Location = new System.Drawing.Point(10, 5);
            this.flowPanel_Title51.Name = "flowPanel_Title51";
            this.flowPanel_Title51.Size = new System.Drawing.Size(200, 19);
            this.flowPanel_Title51.TabIndex = 37;
            // 
            // label_Title51
            // 
            this.label_Title51.AutoSize = true;
            this.label_Title51.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Title51.Location = new System.Drawing.Point(19, 0);
            this.label_Title51.Margin = new System.Windows.Forms.Padding(0);
            this.label_Title51.Name = "label_Title51";
            this.label_Title51.Size = new System.Drawing.Size(60, 17);
            this.label_Title51.TabIndex = 5;
            this.label_Title51.Text = "독성수치";
            // 
            // tablePanel51
            // 
            this.tablePanel51.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tablePanel51.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tablePanel51.ColumnCount = 2;
            this.tablePanel51.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tablePanel51.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 932F));
            this.tablePanel51.Controls.Add(this.label_T51C01, 0, 0);
            this.tablePanel51.Controls.Add(this.label_T51C02, 1, 0);
            this.tablePanel51.Location = new System.Drawing.Point(10, 37);
            this.tablePanel51.Name = "tablePanel51";
            this.tablePanel51.RowCount = 1;
            this.tablePanel51.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tablePanel51.Size = new System.Drawing.Size(980, 41);
            this.tablePanel51.TabIndex = 45;
            // 
            // label_T51C01
            // 
            this.label_T51C01.AutoSize = true;
            this.label_T51C01.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(233)))));
            this.label_T51C01.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_T51C01.Location = new System.Drawing.Point(1, 1);
            this.label_T51C01.Margin = new System.Windows.Forms.Padding(0);
            this.label_T51C01.Name = "label_T51C01";
            this.label_T51C01.Size = new System.Drawing.Size(50, 40);
            this.label_T51C01.TabIndex = 7;
            this.label_T51C01.Text = "No.";
            this.label_T51C01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_T51C02
            // 
            this.label_T51C02.AutoSize = true;
            this.label_T51C02.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(233)))));
            this.label_T51C02.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_T51C02.Location = new System.Drawing.Point(52, 1);
            this.label_T51C02.Margin = new System.Windows.Forms.Padding(0);
            this.label_T51C02.Name = "label_T51C02";
            this.label_T51C02.Size = new System.Drawing.Size(932, 40);
            this.label_T51C02.TabIndex = 7;
            this.label_T51C02.Text = "물질";
            this.label_T51C02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowPanel_Btn51
            // 
            this.flowPanel_Btn51.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flowPanel_Btn51.Controls.Add(this.Btn_DeleteAll);
            this.flowPanel_Btn51.Controls.Add(this.Btn_Delete);
            this.flowPanel_Btn51.Controls.Add(this.Btn_Add);
            this.flowPanel_Btn51.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowPanel_Btn51.Location = new System.Drawing.Point(689, 5);
            this.flowPanel_Btn51.Name = "flowPanel_Btn51";
            this.flowPanel_Btn51.Size = new System.Drawing.Size(300, 26);
            this.flowPanel_Btn51.TabIndex = 1142;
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
            this.Btn_DeleteAll.Text = "전체삭제";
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
            this.Btn_Add.Text = "추가";
            // 
            // label_NoContents
            // 
            this.label_NoContents.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_NoContents.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_NoContents.Location = new System.Drawing.Point(10, 111);
            this.label_NoContents.Margin = new System.Windows.Forms.Padding(0);
            this.label_NoContents.Name = "label_NoContents";
            this.label_NoContents.Size = new System.Drawing.Size(980, 30);
            this.label_NoContents.TabIndex = 1137;
            this.label_NoContents.Text = "등록된 정보가 없습니다";
            this.label_NoContents.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_NoContents.Visible = false;
            // 
            // Panel_Sub51
            // 
            this.Panel_Sub51.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Panel_Sub51.Controls.Add(this.label_NoContents);
            this.Panel_Sub51.Controls.Add(this.flowPanel_Btn51);
            this.Panel_Sub51.Controls.Add(this.tablePanel51);
            this.Panel_Sub51.Controls.Add(this.pictureBox_TableLine51);
            this.Panel_Sub51.Controls.Add(this.flowPanel_Title51);
            this.Panel_Sub51.Location = new System.Drawing.Point(0, 0);
            this.Panel_Sub51.Name = "Panel_Sub51";
            this.Panel_Sub51.Size = new System.Drawing.Size(1000, 141);
            this.Panel_Sub51.TabIndex = 1136;
            // 
            // pictureBox_TableLine51
            // 
            this.pictureBox_TableLine51.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox_TableLine51.BackColor = System.Drawing.Color.SlateGray;
            this.pictureBox_TableLine51.Location = new System.Drawing.Point(10, 35);
            this.pictureBox_TableLine51.Name = "pictureBox_TableLine51";
            this.pictureBox_TableLine51.Size = new System.Drawing.Size(980, 3);
            this.pictureBox_TableLine51.TabIndex = 43;
            this.pictureBox_TableLine51.TabStop = false;
            // 
            // TitleImg51
            // 
            this.TitleImg51.Image = global::CoinExpo.Properties.Resources.bul_img02;
            this.TitleImg51.Location = new System.Drawing.Point(0, 0);
            this.TitleImg51.Margin = new System.Windows.Forms.Padding(0);
            this.TitleImg51.Name = "TitleImg51";
            this.TitleImg51.Size = new System.Drawing.Size(19, 19);
            this.TitleImg51.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.TitleImg51.TabIndex = 22;
            this.TitleImg51.TabStop = false;
            // 
            // P2_Material_Toxic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Panel_Sub51);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "P2_Material_Toxic";
            this.Size = new System.Drawing.Size(1000, 500);
            this.Load += new System.EventHandler(this.P2_Material_Toxic_Load);
            this.flowPanel_Title51.ResumeLayout(false);
            this.flowPanel_Title51.PerformLayout();
            this.tablePanel51.ResumeLayout(false);
            this.tablePanel51.PerformLayout();
            this.flowPanel_Btn51.ResumeLayout(false);
            this.Panel_Sub51.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_TableLine51)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TitleImg51)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowPanel_Title51;
        private System.Windows.Forms.PictureBox TitleImg51;
        private System.Windows.Forms.Label label_Title51;
        private System.Windows.Forms.PictureBox pictureBox_TableLine51;
        private System.Windows.Forms.TableLayoutPanel tablePanel51;
        private System.Windows.Forms.Label label_T51C01;
        private System.Windows.Forms.Label label_T51C02;
        private System.Windows.Forms.FlowLayoutPanel flowPanel_Btn51;
        private DevExpress.XtraEditors.SimpleButton Btn_DeleteAll;
        private DevExpress.XtraEditors.SimpleButton Btn_Delete;
        private DevExpress.XtraEditors.SimpleButton Btn_Add;
        private System.Windows.Forms.Label label_NoContents;
        private System.Windows.Forms.Panel Panel_Sub51;
    }
}
