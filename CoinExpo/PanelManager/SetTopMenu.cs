using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoinExpo.PanelManager
{
    class SetTopMenu
    {
        internal static void Init()
        {
            FluentForm.FM_Fluent fm_fluent = (FluentForm.FM_Fluent)Program.MAIN_FORM;

            // 메뉴 숨김
            fm_fluent.Init_VisibleTopBar(false);
        }
    }
}
