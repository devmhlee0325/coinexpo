using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoinExpo
{
    static class Program
    {
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        
        // FluentForm, MainPanel 초기화
        internal static Form MAIN_FORM = null;
        internal static P_MainPanel MAIN_PANEL = null;
        internal static P_MainView MAIN_VIEW = null;

        // PATH 관련
        internal static string RESOURCE_DIR = "../../Database/";
        internal static string RESOURCE_SYS_DIR = "../System/Database/";
        internal static string SYSTEM_DIR = Application.StartupPath + @"/../System/";
        internal static string FORMULA_DIR = System.IO.Path.Combine(Application.StartupPath, "../System/Image/Formula/");

        // DATABASE 관련
        internal static string DATABASE_NAME = "CoinExpo.db";
        internal static string DATABASE_SOURCE = "Data Source=" + Application.StartupPath + "/" + Program.RESOURCE_DIR + Program.DATABASE_NAME + ";";
        internal static string DATABASE_SYSTEM = "Data Source=" + Application.StartupPath + "/" + Program.RESOURCE_SYS_DIR + Program.DATABASE_NAME + ";";
        internal static bool DATABASE_PASSWORD_FLAG = true;

        // Form 관련
        internal static string FORM_TITLE = "CoInExpo (Consumer product Inhalation Exposure model) ";
        internal static System.Drawing.Font MAIN_FONT = new System.Drawing.Font("Arial", 9f);
        internal static int FORM_WIDTH = 1280;
        internal static int FORM_HEIGHT = 850;


        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            InputVariable(); // 변수 관련내용 입력
            Init_MainForm();
            Init_MainPanel();
            Application.Run(MAIN_FORM);
        }

        private static void Init_MainForm()
        {
            MAIN_FORM = new FluentForm.FM_Fluent();
            MAIN_FORM.Font = MAIN_FONT;
            MAIN_FORM.Width = FORM_WIDTH;
            MAIN_FORM.Height = FORM_HEIGHT;
            MAIN_FORM.MinimumSize = new System.Drawing.Size(Convert.ToInt32(FORM_WIDTH * 0.85), Convert.ToInt32(FORM_HEIGHT * 0.85));
            MAIN_FORM.Icon = Properties.Resources.icon_big;
        }

        private static void Init_MainPanel()
        {
            MAIN_PANEL = new P_MainPanel();
            MAIN_PANEL.Parent = ((FluentForm.FM_Fluent)MAIN_FORM).Panel_Main;

            MAIN_VIEW = new P_MainView();
            MAIN_VIEW.Parent = MAIN_PANEL.Panel_Sub;
        }

        static void InputVariable()
        {
            // Database 관련내용 입력
            // Nuget Package Command: Install-Package System.Data.SQLite -Version 1.0.103
            SQLiteHelper.Variable.DB_NAME = DATABASE_NAME;
            SQLiteHelper.Variable.USE_DB_PATH = RESOURCE_DIR;
            SQLiteHelper.Variable.USE_DB_SOURCE = "Data Source=" + Application.StartupPath + "/" + Program.RESOURCE_DIR + @"\" + DATABASE_NAME + ";";
            SQLiteHelper.Variable.SYS_DB_PATH = RESOURCE_SYS_DIR;
            SQLiteHelper.Variable.SYS_DB_SOURCE = "Data Source=" + Application.StartupPath + "/" + Program.RESOURCE_SYS_DIR + @"\" + DATABASE_NAME + ";";
            SQLiteHelper.Variable.ConnectionPath = SQLiteHelper.Variable.USE_DB_SOURCE;
            SQLiteHelper.Variable.DB_PASSWORD_FLAG = DATABASE_PASSWORD_FLAG;

            // DB 검색
            new SQLiteHelper.SQLiteCopyDB().DBCopy();

            // SPREAD 관련내용 입력
            SpreadHelper.Variable.FONT_CELL = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            SpreadHelper.Variable.FONT_COLHEAD = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            SpreadHelper.Variable.FONT_ROWHEAD = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
        }
    }
}
