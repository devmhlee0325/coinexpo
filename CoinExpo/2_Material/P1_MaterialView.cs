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
    public partial class P_MaterialView : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 외부변수 관련
        internal string[] GET_PARAM { get { return param; } set { param = value; } }
        private static string[] param = new string[1];

        private static Label[] arr_value11 = new Label[10];
        private static Label[] arr_value221 = new Label[10];
        private static Label[] arr_value222 = new Label[10];
        private static Label[] arr_value223 = new Label[10];
        private static Label[] arr_value31 = new Label[11];
        private static Label[] arr_value32D = new Label[4];
        private static Label[] arr_value32I = new Label[4];
        private static Label[] arr_value32N = new Label[4];
        private static Label[] arr_value33D = new Label[4];
        private static Label[] arr_value33I = new Label[4];
        private static Label[] arr_value33N = new Label[4];
        private static Label[] arr_value34 = new Label[9];
        private static PictureBox[] arr_image34 = new PictureBox[9];

        public P_MaterialView()
        {
            InitializeComponent();
        }

        private void P_MaterialView_Load(object sender, EventArgs e)
        {
            Init_Control();
            Init_MaterialInfo();

            // 이벤트 정의
            TitleImg1.Click += new EventHandler(PanelViaibleEvent);
            TitleImg2.Click += new EventHandler(PanelViaibleEvent);
            TitleImg3.Click += new EventHandler(PanelViaibleEvent);
            this.Resize += new EventHandler(Panel_Resize);
            Panel_Resize(sender, e); // 최초 1회 실행
        }

        private void Init_Control()
        {
            // 변수 정의
            arr_value11 = new Label[] { label_T11V01, label_T11V02, label_T11V03, label_T11V04, label_T11V05, label_T11V06, label_T11V07, label_T11V08, label_T11V09, label_T11V10};
            arr_value221 = new Label[] { label_T22C01V01, label_T22C01V02, label_T22C01V03, label_T22C01V04, label_T22C01V05, label_T22C01V06, label_T22C01V07, label_T22C01V08, label_T22C01V09, label_T22C01V10 };
            arr_value222 = new Label[] { label_T22C02V01, label_T22C02V02, label_T22C02V03, label_T22C02V04, label_T22C02V05, label_T22C02V06, label_T22C02V07, label_T22C02V08, label_T22C02V09, label_T22C02V10 };
            arr_value223 = new Label[] { label_T22C03V01, label_T22C03V02, label_T22C03V03, label_T22C03V04, label_T22C03V05, label_T22C03V06, label_T22C03V07, label_T22C03V08, label_T22C03V09, label_T22C03V10 };
            arr_value31 = new Label[] { label_T31V11, label_T31V12, label_T31V13, label_T31V14, label_T31V15, label_T31V16, label_T31V21, label_T31V31, label_T31V32, label_T31V33, label_T31V41 };
            arr_value32D = new Label[] { label_T32C01V01, label_T32C02V01, label_T32C03V01, label_T32C04V01 };
            arr_value32I = new Label[] { label_T32C01V02, label_T32C02V02, label_T32C03V02, label_T32C04V02 };
            arr_value32N = new Label[] { label_T32C01V03, label_T32C02V03, label_T32C03V03, label_T32C04V03 };
            arr_value33D = new Label[] { label_T33C01V01, label_T33C02V01, label_T33C03V01, label_T33C04V01 };
            arr_value33I = new Label[] { label_T33C01V02, label_T33C02V02, label_T33C03V02, label_T33C04V02 };
            arr_value33N = new Label[] { label_T33C01V03, label_T33C02V03, label_T33C03V03, label_T33C04V03 };
            arr_value34 = new Label[] { label_T34V01, label_T34V02, label_T34V03, label_T34V04, label_T34V05, label_T34V06, label_T34V07, label_T34V08, label_T34V09 };
            arr_image34 = new PictureBox[] { Img_GHS01, Img_GHS02, Img_GHS03, Img_GHS04, Img_GHS05, Img_GHS06, Img_GHS07, Img_GHS08, Img_GHS09 };

            // Control 숨김
            label_T21V02.Visible = false;
        }

        private void Init_MaterialInfo()
        {
            string sql_list = "";
            DataTable dt_list = null;
            DataRow[] dr_list = null;

            // 1. 화학물질 기본정보
            sql_list = "SELECT  "
                     + " (SELECT CD_DESC_RPRS FROM " + Variable.CD_MST + " WHERE MODULE = 'SUB_CATG' AND CD = S.SUB_CATG_CM)," // S.SUB_CATG_CM
                     + " S.SUB_CD, S.SUB_ENG, S.SUB_KOR, S.CAS_NO, S.KE_NO, S.IUPAC_NM, S.KOR_SYNONYM, S.ENG_SYNONYM, S.CD_REF "
                     + "FROM " + Variable.SB_INF + " S "
                     + "WHERE S.SUB_CD = '" + param[0] + "' ";
            dt_list = (DataTable)conn.LoadQueryTable(sql_list);
            for (int col = 0; col < dt_list.Columns.Count; col++)
            {
                arr_value11[col].Text = dt_list.Rows[0][col].ToString();
            }

            // 2. 화학물질 상세정보
            sql_list = "SELECT SD.DTL_VAL, SD.DTL_UNIT, SD.DTL_REF, "
                     + " (SELECT CD_DESC_RPRS FROM " + Variable.CD_MST + " WHERE MODULE = SD.SUB_DTL_CLS_B_CM AND CD = SD.DTL_VAL) AS TOX_NAME, "
                     + " SD.SUB_DTL_CLS_A_CM " // DataRow 조건문에 활용
                     + "FROM " + Variable.SB_DTL + " SD "
                     + "INNER JOIN " + Variable.CD_MST + " CM1 ON CM1.MODULE = 'SUB_DTL_CLS_A' AND CM1.CD = SD.SUB_DTL_CLS_A_CM "
                     + "INNER JOIN " + Variable.CD_MST + " CM2 ON CM2.MODULE = 'SUB_DTL_CLS_B' AND CM2.CD = SD.SUB_DTL_CLS_B_CM "
                     + "WHERE SD.SUB_CD = '" + param[0] + "' AND SD.DEL_YN = 'N' "
                     + "ORDER BY CM2.ORDR ";
            dt_list = (DataTable)conn.LoadQueryTable(sql_list);
            if (dt_list.Rows.Count > 0)
            {
                // 2-2. 물리화학적 특성
                dr_list = dt_list.Select("SUB_DTL_CLS_A_CM = 'PHCH_CHRC'");
                label_T21V01.Text = dr_list[0].ItemArray.GetValue(0).ToString();
                label_T21V02.Text = dr_list[1].ItemArray.GetValue(0).ToString();
                for (int row = 2; row < dr_list.Length; row++)
                {
                    arr_value221[row - 2].Text = dr_list[row].ItemArray.GetValue(0).ToString();
                    arr_value222[row - 2].Text = dr_list[row].ItemArray.GetValue(1).ToString();
                    arr_value223[row - 2].Text = dr_list[row].ItemArray.GetValue(2).ToString();
                }

                // 3-1. 기관별 분류 기준
                dr_list = dt_list.Select("SUB_DTL_CLS_A_CM = 'TOX'");
                for (int row = 0; row < dr_list.Length; row++)
                {
                    arr_value31[row].Text = dr_list[row].ItemArray.GetValue(3).ToString();
                }

                // 3-4. GHS 픽토그램
                dr_list = dt_list.Select("SUB_DTL_CLS_A_CM = 'GHS'");
                for (int row = 0; row < dr_list.Length; row++)
                {
                    if (row == dr_list.Length - 1) { label_T35V01.Text = dr_list[row].ItemArray.GetValue(0).ToString(); continue; }
                    arr_image34[row].Tag = dr_list[row].ItemArray.GetValue(0).ToString();
                    InputDataData_GHS(row);
                }
            }
            /*
            // 3. 독성노출정보
            sql_list = "SELECT "
                     + " (SELECT CD_DESC_RPRS FROM " + Variable.CD_MST + " WHERE MODULE = 'EXP_TERM' AND CD = ST.EXP_TERM_CM), "// ST.EXP_TERM_CM
                     + " (SELECT CD_DESC_SHT FROM " + Variable.CD_MST + " WHERE MODULE = 'TOX_TYPE' AND CD = ST.TOX_TYPE_CM), " // ST.TOX_TYPE_CM
                     + " ST.TOX_VAL||' '||(SELECT CD_DESC_RPRS FROM " + Variable.CD_MST + " WHERE MODULE = 'TOX_UNIT' AND CD = ST.TOX_UNIT_CM), " // ST.TOX_UNIT_CM
                     + " ST.TOX_REF, "
                     + " ST.IS_CANCER_YN, ST.EXPO_ROUTE_CM " // DataRow 조건문에 활용
                     + "FROM " + Variable.TX_EXP + " ST "
                     + "WHERE ST.SUB_CD = '" + param[0] + "' ";
            dt_list = (DataTable)conn.LoadQueryTable(sql_list);

            // 3-2. 발암성
            InputData_ToxExp(arr_value32D, dt_list, "Y", "R03");
            InputData_ToxExp(arr_value32I, dt_list, "Y", "R01");
            InputData_ToxExp(arr_value32N, dt_list, "Y", "R02");

            // 3-3. 비발암성
            InputData_ToxExp(arr_value33D, dt_list, "N", "R03");
            InputData_ToxExp(arr_value33I, dt_list, "N", "R01");
            InputData_ToxExp(arr_value33N, dt_list, "N", "R02");
            */
        }

        private void InputData_ToxExp(Label[] arr, DataTable dt, string is_cancer, string expo_route)
        {
            DataRow[] dr = dt.Select("IS_CANCER_YN = '" + is_cancer + "' AND EXPO_ROUTE_CM = '" + expo_route + "'");
            if (dr.Length > 0)
            {
                for (int col = 0; col < arr.Length; col++)
                {
                    arr[col].Text = dr[0].ItemArray.GetValue(col).ToString();
                }
            }
            else
            {
                arr[0].Text = "등록된 정보가 없습니다";
                arr[1].Visible = false;
                arr[2].Visible = false;
                arr[3].Visible = false;
                ((TableLayoutPanel)arr[0].Parent).SetColumnSpan(arr[0], 4);
            }
        }

        private void InputDataData_GHS(int idx)
        {
            // 예외처리
            if (arr_image34[idx].Tag == null) { arr_image34[idx].Visible = false; return; }

            // ImageEffect(Blur) 적용
            if (arr_image34[idx].Tag.Equals("Y"))
            {
                arr_value34[idx].BackColor = Color.Beige;
            }
            else
            {
                arr_image34[idx].Image = ImageEffect(arr_image34[idx].Image);
                arr_value34[idx].BackColor = SystemColors.Window;
            }
        }

        private void PanelViaibleEvent(object sender, EventArgs e)
        {
            PictureBox box = (PictureBox)sender;

            if (box.Tag == null) { box.Tag = "S"; }
            if (box.Tag.Equals("S"))
            {
                if (box.Name == TitleImg1.Name) { Panel1.Visible = false; }
                if (box.Name == TitleImg2.Name) { Panel2.Visible = false; }
                if (box.Name == TitleImg3.Name) { Panel3.Visible = false; }
                box.Image = Properties.Resources.GrayScale_Add_16x16;
                box.Tag = "H";
            }
            else
            {
                if (box.Name == TitleImg1.Name) { Panel1.Visible = true; }
                if (box.Name == TitleImg2.Name) { Panel2.Visible = true; }
                if (box.Name == TitleImg3.Name) { Panel3.Visible = true; }
                box.Image = Properties.Resources.GrayScale_Delete_16x16;
                box.Tag = "S";
            }
        }

        private void Panel_Resize(object sender, EventArgs e)
        {
            Panel_Width.Width = this.Width - (FlowPanel_Main.Padding.Left + FlowPanel_Main.Padding.Right) - SystemInformation.VerticalScrollBarWidth;
        }


        private Image ImageEffect(Image img)
        {
            byte alphaComponent = 31; // 0~255
            Bitmap bmpNew = new Bitmap(img.Width, img.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            using (Graphics graphics = Graphics.FromImage(bmpNew))
            {
                graphics.DrawImage(img, new Rectangle(0, 0, bmpNew.Width, bmpNew.Height), new Rectangle(0, 0, bmpNew.Width, bmpNew.Height), GraphicsUnit.Pixel);
                graphics.Flush();
            }

            // ARGB Copy
            System.Drawing.Imaging.BitmapData bmpData = bmpNew.LockBits(new Rectangle(0, 0, img.Width, img.Height), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            IntPtr ptr = bmpData.Scan0;

            byte[] byteBuffer = new byte[bmpData.Stride * bmpNew.Height];

            System.Runtime.InteropServices.Marshal.Copy(ptr, byteBuffer, 0, byteBuffer.Length);

            for (int k = 3; k < byteBuffer.Length; k += 4)
            {
                byteBuffer[k] = alphaComponent;
            }

            System.Runtime.InteropServices.Marshal.Copy(byteBuffer, 0, ptr, byteBuffer.Length);
            bmpNew.UnlockBits(bmpData);

            bmpData = null;
            byteBuffer = null;

            return bmpNew;
        }
    }
}
