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
    public partial class P2_Material_Cancer : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 부모 Control 참조
        P_MaterialEdit p_parent;

        private static object[] arr_carc_grd = new object[9];
        //private static object[] arr_carc_ref = new object[9];
        private static object[] arr_carc_hum = new object[] { };
        private static object[] arr_carc_ani = new object[] { };
        private static object[] arr_carc_tdai = new object[] { };

        private const int PANEL_GAP_HEIGHT = 10;
        //private const int TABLE_ROW_HEIGHT = 50;

        public P2_Material_Cancer(UserControl uc_parent)
        {
            InitializeComponent();

            // 부모 Control 참조
            p_parent = (P_MaterialEdit)uc_parent;

            DevExpressHelper.Loading.Text("인체유해성-발암성 처리중");
            Init_Control();
            Init_CancerList();
            Init_CancerHumanList();
            Init_CancerAnimalList();
            Init_CancerTdAiList();
            DevExpressHelper.Loading.Text();

            // TextBox MultiLine 이벤트
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V01, this);
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V02, this);
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V03, this);
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V04, this);
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V05, this);
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V06, this);
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V07, this);
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V08, this);
            //new Function.ControlHelper().AutoConvertSize(textBox_T61C02V09, this);

            this.flowLayoutPanel1.SizeChanged += new System.EventHandler(PanelManager.SetPanel.FlowPanel_SizeChanged);
        }

        private void P2_Material_Cancer_Load(object sender, EventArgs e)
        {
            // 보기모드 설정
            if (p_parent.GET_STATE == Variable.MENU_VUE)
            {
                new Function.TableHelper().ControlReadOnly(tablePanel61);
                new Function.TableHelper().MultiLineControlReadOnly(tablePanel62);
                new Function.TableHelper().MultiLineControlReadOnly(tablePanel63);
                new Function.TableHelper().MultiLineControlReadOnly(tablePanel64);
                flowPanel_Btn62.Visible = false;
                flowPanel_Btn63.Visible = false;
                flowPanel_Btn64.Visible = false;

                if (comboBox_T61C01V01.SelectedIndex == 0)
                    ;

                pictureBox_TableLine61.BackColor = Color.SlateGray;
                pictureBox_TableLine62.BackColor = Color.SlateGray;
                pictureBox_TableLine63.BackColor = Color.SlateGray;
                pictureBox_TableLine64.BackColor = Color.SlateGray;
            }
            else
            {
                new Function.TableHelper().CheckBoxEnable(tablePanel62);
                new Function.TableHelper().CheckBoxEnable(tablePanel63);
                new Function.TableHelper().CheckBoxEnable(tablePanel64);
            }


            // 수정모드 설정
            if (p_parent.GET_STATE == Variable.MENU_EDT)
            {
                pictureBox_TableLine61.BackColor = Color.DarkOrange;
                pictureBox_TableLine62.BackColor = Color.DarkOrange;
                pictureBox_TableLine63.BackColor = Color.DarkOrange;
                pictureBox_TableLine64.BackColor = Color.DarkOrange;
            }
            //// 이벤트 정의
            //this.Panel_Sub62.Resize += new System.EventHandler(this.SubPanel_Resize);
            //this.Panel_Sub63.Resize += new System.EventHandler(this.SubPanel_Resize);
            //this.Panel_Sub64.Resize += new System.EventHandler(this.SubPanel_Resize);
        }

        private void Init_Control()
        {
            // Array 설정
            arr_carc_grd = new object[] { comboBox_T61C01V01, comboBox_T61C01V02, comboBox_T61C01V03, comboBox_T61C01V04, comboBox_T61C01V05, comboBox_T61C01V06, comboBox_T61C01V07, comboBox_T61C01V08 };
            //arr_carc_ref = new object[] { textBox_T61C02V01, textBox_T61C02V02, textBox_T61C02V03, textBox_T61C02V04, textBox_T61C02V05, textBox_T61C02V06, textBox_T61C02V07, textBox_T61C02V08 };

            string str_default = "";

            if (p_parent.GET_STATE == Variable.MENU_VUE)
                str_default = "";
            else
                str_default = "선택";

            // 발암성 컨트롤 초기화
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T61C01V01, "OCC_SFE_HLTH", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T61C01V02, "MOEL_NOTICE", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T61C01V03, "IARC_CLASS", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T61C01V04, "OSHA_CLASS", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T61C01V05, "ACGIH_CLASS", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T61C01V06, "NTP_CLASS", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T61C01V07, "EU_CLP_CLASS", "CD_DESC_RPRS", str_default);
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox_T61C01V08, "US_EPA_CLASS", "CD_DESC_RPRS", str_default);
            //new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboBox8, "OCC_SFE_HLTH");

            // 인체/동물 발암성 컨트롤 초기화
            //AddTableLastRows(Panel_Sub62, tablePanel62);
            //AddTableLastRows(Panel_Sub63, tablePanel63);
        }

        private void Init_CancerList()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { return; }

            // 발암성
            string sql_list = Query.Material.LoadDetail("SUB_CARC_CLASS", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { return; }

            for (int row = 0; row < arr_carc_grd.Length; row++)
            {
                new Function.ArrayHelper().InputObject(arr_carc_grd[row], ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString());
                //new Function.ArrayHelper().InputObject(arr_carc_ref[row], ds_list.Tables[0].Rows[row]["DTL_REF"].ToString());
            }
        }

        private void Init_CancerHumanList()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { label_NoContents1.Visible = true; return; }

            // 모드 전환대비 배열 초기화
            arr_carc_hum = new object[] { };

            // 인체 발암성 정보
            string sql_list = Query.Material.LoadDetail("SUB_CARC_HUMAN_INFO", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { label_NoContents1.Visible = true; return; }

            // Table Row Line 추가
            var dr_list = ds_list.Tables[0].AsEnumerable().GroupBy(r => r.Field<string>("DTL_SEQ"));
            for (int row = 0; row < dr_list.Count(); row++)
            {
                arr_carc_hum = AddTableLastRows(Panel_Sub62, tablePanel62, arr_carc_hum);
            }

            // Table Row Data 입력
            for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            {
                ((TextBox)tablePanel62.GetControlFromPosition(2, row + 1)).Text = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString();               
            }

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel62, 1, 0, 2);
        }

        private void Set_AutoSize(TableLayoutPanel obj)
        {
            if(obj != null && obj.RowCount > 1)
            {
                for (int row = 1; row < obj.RowCount; row++)
                {
                    // TextBox MultiLine 이벤트
                    new Function.ControlHelper().AutoConvertSize(((TextBox)tablePanel62.GetControlFromPosition(2, row)), this);
                    //new Function.ControlHelper().AutoConvertSize(((TextBox)tablePanel62.GetControlFromPosition(4, row)), this);
                }
            }
            
        }

        private void Init_CancerAnimalList()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { label_NoContents2.Visible = true; return; }

            // 모드 전환대비 배열 초기화
            arr_carc_ani = new object[] { };

            // 인체 발암성 정보
            string sql_list = Query.Material.LoadDetail("SUB_CARC_ANIMAL_INFO", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { label_NoContents2.Visible = true; return; }

            // Table Row Line 추가
            var dr_list = ds_list.Tables[0].AsEnumerable().GroupBy(r => r.Field<string>("DTL_SEQ"));
            for (int row = 0; row < dr_list.Count(); row++)
            {
                arr_carc_ani = AddTableLastRows(Panel_Sub63, tablePanel63, arr_carc_ani);
            }

            // Table Row Data 입력
            for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            {
                ((TextBox)tablePanel63.GetControlFromPosition(2, row + 1)).Text = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString();
            }

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel63, 1, 0, 2);
        }

        private void Init_CancerTdAiList()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { label_NoContents3.Visible = true; return; }

            // 모드 전환대비 배열 초기화
            arr_carc_tdai = new object[] { };

            // 인체 발암성 정보
            string sql_list = Query.Material.LoadDetail("SUB_CARC_TD_AI_INFO", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { label_NoContents3.Visible = true; return; }

            // Table Row Line 추가
            var dr_list = ds_list.Tables[0].AsEnumerable().GroupBy(r => r.Field<string>("DTL_SEQ"));
            for (int row = 0; row < dr_list.Count(); row++)
            {
                arr_carc_tdai = AddTableLastRows(Panel_Sub64, tablePanel64, arr_carc_tdai);
            }

            // Table Row Data 입력
            for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            {
                ((TextBox)tablePanel64.GetControlFromPosition(2, row + 1)).Text = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString();
            }

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel64, 1, 0, 2);
        }

        private object[] AddTableLastRows(Panel panel, TableLayoutPanel table, object[] arr)
        {
            List<Control> ctrls = new List<Control> { new CheckBox(), new Label(), new TextBox(), null, new Label(), new TextBox() };

            new Function.TableHelper().AddLastRows(panel, table, ctrls, new int[] { 70, 70 }, 2);
            flowLayoutPanel1.Height += 70 + 70;

            // CANCER 배열 처리
            Array.Resize<object>(ref arr, arr.Length + 2);
            arr[arr.Length - 2] = ctrls[2];
            arr[arr.Length - 1] = ctrls[5];

            // ControlBox Decor
            foreach (var item in ctrls)
            {
                new Function.TableHelper().ControlBoxDecor(item);
            }

            // ControlBox Decor 추가설정
            ((CheckBox)ctrls[0]).BackColor = Color.AliceBlue;
            ((Label)ctrls[1]).BackColor = Color.AliceBlue;
            ((Label)ctrls[4]).BackColor = Color.AliceBlue;
            ((Label)ctrls[1]).Text = "내용";
            ((Label)ctrls[4]).Text = "출처";
            ((TextBox)ctrls[2]).Multiline = true;
            //((TextBox)ctrls[2]).Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ((TextBox)ctrls[2]).Dock = DockStyle.Fill;
            //((TextBox)ctrls[2]).ScrollBars = ScrollBars.Vertical;
            ((TextBox)ctrls[5]).Multiline = true;
            //((TextBox)ctrls[5]).Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ((TextBox)ctrls[5]).Dock = DockStyle.Fill;
            //((TextBox)ctrls[5]).ScrollBars = ScrollBars.Vertical;
            table.SetRowSpan(ctrls[0], 2); // CheckBox RowSpan 설정

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(table, 1, 0, 2);

            // TextBox MultiLine 이벤트
            new Function.ControlHelper().AutoConvertSize(ctrls[2], this);
            new Function.ControlHelper().AutoConvertSize(ctrls[5], this);

            return arr;
        }

        private object[] DelTableCheckRows(Panel panel, TableLayoutPanel table, object[] arr, bool flag_all = false)
        {
            for (int row = table.RowStyles.Count - 1; row >= 2; row--)
            {
                CheckBox box = (CheckBox)table.GetControlFromPosition(0, row);
                if (box == null) { continue; }
                if (box.Checked || flag_all)
                {
                    //new WinFormHelper.Control.TableHelper().DeleteRow(table, row);
                    //new WinFormHelper.Control.TableHelper().DeleteRow(table, row - 1);
                    new Function.TableHelper().DeleteRow(table, row);
                    new Function.TableHelper().DeleteRow(table, row - 1);
                    panel.Height -= 70;
                    panel.Height -= 35;

                    // HAZARD 배열 처리
                    arr = new Function.ArrayHelper().RemoveAtObjects(arr, row - 1);
                    arr = new Function.ArrayHelper().RemoveAtObjects(arr, row - 2);
                }
            }

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(table, 1, 0, 2);

            return arr;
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
            string sql_msds = Query.Material.SaveDetail("SUB_CARC_CLASS", p_parent.GET_PARAM[0], arr_carc_grd, null, null);
            conn.SaveQuery(sql_msds);

            // 이미 존재하는 값 초기화(삭제Y 처리)
            conn.SaveQuery(Query.Material.DeleteDetail("SUB_CARC_HUMAN_INFO", p_parent.GET_PARAM[0]));
            conn.SaveQuery(Query.Material.DeleteDetail("SUB_CARC_ANIMAL_INFO", p_parent.GET_PARAM[0]));
            conn.SaveQuery(Query.Material.DeleteDetail("SUB_CARC_TD_AI_INFO", p_parent.GET_PARAM[0]));

            // 저장 쿼리문 작성: 발암성
            string sql_hum = Query.Material.SaveDetail("SUB_CARC_HUMAN_INFO", p_parent.GET_PARAM[0], 2, arr_carc_hum);
            string sql_ani = Query.Material.SaveDetail("SUB_CARC_ANIMAL_INFO", p_parent.GET_PARAM[0], 2, arr_carc_ani);
            string sql_td_ai = Query.Material.SaveDetail("SUB_CARC_TD_AI_INFO", p_parent.GET_PARAM[0], 2, arr_carc_tdai);
            conn.SaveQuery(sql_hum);
            conn.SaveQuery(sql_ani);
            conn.SaveQuery(sql_td_ai);

            return true;
        }


        private void Btn_Human_Add_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_Human_Add;
            //Panel_Sub62.Visible = false;
            DevExpressHelper.Loading.Open();
            DevExpressHelper.Loading.Text("인체유해성-발암성 처리중");

            arr_carc_hum = AddTableLastRows(Panel_Sub62, tablePanel62, arr_carc_hum);

            DevExpressHelper.Loading.Text();
            DevExpressHelper.Loading.Close();
            //Panel_Sub62.Visible = true;

            if (tablePanel62.RowCount > 2) { label_NoContents1.Visible = false; }


        }

        private void Btn_Human_Delete_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_Human_Add;
            //  선택 된 정보가 있는지 확인
            if (!new Function.TableHelper().CheckRowFlag(tablePanel62, 2)) { FluentForm.FluentMessageBox.Show("선택 된 정보가 없습니다", "알림"); return; }

            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("선택 된 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { arr_carc_hum = DelTableCheckRows(Panel_Sub62, tablePanel62, arr_carc_hum); }

            if (tablePanel62.RowCount <= 2) { label_NoContents1.Visible = true; }
        }

        private void Btn_Human_DeleteAll_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_Human_Add;
            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("모든 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelTableCheckRows(Panel_Sub62, tablePanel62, arr_carc_hum, true); }

            if (tablePanel62.RowCount <= 2) { label_NoContents1.Visible = true; }


        }

        private void Btn_Animal_Add_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_Animal_Add;
            //Panel_Sub63.Visible = false;
            DevExpressHelper.Loading.Open();
            DevExpressHelper.Loading.Text("인체유해성-발암성 처리중");

            arr_carc_ani = AddTableLastRows(Panel_Sub63, tablePanel63, arr_carc_ani);

            DevExpressHelper.Loading.Text();
            DevExpressHelper.Loading.Close();
            //Panel_Sub63.Visible = true;

            if (tablePanel63.RowCount > 2) { label_NoContents2.Visible = false; }


        }

        private void Btn_Animal_Delete_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_Animal_Add;
            //  선택 된 정보가 있는지 확인
            if (!new Function.TableHelper().CheckRowFlag(tablePanel63, 2)) { FluentForm.FluentMessageBox.Show("선택 된 정보가 없습니다", "알림"); return; }

            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("선택 된 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { arr_carc_ani = DelTableCheckRows(Panel_Sub63, tablePanel63, arr_carc_ani); }

            if (tablePanel63.RowCount <= 2) { label_NoContents2.Visible = true; }


        }

        private void Btn_Animal_DeleteAll_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_Animal_Add;
            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("모든 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelTableCheckRows(Panel_Sub63, tablePanel63, arr_carc_ani, true); }

            if (tablePanel63.RowCount <= 2) { label_NoContents2.Visible = true; }


        }


        private void PanelLocation(Panel p_parent, Panel p_main)
        {
            p_main.Location = new Point(p_parent.Location.X, p_parent.Location.Y + p_parent.Height + PANEL_GAP_HEIGHT);
        }

        private void SubPanel_Resize(object sender, EventArgs e)
        {
            //PanelLocation(Panel_Sub61, Panel_Sub62);
            //PanelLocation(Panel_Sub62, Panel_Sub63);
            //PanelLocation(Panel_Sub63, Panel_Sub64);

            if(FocusObject != null)
            {
                if (FocusObject == Btn_Human_Add)
                    Panel_Sub62.Focus();
                else if (FocusObject == Btn_Animal_Add)
                    Panel_Sub63.Focus();
                else if (FocusObject == Btn_TdAi_Add)
                    Panel_Sub64.Focus();
            }
        }
        object FocusObject = null;
        private void Btn_TdAi_Add_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_TdAi_Add;
            //Panel_Sub64.Visible = false;
            DevExpressHelper.Loading.Open();
            DevExpressHelper.Loading.Text("인체유해성-발암성 처리중");

            arr_carc_tdai = AddTableLastRows(Panel_Sub64, tablePanel64, arr_carc_tdai);

            DevExpressHelper.Loading.Text();
            DevExpressHelper.Loading.Close();
            //Panel_Sub64.Visible = true;

            if (tablePanel64.RowCount > 2) { label_NoContents3.Visible = false; }


        }

        private void Btn_TdAi_Delete_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_TdAi_Add;
            //  선택 된 정보가 있는지 확인
            if (!new Function.TableHelper().CheckRowFlag(tablePanel64, 2)) { FluentForm.FluentMessageBox.Show("선택 된 정보가 없습니다", "알림"); return; }

            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("선택 된 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { arr_carc_tdai = DelTableCheckRows(Panel_Sub64, tablePanel64, arr_carc_tdai); }

            if (tablePanel64.RowCount <= 2) { label_NoContents3.Visible = true; }


        }

        private void Btn_TdAi_DeleteAll_Click(object sender, EventArgs e)
        {
            FocusObject = Btn_TdAi_Add;
            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("모든 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelTableCheckRows(Panel_Sub64, tablePanel64, arr_carc_tdai, true); }

            if (tablePanel64.RowCount <= 2) { label_NoContents3.Visible = true; }

            
        }
    }
}
