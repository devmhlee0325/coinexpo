using System;
using System.Data;
using System.Windows.Forms;

namespace CoinExpo._4_Exposure
{
    public partial class P2_Exposure_Add : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        P1_ExposureEdit p_parent;

        private string exp_seq = "";
        //private string prod_seq = "";
        private string sub_seq = "";

        public P2_Exposure_Add(object control)
        {
            InitializeComponent();

            p_parent = (P1_ExposureEdit)control;

            Setup();
        }

        private void P2_Exposure_Add_Load(object sender, EventArgs e)
        {
            Init_Control();
            Init_ExpInfo();
        }

        private void Init_Control()
        {
            // 수정모드 설정
            if (p_parent.GET_STATE == Variable.MENU_EDT || p_parent.GET_STATE == Variable.MENU_VUE)
            {
                exp_seq = p_parent.GET_PARAM[0].PadLeft(6, '0');

                //제품 ID Load
                //DataSet ds_prod = (DataSet)conn.LoadQuery("SELECT PROD_SEQ FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + exp_seq + "' ");
                //prod_seq = ds_prod.Tables[0].Rows[0]["PROD_SEQ"].ToString().PadLeft(6, '0');

                sub_seq = new Function.CodeManager().LoadKey_SubSeq(exp_seq);
                //prod_seq = new Function.CodeManager().LoadKey_ProdSeq(exp_seq);

            }
            else if (p_parent.GET_STATE == Variable.MENU_REG)
            {
                p_parent.GET_PARAM = null;

                //제품 ID 자동 생성
                //DataSet ds_exp = (DataSet)conn.LoadQuery("SELECT COUNT(*)+1 AS NEWID FROM " + Variable.EXP_INF);
                //exp_seq = ds_exp.Tables[0].Rows[0]["NEWID"].ToString().PadLeft(6, '0');
                exp_seq = new Function.CodeManager().CreateKey_ExpSeq();
                

                //제품 ID 자동 생성
                //prod_seq = new Function.CodeManager().CreateKey_ProdSeq();
            }
        }

        private void Setup()
        {
            Setup_ButtonImage();
            Init_ComboBox();
            WireViewEvents();
            Setup_SearchText();
        }
        private void Setup_SearchText()
        {
            if (tb_SUB_SEARCH.Text.Replace(" ", "") == "")
                tb_SUB_SEARCH.Text = "오른쪽 '검색' 버튼을 클릭하세요.";
        }
        private void Setup_ButtonImage()
        {
            new WinFormHelper.Control.ImageButtonHelper(Btn_Search, Resource.SRCH_MID.basic, Resource.SRCH_MID.mouse, Resource.SRCH_MID.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_Delete, Resource.DEL.basic, Resource.DEL.mouse, Resource.DEL.press);            
        }

