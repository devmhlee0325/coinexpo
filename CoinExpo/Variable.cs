using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace CoinExpo
{
    class Variable
    {
        // UI Depth 설정
        internal const string PAGE0 = "PAGE0";
        internal const string PAGE1 = "PAGE1";
        internal const string PAGE2 = "PAGE2";
        internal const string PAGE3 = "PAGE3";
        internal const string PAGE4 = "PAGE4";
        internal const string PAGE5 = "PAGE5";

        internal const string MENU_LST = "LIST";
        internal const string MENU_REG = "REGISTER";
        internal const string MENU_EDT = "EDIT";
        internal const string MENU_VUE = "VIEW";

        internal const string STEP1 = "STEP1";
        internal const string STEP2 = "STEP2";
        internal const string STEP3 = "STEP3";
        internal const string STEP4 = "STEP4";
        internal const string STEP5 = "STEP5";
        internal const string STEP6 = "STEP6";
        internal const string STEP7 = "STEP7";
        internal const string STEP8 = "STEP8";
        internal const string STEP9 = "STEP9";

        // 기본 변수 설정
        internal const string FIX_COLUMN = "FIX";
        internal static string TRUE = "TRUE";
        internal static string FALSE = "FALSE";
        internal static string SYS_USER_NAME = "USER";
        internal static string HINT_METERIAL = "CAS No., 물질명(영문/국문)을 입력하세요";

        // SQLite Table Name
        internal const string CD_MST = "CD_MASTER";
        internal const string PD_INF = "PROD_INFO";
        internal const string BH_PD_INF = "BH_PROD_INFO";
        internal const string PD_EXP_INF = "PROD_EXP_INFO";
        internal const string PD_SUB = "PROD_SUB";
        internal const string PD_CONC = "PROD_CONC";
        internal const string SB_INF = "SUB_INFO";
        internal const string SB_DTL = "SUB_INFO_DTL";
        internal const string EXP_INF = "EXP_INFO";
        //internal const string TX_EXP = "SUB_TOX_EXP";
        internal const string SC_INF = "SCNR_INFO";        
        internal const string EXP_SCNR = "EXP_SCNR";
        internal const string EXP_RSLT = "EXP_RESULT";
        internal const string PROD_RT_RSLT = "PROD_RT_RSLT";
        internal const string PROD_CUM_RSLT = "PROD_CUM_RSLT";

        // Color, Font Setting
        internal static Color Color_ForeBasic = Color.Black;
        internal static Color Color_ForePoint = Color.GhostWhite;
        internal static Color Color_ForeRed = Color.Red;
        internal static Color Color_BackBasic = Color.White;
        internal static Color Color_BackPoint = Color.FromArgb(255, 240, 245);
        internal static Color Color_BackPoint2 = Color.FromArgb(250, 250, 255);
        internal static Color Color_LeftBasic1 = Color.FromArgb(233, 236, 246);
        internal static Color Color_LeftBasic2 = Color.FromArgb(213, 219, 234);
        internal static Color Color_LeftPoint1 = Color.FromArgb(211, 44, 136);
        internal static Color Color_LeftPoint2 = Color.FromArgb(178, 42, 117);
        internal static Color Color_GHS_Checked = Color.FromArgb(255, 235, 255);
        internal static Color Color_GHS_Unchecked = Color.FromArgb(255, 255, 255);
        internal static Font Font_LeftBasic = new Font("맑은 고딕", 9.75F, FontStyle.Regular);
        internal static Font Font_LeftPoint = new Font("맑은 고딕", 9.75F, FontStyle.Bold);

        // Panel Location & Size
        internal static int FACTOR_PANEL_HEIGHT = 780;
        internal static int FACTOR_TABLE_HEIGHT = 30;
        internal static int FACTOR_TABLE_GAP = 20;
        internal static int FACTOR_TABLE_LOCATION_Y = 250;
        public static string HINT_PRODNAME = "제품명을 입력하세요.";

        // Login Default Set
        internal static string ADMIN_ID = "SNU880";
        internal static string ADMIN_PW = "!qwer";
        internal static bool ADMIN_LOGIN_STATE { get; set; }
    }
}
