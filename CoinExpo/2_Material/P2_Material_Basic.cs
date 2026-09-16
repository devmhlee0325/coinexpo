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
    public partial class P2_Material_Basic : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 부모 Control 참조
        P_MaterialEdit p_parent;

        private const string STR_SUBCD = "물질분류 코드를 선택하세요";
        private const string STR_HINT_ENG = "세미콜론(;) 으로 구분하여 작성해주세요 ex) Melamine;CYMEL";
        private const string STR_HINT_KOR = "세미콜론(;) 으로 구분하여 작성해주세요 ex) 멜라민;맬라민";

        private bool isCasNoDuplicate = true;

        public P2_Material_Basic(UserControl uc_parent)
        {
            InitializeComponent();

            // 부모 Control 참조
            p_parent = (P_MaterialEdit)uc_parent;

            DevExpressHelper.Loading.Text("기본정보 처리중");
            Init_Control();
            Init_BasicInfo();
            DevExpressHelper.Loading.Text();

            //// TextBox Hint 설정
            //new WinFormHelper.Control.TextBoxHelper().Hint(textBox_T11V06, STR_HINT_ENG);
            //new WinFormHelper.Control.TextBoxHelper().Hint(textBox_T11V07, STR_HINT_KOR);

            // TextBox MultiLine 이벤트
            new Function.ControlHelper().AutoConvertSize(textBox_T11V06, this);
            new Function.ControlHelper().AutoConvertSize(textBox_T11V07, this);
            new Function.ControlHelper().AutoConvertSize(textBox_T11V99, this);
            this.flowLayoutPanel1.SizeChanged += new System.EventHandler(PanelManager.SetPanel.FlowPanel_SizeChanged);
            
        }

        private void P2_Material_Basic_Load(object sender, EventArgs e)
        {
            // 임시: 물질분류/코드 행 숨김
            new WinFormHelper.Control.TableHelper().DeleteRow(tablePanel11, 0);
            //this.Panel_Sub2.Location = new Point(Panel_Sub2.Location.X, Panel_Sub2.Location.Y - 35);
            this.Panel_Sub1.Height = 33 + tablePanel11.Height;

            // 보기모드 설정
            if (p_parent.GET_STATE == Variable.MENU_VUE)
            {
                new Function.TableHelper().ControlReadOnly(tablePanel11);
                new Function.TableHelper().ControlReadOnly(tablePanel12);
                label_Help1.Visible = false;
                label_T11H03P.Visible = false;
                label_T11H04P.Visible = false;
                Btn_Duplicate.Visible = false;
                tablePanel12_2.Controls.RemoveAt(1);
                tablePanel12_2.Controls.RemoveAt(0);
                tablePanel12_2.ColumnCount = 1;
                if (textBox_T11V06.Text == STR_HINT_ENG) { textBox_T11V06.Text = ""; }
                if (textBox_T11V07.Text == STR_HINT_ENG) { textBox_T11V06.Text = ""; }

                pictureBox_TableLine11.BackColor = Color.SlateGray;
                pictureBox_TableLine12.BackColor = Color.SlateGray;
            }
            else
            {
                // TextBox Hint 설정
                new WinFormHelper.Control.TextBoxHelper().Hint(textBox_T11V06, STR_HINT_ENG);
                new WinFormHelper.Control.TextBoxHelper().Hint(textBox_T11V07, STR_HINT_KOR);
            }

            // 수정모드 설정
            if (p_parent.GET_STATE == Variable.MENU_EDT)
            {
                textBox_T11V03.Enabled = false;
                tablePanel11_3.ColumnCount = 1;

                pictureBox_TableLine11.BackColor = Color.DarkOrange;
                pictureBox_TableLine12.BackColor = Color.DarkOrange;
            }

            // 이벤트 설정
            this.Btn_Duplicate.Click += new System.EventHandler(this.Btn_Duplicate_Click);
            this.Btn_Formula.Click += new System.EventHandler(this.Btn_Formula_Click);
            this.Btn_DelFormula.Click += new System.EventHandler(this.Btn_DelFormula_Click);
            this.comboBox_T11V01.SelectionChangeCommitted += new System.EventHandler(this.comboBox_T11V01_SelectionChangeCommitted);
        }

        private void Init_Control()
        {
            // 초기설정
            if (p_parent.GET_PARAM == null) { label_T11V02.Text = STR_SUBCD; }
            else { label_T11V02.Text = p_parent.GET_PARAM[0]; comboBox_T11V01.Enabled = false; }

            // ComboBox 설정
            string sql_list = "";
            sql_list = "SELECT CD, CD_DESC_RPRS FROM " + Variable.CD_MST + " "
                     + "WHERE MODULE = 'SUB_CATG' AND DEL_YN = 'N'";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            new WinFormHelper.Control.ComboBoxHelper(comboBox_T11V01, ds_list, "CD", "CD_DESC_RPRS", "선택");
        }

        private void Init_BasicInfo()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { return; }

            string sql_list = "";
            DataSet ds_list = null;

            sql_list = "SELECT S.SUB_SEQ, S.CAS_NO, S.SUB_ENG, S.SUB_KOR, S.ENG_SYNONYM, S.KOR_SYNONYM, "
                     + " S.RTECS_NO, S.UN_NO, S.EC_NO, S.HS_NO, S.ICSC_NO, S.M_COEFFICIENT, S.KE_NO, S.EU_NO, "
                     + " S.MOL_FORMULA, S.STRUCTURLA_FORMULA "
                     + "FROM " + Variable.SB_INF + " S "
                     + "WHERE S.SUB_SEQ = '" + p_parent.GET_PARAM[0] + "' ";
            ds_list = (DataSet)conn.LoadQuery(sql_list);

            //comboBox_T11V01.SelectedValue = ds_list.Tables[0].Rows[0]["SUB_CATG_CM"].ToString();
            label_T11V02.Text = ds_list.Tables[0].Rows[0]["SUB_SEQ"].ToString();
            textBox_T11V03.Text = ds_list.Tables[0].Rows[0]["CAS_NO"].ToString();
            textBox_T11V04.Text = ds_list.Tables[0].Rows[0]["SUB_ENG"].ToString();
            textBox_T11V05.Text = ds_list.Tables[0].Rows[0]["SUB_KOR"].ToString();
            textBox_T11V06.Text = ds_list.Tables[0].Rows[0]["KOR_SYNONYM"].ToString();
            textBox_T11V07.Text = ds_list.Tables[0].Rows[0]["ENG_SYNONYM"].ToString();
            textBox_T11V11.Text = ds_list.Tables[0].Rows[0]["RTECS_NO"].ToString();
            textBox_T11V12.Text = ds_list.Tables[0].Rows[0]["ICSC_NO"].ToString();
            textBox_T11V13.Text = ds_list.Tables[0].Rows[0]["UN_NO"].ToString();
            textBox_T11V14.Text = ds_list.Tables[0].Rows[0]["M_COEFFICIENT"].ToString();
            textBox_T11V15.Text = ds_list.Tables[0].Rows[0]["EC_NO"].ToString();
            textBox_T11V16.Text = ds_list.Tables[0].Rows[0]["KE_NO"].ToString();
            textBox_T11V17.Text = ds_list.Tables[0].Rows[0]["HS_NO"].ToString();
            textBox_T11V18.Text = ds_list.Tables[0].Rows[0]["EU_NO"].ToString();
            textBox_T12V01.Text = ds_list.Tables[0].Rows[0]["MOL_FORMULA"].ToString();
            textBox_T12V02.Text = ds_list.Tables[0].Rows[0]["STRUCTURLA_FORMULA"].ToString();

            if (textBox_T12V02.Text.Length > 0)
            {
                new WinFormHelper.Control.PictureBoxHelper().View(Img_Formula, Program.FORMULA_DIR + p_parent.GET_PARAM[0] + "/" + textBox_T12V02.Text);
            }
        }

        private bool Validation_Save()
        {
            string str_err = "";

            // 임시: 물질분류/코드 행 숨김
            //if (comboBox_T11V01.SelectedIndex == 0) { str_err += label_T11H01.Text + ","; }
            if (isCasNoDuplicate && p_parent.GET_STATE != Variable.MENU_EDT) { str_err += "CAS No. 중복,"; }
            if (textBox_T11V03.Text.Trim().Length == 0) { str_err += label_T11H04.Text + ","; }
            if (textBox_T11V04.Text.Trim().Length == 0) { str_err += label_T11H05.Text + ","; }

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
            //// 예외처리 설정: 신규 코드 발급
            //if (p_parent.GET_PARAM == null) { return; }

            // 예외처리
            if (!Validation_Save()) { return false; }

            string sql_save = "";
            sql_save = "INSERT OR REPLACE INTO " + Variable.SB_INF + " "
                     + "(SUB_SEQ, CAS_NO, SUB_ENG, SUB_KOR, KOR_SYNONYM, ENG_SYNONYM, RTECS_NO, UN_NO, EC_NO, HS_NO, ICSC_NO, M_COEFFICIENT, KE_NO, EU_NO,"
                     + " MOL_FORMULA, STRUCTURLA_FORMULA, "
                     + " ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USER, LAST_UPDT_DT, LAST_UPDT_USER) "
                     + "SELECT "
                     + " '" + p_parent.GET_PARAM[0] + "'," // SUB_SEQ
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V03.Text) + "'," // CAS_NO
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V04.Text) + "'," // SUB_ENG
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V05.Text) + "'," // SUB_KOR
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert((textBox_T11V06.Text == STR_HINT_ENG ? "" : textBox_T11V06.Text)) + "'," // ENG_SYNONYM
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert((textBox_T11V07.Text == STR_HINT_KOR ? "" : textBox_T11V07.Text)) + "'," // KOR_SYNONYM
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V11.Text) + "'," // RTECS_NO
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V13.Text) + "'," // UN_NO
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V15.Text) + "'," // EC_NO
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V17.Text) + "'," // HS_NO
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V12.Text) + "'," // ICSC_NO
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V14.Text) + "'," // M_COEFFICIENT
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V16.Text) + "'," // KE_NO
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T11V18.Text) + "'," // EU_NO
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T12V01.Text) + "'," // MOL_FORMULA
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(textBox_T12V02.Text) + "'," // STRUCTURLA_FORMULA
                     + " NULL," // ORDR
                     + " 'N'," // DEL_YN
                     + " (SELECT FRST_REG_DT FROM " + Variable.SB_INF + " WHERE SUB_SEQ = '" + label_T11V02.Text + "')," // FRST_REG_DT
                     + " (SELECT FRST_REG_USER FROM " + Variable.SB_INF + " WHERE SUB_SEQ = '" + label_T11V02.Text + "')," // FRST_REG_USER
                     + " DATE()," // LAST_UPDT_DT
                     + " '" + Variable.SYS_USER_NAME + "'"; // LAST_UPDT_USER
            conn.SaveQuery(sql_save);

            return true;
        }

        private void RegImage()
        {
            System.Windows.Forms.OpenFileDialog openFile = new System.Windows.Forms.OpenFileDialog();
            openFile.DefaultExt = "jpg";
            openFile.Filter = "Image Files(*.jpg;*.jpeg;*.gif;*.bmp;*.png)|*.jpg;*.jpeg;*.gif;*.bmp;*.png|All files(*.*)|*.*";
            openFile.ShowDialog();

            // 파일 불러오기 성공시
            if (openFile.FileName.Length > 0)
            {
                // 파일명
                string new_filename = openFile.SafeFileName;

                // PictureBox
                WinFormHelper.Control.PictureBoxHelper img_helper = new WinFormHelper.Control.PictureBoxHelper();
                img_helper.Close(Img_Formula);
                img_helper.Copy(Program.FORMULA_DIR + p_parent.GET_PARAM[0], openFile.FileName, new_filename);
                img_helper.View(Img_Formula, openFile.FileName);

                // TextBox
                textBox_T12V02.Text = new_filename;
            }
        }

        //private void LoadImage(string filename)
        //{
        //    new WinFormHelper.Control.PictureBoxHelper().View(Img_Formula, Program.FORMULA_DIR + "/" + p_parent.GET_PARAM[0] + "/" + filename);
        //}

        private void Btn_Duplicate_Click(object sender, EventArgs e)
        {
            string cas_no = textBox_T11V03.Text.Trim();
            string sql_list = "";

            sql_list = "SELECT * FROM SUB_INFO WHERE CAS_NO = '" + cas_no + "'";
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);

            if (cas_no.Length == 0) { FluentForm.FluentMessageBox.Show("CAS No 가 입력되지 않았습니다", "알림"); isCasNoDuplicate = true; return; }
            if (dt_list.Rows.Count > 0) { FluentForm.FluentMessageBox.Show("기존에 등록된 정보가 있습니다", "알림"); isCasNoDuplicate = true; return; }
            
            isCasNoDuplicate = false;
            FluentForm.FluentMessageBox.Show("신규 등록 가능합니다", "알림");
        }

        private void Btn_Formula_Click(object sender, EventArgs e)
        {
            RegImage();
        }

        private void Btn_DelFormula_Click(object sender, EventArgs e)
        {
            Img_Formula.Image = null;
            textBox_T12V02.Text = "";
        }

        private void comboBox_T11V01_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ComboBox box = (ComboBox)sender;
            if (box.SelectedIndex == 0) { label_T11V02.Text = STR_SUBCD; return; }

            string sql_list = "";
            sql_list = "SELECT COUNT(*) + 1 FROM " + Variable.SB_INF + " "
                     + "WHERE SUB_CD LIKE '" + comboBox_T11V01.SelectedValue + "%'";
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);
            label_T11V02.Text = comboBox_T11V01.SelectedValue + Convert.ToInt32(ds_list.Tables[0].Rows[0][0].ToString()).ToString("D5");
            p_parent.GET_PARAM = new string[1] { label_T11V02.Text };
        }
    }
}
