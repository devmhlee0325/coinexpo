using FarPoint.Win.Spread;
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
    public partial class P_AddProduct : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private const int TABLE_ROW_HEIGHT = 35;

        private int column_CK = 0; // 체크박스      
        private int column_NO = 1; // NO
        private int column_CN = 2; // CAS No
        private int column_NE = 3; // 물질명(영문)
        private int column_CR = 4; // 함유량(%)
        private int column_RM = 5; // 비고(분류)

        internal string[] GET_PARAM { get { return param; } set { param = value; } }
        private static string[] param = new string[1];

        internal string GET_STATE { get { return state; } set { state = value; } }
        private static string state = null;

        int layout_num = 0;
        int layout_num2 = 0;
        string product_seq = "";
        string label_name = "";
        public P_AddProduct()
        {
            InitializeComponent();

            WireViewEvents();
            Panel_Sub1.Visible = false;
        }

        private void WireViewEvents()
        {
            // 이벤트 정의
            this.Btn_Add.Click += new System.EventHandler(this.Btn_Add_Click);
            this.Btn_Delete.Click += new System.EventHandler(this.Btn_Delete_Click);
            this.Btn_DeleteAll.Click += new System.EventHandler(this.Btn_DeleteAll_Click);
            this.Btn_Add2.Click += new System.EventHandler(this.Btn_Add2_Click);
            this.Btn_Delete2.Click += new System.EventHandler(this.Btn_Delete2_Click);
            this.Btn_DeleteAll2.Click += new System.EventHandler(this.Btn_DeleteAll2_Click);
            this.cb_USG_CM.SelectedIndexChanged += new System.EventHandler(this.cb_USG_CM_SelectedIndexChanged);
            //this.cb_FORM2_CM.SelectedIndexChanged += new System.EventHandler(this.cb_FORM2_CM_SelectedIndexChanged);

            cb_PROD_CLASS.SelectionChangeCommitted += new EventHandler(cb_PROD_CLASS_SelectionChangeCommitted);
            cb_PROD_TYPE.SelectionChangeCommitted += new EventHandler(cb_PROD_TYPE_SelectionChangeCommitted);
            cb_FORM1_CM.SelectionChangeCommitted += new EventHandler(cb_FORM1_CM_SelectionChangeCommitted);
        }

        private void P_AddProduct_Load(object sender, EventArgs e)
        {
            DevExpressHelper.Loading.Open();

            // 데이터 초기화
            Init_Control();

            //제품 정보 생성
            Init_ProductInfo();
            //물질 List 생성
            Init_IngredientList();
            //원액 검출 정보 생성
            Init_ProdConList();
            Panel_Sub1.Visible = true;
            DevExpressHelper.Loading.Close();
        }

        private void Init_Control()
        {
            // 수정모드 설정
            if (this.GET_STATE == Variable.MENU_EDT)
            {
                //product_seq = this.GET_PARAM[0].PadLeft(6, '0');
                product_seq = this.GET_PARAM[0];
                //tb_PROD_SEQ.Text = product_seq;
            }
            else if (this.GET_STATE == Variable.MENU_REG)
            {
                this.GET_PARAM = null;

                ////제품 ID 자동 생성
                //DataSet ds_newcode = (DataSet)conn.LoadQuery("SELECT COUNT(*)+1 AS NEWID FROM " + Variable.PD_INF);
                //product_seq = ds_newcode.Tables[0].Rows[0]["NEWID"].ToString().PadLeft(6, '0');
                //tb_PROD_SEQ.Text = product_seq;
            }

            //ComboBox Item 추가
            Init_ComboBox();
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

        //제품 정보
        private void Init_ProductInfo()
        {
            // 예외처리 설정
            if (this.GET_PARAM == null) { return; }

            string sql_product = " SELECT PROD_SEQ, PROD_NM, MANUFAC_NM, PROD_CLASS_CM, PROD_TYPE_CM, PROD_USG_CM, PROD_USG_ETC, PROD_FORM1_CM, PROD_FORM2_CM, PROD_FORM_ETC, LABEL_PROD_FORM, USE_METHOD, LABEL_NM, REMARK "
                + " FROM " + Variable.PD_INF
                + " WHERE PROD_SEQ = '" + product_seq + "' ";
                //+ " ORDER BY ORDR ";

            
            try
            {
                DataTable dt_product = (DataTable)conn.LoadQueryTable(sql_product);

                if(dt_product != null && dt_product.Rows.Count > 0)
                {
                    string str_seq = dt_product.Rows[0]["PROD_SEQ"].ToString();
                    string str_prodnm = dt_product.Rows[0]["PROD_NM"].ToString();
                    string str_manufacnm = dt_product.Rows[0]["MANUFAC_NM"].ToString();
                    string str_class = dt_product.Rows[0]["PROD_CLASS_CM"].ToString();
                    string str_type = dt_product.Rows[0]["PROD_TYPE_CM"].ToString();
                    string str_usg = dt_product.Rows[0]["PROD_USG_CM"].ToString();
                    string str_usgetc = dt_product.Rows[0]["PROD_USG_ETC"].ToString();
                    string str_form1 = dt_product.Rows[0]["PROD_FORM1_CM"].ToString();
                    string str_form2 = dt_product.Rows[0]["PROD_FORM2_CM"].ToString();
                    string str_formetc = dt_product.Rows[0]["PROD_FORM_ETC"].ToString();
                    //string str_labelform = dt_product.Rows[0]["LABEL_PROD_FORM"].ToString();
                    string str_usemethod = dt_product.Rows[0]["USE_METHOD"].ToString();
                    //string str_labelnm = dt_product.Rows[0]["LABEL_NM"].ToString();
                    string str_remark = dt_product.Rows[0]["REMARK"].ToString();
                    string str_labelname = dt_product.Rows[0]["LABEL_NM"].ToString();

                    product_seq = str_seq;
                    label_name = str_labelname;
                    //tb_PROD_SEQ.Text = str_class + str_seq;
                    tb_PROD_NM.Text = str_prodnm;
                    tb_MANUFAC_NM.Text = str_manufacnm;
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
                        //new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_FORM1_CM, "PRDT_FORM1", "");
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

                    //tb_FORM_ETC.Text = str_formetc;
                    //tb_LABEL_PROD_FORM.Text = str_labelform;
                    tb_USE_METHOD.Text = str_usemethod;
                    //tb_LABEL_NM.Text = str_labelnm;
                    tb_REMARK.Text = str_remark;
                }
            }
            catch(Exception ex)
            {

            }

            
        }

        //물질 List
        private void Init_IngredientList()
        {
            // 예외처리 설정
            if (this.GET_PARAM == null) { return; }

            string sql_list = " SELECT NULL, S.SUB_SEQ, S.CAS_NO, S.SUB_ENG, PS.SUB_CONTENT_RATIO, PS.REMARK "
                            + " FROM " + Variable.PD_SUB + " PS "
                            + " INNER JOIN " + Variable.SB_INF + " S ON PS.SUB_SEQ = S.SUB_SEQ "
                            + " WHERE PS.PROD_SEQ = '" + product_seq + "' "
                            + " ORDER BY PS.SUB_SEQ ";

            
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);

            //유효 성분 Setting
            if(dt_list != null && dt_list.Rows.Count > 0)
            {
                TableLayoutPanel table = tp_SUB_INFO_LIST;

                for (int row = 0; row < dt_list.Rows.Count; row++)
                {
                    AddTableLastRows(Panel_Sub32, table);

                    Label label = (Label)table.GetControlFromPosition(1, row + 1);
                    label.Text = (row + 1).ToString();

                    PictureBox box = (PictureBox)table.GetControlFromPosition(2, row + 1);
                    box.Name = dt_list.Rows[row]["SUB_SEQ"].ToString();

                    Label label_cas = (Label)table.GetControlFromPosition(3, row + 1);
                    label_cas.Text = dt_list.Rows[row]["CAS_NO"].ToString();

                    Label label_name = (Label)table.GetControlFromPosition(4, row + 1);
                    label_name.Text = dt_list.Rows[row]["SUB_ENG"].ToString();

                    TextBox box_content = (TextBox)table.GetControlFromPosition(5, row + 1);
                    box_content.Text = dt_list.Rows[row]["SUB_CONTENT_RATIO"].ToString();

                    TextBox box_remark = (TextBox)table.GetControlFromPosition(6, row + 1);
                    box_remark.Text = dt_list.Rows[row]["REMARK"].ToString();
                }
            }

            TableLayoutPanelDesign(tp_SUB_INFO_LIST);

            
        }

        private void Init_ProdConList()
        {
            // 예외처리 설정
            if (this.GET_PARAM == null) { return; }
            if(label_name == null || label_name == "")
            {
                TableLayoutRowStyleCollection styles = this.tablePanel11.RowStyles;

                styles[3].Height = 100;
                styles[4].Height = 0;

                return;
            }

            string sql_list = " SELECT NULL, NULL, PC.MEAS_CTGR_CM, PC.CHEM_NM, PC.RSLT_VALUE "
                            + " FROM " + Variable.PD_CONC + " PC "
                            + " WHERE PC.PROD_SEQ = '" + product_seq + "' "
                            + " ORDER BY PC.PROD_SEQ ";

            
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);

            //유효 성분 Setting
            if (dt_list != null && dt_list.Rows.Count > 0)
            {
                TableLayoutPanel table = tp_SUB_INFO_LIST2;

                for (int row = 0; row < dt_list.Rows.Count; row++)
                {
                    AddTableLastRows2(panel6, table);

                    Label label = (Label)table.GetControlFromPosition(1, row + 1);
                    label.Text = (row + 1).ToString();

                    ComboBox box = (ComboBox)table.GetControlFromPosition(2, row + 1);
                    box.SelectedValue = dt_list.Rows[row]["MEAS_CTGR_CM"].ToString();

                    TextBox tb_cn = (TextBox)table.GetControlFromPosition(3, row + 1);
                    tb_cn.Text = dt_list.Rows[row]["CHEM_NM"].ToString();

                    TextBox tb_rv = (TextBox)table.GetControlFromPosition(4, row + 1);
                    tb_rv.Text = dt_list.Rows[row]["RSLT_VALUE"].ToString();
                }
            }

            TableLayoutPanelDesign2(tp_SUB_INFO_LIST2);            
        }

        private void TableLayoutPanelDesign(TableLayoutPanel panel)
        {
            TableLayoutPanel table = panel;

            for (int row = 1; row < table.RowCount; row++)
            {
                CheckBox cb_box = (CheckBox)table.GetControlFromPosition(0, row);
                cb_box.Margin = new Padding(17,5,5,5);

                Label label = (Label)table.GetControlFromPosition(1, row);
                
                label.Anchor = (AnchorStyles.Right | AnchorStyles.Left);  //label.Dock = DockStyle.Fill;
                label.TextAlign = ContentAlignment.MiddleCenter;

                PictureBox box = (PictureBox)table.GetControlFromPosition(2, row); 
                box.Anchor = (AnchorStyles.Right | AnchorStyles.Left);

                Label label_cas = (Label)table.GetControlFromPosition(3, row);                
                label_cas.TextAlign = ContentAlignment.MiddleCenter;
                label_cas.Anchor = (AnchorStyles.Right | AnchorStyles.Left);

                Label label_name = (Label)table.GetControlFromPosition(4, row);                
                label_name.TextAlign = ContentAlignment.MiddleLeft;
                label_name.Anchor = (AnchorStyles.Right | AnchorStyles.Left);

                TextBox box_content = (TextBox)table.GetControlFromPosition(5, row);
                box_content.Anchor = (AnchorStyles.Right | AnchorStyles.Left);
                TextBox box_remark = (TextBox)table.GetControlFromPosition(6, row);
                box_remark.Anchor = (AnchorStyles.Right | AnchorStyles.Left);
            }
        }

        private void TableLayoutPanelDesign2(TableLayoutPanel panel)
        {
            TableLayoutPanel table = panel;

            for (int row = 1; row < table.RowCount; row++)
            {
                for(int col = 0; col < table.ColumnCount; col++)
                {
                    var control = table.GetControlFromPosition(col, row);

                    if (control.GetType() == typeof(CheckBox))
                        ((CheckBox)control).Margin = new Padding(17, 5, 5, 5);
                    else if (control.GetType() == typeof(Label))
                    { 
                        ((Label)control).Anchor = (AnchorStyles.Right | AnchorStyles.Left);  //label.Dock = DockStyle.Fill;

                        ((Label)control).TextAlign = ContentAlignment.MiddleCenter;
                    }
                    else if (control.GetType() == typeof(PictureBox))
                    {
                        ((PictureBox)control).Anchor = (AnchorStyles.Right | AnchorStyles.Left);                        
                    }
                    else if (control.GetType() == typeof(TextBox))
                    {
                        ((TextBox)control).Anchor = (AnchorStyles.Right | AnchorStyles.Left);

                        if (col == 3 || col == 4)
                            ((TextBox)control).TextAlign = HorizontalAlignment.Left;
                    }
                    else if (control.GetType() == typeof(ComboBox))
                    {
                        ((ComboBox)control).Anchor = (AnchorStyles.Right | AnchorStyles.Left);
                    }
                }
            }
        }

        private void AddTableLastRows(Panel panel, TableLayoutPanel table)
        {
            Label[] labels = new Label[] { new Label(), new Label(), new Label() };
            TextBox[] textboxs = new TextBox[] { new TextBox(), new TextBox() };
            PictureBox[] picturboxs = new PictureBox[] { new PictureBox()};

            List<Control> ctrls = new List<Control> { new CheckBox(), labels[0], picturboxs[0], labels[1], labels[2], textboxs[0], textboxs[1]};

            new Function.TableHelper().AddLastRow(panel, table, ctrls, TABLE_ROW_HEIGHT);
            
            layout_num++;
            labels[0].Text = layout_num.ToString();

            picturboxs[0].Click += Btn_Material_Add_Click;
            picturboxs[0].Image = Properties.Resources.search_small;            
        }

        private void AddTableLastRows2(Panel panel, TableLayoutPanel table)
        {
            List<Control> ctrls = new List<Control> { new CheckBox(), new Label(), new ComboBox(), new TextBox(), new TextBox()};

            new Function.TableHelper().AddLastRow(panel, table, ctrls, TABLE_ROW_HEIGHT);

            layout_num2++;
            ((Label)ctrls[1]).Text = layout_num2.ToString();

            // ComboBox 속성
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(((ComboBox)ctrls[2]), "MEAS_CTGR", "CD_DESC_RPRS", "선택");
        }

        private void DelTableCheckRows(Panel panel, TableLayoutPanel table, bool flag_all = false)
        {
            for (int row = table.RowStyles.Count - 1; row >= 1; row--)
            {
                CheckBox box = (CheckBox)table.GetControlFromPosition(0, row);
                if (box.Checked || flag_all)
                {
                    //DB Data 삭제
                    PictureBox sub_seq = (PictureBox)table.GetControlFromPosition(2, row);
                    string sql_del = " DELETE FROM " + Variable.PD_SUB + " WHERE PROD_SEQ = '" + product_seq + "' AND SUB_SEQ = '" + sub_seq.Name + "' ";
                    conn.SaveQuery(sql_del);

                    new WinFormHelper.Control.TableHelper().DeleteRow(table, row);
                    panel.Height -= TABLE_ROW_HEIGHT;
                    layout_num--;
                }
            }
        }

        private void DelTableCheckRows2(Panel panel, TableLayoutPanel table, bool flag_all = false)
        {
            for (int row = table.RowStyles.Count - 1; row >= 1; row--)
            {
                CheckBox box = (CheckBox)table.GetControlFromPosition(0, row);
                if (box.Checked || flag_all)
                {
                    //DB Data 삭제
                    TextBox tb_cn = (TextBox)table.GetControlFromPosition(3, row);
                    string sql_del = " DELETE FROM " + Variable.PD_CONC + " WHERE PROD_SEQ = '" + product_seq + "' AND CHEM_NM = '" + tb_cn.Text + "' ";
                    conn.SaveQuery(sql_del);

                    new WinFormHelper.Control.TableHelper().DeleteRow(table, row);
                    panel.Height -= TABLE_ROW_HEIGHT;
                    layout_num2--;
                }
            }
        }
        //No. 정렬
        private void RowNumSort(TableLayoutPanel table)
        {
            for (int row = 1;  row < table.RowStyles.Count ; row++)
            {
                Label label = (Label)table.GetControlFromPosition(1, row);
                label.Text = row.ToString();
            }
        }
        //물질 선택시 물질의 SEQ 받는 함수
        private void MaterialCallBack(string seq, int rownum)
        {
            if(seq != null && seq != "")
            {
                string sql_list = "SELECT S.CAS_NO, S.SUB_ENG FROM " + Variable.SB_INF + " S "
                                + "WHERE S.SUB_SEQ = '" + seq + "' ";

                DevExpressHelper.Loading.Open();
                DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);

                if(dt_list != null && dt_list.Rows.Count > 0)
                {
                    PictureBox pb_seq = (PictureBox)tp_SUB_INFO_LIST.GetControlFromPosition(2, rownum);
                    Label label_cas = (Label)tp_SUB_INFO_LIST.GetControlFromPosition(3, rownum);
                    Label label_name = (Label)tp_SUB_INFO_LIST.GetControlFromPosition(4, rownum);

                    label_cas.Text = dt_list.Rows[0]["CAS_NO"].ToString();
                    label_name.Text = dt_list.Rows[0]["SUB_ENG"].ToString();
                    pb_seq.Name = seq;
                }

                DevExpressHelper.Loading.Close();
            }
        }

        internal bool Save()
        {
            DevExpressHelper.Loading.Open();
            if (!ProductSave()) { DevExpressHelper.Loading.Close(); return false; }
            //if (!SUB2.Save()) { return; }
            DevExpressHelper.Loading.Close();
            FluentForm.FluentMessageBox.Show("저장되었습니다", "알림");
            return true;
        }

        private bool ProductSave()
        {
            // 예외처리
            if (!Validation_Save()) { return false; }

            //제품정보 Save
            Save_ProductInfo();

            //유효성분 Save
            Save_MaterialList();

            //원액 검출 정보 Save
            Save_ProdConcList();

            return true;
        }

        private bool Validation_Save()
        {
            string str_err = "";
            // 임시: 물질분류/코드 행 숨김
            if (tb_PROD_NM.Text.Trim().Length == 0) { str_err += label_T11H01.Text + ","; }
            if (cb_PROD_CLASS.SelectedIndex <= 0) { str_err += label_T11H04.Text + ","; }
            if(cb_USG_CM.SelectedIndex <= 0) { str_err += label12.Text + ","; }
            if (cb_FORM1_CM.SelectedIndex <= 0) { str_err += label5.Text + ","; }
            if(layout_num <= 0 ) { str_err += label7.Text + ","; }

            if(tp_SUB_INFO_LIST.RowCount <= 1) { str_err += label7.Text + ","; }
            else
            {
                for (int row = 1; row < tp_SUB_INFO_LIST.RowCount; row++)
                {
                    Label label_cas = (Label)tp_SUB_INFO_LIST.GetControlFromPosition(3, row);
                    Label label_name = (Label)tp_SUB_INFO_LIST.GetControlFromPosition(4, row);

                    if (label_cas.Text.Trim() == "" || label_name.Text.Trim() == "")                                            
                        str_err += string.Format("{0}번째 유효 성분,", row);
                    
                }
            }

            if (str_err.Trim().Length > 0)
            {
                str_err = "필수값을 확인하세요\n\n" + str_err.Substring(0, str_err.Length - 1);
                FluentForm.FluentMessageBox.Show(str_err, "알림");
                return false;
            }

            string str_specialchar = "";
            if(tb_PROD_NM.Text.Contains("'")) { str_specialchar += label_T11H01.Text + ","; }
            if (tb_MANUFAC_NM.Text.Contains("'")) { str_specialchar += label_T11H03.Text + ","; }
            if (tb_USG_ETC.Text.Contains("'")) { str_specialchar += label12.Text + ","; }
            //if (tb_FORM_ETC.Text.Contains("'")) { str_specialchar += panel2.Text + ","; }
            if (tb_USE_METHOD.Text.Contains("'")) { str_specialchar += label_T11H07.Text + ","; }
            if (tb_REMARK.Text.Contains("'")) { str_specialchar += label_T11H11.Text + ","; }

            if (str_specialchar.Trim().Length > 0)
            {
                str_specialchar = "입력 값에 특수문자 [']이 포함되어 있습니다.\n\n- " + str_specialchar.Substring(0, str_specialchar.Length - 1);
                FluentForm.FluentMessageBox.Show(str_specialchar, "알림");
                return false;
            }

            return true;
        }

        private void Save_ProductInfo()
        {
            //string prod_seq = product_seq.PadLeft(6, '0');
            string prod_seq = product_seq;
            string sql_save = "";
            sql_save = "INSERT OR REPLACE INTO " + Variable.PD_INF + " "
                     + "(PROD_SEQ, PROD_NM, MANUFAC_NM, PROD_CLASS_CM, PROD_TYPE_CM, PROD_USG_CM, PROD_USG_ETC, PROD_FORM1_CM, PROD_FORM2_CM, PROD_FORM_ETC, "
                     + " LABEL_PROD_FORM, USE_METHOD, LABEL_NM, REMARK, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR ) "
                     + "SELECT "
                     + " '" + prod_seq + "'," // PROD_SEQ
                     + " '" + tb_PROD_NM.Text + "'," // PROD_NM
                     + " '" + tb_MANUFAC_NM.Text + "'," // MANUFAC_NM
                     + " '" + (cb_PROD_CLASS.SelectedIndex > 0 ? cb_PROD_CLASS.SelectedValue.ToString() : "") + "'," // PROD_CLASS_CM
                     + " '" + (cb_PROD_TYPE.SelectedIndex > 0 ? cb_PROD_TYPE.SelectedValue.ToString() : "") + "'," // PROD_TYPE_CM
                     + " '" + (cb_USG_CM.SelectedIndex > 0 ? cb_USG_CM.SelectedValue.ToString() : "") + "',"  // PROD_USG_CM
                     + " '" + tb_USG_ETC.Text + "'," // PROD_USG_ETC
                     + " '" + (cb_FORM1_CM.SelectedIndex > 0 ? cb_FORM1_CM.SelectedValue.ToString() : "") + "',"  // FORM1_CM
                     + " '" + (cb_FORM2_CM.SelectedIndex > 0 ? cb_FORM2_CM.SelectedValue.ToString() : "") + "',"  // FORM2_CM
                     //+ " '" + tb_FORM_ETC.Text + "'," // FORM_ETC
                     + " NULL," // FORM_ETC
                     + " NULL," // LABEL_PROD_FORM
                     + " '" + tb_USE_METHOD.Text + "'," // USE_METHOD
                     + " '" + label_name + "', "
                     + " '" + tb_REMARK.Text + "'," // REMARK
                     + " 'N'," // DEL_YN
                     + " (SELECT FRST_REG_DT FROM " + Variable.PD_INF + " WHERE PROD_SEQ = '" + prod_seq + "')," // FRST_REG_DT
                     + " (SELECT FRST_REG_USR FROM " + Variable.PD_INF + " WHERE PROD_SEQ = '" + prod_seq + "')," // FRST_REG_USER
                     + " DATE()," // LAST_UPDT_DT
                     + " '" + Variable.SYS_USER_NAME + "'"; // LAST_UPDT_USER

            conn.SaveQuery(sql_save);
        }

        private void Save_MaterialList()
        {
            if (tp_SUB_INFO_LIST.RowCount < 1)
                return;

            //SUB_SEQ 생성
            string sql_list = " SELECT SUB_SEQ, CAS_NO, SUB_ENG, SUB_KOR FROM " + Variable.SB_INF;
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);


            string sql_save = "";
            sql_save = "INSERT OR REPLACE INTO " + Variable.PD_SUB + " "
                     + "(PROD_SEQ, SUB_SEQ, SUB_CONTENT_RATIO, REMARK, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR ) VALUES ";

            TableLayoutPanel table = tp_SUB_INFO_LIST;

            for (int row = 1; row < table.RowCount; row++)
            {
                Label label_cas = (Label)table.GetControlFromPosition(3, row);
                TextBox box_ratio = (TextBox)table.GetControlFromPosition(5, row);
                TextBox box_remark = (TextBox)table.GetControlFromPosition(6, row);

                var subseq = from order in ds_list.Tables[0].AsEnumerable()
                             where order.Field<string>("CAS_NO") == label_cas.Text
                             select order;
                DataTable dt = subseq.CopyToDataTable();

                sql_save += "( "
                     + " '" + product_seq + "'," // PROD_SEQ
                     + " '" + dt.Rows[0]["SUB_SEQ"].ToString() + "', " // SUB_SEQ
                     + " '" + box_ratio.Text + "', "    // SUB_CONTENT_RATIO
                     + " '" + box_remark.Text + "', "    // REMARK
                     + " NULL," // ORDR
                     + " 'N'," // DEL_YN
                     + " (SELECT FRST_REG_DT FROM " + Variable.PD_INF + " WHERE PROD_SEQ = '" + product_seq + "')," // FRST_REG_DT
                     + " (SELECT FRST_REG_USR FROM " + Variable.PD_INF + " WHERE PROD_SEQ = '" + product_seq + "')," // FRST_REG_USER
                     + " DATE()," // LAST_UPDT_DT
                     + " '" + Variable.SYS_USER_NAME + "'" // LAST_UPDT_USER
                     + "),";
            }

            sql_save = sql_save.Substring(0, sql_save.Length - 1);

            conn.SaveQuery(sql_save);
        }

        private void Save_ProdConcList()
        {
            if (tp_SUB_INFO_LIST2.RowCount < 1 || label_name == null || label_name == "" )
                return;

            string sql_del = " DELETE FROM " + Variable.PD_CONC + " WHERE PROD_SEQ ='" + product_seq + "' ";
            conn.SaveQuery(sql_del);

            string sql_save = "";
            sql_save = "INSERT OR REPLACE INTO " + Variable.PD_CONC + " "
                     + "(PROD_SEQ, MEAS_CTGR_CM, CHEM_NM, RSLT_VALUE, UNIT, DEL_YN ) VALUES ";

            TableLayoutPanel table = tp_SUB_INFO_LIST2;

            for (int row = 1; row < table.RowCount; row++)
            {
                ComboBox cb_mc = (ComboBox)table.GetControlFromPosition(2, row);
                TextBox tb_cn = (TextBox)table.GetControlFromPosition(3, row);
                TextBox tb_rv = (TextBox)table.GetControlFromPosition(4, row);

                sql_save += "( "
                     + " '" + product_seq + "'," // PROD_SEQ
                     + " '" + cb_mc.SelectedValue.ToString() + "'," // PROD_SEQ
                     + " '" + tb_cn.Text + "', "    // SUB_CONTENT_RATIO
                     + " '" + tb_rv.Text + "', "    // REMARK
                     + " 'ppm', "    // REMARK
                     + " 'N'),";
            }

            sql_save = sql_save.Substring(0, sql_save.Length - 1);

            conn.SaveQuery(sql_save);
        }

        private void Btn_Add_Click(object sender, EventArgs e)
        {
            AddTableLastRows(Panel_Sub32, tp_SUB_INFO_LIST);
            TableLayoutPanelDesign(tp_SUB_INFO_LIST);
        }
        private void Btn_Add2_Click(object sender, EventArgs e)
        {
            AddTableLastRows2(panel6, tp_SUB_INFO_LIST2);
            TableLayoutPanelDesign2(tp_SUB_INFO_LIST2);
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            //  선택 된 정보가 있는지 확인
            if (!new Function.TableHelper().CheckRowFlag(tp_SUB_INFO_LIST, 1)) { FluentForm.FluentMessageBox.Show("선택 된 정보가 없습니다", "알림"); return; }

            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("선택 된 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes)
            {
                DelTableCheckRows(Panel_Sub32, tp_SUB_INFO_LIST);
                RowNumSort(tp_SUB_INFO_LIST);
            }

            if (tp_SUB_INFO_LIST.RowCount <= 0) { AddTableLastRows(Panel_Sub32, tp_SUB_INFO_LIST); layout_num = 0; }
        }

        private void Btn_Delete2_Click(object sender, EventArgs e)
        {
            //  선택 된 정보가 있는지 확인
            if (!new Function.TableHelper().CheckRowFlag(tp_SUB_INFO_LIST2, 1)) { FluentForm.FluentMessageBox.Show("선택 된 정보가 없습니다", "알림"); return; }

            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("선택 된 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes)
            {
                DelTableCheckRows2(panel6, tp_SUB_INFO_LIST2);
                RowNumSort(tp_SUB_INFO_LIST2);
            }

            if (tp_SUB_INFO_LIST2.RowCount <= 0) { AddTableLastRows2(panel6, tp_SUB_INFO_LIST2); layout_num2 = 0; }
        }

        private void Btn_DeleteAll_Click(object sender, EventArgs e)
        {
            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("모든 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes)
            {
                DelTableCheckRows(Panel_Sub32, tp_SUB_INFO_LIST, true);
                AddTableLastRows(Panel_Sub32, tp_SUB_INFO_LIST); // 유해성 분류 테이블 초기값
                TableLayoutPanelDesign(tp_SUB_INFO_LIST);
            }
        }

        private void Btn_DeleteAll2_Click(object sender, EventArgs e)
        {
            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("모든 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes)
            {
                DelTableCheckRows2(panel6, tp_SUB_INFO_LIST2, true);
                AddTableLastRows2(panel6, tp_SUB_INFO_LIST2); // 유해성 분류 테이블 초기값
                TableLayoutPanelDesign2(tp_SUB_INFO_LIST2);
            }
        }

        private void Btn_Material_Add_Click(object sender, EventArgs e)
        {
            int rownum = tp_SUB_INFO_LIST.GetRow((Control)sender);
            
            //유효성분 검색 View Show
            F_Material_Search _view = new F_Material_Search(MaterialCallBack, rownum);
            _view.ShowDialog();
        }

        private void cb_PROD_CLASS_SelectionChangeCommitted(object sender, EventArgs e)
        {
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_PROD_TYPE, "PRDT_TYPE", " AND PAR_CD='" + cb_PROD_CLASS.SelectedValue + "'");
            //new WinFormHelper.Control.ComboBoxHelper(cb_USG_CM, "선택");
            //new WinFormHelper.Control.ComboBoxHelper(cb_FORM1_CM, "선택");
            //new WinFormHelper.Control.ComboBoxHelper(cb_FORM2_CM, "선택");

            //제품 ID 자동 생성
            //string sql_id = "SELECT IFNULL(COUNT(PROD_SEQ) + 1, 1) AS NEWID FROM " + Variable.PD_INF + " WHERE PROD_CLASS_CM ='" + cb_PROD_CLASS.SelectedValue.ToString() + "' ";
            string sql_id = "SELECT COUNT(*)+1 AS NEWID FROM " + Variable.PD_INF;
            DataSet ds_newcode = (DataSet)conn.LoadQuery(sql_id);
            //product_seq = ds_newcode.Tables[0].Rows[0]["NEWID"].ToString().PadLeft(6, '0');
            product_seq = ds_newcode.Tables[0].Rows[0]["NEWID"].ToString();

            //제품 ID = 제품분류코드 + 고유번호 자동부여                
            //tb_PROD_SEQ.Text = cb_PROD_CLASS.SelectedValue.ToString() + product_seq.PadLeft(6, '0');
            //tb_PROD_SEQ.Text = cb_PROD_CLASS.SelectedValue.ToString() + product_seq;
        }

        private void cb_PROD_TYPE_SelectionChangeCommitted(object sender, EventArgs e)
        {
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_USG_CM, "PRDT_USG", " AND PAR_CD='" + cb_PROD_TYPE.SelectedValue + "'");
            //new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_FORM1_CM, "PRDT_FORM1", " AND PAR_CD='" + cb_PROD_TYPE.SelectedValue + "'");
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

        //private void cb_FORM2_CM_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ComboBox combo = (ComboBox)sender;
        //    string value = combo.SelectedValue.ToString();

        //    //기타
        //    if (value == "U0118" || value == "U0324" || value == "U0528" || value == "U0622" || value == "U0715" || value == "U0812")
        //    {
        //        tb_FORM_ETC.Enabled = true;
        //    }
        //    else
        //    {
        //        tb_FORM_ETC.Text = "";
        //        tb_FORM_ETC.Enabled = false;
        //    }
        //}

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
