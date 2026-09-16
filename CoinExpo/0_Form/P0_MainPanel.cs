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
    public partial class P_MainPanel : UserControl
    {
        public P_MainPanel()
        {
            InitializeComponent();

            // 로딩 초기화
            new DevExpressHelper.Loading(Program.MAIN_FORM);

            // FluentDesign 초기화
            Init_FluentFormDesign();

            // Panel 초기화
            PanelManager.SetPanel.Init(this);
            PanelManager.SetTopButton.Init(this);

            // 폰트 설정
            this.Font = Program.MAIN_FONT;
        }

        private void P_MainPanel_Load(object sender, EventArgs e)
        {
            PanelManager.SetPanel.PM_MAIN.Resize += new EventHandler(Panel_Resize);
            PanelManager.SetPanel.Move(Variable.PAGE0, null);
            //PanelManager.SetPanel.MainImage();
        }

        private void Init_FluentFormDesign()
        {
            FluentForm.FM_Fluent fm_fluent = (FluentForm.FM_Fluent)Program.MAIN_FORM;

            // 명칭 설정
            fm_fluent.Text = Program.FORM_TITLE;

            // 메뉴 설정
            PanelManager.SetTopMenu.Init();
            PanelManager.SetAccordion.Init();

            // 스킨 설정
            //DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.SkinSvgPalette.Bezier.BlackberryShake);
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.SkinSvgPalette.Bezier.VSBlue);
        }

        private void Panel_Resize(object sender, EventArgs e)
        {
            PanelManager.SetPanel.FormResize();
            PanelManager.SetTopButton.FormResize();
        }

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
