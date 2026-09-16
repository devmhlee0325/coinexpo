using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing;

namespace CoinExpo.PanelManager
{
    class SetTopButton
    {
        // UserControl 관리
        internal static P_TopButton ps_top;

        // PANEL 관리
        internal static Panel P_TOP;

        internal static void Init(P_MainPanel panel)
        {
            // TopButton 초기화
            P_TOP = panel.Panel_Menu;
            ps_top = new P_TopButton();

            // Panel 전환
            new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, panel.Panel_Menu, ps_top);

            // 이벤트 정의
            ps_top.Img_Logo.Click += (sender, e) => { SetPanel.Move(Variable.PAGE0); };
            ps_top.Img_Menu01.Click += (sender, e) => { SetPanel.Move(Variable.PAGE1); };
            ps_top.Img_Menu02.Click += (sender, e) => { SetPanel.Move(Variable.PAGE2); };
            ps_top.Img_Menu03.Click += (sender, e) => { SetPanel.Move(Variable.PAGE3); };
            ps_top.Img_Menu04.Click += (sender, e) => { SetPanel.Move(Variable.PAGE4); };
            ps_top.Img_Menu05.Click += (sender, e) => { SetPanel.Move(Variable.PAGE5); };

        }

        internal static void FormResize()
        {
            // 메인 이미지 Resize
            PanelResize(ps_top, P_TOP);
        }

        private static void PanelResize(UserControl uc, Panel pn)
        {
            uc.Width = pn.Width;
            uc.Height = pn.Height;
        }
    }
}
