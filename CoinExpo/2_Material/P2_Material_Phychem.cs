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
    public partial class P2_Material_Phychem : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 부모 Control 참조
        P_MaterialEdit p_parent;

        private static object[] arr_value1 = new object[21];
        private static object[] arr_value2 = new object[21];
        private static object[] arr_value3 = new object[21];
        private static object[] arr_value4 = new object[21];

        public P2_Material_Phychem(UserControl uc_parent)
        {
            InitializeComponent();

            // 부모 Control 참조
            p_parent = (P_MaterialEdit)uc_parent;

            DevExpressHelper.Loading.Open();
            DevExpressHelper.Loading.Text("물리화학적 특성 처리중");
            //Panel_Sub41.Visible = false;

            Init_Control();
            Init_PhychemInfo();
            
            //Panel_Sub41.Visible = true;
            DevExpressHelper.Loading.Text();
            DevExpressHelper.Loading.Close();


            foreach (var item in tablePanel41.Controls)
            {
                if (item.GetType() == typeof(TextBox))
                {
                    new Function.ControlHelper().AutoConvertSize((TextBox)item, this);
                }
            }
        }

        private void P2_Material_Phychem_Load(object sender, EventArgs e)
        {
            // 보기모드 설정
            if (p_parent.GET_STATE == Variable.MENU_VUE)
            {
                new Function.TableHelper().ControlReadOnly(tablePanel41);
                pictureBox_TableLine41.BackColor = Color.SlateGray;
            }

            // 수정모드 설정
            if (p_parent.GET_STATE == Variable.MENU_EDT)
            {
                pictureBox_TableLine41.BackColor = Color.DarkOrange;
            }
        }

        private void Init_Control()
        {
            string sql_list = "";

            // Array 설정
            //arr_label2 = new Label[] { new Label(), new Label(), label_T22C02V01, label_T22C02V02, new Label(), label_T22C02V04, label_T22C02V05, label_T22C02V06, label_T22C02V07, label_T22C02V08, label_T22C02V09, label_T22C02V10 };
            //arr_value1 = new TextBox[] { textBox_T22C01V01, textBox_T22C01V02, textBox_T22C01V03, textBox_T22C01V04, textBox_T22C01V05, textBox_T22C01V06, textBox_T22C01V07, textBox_T22C01V08, textBox_T22C01V09, textBox_T22C01V10 };
            //arr_value2 = new ComboBox[] { new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox(), comboBox_T22C02V03, new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox() };
            //arr_value3 = new TextBox[] { textBox_T22C03V01, textBox_T22C03V02, textBox_T22C03V03, textBox_T22C03V04, textBox_T22C03V05, textBox_T22C03V06, textBox_T22C03V07, textBox_T22C03V08, textBox_T22C03V09, textBox_T22C03V10 };
            arr_value1 = new object[] { textBox_T41C01V01, textBox_T41C01V02, textBox_T41C01V03, textBox_T41C01V04, textBox_T41C01V05, textBox_T41C01V06, textBox_T41C01V07, textBox_T41C01V08, textBox_T41C01V09, textBox_T41C01V10, textBox_T41C01V11, textBox_T41C01V13, textBox_T41C01V14, textBox_T41C01V15, textBox_T41C01V16, textBox_T41C01V17, textBox_T41C01V18, textBox_T41C01V19, textBox_T41C01V20, textBox_T41C01V21 };
            arr_value2 = new object[] { null, null, null, cb_T41C02V04, null, cb_T41C02V06, cb_T41C02V07, cb_T41C02V08, null, null, cb_T41C02V11, cb_T41C02V12, cb_T41C02V13, cb_T41C02V14, cb_T41C02V15, null, cb_T41C02V17, cb_T41C02V18, cb_T41C02V19, cb_T41C02V20 };
            arr_value3 = new object[] { textBox_T41C03V01, textBox_T41C03V02, textBox_T41C03V03, textBox_T41C03V04, textBox_T41C03V05, textBox_T41C03V06, textBox_T41C03V07, textBox_T41C03V08, textBox_T41C03V09, textBox_T41C03V10, textBox_T41C03V11, textBox_T41C03V13, textBox_T41C03V14, textBox_T41C03V15, textBox_T41C03V16, textBox_T41C03V17, textBox_T41C03V18, textBox_T41C03V19, textBox_T41C03V20, textBox_T41C03V21 };
            arr_value4 = new object[] { textBox_T41C04V01, textBox_T41C04V02, textBox_T41C04V03, textBox_T41C04V04, textBox_T41C04V05, textBox_T41C04V06, textBox_T41C04V07, textBox_T41C04V08, textBox_T41C04V09, textBox_T41C04V10, textBox_T41C04V11, textBox_T41C04V13, textBox_T41C04V14, textBox_T41C04V15, textBox_T41C04V16, textBox_T41C04V17, textBox_T41C04V18, textBox_T41C04V19, textBox_T41C04V20, textBox_T41C04V21 };

            // ComboBox 설정
            string str_default = "";

            if (p_parent.GET_STATE == Variable.MENU_VUE)
                str_default = "";
            else
                str_default = "선택";

            // 발암성 컨트롤 초기화
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V04, "UNIT_SMELL_THRESHOLD", "CD_DESC_RPRS", str_default);
            //new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V05, "UNIT_SMELL_THRESHOLD", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V06, "UNIT_TEMP", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V07, "UNIT_TEMP", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V08, "UNIT_TEMP", "CD_DESC_RPRS", str_default);
            //new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V09, "UNIT_SMELL_THRESHOLD", "CD_DESC_RPRS", str_default);
            //new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V10, "UNIT_SMELL_THRESHOLD", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V11, "UNIT_FLAMMABILITY_VAL", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V12, "UNIT_PRESS", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V13, "UNIT_SOLUBILITY", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V14, "UNIT_DNST", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V15, "UNIT_SPCF_GRVY", "CD_DESC_RPRS", str_default);
            //new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V16, "UNIT_SMELL_THRESHOLD", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V17, "UNIT_TEMP", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V18, "UNIT_DECMPST_TEMP", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V19, "UNIT_VISCOSITY", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_T41C02V20, "UNIT_MW", "CD_DESC_RPRS", str_default);


            //DataRow[] dr_steam = ds_list.Tables[0].Select("MODULE='STEAM_P_UNIT'");
            //new WinFormHelper.Control.ComboBoxHelper(comboBox_T41C02V13, dr_steam, "CD", "CD_DESC_EN", "선택");
        }

        private void Init_PhychemInfo()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { return; }

            string sql_list = Query.Material.LoadDetail("SUB_PHYSICAL_PRO", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { return; }

            // 데이터 입력
            for (int row = 0; row < arr_value1.Length; row++)
            {
                new Function.ArrayHelper().InputObject(arr_value1[row], ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString());
                new Function.ArrayHelper().InputObject(arr_value2[row], ds_list.Tables[0].Rows[row]["DTL_UNIT"].ToString());
                new Function.ArrayHelper().InputObject(arr_value3[row], ds_list.Tables[0].Rows[row]["REMARK"].ToString());
                new Function.ArrayHelper().InputObject(arr_value4[row], ds_list.Tables[0].Rows[row]["DTL_REF"].ToString());
            }
        }

        private bool Validation_Save()
        {
            string str_err = "";
            //if (textBox_T21V02.Text.Trim().Length == 0) { str_err += label_T21H02.Text + ","; }

            if (str_err.Trim().Length > 0)
            {
                str_err = "필수값을 확인하세요\n\n" + str_err.Substring(0, str_err.Length - 1);
                FluentForm.FluentMessageBox.Show(str_err, "알림");
                return false;
            }
            return true;
        }
        
        internal bool Save()
        {
            // 예외처리
            if (!Validation_Save()) { return false; }

            // 저장 쿼리문 작성
            string sql_save = Query.Material.SaveDetail("SUB_PHYSICAL_PRO", p_parent.GET_PARAM[0], arr_value1, arr_value2, arr_value4, arr_value3);
            conn.SaveQuery(sql_save);
            return true;
        }

        private void Btn_Formula_Click(object sender, EventArgs e)
        {
            string filepath, filename;
            string sql_save;

            System.Windows.Forms.OpenFileDialog openFile = new System.Windows.Forms.OpenFileDialog();
            openFile.DefaultExt = "jpg";
            openFile.Filter = "Image Files(*.jpg;*.jpeg;*.gif;*.bmp;*.png)|*.jpg;*.jpeg;*.gif;*.bmp;*.png|All files(*.*)|*.*";
            openFile.ShowDialog();
            if (openFile.FileName.Length > 0)
            {
                // 파일 저장
                filepath = System.IO.Path.Combine(Program.FORMULA_DIR, p_parent.GET_PARAM[0]);
                filename = openFile.SafeFileName;
                new WinFormHelper.Control.PictureBoxHelper().Copy(filepath, openFile.FileName, filename); // 시스템 내부에 파일 복사

                // 파일명 출력
                //textBox_T21V02.Text = filename;

                // DB 저장
                sql_save = "INSERT OR REPLACE INTO " + Variable.SB_DTL + " "
                         + "(SUB_SEQ, SUB_DTL_CLS_A_CM, SUB_DTL_CLS_B_CM, DTL_VAL, DTL_UNIT, DTL_REF, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) VALUES("
                         + " '" + p_parent.GET_PARAM[0] + "',"
                         + " 'PHCH_CHRC','FOMULA',"
                         + " '" + filename + "','','',"
                         + " '2','N',"
                         + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SUB_DTL_CLS_A_CM = 'PHCH_CHRC' AND SUB_DTL_CLS_B_CM = 'FOMULA'), DATE()),"
                         + " IFNULL((SELECT FRST_REG_USR FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SUB_DTL_CLS_A_CM = 'PHCH_CHRC' AND SUB_DTL_CLS_B_CM = 'FOMULA'), '" + Variable.SYS_USER_NAME + "'),"
                         + " DATE(),'" + Variable.SYS_USER_NAME + "')";
                conn.SaveQuery(sql_save);
            }
        }
    }
}
