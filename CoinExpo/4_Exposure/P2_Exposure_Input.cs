using CoinExpo.Function;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CoinExpo._4_Exposure
{
    public partial class P2_Exposure_Input : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 부모 Control 참조
        P1_ExposureEdit p_parent;

        private static object[] arr_nier = new object[4];
        private static object[] arr_coin = new object[4];
        private static object[] arr_cem = new object[4];
        //private static object[] arr_spray = new object[4];
        private static object[] arr_coinexpo = new object[4];

        private static string[] arr_fctr = new string[] { };
        private static object[] arr_val = new object[] { };
        private static object[] arr_unit = new object[] { };
        private static object[] arr_ref = new object[] { };

        private const int InputNum = 4;
        private const int cemInputNum = 16;

        enum TabPageNumber
        {
            NIER = 0,
            CONSEXPO = 1,
            CEM = 2,
            COINEXPO = 3
        }

        public P2_Exposure_Input(object control)
        {
            InitializeComponent();

            p_parent = (P1_ExposureEdit)control;           
        }

        private void P2_Exposure_Input_Load(object sender, EventArgs e)
        {
            Setup();
            Init_Control();

            Init_FactorList("N");   // NIER
            Init_FactorList("I");   // ConsExpo
            Init_FactorList("C");   // CEM
            Init_FactorList("E");   //CoInExpo

            WireViewEvents();
        }

        private void WireViewEvents()
        {
            tabControl1.Selecting += new TabControlCancelEventHandler(tabControl_Selecting);
            Btn_NIER_Refresh.Click += new EventHandler(Btn_NIER_Refresh_Click);
            Btn_CONS_Refresh.Click += new EventHandler(Btn_CONS_Refresh_Click);
            Btn_CEM_Refresh.Click += new EventHandler(Btn_CEM_Refresh_Click);
            Btn_COINEXPO_Refresh.Click += new EventHandler(Btn_COINEXPO_Refresh_Click);
        }

        private void Setup()
        {
            Setup_ButtonImage();
        }
        private void Setup_ButtonImage()
        {
            new WinFormHelper.Control.ImageButtonHelper(Btn_NIER_Refresh, Resource.DAR.basic, Resource.DAR.mouse, Resource.DAR.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_CONS_Refresh, Resource.DAR.basic, Resource.DAR.mouse, Resource.DAR.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_CEM_Refresh, Resource.DAR.basic, Resource.DAR.mouse, Resource.DAR.press);           
            new WinFormHelper.Control.ImageButtonHelper(Btn_COINEXPO_Refresh, Resource.DAR.basic, Resource.DAR.mouse, Resource.DAR.press);
        }
        public void Init_Control()
        {
            label_Title31.Text = "NIER";
            label8.Text = "ConsExpo";
            label13.Text = "CEM";
            label24.Text = "CoInExpo";

            pb_NIER.Image = null;
            pb_CONSEXPO.Image = null;
            pb_CEM.Image = null;
            pb_COINEXPO.Image = null;

            SetTablePanel(panel1, tp_NIER);
            SetTablePanel(panel2, tp_ComnsExpo);
            SetTablePanel(panel3, tp_CEM);
            SetTablePanel(panel5, tp_COINEXPO);
        }
        private const int TABLE_ROW_HEIGHT = 35;
        private void SetTablePanel(Panel panel, TableLayoutPanel tablePanel)
        {
            if (tablePanel.RowCount > 1)
            {
                for(int row = tablePanel.RowCount -1;  row > 0; row--)
                {
                    new WinFormHelper.Control.TableHelper().DeleteRow(tablePanel, row);
                    panel.Height -= TABLE_ROW_HEIGHT;                    
                }
            }
        }

        public bool Init_FactorList(string model_cd)
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { return false; }

            // 예외처리 설정
            DataTable dt_model = (DataTable)conn.LoadQueryTable(Query.Exposure.LoadScenario(p_parent.GET_PARAM[0], model_cd));
            if (dt_model.Rows.Count == 0) { return false; }

            // 노출계수 호출
            string scnr_cd = dt_model.Rows[0]["SCNR_CD"].ToString();
            DataTable dt_fctr = (DataTable)conn.LoadQueryTable(Query.Exposure.LoadFactor(p_parent.GET_PARAM[0], scnr_cd));

            Panel factorPanel = null;
            TableLayoutPanel tablePanel = null;
            int startrow = 0;
            switch (model_cd)
            {
                case "N": 
                    tablePanel = tp_NIER; factorPanel = panel1;
                    try { new Fn_InputFormulaImage(pb_NIER, scnr_cd); } catch { }   //이미지
                    try { label_Title31.Text = "NIER" + " (" + dt_model.Rows[0]["CD_DESC_RPRS"].ToString() + ")"; } catch { }   //Title
                    startrow = InputNum - 2;
                    break;
                case "I": 
                    tablePanel = tp_ComnsExpo; factorPanel = panel2;
                    try { new Fn_InputFormulaImage(pb_CONSEXPO, scnr_cd); } catch { }   //이미지
                    try { label8.Text = "ConsExpo" + " (" + dt_model.Rows[0]["CD_DESC_RPRS"].ToString() + ")"; } catch { }   //Title
                    startrow = InputNum - 2;
                    break;
                case "C": 
                    tablePanel = tp_CEM; factorPanel = panel3;
                    try { new Fn_InputFormulaImage(pb_CEM, scnr_cd); } catch { }    //이미지
                    try { label13.Text = "CEM" + " (" + dt_model.Rows[0]["CD_DESC_RPRS"].ToString() + ")"; } catch { }   //Title
                    startrow = cemInputNum - 2;
                    break;
                case "E":
                    tablePanel = tp_COINEXPO; factorPanel = panel5;
                    try { new Fn_InputFormulaImage(pb_COINEXPO, scnr_cd); } catch { }   //이미지
                    try { label24.Text = "CoInExpo" + " (" + dt_model.Rows[0]["CD_DESC_RPRS"].ToString() + ")"; } catch { }   //Title
                    startrow = InputNum - 2;
                    break;
            }

            // 전역배열 초기화
            arr_fctr = new string[] { };
            arr_val = new object[] { };
            arr_unit = new object[] { };
            arr_ref = new object[] { };

            if (dt_fctr.Rows.Count < tablePanel.RowCount)
                return false;

            for (int row = 0; row < dt_fctr.Rows.Count; row++)
            {
                // 배열 처리
                List<Control> ctrls = null;

                if (row <= startrow)
                {
                    ctrls = new List<Control> { new RichTextBox(), new Label(), new Label(), new Label(), new Label() };
                }
                else
                {

                    if (model_cd == "C")
                    {
                        if (row < dt_fctr.Rows.Count - 3)
                        {
                            ctrls = new List<Control> { new RichTextBox(), new Label(), new Label(), new TextBox(), new TextBox() };
                        }
                        else
                        {
                            ctrls = new List<Control> { new RichTextBox(), new Label(), new Label(), new Label(), new Label() };
                        }
                    }
                    else if (scnr_cd == "I08")
                    {
                        if (dt_fctr.Rows[row]["FCTR_CD"].ToString() == "_k")
                        {
                            ComboBox combobox = new ComboBox();
                            combobox.Items.Add("Thibodeaux's method (기체,액체)");
                            combobox.Items.Add("Langmuir's method (고체)");
                            combobox.DisplayMember = "Display";
                            combobox.ValueMember = "Value";

                            if (dt_fctr.Rows[row]["FCTR_REF"].ToString() != null && dt_fctr.Rows[row]["FCTR_REF"].ToString() != "")
                                combobox.SelectedIndex = int.Parse(dt_fctr.Rows[row]["FCTR_REF"].ToString());
                            else
                                combobox.SelectedIndex = 0;

                            ctrls = new List<Control> { new RichTextBox(), combobox, new Label(), new Label(), new Label() };
                        }
                        else
                            ctrls = new List<Control> { new RichTextBox(), new Label(), new Label(), new TextBox(), new TextBox() };
                    }
                    else
                        ctrls = new List<Control> { new RichTextBox(), new Label(), new Label(), new TextBox(), new TextBox() };
                }

                new Function.TableHelper().AddLastRow(factorPanel, tablePanel, ctrls, 30);
                new Function.TableHelper().FactorTableDecor(tablePanel, ctrls, row, startrow);

                // ControlBox TabIndex 처리
                //((TextBox)ctrls[3]).TabIndex = 100 + row;
                ctrls[3].TabIndex = 100 + row;
                //((TextBox)ctrls[4]).TabIndex = 200 + row;
                ctrls[4].TabIndex = 100 + row;
                // 데이터 입력 
                new WinFormHelper.Control.RichTextBoxHelper().InputSubscribe((RichTextBox)tablePanel.GetControlFromPosition(0, row + 1), dt_fctr.Rows[row]["FCTR_SYMB1"].ToString(), dt_fctr.Rows[row]["FCTR_SYMB2"].ToString());

                string fctr_val = dt_fctr.Rows[row]["FCTR_VAL"].ToString();
                string fctr_ref = dt_fctr.Rows[row]["FCTR_REF"].ToString();
                //fctr_cd == F?
                if (dt_fctr.Rows[row]["FCTR_CD"].ToString() == "F")
                {
                    string seq = dt_fctr.Rows[row]["EXP_SEQ"].ToString();
                    string query = $" SELECT SID.* FROM EXP_INFO EI LEFT OUtER JOIN SUB_INFO_DTL SID ON SID.SUB_SEQ = EI.SUB_SEQ AND SID.DTL_CLS_B_CM = 'STEMA_PRESSURE' WHERE EI.EXP_SEQ = '{seq}' ";
                    var table = (DataTable)conn.LoadQueryTable(query);

                    if (fctr_val == "")
                    {
                        if(table.Rows[0]["DTL_UNIT"].ToString() == "PA")
                        {
                            double dtl_val = double.Parse(table.Rows[0]["DTL_VAL"].ToString());

                            if (dtl_val < 0.1)
                                fctr_val = "0.001";
                            else if (dtl_val >= 0.1 && dtl_val < 1)
                                fctr_val = "0.01";
                            else if (dtl_val >= 1 && dtl_val < 10)
                                fctr_val = "0.1";
                            else if (dtl_val >= 10)
                                fctr_val = "1";
                        }
                    }

                    if (fctr_ref == "")
                    {
                        fctr_ref = "10Pa 이상: 1, 1~10Pa: 0.1, 0.1~1Pa: 0.01, 0.01Pa 미만: 0.001";
                    }
                }
                else if (dt_fctr.Rows[row]["FCTR_CD"].ToString() == "Fair")
                {
                    string seq = dt_fctr.Rows[row]["EXP_SEQ"].ToString();
                    string query = $" SELECT * FROM EXP_INFO WHERE EXP_SEQ = '{seq}' ";
                    var table = (DataTable)conn.LoadQueryTable(query);

                    if (fctr_ref == "")
                    {
                        if (table.Rows[0]["PROD_FORM2_CM"].ToString() == "PF0101")
                        {
                            if (scnr_cd == "I04")
                                fctr_ref = "공기: 0.9 바닥: 0.008 물체: 0.02";
                            else if (scnr_cd == "I05")
                                fctr_ref = "공기: 0.9 바닥: 0.008 물체: 0.02";
                            else if (scnr_cd == "I06")
                                fctr_ref = "공기: 0.9 바닥: 0.008 물체: 0.02";
                            else if (scnr_cd == "I07")
                                fctr_ref = "공기: 0.9 바닥: 0.008 물체: 0.02";
                            else if (scnr_cd == "E01")
                                fctr_ref = "공기: 0.49 바닥: 0.008 물체: 0.02";
                        }
                        else if (table.Rows[0]["PROD_FORM2_CM"].ToString() == "PF0109")
                        {
                            if (scnr_cd == "I04")
                                fctr_ref = "공기: 0.9 바닥: 0.008 물체: 0.02";
                            else if (scnr_cd == "I05")
                                fctr_ref = "공기: 0.9 바닥: 0.008 물체: 0.02";
                            else if (scnr_cd == "I06")
                                fctr_ref = "공기: 0.9 바닥: 0.008 물체: 0.02";
                            else if (scnr_cd == "I07")
                                fctr_ref = "공기: 0.9 바닥: 0.008 물체: 0.02";
                            else if (scnr_cd == "E01")
                                fctr_ref = "공기: 0.035 바닥: 0.008 물체: 0.02";
                        }
                        else if (table.Rows[0]["PROD_FORM2_CM"].ToString() == "PF0102")
                        {
                            if (scnr_cd == "N05")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "N06")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "N07")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "I04")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "I05")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "I06")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "I07")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "E01")
                                fctr_ref = "공기: 0.933 바닥: 0.2 물체: 0.3";
                        }
                        else if (table.Rows[0]["PROD_FORM2_CM"].ToString() == "PF0110")
                        {
                            if (scnr_cd == "N05")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "N06")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "N07")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "I04")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "I05")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "I06")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "I07")
                                fctr_ref = "공기: 0.9 바닥: 0.2 물체: 0.3";
                            else if (scnr_cd == "E01")
                                fctr_ref = "공기: 0.071 바닥: 0.2 물체: 0.3";
                        }
                    }
                }
                else if (dt_fctr.Rows[row]["FCTR_CD"].ToString() == "VP" && dt_fctr.Rows[row]["FCTR_NM"].ToString() == "증기압")
                {
                    if (dt_fctr.Rows[row]["FCTR_REF"].ToString() == "")
                    {
                        string sql = " SELECT SD.DTL_VAL, CM.CD_DESC_RPRS AS DTL_UNIT, SD.DTL_REF, SD.REMARK FROM SUB_INFO_DTL SD "
                                   + " LEFT OUTER JOIN EXP_INFO E ON SD.SUB_SEQ = E.SUB_SEQ LEFT OUTEr JOIN CD_MASTER CM ON SD.DTL_UNIT = CM.CD "
                                   + $" WHERE E.EXP_SEQ = '{p_parent.GET_PARAM[0]}' AND SD.DTL_CLS_B_CM = 'STEMA_PRESSURE' ";
                        DataTable table = (DataTable)conn.LoadQueryTable(sql);

                        if(table.Rows[0]["REMARK"].ToString() != "")
                            fctr_ref = $"{table.Rows[0]["DTL_VAL"]} {table.Rows[0]["DTL_UNIT"]} ({table.Rows[0]["REMARK"]})";
                        else
                            fctr_ref = $"{table.Rows[0]["DTL_VAL"]} {table.Rows[0]["DTL_UNIT"]}";
                    }
                }
                else if (dt_fctr.Rows[row]["FCTR_CD"].ToString() == "MW" && dt_fctr.Rows[row]["FCTR_NM"].ToString() == "분자량")
                {
                    if(dt_fctr.Rows[row]["FCTR_REF"].ToString() == "")
                    {
                        string sql = " SELECT SD.DTL_VAL, CM.CD_DESC_RPRS AS DTL_UNIT, SD.DTL_REF, SD.REMARK FROM SUB_INFO_DTL SD "
                                   + " LEFT OUTER JOIN EXP_INFO E ON SD.SUB_SEQ = E.SUB_SEQ LEFT OUTEr JOIN CD_MASTER CM ON SD.DTL_UNIT = CM.CD "
                                   + $" WHERE E.EXP_SEQ = '{p_parent.GET_PARAM[0]}' AND SD.DTL_CLS_B_CM = 'MOL_WEIGHT' ";
                        DataTable table = (DataTable)conn.LoadQueryTable(sql);

                        if (table.Rows[0]["REMARK"].ToString() != "")
                            fctr_ref = $"{table.Rows[0]["DTL_VAL"]} {table.Rows[0]["DTL_UNIT"]} ({table.Rows[0]["REMARK"]})";
                        else
                            fctr_ref = $"{table.Rows[0]["DTL_VAL"]} {table.Rows[0]["DTL_UNIT"]}";
                    }
                }
                else if (dt_fctr.Rows[row]["FCTR_CD"].ToString() == "M" && dt_fctr.Rows[row]["FCTR_NM"].ToString() == "분자량")
                {
                    if (dt_fctr.Rows[row]["FCTR_REF"].ToString() == "")
                    {
                        string sql = " SELECT SD.DTL_VAL, CM.CD_DESC_RPRS AS DTL_UNIT, SD.DTL_REF, SD.REMARK FROM SUB_INFO_DTL SD "
                                   + " LEFT OUTER JOIN EXP_INFO E ON SD.SUB_SEQ = E.SUB_SEQ LEFT OUTEr JOIN CD_MASTER CM ON SD.DTL_UNIT = CM.CD "
                                   + $" WHERE E.EXP_SEQ = '{p_parent.GET_PARAM[0]}' AND SD.DTL_CLS_B_CM = 'MOL_WEIGHT' ";
                        DataTable table = (DataTable)conn.LoadQueryTable(sql);
                        if (table.Rows[0]["REMARK"].ToString() != "")
                            fctr_ref = $"{table.Rows[0]["DTL_VAL"]} {table.Rows[0]["DTL_UNIT"]} ({table.Rows[0]["REMARK"]})";
                        else
                            fctr_ref = $"{table.Rows[0]["DTL_VAL"]} {table.Rows[0]["DTL_UNIT"]}";
                    }
                }


                if ((tablePanel.GetControlFromPosition(1, row + 1)).GetType() == typeof(Label))
                    ((Label)tablePanel.GetControlFromPosition(1, row + 1)).Text = dt_fctr.Rows[row]["FCTR_NM"].ToString();
                ((Label)tablePanel.GetControlFromPosition(2, row + 1)).Text = dt_fctr.Rows[row]["FCTR_UNIT"].ToString();
                if ((tablePanel.GetControlFromPosition(3, row + 1)).GetType() != typeof(Label))
                    (tablePanel.GetControlFromPosition(3, row + 1)).Text = fctr_val;
                if ((tablePanel.GetControlFromPosition(4, row + 1)).GetType() != typeof(Label))
                    (tablePanel.GetControlFromPosition(4, row + 1)).Text = fctr_ref;


                // 전역배열 처리
                Array.Resize<string>(ref arr_fctr, arr_fctr.Length + 1);
                Array.Resize<object>(ref arr_val, arr_val.Length + 1);
                Array.Resize<object>(ref arr_unit, arr_unit.Length + 1);
                Array.Resize<object>(ref arr_ref, arr_ref.Length + 1);

                arr_fctr[arr_fctr.Length - 1] = dt_fctr.Rows[row]["FCTR_CD"].ToString();
                arr_unit[arr_unit.Length - 1] = ctrls[2];
                arr_val[arr_val.Length - 1] = ctrls[3];
                arr_ref[arr_ref.Length - 1] = ctrls[4];
            }

            switch (model_cd)
            {
                case "N":
                    Array.Resize<object>(ref arr_nier, arr_nier.Length + 1);
                    arr_nier = new object[] { arr_fctr, arr_val, arr_unit, arr_ref };
                    break;
                case "I":
                    Array.Resize<object>(ref arr_coin, arr_coin.Length + 1);
                    arr_coin = new object[] { arr_fctr, arr_val, arr_unit, arr_ref };
                    break;
                case "C":
                    Array.Resize<object>(ref arr_cem, arr_cem.Length + 1);
                    arr_cem = new object[] { arr_fctr, arr_val, arr_unit, arr_ref };
                    break;
                case "E":
                    Array.Resize<object>(ref arr_coinexpo, arr_coinexpo.Length + 1);
                    arr_coinexpo = new object[] { arr_fctr, arr_val, arr_unit, arr_ref };
                    break;
            }

            return true;
        }

        private bool Validation_Save(TableLayoutPanel panel, int startrow)
        {
            bool flag = true;
            string str_err = "";

            if (panel.RowCount <= 1)
                return flag;

            for (int row = startrow; row < panel.RowCount; row++)
            {
                string value = null;

                if (panel.GetControlFromPosition(3, row).GetType() == typeof(TextBox))
                    value = ((TextBox)panel.GetControlFromPosition(3, row)).Text;
                else if (panel.GetControlFromPosition(3, row).GetType() == typeof(Label))
                { 
                    if(panel.GetControlFromPosition(1, row).GetType() == typeof(ComboBox))
                        value = "I08";                    
                    else
                        value = ((Label)panel.GetControlFromPosition(3, row)).Text;
                }


                if ((value == null || value.Trim().Length == 0) && row < 40)
                {
                    string panel_type = panel.Name.Replace("tp_", "");
                    //var name = ((Label)panel.GetControlFromPosition(1, row)).Text;
                    //str_err += string.Format("[{0}] Tab에 '{1}'가 입력되지 않았습니다.", panel_type, name);
                    str_err = "노출계수 값을 입력하세요.";
                    flag = false; 
                    break; 
                }
            }

            if (!flag)
            { 
                FluentForm.FluentMessageBox.Show(str_err, "알림");
                return flag;
            }

            return flag;
        }

        internal bool Save()
        {
            // 예외처리
            if (!Validation_Save(tp_NIER, InputNum)) { return false; }
            if (!Validation_Save(tp_ComnsExpo, InputNum)) { return false; }
            if (!Validation_Save(tp_CEM, cemInputNum)) { return false; }
            if (!Validation_Save(tp_COINEXPO, InputNum)) { return false; }

            DevExpressHelper.Loading.Open();

            DataTable dt_model = null;

            // NIER SAVE
            dt_model = (DataTable)conn.LoadQueryTable(Query.Exposure.LoadScenario(p_parent.GET_PARAM[0], "N"));
            if (dt_model.Rows.Count > 0)
            {
                string scnr_cd = dt_model.Rows[0]["SCNR_CD"].ToString();
                conn.SaveQuery(Query.Exposure.SaveFactor(p_parent.GET_PARAM[0], scnr_cd, (string[])arr_nier[0], (object[])arr_nier[1], (object[])arr_nier[2], (object[])arr_nier[3]));
            }

            // ConsExpo SAVE
            dt_model = (DataTable)conn.LoadQueryTable(Query.Exposure.LoadScenario(p_parent.GET_PARAM[0], "I"));
            if (dt_model.Rows.Count > 0)
            {
                string scnr_cd = dt_model.Rows[0]["SCNR_CD"].ToString();

                if (scnr_cd == "I08")
                {
                    //ComboBox 선택에 따른 k계수 자동 계산
                    if (((ComboBox)tp_ComnsExpo.GetControlFromPosition(1, 4)).SelectedIndex == 0)
                    {
                        var S = ((object[])arr_coin[1])[4] as TextBox; 
                        var M = ((object[])arr_coin[1])[5] as TextBox;
                        ((Label)tp_ComnsExpo.GetControlFromPosition(3, 4)) .Text = ((30 * Math.Pow(double.Parse(S.Text), 3)) / Math.Sqrt(0.018) / double.Parse(M.Text)).ToString();
                        ((Label)tp_ComnsExpo.GetControlFromPosition(4, 4)).Text = "0";

                    }
                    else
                    {
                        var R = ((object[])arr_coin[1])[6] as TextBox;
                        var T = ((object[])arr_coin[1])[7] as TextBox;
                        var M = ((object[])arr_coin[1])[5] as TextBox;
                        ((Label)tp_ComnsExpo.GetControlFromPosition(3, 4)).Text = (Math.Pow(double.Parse(R.Text) * double.Parse(T.Text) / (2 * Math.PI * double.Parse(M.Text)), 1)).ToString();
                        ((Label)tp_ComnsExpo.GetControlFromPosition(4, 4)).Text = "1";
                    }
                }

                conn.SaveQuery(Query.Exposure.SaveFactor(p_parent.GET_PARAM[0], scnr_cd, (string[])arr_coin[0], (object[])arr_coin[1], (object[])arr_coin[2], (object[])arr_coin[3]));
            }

            // CEM SAVE
            dt_model = (DataTable)conn.LoadQueryTable(Query.Exposure.LoadScenario(p_parent.GET_PARAM[0], "C"));
            if (dt_model.Rows.Count > 0)
            {
                string scnr_cd = dt_model.Rows[0]["SCNR_CD"].ToString();
                conn.SaveQuery(Query.Exposure.SaveFactor(p_parent.GET_PARAM[0], scnr_cd, (string[])arr_cem[0], (object[])arr_cem[1], (object[])arr_cem[2], (object[])arr_cem[3]));
            }

            // CoInExpo SAVE
            dt_model = (DataTable)conn.LoadQueryTable(Query.Exposure.LoadScenario(p_parent.GET_PARAM[0], "E"));
            if (dt_model.Rows.Count > 0)
            {
                string scnr_cd = dt_model.Rows[0]["SCNR_CD"].ToString();
                conn.SaveQuery(Query.Exposure.SaveFactor(p_parent.GET_PARAM[0], scnr_cd, (string[])arr_coinexpo[0], (object[])arr_coinexpo[1], (object[])arr_coinexpo[2], (object[])arr_coinexpo[3]));
            }

            // 임시: 노출량 계산 결과 확인
            string sql = Query.Exposure.CalcExpVal(p_parent.GET_PARAM[0]);
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql);
            string[] cemArr = null;

            for (int row = 0; row < dt_list.Rows.Count; row++)
            {
                if(dt_list.Rows[row]["SCNR_CD"].ToString().Contains("C"))
                {
                    string[] argGroup = { "MW", "VP", "tstart", "ta", "M", "WF", "f", "t", "VR1", "VNF", "VTOTAL", "AERR1", "AERR2", "AERNF", "QR1R2", "CR2", "CNF", "CFF", "INH", "FQ", "DCR", "ED", "BW", "AT", "CF", "CF1", "CF2" };
                    string argument = "";
                    string param = "";
                    for (int tpRow = cemInputNum; tpRow < tp_CEM.RowCount; tpRow++)
                    {
                        if (tp_CEM.GetControlFromPosition(3, tpRow).GetType() == typeof(TextBox))
                            param = ((TextBox)tp_CEM.GetControlFromPosition(3, tpRow)).Text;
                        else if (tp_CEM.GetControlFromPosition(3, tpRow).GetType() == typeof(Label))
                        { 
                            if(argGroup[tpRow - cemInputNum] == "CF")
                                param = "1000"; 
                            else if(argGroup[tpRow - cemInputNum] == "CF1")
                                param = "365";
                            else if (argGroup[tpRow - cemInputNum] == "CF2")
                                param = "60";
                        }
                        argument += $" \"{argGroup[tpRow - cemInputNum]}={param}\" ";
                    }
                    //string argument = string.Format(" \"MW={0}\" \"VP={1}\" \"tstart={2}\" \"ta={3}\" \"M={4}\" \"WF={5}\" \"f={6}\" \"t={7}\" \"V={8}\" \"VR1={9}\" \"VNF={10}\" \"VTOTAL={11}\" \"QR1={12}\" \"QR2={13}\" \"QNF={14}\" \"QR1R2={15}\" \"CR2={16}\" \"CNF={17}\" \"CFF={18}\" \"INH={19}\" \"FQ={20}\" \"DCR={21}\" \"ED={22}\" \"BW={23}\" \"AT={23}\" \"CF=1000\" \"CF1=365\" \"CF2=60\" ",
                    //    ((TextBox)((object[])arr_cem[1])[14]).Text, ((TextBox)((object[])arr_cem[1])[15]).Text, ((TextBox)((object[])arr_cem[1])[16]).Text, ((TextBox)((object[])arr_cem[1])[17]).Text, ((TextBox)((object[])arr_cem[1])[18]).Text, ((TextBox)((object[])arr_cem[1])[19]).Text, ((TextBox)((object[])arr_cem[1])[20]).Text,
                    //    ((TextBox)((object[])arr_cem[1])[21]).Text, ((TextBox)((object[])arr_cem[1])[22]).Text, ((TextBox)((object[])arr_cem[1])[23]).Text, ((TextBox)((object[])arr_cem[1])[24]).Text, ((TextBox)((object[])arr_cem[1])[25]).Text, ((TextBox)((object[])arr_cem[1])[26]).Text, ((TextBox)((object[])arr_cem[1])[27]).Text,
                    //    ((TextBox)((object[])arr_cem[1])[28]).Text, ((TextBox)((object[])arr_cem[1])[29]).Text, ((TextBox)((object[])arr_cem[1])[30]).Text, ((TextBox)((object[])arr_cem[1])[31]).Text, ((TextBox)((object[])arr_cem[1])[32]).Text, ((TextBox)((object[])arr_cem[1])[33]).Text,
                    //    ((TextBox)((object[])arr_cem[1])[24]).Text, ((TextBox)((object[])arr_cem[1])[35]).Text, ((TextBox)((object[])arr_cem[1])[36]).Text, ((TextBox)((object[])arr_cem[1])[37]).Text, ((TextBox)((object[])arr_cem[1])[38]).Text);
                    var pyExeInstance = new PythonExeHelper(argument);
                    string returnVal = pyExeInstance.Run();

                    returnVal = returnVal.Replace("\r\n", "");

                    cemArr = returnVal.Split(' ');

                    if(cemArr == null || cemArr.Length <= 1)
                    {
                        string msg = string.Format("[{0}] 모델의 입력값이 잘못되어 노출농도, 노출량을 계산할 수 없습니다.", "CEM");

                        FluentForm.FluentMessageBox.Show(msg, "알림");
                        DevExpressHelper.Loading.Close();
                        return false;
                    }
                }
                else
                {
                    string val_cair = dt_list.Rows[row]["VAL_CINH"].ToString();
                    string val_cinh = dt_list.Rows[row]["VAL_DINH"].ToString();

                    if (val_cair == null || val_cair.Trim() == "" || val_cinh == null || val_cinh.Trim() == "")
                    {
                        string type = "";

                        if (dt_list.Rows[row]["SCNR_CD"].ToString().Contains("N"))
                            type = "NIER";
                        else if (dt_list.Rows[row]["SCNR_CD"].ToString().Contains("I"))
                            type = "ConsExpo";
                        else if (dt_list.Rows[row]["SCNR_CD"].ToString().Contains("C"))
                            type = "CEM";
                        else if (dt_list.Rows[row]["SCNR_CD"].ToString().Contains("S"))
                            type = "SprayExpo";
                        else if (dt_list.Rows[row]["SCNR_CD"].ToString().Contains("E"))
                            type = "CoInExpo";

                        string msg = string.Format("[{0}] 모델의 입력값이 잘못되어 노출농도, 노출량을 계산할 수 없습니다.", type);

                        FluentForm.FluentMessageBox.Show(msg, "알림");
                        DevExpressHelper.Loading.Close();
                        return false;
                    }
                }
            }

            // Result 초기화
            conn.SaveQuery("UPDATE " + Variable.EXP_RSLT + " SET DEL_YN = 'Y' WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "'");

            //Result 저장
            string sql_result = " INSERT OR REPLACE INTO " + Variable.EXP_RSLT;

            sql_result += " ( EXP_SEQ, SCNR_CD, VAL_CAIR, VAL_CINH, VAL_DINH, "
                           + " TOX_VAL, RSK_CD, RSK_LVL, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USER, LAST_UPDT_DT, LAST_UPDT_USER ) VALUES ";

            int cnt = 0;
            for (int row = 0; row < dt_list.Rows.Count; row++)
            {
                if (dt_list.Rows[row]["SCNR_CD"].ToString().Contains("C"))
                {
                    if(cemArr != null)
                    {
                        string sql_cem_result = " INSERT OR REPLACE INTO " + Variable.EXP_RSLT
                                              + " ( EXP_SEQ, SCNR_CD, VAL_CEM_CAIR1, VAL_CEM_CAIR2, VAL_CEM_CAIR3, VAL_CEM_DINH1, VAL_CEM_DINH2, VAL_CEM_DINH3,"
                                              + " CEM_TOX_VAL1, CEM_RSK_CD1, CEM_RSK_LVL1, CEM_TOX_VAL2, CEM_RSK_CD2, CEM_RSK_LVL2, CEM_TOX_VAL3, CEM_RSK_CD3, CEM_RSK_LVL3, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USER, LAST_UPDT_DT, LAST_UPDT_USER ) VALUES ";

                        string cem_cair1 = cemArr[0];
                        string cem_cair2 = cemArr[1];
                        string cem_cair3 = cemArr[2];
                        string cem_dinh1 = cemArr[3];
                        string cem_dinh2 = cemArr[4];
                        string cem_dinh3 = cemArr[5];

                        sql_cem_result += "("
                                + " '" + p_parent.GET_PARAM[0] + "', " //EXP_SEQ
                                + " '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "', "
                                + " '" + cem_cair1 + "', "
                                + " '" + cem_cair2 + "', "
                                + " '" + cem_cair3 + "', "
                                + " '" + cem_dinh1 + "', "
                                + " '" + cem_dinh2 + "', "
                                + " '" + cem_dinh3 + "', "
                                + " COALESCE((SELECT CEM_TOX_VAL1 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT CEM_RSK_CD1 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT CEM_RSK_LVL1 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT CEM_TOX_VAL2 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT CEM_RSK_CD2 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT CEM_RSK_LVL2 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT CEM_TOX_VAL3 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT CEM_RSK_CD3 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT CEM_RSK_LVL3 FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " '" + (row + 1).ToString() + "', "
                                + " 'N', "
                                + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.EXP_RSLT + " WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "' ), DATE()), "
                                + " IFNULL((SELECT FRST_REG_USER FROM " + Variable.EXP_RSLT + " WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), '" + Variable.SYS_USER_NAME + "'), "
                                + " DATE()," // LAST_UPDT_DT
                                + " '" + Variable.SYS_USER_NAME + "'" // LAST_UPDT_USER
                                + ")";

                        conn.SaveQuery(sql_cem_result);
                    }
                }
                else
                {
                    string val_cair = dt_list.Rows[row]["VAL_CAIR"].ToString();
                    string val_cinh = dt_list.Rows[row]["VAL_CINH"].ToString();
                    string val_dinh = dt_list.Rows[row]["VAL_DINH"].ToString();

                    sql_result += "("
                                + " '" + p_parent.GET_PARAM[0] + "', " //EXP_SEQ
                                + " '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "', "
                                + " '" + val_cair + "', "
                                //+ " '" + dt_list.Rows[row]["VAL_CINH"].ToString() + "', "
                                //+ " '" + dt_list.Rows[row]["VAL_DINH"].ToString() + "', "
                                + " '" + val_cinh + "', "
                                + " '" + val_dinh + "', "
                                + " COALESCE((SELECT TOX_VAL FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT RSK_CD FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " COALESCE((SELECT RSK_LVL FROM EXP_RESULT WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), NULL), "
                                + " '" + (row + 1).ToString() + "', "
                                + " 'N', "
                                + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.EXP_RSLT + " WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "' ), DATE()), "
                                + " IFNULL((SELECT FRST_REG_USER FROM " + Variable.EXP_RSLT + " WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' AND SCNR_CD = '" + dt_list.Rows[row]["SCNR_CD"].ToString() + "'), '" + Variable.SYS_USER_NAME + "'), "
                                + " DATE()," // LAST_UPDT_DT
                                + " '" + Variable.SYS_USER_NAME + "'" // LAST_UPDT_USER
                                + "),";

                    cnt++;
                }                    
            }

            if(cnt > 0)
            {
                sql_result = sql_result.Substring(0, sql_result.Length - 1);
                conn.SaveQuery(sql_result);
            }

            DevExpressHelper.Loading.Close();

            return true;
        }

        private void RefreshInputData(TableLayoutPanel panel)
        {
            for (int row = 1; row < panel.RowCount; row++)
            {
                if (panel.GetControlFromPosition(3, row).GetType() == typeof(TextBox))
                {
                    ((TextBox)panel.GetControlFromPosition(3, row)).Text = "";
                    ((TextBox)panel.GetControlFromPosition(4, row)).Text = "";
                }
                else if (panel.GetControlFromPosition(3, row).GetType() == typeof(Label))
                {
                    ((Label)panel.GetControlFromPosition(3, row)).Text = "";
                    ((Label)panel.GetControlFromPosition(4, row)).Text = "";
                }
            }
        }

        int currentSelectedTab = 0;
        private void tabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            int selectedTab = tabControl1.SelectedIndex;

            //if (selectedTab == (int)TabPageNumber.SPRAYEXPO)
            //{
            //    tabControl1.SelectTab(currentSelectedTab);
            //    FluentForm.FluentMessageBox.Show("개발 중입니다.", "알림");
            //}
            //else
                currentSelectedTab = selectedTab;

        }

        private void Btn_NIER_Refresh_Click(object sender, EventArgs e)
        {
            RefreshInputData(tp_NIER);
        }

        private void Btn_CONS_Refresh_Click(object sender, EventArgs e)
        {
            RefreshInputData(tp_ComnsExpo);
        }

        private void Btn_CEM_Refresh_Click(object sender, EventArgs e)
        {
            RefreshInputData(tp_CEM);
        }

        private void Btn_COINEXPO_Refresh_Click(object sender, EventArgs e)
        {
            RefreshInputData(tp_COINEXPO);
        }

        private void CemMouseWheelEvent(object sender, MouseEventArgs e)
        {
            var pictureBox = sender as PictureBox;

            if (e.Delta > 0)
            {
                pictureBox.Size = new Size((int)(pictureBox.Width * 1.2), (int)(pictureBox.Height * 1.2));
            }
            else if (e.Delta < 0)
            {
                pictureBox.Size = new Size((int)(pictureBox.Width * 0.8), (int)(pictureBox.Height * 0.8));
            }
        }
    }
}
