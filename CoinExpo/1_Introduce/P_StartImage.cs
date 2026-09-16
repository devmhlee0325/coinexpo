using CoinExpo._0_Form;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoinExpo
{
    public partial class P_StartImage : UserControl
    {
        private Size initialPanelSize;
        private Point initialPictureBoxLocation;
        private Size initialPictureBoxSize;

        public P_StartImage()
        {
            InitializeComponent();

            Setup();
        }

        private void Setup()
        {
            // 초기 패널 및 픽처박스 크기 및 위치 설정
            initialPanelSize = this.ClientSize;
            initialPictureBoxLocation = btn_Exposure.Location;
            initialPictureBoxSize = btn_Exposure.Size;

            LoginControl_Setup();
            ButtonImage_Setup();
        }

        private void LoginControl_Setup()
        {
            if (Variable.ADMIN_LOGIN_STATE)
            {
                //관리자
                btn_Logout.Visible = true;
                btn_Login.Visible = false;
            }
            else
            {
                //일반사용자
                btn_Login.Visible = true;
                btn_Logout.Visible = false;
            }
        }

        private void ButtonImage_Setup()
        {
            new WinFormHelper.Control.ImageButtonHelper(btn_Exposure, Resource.EXP.basic, Resource.EXP.mouse, Resource.EXP.press);
        }

        private void Main_Resize(object sender, EventArgs e)
        {
            // 패널과 픽처박스 크기 변화 비율 계산
            float widthRatio = (float)this.ClientSize.Width / (float)initialPanelSize.Width;
            float heightRatio = (float)this.ClientSize.Height / (float)initialPanelSize.Height;

            // 새로운 픽처박스 크기 계산
            int newPictureBoxWidth = (int)(initialPictureBoxSize.Width * widthRatio);
            int newPictureBoxHeight = (int)(initialPictureBoxSize.Height * heightRatio);

            // 새로운 픽처박스 위치 계산
            int newPictureBoxX = (int)(initialPictureBoxLocation.X * widthRatio);
            int newPictureBoxY = (int)(initialPictureBoxLocation.Y * heightRatio);

            // 새로운 크기와 위치로 픽처박스 설정
            btn_Exposure.Size = new Size(newPictureBoxWidth, newPictureBoxHeight);
            btn_Exposure.Location = new Point(newPictureBoxX, newPictureBoxY);
        }

        public event EventHandler btnExposureClick;
        private void btn_Exposure_Click(object sender, EventArgs e)
        {
            if (btnExposureClick != null) 
                btnExposureClick(sender, e);
        }

        private void lb_Login_Click(object sender, EventArgs e)
        {
            //LoginView
            var view = new F_LoginView();
            view.ShowDialog();

            if(view.DialogResult == DialogResult.OK)
            {
                Variable.ADMIN_LOGIN_STATE = true;

                var mainform = (FluentForm.FM_Fluent)Program.MAIN_FORM;
                Program.FORM_TITLE = "CoInExpo (Consumer product Inhalation Exposure model) - 관리자 모드";
                mainform.Text = Program.FORM_TITLE;

                LoginControl_Setup();
            }
        }

        private void lb_Logout_Click(object sender, EventArgs e)
        {
            //Message
            var result = MessageBox.Show("관리자 계정을 로그아웃 하시겠습니까?", "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if(result == DialogResult.Yes)
            {
                Variable.ADMIN_LOGIN_STATE = false;

                var mainform = (FluentForm.FM_Fluent)Program.MAIN_FORM;
                Program.FORM_TITLE = "CoInExpo (Consumer product Inhalation Exposure model) ";
                mainform.Text = Program.FORM_TITLE;
                LoginControl_Setup();
            }
        }
    }
}