        private void Init_ComboBox()
        {
            // ComboBox 속성
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_PROD_CLASS, "PRDR_CTGR", "CD_DESC_RPRS", "선택");
            new WinFormHelper.Control.ComboBoxHelper(cb_PROD_TYPE, "선택");
            new WinFormHelper.Control.ComboBoxHelper(cb_USG_CM, "선택");
            //new WinFormHelper.Control.ComboBoxHelper(cb_FORM1_CM, "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_FORM1_CM, "PRDT_FORM1", "CD_DESC_RPRS", "선택");
            new WinFormHelper.Control.ComboBoxHelper(cb_FORM2_CM, "선택");
        }

        private void WireViewEvents()
        {
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            Btn_Delete.Click += new EventHandler(Btn_Delete_Click);
            cb_PROD_CLASS.SelectionChangeCommitted += new EventHandler(cb_PROD_CLASS_SelectionChangeCommitted);
            cb_PROD_TYPE.SelectionChangeCommitted += new EventHandler(cb_PROD_TYPE_SelectionChangeCommitted);
            cb_FORM1_CM.SelectionChangeCommitted += new EventHandler(cb_FORM1_CM_SelectionChangeCommitted);
            this.cb_USG_CM.SelectedIndexChanged += new System.EventHandler(this.cb_USG_CM_SelectedIndexChanged);
        }

        public void Init_ExpInfo()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { p_parent.GET_PARAM = new string[1] { exp_seq }; return; }

            string sql_exp = " SELECT E.EXP_SEQ, (S.SUB_ENG || '/' || S.SUB_KOR) AS SUB_TITLE, E.SUB_SEQ, E.EXP_PROD_NM, E.PROD_CLASS_CM, "
                               + " E.PROD_TYPE_CM, E.PROD_USG_CM, E.PROD_USG_ETC, E.PROD_FORM1_CM, E.PROD_FORM2_CM, E.PROD_FORM_ETC "
                               + " FROM " + Variable.EXP_INF + " E "
                               + " INNER JOIN " + Variable.SB_INF + " S ON E.SUB_SEQ = S.SUB_SEQ "
                               + " WHERE E.EXP_SEQ = '" + exp_seq + "' ";


            DevExpressHelper.Loading.Open();
            try
            {
                DataTable dt_product = (DataTable)conn.LoadQueryTable(sql_exp);

                if (dt_product != null && dt_product.Rows.Count > 0)
                {
                    string str_exp_seq = dt_product.Rows[0]["EXP_SEQ"].ToString();
                    string str_title = dt_product.Rows[0]["SUB_TITLE"].ToString();
                    //string str_prod_seq = dt_product.Rows[0]["PROD_SEQ"].ToString();
                    string str_sub_seq = dt_product.Rows[0]["SUB_SEQ"].ToString();
                    string str_prodnm = dt_product.Rows[0]["EXP_PROD_NM"].ToString();
                    string str_class = dt_product.Rows[0]["PROD_CLASS_CM"].ToString();
                    string str_type = dt_product.Rows[0]["PROD_TYPE_CM"].ToString();
                    string str_usg = dt_product.Rows[0]["PROD_USG_CM"].ToString();
                    string str_usgetc = dt_product.Rows[0]["PROD_USG_ETC"].ToString();
                    string str_form1 = dt_product.Rows[0]["PROD_FORM1_CM"].ToString();
                    string str_form2 = dt_product.Rows[0]["PROD_FORM2_CM"].ToString();


                    //prod_seq = str_prod_seq;                    
                    tb_PROD_NM.Text = str_prodnm;
                    tb_SUB_SEARCH.Text = str_title;

                    //제품분류
                    if (str_class != null && str_class != "" && str_class != "NA")
                    {
                        cb_PROD_CLASS.SelectedValue = str_class;
                        new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_PROD_TYPE, "PRDT_TYPE", " AND PAR_CD='" + cb_PROD_CLASS.SelectedValue + "'");
                    }
                    //제품유형
                    if (str_type != null && str_type != "" && str_type != "NA")
                    {
                        cb_PROD_TYPE.SelectedValue = str_type;
                        new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_USG_CM, "PRDT_USG", " AND PAR_CD='" + cb_PROD_TYPE.SelectedValue + "'");
                        //new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_FORM1_CM, "PRDT_FORM_1", " AND PAR_CD='" + cb_PROD_TYPE.SelectedValue + "'");
                    }
                    //제품용도
                    if (str_usg != null && str_usg != "" && str_usg != "NA")
                        cb_USG_CM.SelectedValue = str_usg;

                    tb_USG_ETC.Text = str_usgetc;

                    //제형1
                    if (str_form1 != null && str_form1 != "" && str_form1 != "NA")
                    {
                        cb_FORM1_CM.SelectedValue = str_form1;
                        new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_FORM2_CM, "PRDT_FORM2", " AND PAR_CD='" + cb_FORM1_CM.SelectedValue + "'");
                    }
                    //제형2
                    if (str_form2 != null && str_form2 != "" && str_form2 != "NA")
                        cb_FORM2_CM.SelectedValue = str_form2;
                }
            }
            catch (Exception ex)
            {

            }

            DevExpressHelper.Loading.Close();
        }

        internal bool Save()
        {
            // 예외처리
            if (!Validation_Save()) { return false; }

            Save_ExpInfo();
            //Save_ProdInfo();
            //Save_ProdSub();

            return true;
        }

        private void Save_ExpInfo()
        {
            //EXP_INFO SAVE
            string sql_exp = "";
            sql_exp = "INSERT OR REPLACE INTO " + Variable.EXP_INF + " "
                     + "( EXP_SEQ, EXP_PROD_NM, PROD_CLASS_CM, PROD_TYPE_CM, PROD_USG_CM, PROD_USG_ETC, PROD_FORM1_CM, PROD_FORM2_CM, PROD_FORM_ETC, " 
                     + " SUB_SEQ, STATE, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USER, LAST_UPDT_DT, LAST_UPDT_USER ) "
                     + "SELECT "
                     + " '" + exp_seq + "'," // SUB_SEQ
                     + " '" + tb_PROD_NM.Text + "'," // PROD_NM
                     + " '" + (cb_PROD_CLASS.SelectedIndex > 0 ? cb_PROD_CLASS.SelectedValue.ToString() : "") + "'," // PROD_CLASS_CM
                     + " '" + (cb_PROD_TYPE.SelectedIndex > 0 ? cb_PROD_TYPE.SelectedValue.ToString() : "") + "'," // PROD_TYPE_CM
                     + " '" + (cb_USG_CM.SelectedIndex > 0 ? cb_USG_CM.SelectedValue.ToString() : "") + "',"  // PROD_USG_CM
                     + " '" + tb_USG_ETC.Text + "'," // PROD_USG_ETC
                     + " '" + (cb_FORM1_CM.SelectedIndex > 0 ? cb_FORM1_CM.SelectedValue.ToString() : "") + "',"  // FORM1_CM
                     + " '" + (cb_FORM2_CM.SelectedIndex > 0 ? cb_FORM2_CM.SelectedValue.ToString() : "") + "',"  // FORM2_CM
                     + " NULL, " // " '" + tb_FORM_ETC.Text + "'," // FORM_ETC
                     + " '" + sub_seq + "'," // SUB_SEQ
                     + " 'STEP1'," // STATE
                     + " NULL," // ORDR
                     + " 'N'," // DEL_YN
                     + " COALESCE((SELECT FRST_REG_DT FROM EXP_INFO WHERE EXP_SEQ = '" + exp_seq + "'), DATE('now')) AS FRST_REG_DT," // FRST_REG_DT
                     + " COALESCE((SELECT FRST_REG_USER FROM EXP_INFO WHERE EXP_SEQ = '" + exp_seq + "'), 'user') AS FRST_REG_USER," // FRST_REG_USER
                     + " DATE()," // LAST_UPDT_DT
                     + " 'user'"; // LAST_UPDT_USER
            conn.SaveQuery(sql_exp);
        }

        //private void Save_ProdInfo()
        //{
        //    //PROD_INFO SAVE
        //    string sql_prod = "";
        //    sql_prod = "INSERT OR REPLACE INTO " + Variable.PD_INF + " "
        //             + "( PROD_SEQ, PROD_NM, MANUFAC_NM, PROD_CLASS_CM, PROD_TYPE_CM, PROD_USG_CM, PROD_USG_ETC, PROD_FORM1_CM, PROD_FORM2_CM, PROD_FORM_ETC, USE_METHOD, REMARK, "
        //             + " DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR ) "
        //             + "SELECT "
        //             //+ " '" + prod_seq + "'," // PROD_SEQ
        //             + " '" + tb_PROD_NM.Text + "'," // PROD_NM
        //             + " NULL," // MANUFAC_NM
        //             + " '" + (cb_PROD_CLASS.SelectedIndex > 0 ? cb_PROD_CLASS.SelectedValue.ToString() : "") + "'," // PROD_CLASS_CM
        //             + " '" + (cb_PROD_TYPE.SelectedIndex > 0 ? cb_PROD_TYPE.SelectedValue.ToString() : "") + "'," // PROD_TYPE_CM
        //             + " '" + (cb_USG_CM.SelectedIndex > 0 ? cb_USG_CM.SelectedValue.ToString() : "") + "',"  // PROD_USG_CM
        //             + " '" + tb_USG_ETC.Text + "'," // PROD_USG_ETC
        //             + " '" + (cb_FORM1_CM.SelectedIndex > 0 ? cb_FORM1_CM.SelectedValue.ToString() : "") + "',"  // FORM1_CM
        //             + " '" + (cb_FORM2_CM.SelectedIndex > 0 ? cb_FORM2_CM.SelectedValue.ToString() : "") + "',"  // FORM2_CM
        //             + " NULL, " // " '" + tb_FORM_ETC.Text + "'," // FORM_ETC
        //             + " NULL, " //" '" + tb_USE_METHOD.Text + "'," // USE_METHOD
        //             + " NULL, " //" '" + tb_REMARK.Text + "'," // REMARK
                     
        //             + " 'N'," // DEL_YN
        //             + " (SELECT FRST_REG_DT FROM " + Variable.PD_INF + " WHERE EXP_SEQ = '" + exp_seq + "')," // FRST_REG_DT
        //             + " (SELECT FRST_REG_USR FROM " + Variable.PD_INF + " WHERE EXP_SEQ = '" + exp_seq + "')," // FRST_REG_USER
        //             + " DATE()," // LAST_UPDT_DT
        //             + " 'user'"; // LAST_UPDT_USER
        //    conn.SaveQuery(sql_prod);
        //}

        //private void Save_ProdSub()
        //{
        //    //PROD_SUB SAVE            
        //    string sql_sub = "INSERT OR REPLACE INTO " + Variable.PD_SUB + " "
        //             + "(PROD_SEQ, SUB_SEQ, SUB_CONTENT_RATIO, REMARK, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR ) ";
        //    sql_sub += " SELECT "
        //             //+ " '" + prod_seq + "'," // PROD_SEQ
        //             + " '" + sub_seq + "', " // SUB_SEQ
        //             + " NULL, "    // SUB_CONTENT_RATIO
        //             + " NULL, "    // REMARK
        //             + " NULL," // ORDR
        //             + " 'N'," // DEL_YN
        //             + " (SELECT FRST_REG_DT FROM " + Variable.PD_INF + " WHERE EXP_SEQ = '" + exp_seq + "')," // FRST_REG_DT
        //             + " (SELECT FRST_REG_USR FROM " + Variable.PD_INF + " WHERE EXP_SEQ = '" + exp_seq + "')," // FRST_REG_USER
        //             + " DATE()," // LAST_UPDT_DT
        //             + " 'user' "; // LAST_UPDT_USER
        //    conn.SaveQuery(sql_sub);
        //}
        private bool Validation_Save()
        {
            bool stop_flag = true;
            //if (prod_seq.Trim().Length == 0 /*|| prod_seq.Trim().Length != 9*/) { stop_flag = false; }
            if (sub_seq.Trim().Length == 0) { stop_flag = false; }
            if (tb_SUB_SEARCH.Text.Trim().Length == 0) { stop_flag = false; }
            if (tb_PROD_NM.Text.Trim().Length == 0) { stop_flag = false; }

            if (cb_PROD_CLASS.SelectedIndex <= 0) { stop_flag = false; }
            if (cb_PROD_TYPE.SelectedIndex <= 0) { stop_flag = false; }
            if (cb_USG_CM.SelectedIndex <= 0) { stop_flag = false; }
            if (cb_FORM1_CM.SelectedIndex <= 0) { stop_flag = false; }

            if (!stop_flag)
            {
                string str_err = "필수값을 확인하세요.";
                FluentForm.FluentMessageBox.Show(str_err, "알림");
                return stop_flag;
            }

            return stop_flag;
        }

        private void MaterialCallBack(string seq, string name)
        {
            if(seq != null && seq != "")
            {
                tb_SUB_SEARCH.Text = name;
                sub_seq = seq;
            }
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            F_Exposure_Search _view = new F_Exposure_Search(MaterialCallBack);
            _view.ShowDialog();
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            tb_SUB_SEARCH.Text = "";
            sub_seq = "";
        }

        private void cb_PROD_CLASS_SelectionChangeCommitted(object sender, EventArgs e)
        {
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_PROD_TYPE, "PRDT_TYPE", " AND PAR_CD='" + cb_PROD_CLASS.SelectedValue + "'");
            new WinFormHelper.Control.ComboBoxHelper(cb_USG_CM, "선택");
            //new WinFormHelper.Control.ComboBoxHelper(cb_FORM1_CM, "선택");
            //new WinFormHelper.Control.ComboBoxHelper(cb_FORM2_CM, "선택");

            //DataSet ds_exp = (DataSet)conn.LoadQuery("SELECT COUNT(*)+1 AS NEWID FROM " + Variable.PD_INF);
            //exp_seq = ds_exp.Tables[0].Rows[0]["NEWID"].ToString().PadLeft(6, '0');
        }

        private void cb_PROD_TYPE_SelectionChangeCommitted(object sender, EventArgs e)
        {
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_USG_CM, "PRDT_USG", " AND PAR_CD='" + cb_PROD_TYPE.SelectedValue + "'");
            //new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_FORM1_CM, "PRDT_FORM_1", " AND PAR_CD='" + cb_PROD_TYPE.SelectedValue + "'");
            //new WinFormHelper.Control.ComboBoxHelper(cb_FORM2_CM, "선택");
        }

        private void cb_FORM1_CM_SelectionChangeCommitted(object sender, EventArgs e)
        {
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_FORM2_CM, "PRDT_FORM2", " AND PAR_CD='" + cb_FORM1_CM.SelectedValue + "'");
        }

        private void cb_USG_CM_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox combo = (ComboBox)sender;
            string value = combo.SelectedValue.ToString();

            //기타
            if (value == "U0118" || value == "U0324" || value == "U0528" || value == "U0622" || value == "U0715" || value == "U0812")
            {
                tb_USG_ETC.Enabled = true;
            }
            else
            {
                tb_USG_ETC.Text = "";
                tb_USG_ETC.Enabled = false;
            }
        }

        private void tb_SUB_SEARCH_TextChanged(object sender, EventArgs e)
        {
            Setup_SearchText();
        }
    }
}
