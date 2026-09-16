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
    public partial class P_MainView : UserControl
    {
        public P_MainView()
        {
            InitializeComponent();

            Setup();
        }

        private void Setup()
        {
            // Panel 초기화
            PanelManager.SetPanel.Init(this);
            //PanelManager.SetTopTitle.Init(this);

            // 폰트 설정
            this.Font = Program.MAIN_FONT;

            Variable.ADMIN_LOGIN_STATE = false;
        }

        private void P_MainView_Load(object sender, EventArgs e)
        {
            //PanelManager.SetPanel.PV_MAIN.Resize += new EventHandler(Panel_Resize);
        }

        //private void Panel_Resize(object sender, EventArgs e)
        //{
        //    PanelManager.SetTopTitle.FormResize();
        //}

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
