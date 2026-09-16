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
    public partial class P2_Material_Classified : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 부모 Control 참조
        P_MaterialEdit p_parent;

        private static object[] arr_msds = new object[9];
        private static object[] arr_hzrd = new object[] { };

        private const int TABLE_ROW_HEIGHT = 70;

        public P2_Material_Classified(UserControl uc_parent)
        {
            InitializeComponent();

            // 부모 Control 참조
            p_parent = (P_MaterialEdit)uc_parent;

            try
            {
                DevExpressHelper.Loading.Text("분류표시 처리중");
                Init_Control();
                Init_MSDSInfo();
                Init_HzClassList();
                DevExpressHelper.Loading.Text();
            }
            catch(Exception ex)
            {

            }
        }

        private void P2_Material_Classified_Load(object sender, EventArgs e)
        {
            // 보기모드 설정
            if (p_parent.GET_STATE == Variable.MENU_VUE)
            {
                new Function.TableHelper().ControlReadOnly(tablePanel31);
                new Function.TableHelper().ControlReadOnly(tablePanel32);
                flowPanel_Btn32.Visible = false;

                checkBox_GHS01.Visible = false;
                checkBox_GHS02.Visible = false;
                checkBox_GHS03.Visible = false;
                checkBox_GHS04.Visible = false;
                checkBox_GHS05.Visible = false;
                checkBox_GHS06.Visible = false;
                checkBox_GHS07.Visible = false;
                checkBox_GHS08.Visible = false;
                checkBox_GHS09.Visible = false;

                pictureBox_TableLine31.BackColor = Color.SlateGray;
                pictureBox_TableLine32.BackColor = Color.SlateGray;
            }
            else
            {
                checkBox_GHS01.Visible = true;
                checkBox_GHS02.Visible = true;
                checkBox_GHS03.Visible = true;
                checkBox_GHS04.Visible = true;
                checkBox_GHS05.Visible = true;
                checkBox_GHS06.Visible = true;
                checkBox_GHS07.Visible = true;
                checkBox_GHS08.Visible = true;
                checkBox_GHS09.Visible = true;

                new Function.TableHelper().CheckBoxEnable(tablePanel32);
            }

            // 수정모드 설정
            if (p_parent.GET_STATE == Variable.MENU_EDT)
            {
                pictureBox_TableLine31.BackColor = Color.DarkOrange;
                pictureBox_TableLine32.BackColor = Color.DarkOrange;
            }

            // 이벤트 정의
            this.Btn_Add.Click += new System.EventHandler(this.Btn_Add_Click);
            this.Btn_Delete.Click += new System.EventHandler(this.Btn_Delete_Click);
            this.Btn_DeleteAll.Click += new System.EventHandler(this.Btn_DeleteAll_Click);
            this.checkBox_GHS01.Click += new System.EventHandler(this.checkBox_GHS_Click);
            this.checkBox_GHS02.Click += new System.EventHandler(this.checkBox_GHS_Click);
            this.checkBox_GHS03.Click += new System.EventHandler(this.checkBox_GHS_Click);
            this.checkBox_GHS04.Click += new System.EventHandler(this.checkBox_GHS_Click);
            this.checkBox_GHS05.Click += new System.EventHandler(this.checkBox_GHS_Click);
            this.checkBox_GHS06.Click += new System.EventHandler(this.checkBox_GHS_Click);
            this.checkBox_GHS07.Click += new System.EventHandler(this.checkBox_GHS_Click);
            this.checkBox_GHS08.Click += new System.EventHandler(this.checkBox_GHS_Click);
            this.checkBox_GHS09.Click += new System.EventHandler(this.checkBox_GHS_Click);
        }

        private void Init_Control()
        {
            // Array 설정
            arr_msds = new object[] { comboBox_T31V00, checkBox_GHS01, checkBox_GHS02, checkBox_GHS03, checkBox_GHS04, checkBox_GHS05, checkBox_GHS06, checkBox_GHS07, checkBox_GHS08, checkBox_GHS09 };

            // 분류표시 컨트롤 초기화
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T31V00, "SIGN_LANGUAGE", "CD_DESC_RPRS", "선택");

            // 유해성 분류 테이블 초기값
            //AddTableLastRows(Panel_Sub32, tablePanel32);
        }

        private void Init_MSDSInfo()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { return; }

            // 분류표시 (MSDS)
            string sql_list = Query.Material.LoadDetail("SUB_MSDS", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { return; }

            comboBox_T31V00.SelectedValue = ds_list.Tables[0].Rows[0]["DTL_VAL"].ToString();
            for (int row = 1; row < arr_msds.Length; row++)
            {
                new Function.ArrayHelper().InputObject(arr_msds[row], ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString());

                if (arr_msds[row].GetType() == typeof(CheckBox))
                    Set_GHS_BackColor((CheckBox)arr_msds[row]);
            }
        }

        private void Init_HzClassList()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { label_NoContents.Visible = true; return; }

            // 모드 전환대비 배열 초기화
            arr_hzrd = new object[] { };

            // 유해성 분류
            string sql_list = Query.Material.LoadDetail("SUB_HZ_CLASS", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { label_NoContents.Visible = true; return; }

            var dr_list = ds_list.Tables[0].AsEnumerable().GroupBy(r => r.Field<string>("DTL_SEQ"));
            for (int row = 0; row < dr_list.Count(); row++)
            {
                AddTableLastRows(Panel_Sub32, tablePanel32);
            }

            for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            {
                int rows = (row / 4) + 2, cols = row % 4;

                if (cols == 0) { ((ComboBox)tablePanel32.GetControlFromPosition(1, rows)).SelectedValue = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString(); }
                if (cols == 1) { ((ComboBox)tablePanel32.GetControlFromPosition(2, rows)).SelectedValue = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString(); }
                if (cols == 2) { ((TextBox)tablePanel32.GetControlFromPosition(3, rows)).Text = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString(); }
                if (cols == 3) { ((ComboBox)tablePanel32.GetControlFromPosition(4, rows)).SelectedValue = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString(); }
                //if (cols == 4) { ((TextBox)tablePanel32.GetControlFromPosition(5, rows)).Text = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString(); }
            }

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel32, 2, 0);
        }

        private void AddTableLastRows(Panel panel, TableLayoutPanel table)
        {
            ComboBox[] comboboxs = new ComboBox[] { new ComboBox(), new ComboBox(), new ComboBox() };
            //TextBox[] textboxs = new TextBox[] { new TextBox(), new TextBox() { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical } };
            TextBox[] textboxs = new TextBox[] { new TextBox() { Dock = DockStyle.Fill, Multiline = true }, new TextBox() { Dock = DockStyle.Fill, Multiline = true, Enabled = false } };
            List<Control> ctrls = new List<Control> { new CheckBox(), comboboxs[0], comboboxs[1], textboxs[0], comboboxs[2], textboxs[1] };
            
            new Function.TableHelper().AddLastRow(panel, table, ctrls, TABLE_ROW_HEIGHT);

            string strWhere = "SELECT (CD || ' ' || CD_DESC_RPRS) AS CD_DESC_RPRS, CD, PAR_CD  FROM " + Variable.CD_MST + " WHERE MODULE = 'HAZARD_CATEGORY' ORDER BY ORDR ";
            // ComboBox 속성
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[0], strWhere);

            new WinFormHelper.Control.ComboBoxHelper(comboboxs[1], "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[2], "HZ_RISK_SENTENCE", "CD", "선택");
            //new WinFormHelper.Control.ComboBoxHelper(comboboxs[2], "선택");
            comboboxs[0].SelectedValueChanged += (sender, e) => { new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(comboboxs[1], "HAZAR_CLASS", " AND PAR_CD='" + comboboxs[0].SelectedValue + "'"); };// new WinFormHelper.Control.ComboBoxHelper(comboboxs[2], "선택"); };
            //comboboxs[1].SelectedValueChanged += (sender, e) => { new Function.ComboBoxHelper().Init_ComboBox_CDMST_SENTENCE(textboxs, "HZ_RISK_SENTENCE", comboboxs[1].SelectedValue == null ? "" : comboboxs[1].SelectedValue.ToString()); };
            comboboxs[2].SelectedIndexChanged += (sender, e) => { if(comboboxs[2].SelectedValue != null) textboxs[1].Text = comboboxs[2].SelectedValue.ToString(); };

            // HAZARD 배열 처리
            Array.Resize<object>(ref arr_hzrd, arr_hzrd.Length + 4);
            arr_hzrd[arr_hzrd.Length - 4] = comboboxs[0];
            arr_hzrd[arr_hzrd.Length - 3] = comboboxs[1];
            arr_hzrd[arr_hzrd.Length - 2] = textboxs[0];
            arr_hzrd[arr_hzrd.Length - 1] = comboboxs[2];
            //arr_hzrd[arr_hzrd.Length - 1] = textboxs[1];//comboboxs[2];

            // ControlBox Decor
            foreach (var item in ctrls) { new Function.TableHelper().ControlBoxDecor(item); }
            textboxs[1].Dock = DockStyle.Fill;

            // ControlBox Decor 추가설정
            //((TextBox)textboxs[0]).Enabled = false;            

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel32, 2, 0);

            // TextBox MultiLine 이벤트
            new Function.ControlHelper().AutoConvertSize(textboxs[0], this);
            new Function.ControlHelper().AutoConvertSize(textboxs[1], this);
        }

        private void DelTableCheckRows(Panel panel, TableLayoutPanel table, bool flag_all = false)
        {
            for (int row = table.RowStyles.Count - 1; row >= 2 ; row--)
            {
                CheckBox box = (CheckBox)table.GetControlFromPosition(0, row);
                if (box.Checked || flag_all)
                {
                    new WinFormHelper.Control.TableHelper().DeleteRow(table, row);
                    panel.Height -= TABLE_ROW_HEIGHT;

                    // HAZARD 배열 처리
                    arr_hzrd = new Function.ArrayHelper().RemoveAtObjects(arr_hzrd, (((row - 2) * 4) + 3));
                    arr_hzrd = new Function.ArrayHelper().RemoveAtObjects(arr_hzrd, (((row - 2) * 3) + 2));
                    arr_hzrd = new Function.ArrayHelper().RemoveAtObjects(arr_hzrd, (((row - 2) * 2) + 1));
                    arr_hzrd = new Function.ArrayHelper().RemoveAtObjects(arr_hzrd, (((row - 2) * 1) + 0));
                    //arr_hzrd = new Function.ArrayHelper().RemoveAtObjects(arr_hzrd, (((row - 2) * 5) + 0));
                }
            }

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel32, 2, 0);
        }

        private bool Validation_Save()
        {
            return true;
        }

        internal bool Save()
        {
            // 예외처리
            if (!Validation_Save()) { return false; }

            // 저장 쿼리문 작성: MSDS
            string sql_msds = Query.Material.SaveDetail("SUB_MSDS", p_parent.GET_PARAM[0], arr_msds);
            conn.SaveQuery(sql_msds);

            // 이미 존재하는 값 초기화(삭제Y 처리)
            conn.SaveQuery(Query.Material.DeleteDetail("SUB_HZ_CLASS", p_parent.GET_PARAM[0]));

            // 저장 쿼리문 작성: 유해성 분류
            string sql_hzrd = Query.Material.SaveDetail("SUB_HZ_CLASS", p_parent.GET_PARAM[0], 4, arr_hzrd);
            conn.SaveQuery(sql_hzrd);

            return true;
        }

        private void Set_GHS_BackColor(CheckBox box)
        {
            if (box.Checked)
            {
                if (box.Name == "checkBox_GHS01") { tablePanel31_1.BackColor = Variable.Color_GHS_Checked; }
                else if (box.Name == "checkBox_GHS02") { tablePanel31_2.BackColor = Variable.Color_GHS_Checked; }
                else if (box.Name == "checkBox_GHS03") { tablePanel31_3.BackColor = Variable.Color_GHS_Checked; }
                else if (box.Name == "checkBox_GHS04") { tablePanel31_4.BackColor = Variable.Color_GHS_Checked; }
                else if (box.Name == "checkBox_GHS05") { tablePanel31_5.BackColor = Variable.Color_GHS_Checked; }
                else if (box.Name == "checkBox_GHS06") { tablePanel31_6.BackColor = Variable.Color_GHS_Checked; }
                else if (box.Name == "checkBox_GHS07") { tablePanel31_7.BackColor = Variable.Color_GHS_Checked; }
                else if (box.Name == "checkBox_GHS08") { tablePanel31_8.BackColor = Variable.Color_GHS_Checked; }
                else if (box.Name == "checkBox_GHS09") { tablePanel31_9.BackColor = Variable.Color_GHS_Checked; }
            }
            else
            {
                if (box.Name == "checkBox_GHS01") { tablePanel31_1.BackColor = Variable.Color_GHS_Unchecked; }
                else if (box.Name == "checkBox_GHS02") { tablePanel31_2.BackColor = Variable.Color_GHS_Unchecked; }
                else if (box.Name == "checkBox_GHS03") { tablePanel31_3.BackColor = Variable.Color_GHS_Unchecked; }
                else if (box.Name == "checkBox_GHS04") { tablePanel31_4.BackColor = Variable.Color_GHS_Unchecked; }
                else if (box.Name == "checkBox_GHS05") { tablePanel31_5.BackColor = Variable.Color_GHS_Unchecked; }
                else if (box.Name == "checkBox_GHS06") { tablePanel31_6.BackColor = Variable.Color_GHS_Unchecked; }
                else if (box.Name == "checkBox_GHS07") { tablePanel31_7.BackColor = Variable.Color_GHS_Unchecked; }
                else if (box.Name == "checkBox_GHS08") { tablePanel31_8.BackColor = Variable.Color_GHS_Unchecked; }
                else if (box.Name == "checkBox_GHS09") { tablePanel31_9.BackColor = Variable.Color_GHS_Unchecked; }
            }
        }

        private void Btn_Add_Click(object sender, EventArgs e)
        {
            DevExpressHelper.Loading.Open();
            DevExpressHelper.Loading.Text("분류표시 처리중");
            AddTableLastRows(Panel_Sub32, tablePanel32);
            DevExpressHelper.Loading.Text();
            DevExpressHelper.Loading.Close();

            if (tablePanel32.RowCount > 2) { label_NoContents.Visible = false; }
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            //  선택 된 정보가 있는지 확인
            if (!new Function.TableHelper().CheckRowFlag(tablePanel32, 2)) { FluentForm.FluentMessageBox.Show("선택 된 정보가 없습니다", "알림"); return; }

            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("선택 된 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelTableCheckRows(Panel_Sub32, tablePanel32); }

            if (tablePanel32.RowCount <= 2) { label_NoContents.Visible = true; }
        }

        private void Btn_DeleteAll_Click(object sender, EventArgs e)
        {
            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("모든 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelTableCheckRows(Panel_Sub32, tablePanel32, true); }

            if (tablePanel32.RowCount <= 2) { label_NoContents.Visible = true; }
        }

        private void checkBox_GHS_Click(object sender, EventArgs e)
        {
            CheckBox box = (CheckBox)sender;

            Set_GHS_BackColor(box);
        }
    }
}
