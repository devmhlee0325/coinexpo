using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoinExpo.PanelManager
{
    class SetAccordion
    {
        internal static void Init()
        {
            FluentForm.FM_Fluent fm_fluent = (FluentForm.FM_Fluent)Program.MAIN_FORM;

            // 사이드메뉴 숨김
            fm_fluent.AccordionVisible(false);
        }
    }
}
