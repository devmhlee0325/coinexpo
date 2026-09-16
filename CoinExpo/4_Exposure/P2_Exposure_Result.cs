using FarPoint.Win.Spread;
using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace CoinExpo._4_Exposure
{
    public partial class P2_Exposure_Result : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        P1_ExposureEdit p_parent;

        private string exp_seq = "";

        private int column_CK = 0; // 체크박스      
        private int column_NO = 1; // NO
        private int column_MD = 2; // 평가모델
        private int column_SN = 3; // 노출 시나리오
        private int column_VC = 4; // 노출농도(mg/m³)
        private int column_VD = 5; // 노출량(ug/kg/day)
        private int column_TP = 6; // 위해도 결정 선택
        private int column_VU = 7; // 독성참고치
        private int column_RS = 8; // 위해도 수준

        private int column_CEM_NO = 0; // NO
        private int column_CEM_MD = 1; // 평가모델
        private int column_CEM_SN = 2; // 노출 시나리오
        private int column_CEM_ST = 3; // 거리
        private int column_CEM_VC = 4; // 노출농도(mg/m³)
        private int column_CEM_VD = 5; // 노출량(ug/kg/day)
        private int column_CEM_TP = 6; // 위해도 결정 선택
        private int column_CEM_VU = 7; // 독성참고치
        private int column_CEM_RS = 8; // 위해도 수준

        public P2_Exposure_Result(object control)
        {
            InitializeComponent();

            p_parent = (P1_ExposureEdit)control;
        }

        private void Setup()
        {
            WireViewEvents();

            Setup_ButtonImage();
            Init_Control();
        }

        private void WireViewEvents()
        {
            Btn_Decision.Click += new EventHandler(Btn_Decision_Click);
            Btn_ExcelDown.Click += new EventHandler(Btn_ExcelDown_Click);
        }

        private void Setup_ButtonImage()
        {
            new WinFormHelper.Control.ImageButtonHelper(Btn_Decision, Resource.DCS.basic, Resource.DCS.mouse, Resource.DCS.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_ExcelDown, Resource.DWL.basic, Resource.DWL.mouse, Resource.DWL.press);
        }

        private void Init_Control()
        {
            //// 수정모드 설정
            //if (p_parent.GET_STATE == Variable.MENU_EDT || p_parent.GET_STATE == Variable.MENU_VUE)
            //{
            //    exp_seq = p_parent.GET_PARAM[0].PadLeft(6, '0');
            //}
            //else if (p_parent.GET_STATE == Variable.MENU_REG)
            //{
            //    p_parent.GET_PARAM = null;

            //    //제품 ID 자동 생성
            //    DataSet ds_exp = (DataSet)conn.LoadQuery("SELECT COUNT(*)+1 AS NEWID FROM " + Variable.EXP_INF);
            //    exp_seq = ds_exp.Tables[0].Rows[0]["NEWID"].ToString().PadLeft(6, '0');
            //}
            exp_seq = p_parent.GET_PARAM[0].PadLeft(6, '0');
        }

        private void P2_Exposure_Result_Load(object sender, EventArgs e)
        {
            Setup();

            Init_ExpResultList();
        }

        public void Init_ExpResultList()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { return; }

            DevExpressHelper.Loading.Open();

            //평가물질 정보
            string sql_info = " SELECT E.EXP_PROD_NM, S.SUB_ENG, S.SUB_KOR, S.CAS_NO, (CM1.CD_DESC_RPRS || '/' || CM2.CD_DESC_RPRS) AS PROD_CLASS_TYPE "
                            + " FROM " + Variable.EXP_INF + " E "
                            + " INNER JOIN " + Variable.SB_INF + " S ON E.SUB_SEQ = S.SUB_SEQ "
                            + " INNER JOIN " + Variable.CD_MST + " CM1 ON E.PROD_CLASS_CM = CM1.CD AND CM1.MODULE = 'PRDR_CTGR' "
                            + " INNER JOIN " + Variable.CD_MST + " CM2 ON E.PROD_TYPE_CM = CM2.CD AND CM2.MODULE = 'PRDT_TYPE' "
                            + " WHERE E.EXP_SEQ = '" + exp_seq + "' ";

            DataTable dt_info = (DataTable)conn.LoadQueryTable(sql_info);

            if(dt_info != null && dt_info.Rows.Count > 0)
            {
                string str_prod_nm = dt_info.Rows[0]["EXP_PROD_NM"].ToString();
                string str_eng = dt_info.Rows[0]["SUB_ENG"].ToString();
                string str_kor = dt_info.Rows[0]["SUB_KOR"].ToString();
                string str_cas_no = dt_info.Rows[0]["CAS_NO"].ToString();
                string str_class_type = dt_info.Rows[0]["PROD_CLASS_TYPE"].ToString();

                lb_PROD_NAME.Text = str_prod_nm;
                lb_SUB_ENG.Text = str_eng;
                lb_SUB_KOR.Text = str_kor;
                lb_CAS_NO.Text = str_cas_no;
                lb_CLASS_TYPE.Text = str_class_type;
            }

            Init_Model01List();
            Init_Model02List();

            DevExpressHelper.Loading.Close();
        }

        private void Init_Model01List()
        {
            //평가모델 List
            string sql_model = " SELECT R.SCNR_CD, NULL, CM2.CD_DESC_RPRS, CM1.CD_DESC_RPRS, VAL_CINH, VAL_DINH, R.RSK_CD, R.TOX_VAL, R.RSK_LVL "
                             + " FROM " + Variable.EXP_RSLT + " R "
                             + " INNER JOIN " + Variable.CD_MST + " CM1 ON R.SCNR_CD = CM1.CD AND CM1.MODULE = 'EXP_SCNR' "
                             + " INNER JOIN " + Variable.CD_MST + " CM2 ON CM1.PAR_CD = CM2.CD AND CM2.MODULE = 'EVL_MODEL' "
                             + " WHERE R.EXP_SEQ = '" + exp_seq + "' AND R.DEL_YN = 'N' AND CM2.CD_DESC_RPRS != 'CEM' "
                             + " ORDER BY CM2.ORDR ";

            DataTable dt_model = (DataTable)conn.LoadQueryTable(sql_model);
            fpSpread_ModelList_Sheet1.Rows.Clear();
            fpSpread_ModelList_Sheet1.DataSource = dt_model;
            fpSpread_ModelList.Sheets[0].SheetName = "1-box";

            Init_SheetDecor(fpSpread_ModelList_Sheet1);
        }

        private void Init_Model02List()
        {
            //평가모델 List
            StringBuilder strBuilder = new StringBuilder();
            string sql_model = " SELECT NULL, CM2.CD_DESC_RPRS, CM1.CD_DESC_RPRS, 'Near Field, Zone1', VAL_CEM_CAIR1 AS VAL_CEM_CAIR, VAL_CEM_DINH1 AS VAL_CEM_DINH, CEM_RSK_CD1 AS CEM_RSK_CD, CEM_TOX_VAL1 AS CEM_TOX_VAL, CEM_RSK_LVL1 AS CEM_RSK_LVL "
                 + " FROM " + Variable.EXP_RSLT + " R "
                 + " INNER JOIN " + Variable.CD_MST + " CM1 ON R.SCNR_CD = CM1.CD AND CM1.MODULE = 'EXP_SCNR' "
                 + " INNER JOIN " + Variable.CD_MST + " CM2 ON CM1.PAR_CD = CM2.CD AND CM2.MODULE = 'EVL_MODEL' "
                 + " WHERE R.EXP_SEQ = '" + exp_seq + "' AND R.DEL_YN = 'N' AND R.SCNR_CD LIKE 'C%' UNION ALL ";
            strBuilder.Append(sql_model);

            sql_model = " SELECT NULL, NULL, NULL, 'Far Field, Zone1', VAL_CEM_CAIR2, VAL_CEM_DINH2, CEM_RSK_CD2, CEM_TOX_VAL2, CEM_RSK_LVL2 "
                 + " FROM " + Variable.EXP_RSLT + " R "
                 + " INNER JOIN " + Variable.CD_MST + " CM1 ON R.SCNR_CD = CM1.CD AND CM1.MODULE = 'EXP_SCNR' "
                 + " INNER JOIN " + Variable.CD_MST + " CM2 ON CM1.PAR_CD = CM2.CD AND CM2.MODULE = 'EVL_MODEL' "
                 + " WHERE R.EXP_SEQ = '" + exp_seq + "' AND R.DEL_YN = 'N' AND R.SCNR_CD LIKE 'C%' UNION ALL ";
            strBuilder.Append(sql_model);

            sql_model = " SELECT NULL, NULL, NULL, 'Zone2', VAL_CEM_CAIR3, VAL_CEM_DINH3, CEM_RSK_CD3, CEM_TOX_VAL3, CEM_RSK_LVL3 "
                 + " FROM " + Variable.EXP_RSLT + " R "
                 + " INNER JOIN " + Variable.CD_MST + " CM1 ON R.SCNR_CD = CM1.CD AND CM1.MODULE = 'EXP_SCNR' "
                 + " INNER JOIN " + Variable.CD_MST + " CM2 ON CM1.PAR_CD = CM2.CD AND CM2.MODULE = 'EVL_MODEL' "
                 + " WHERE R.EXP_SEQ = '" + exp_seq + "' AND R.DEL_YN = 'N' AND R.SCNR_CD LIKE 'C%' ORDER BY 1 DESC; ";
            strBuilder.Append(sql_model);

            
            DataTable dt_model = (DataTable)conn.LoadQueryTable(strBuilder.ToString());
            fpSpread_ModelList2_Sheet1.Rows.Clear();
            fpSpread_ModelList2_Sheet1.DataSource = dt_model;
            fpSpread_ModelList2.Sheets[0].SheetName = "2-box";

            Init_SheetDecor2(fpSpread_ModelList2_Sheet1);
        }


        private void Init_SheetDecor(SheetView sheet)
        {
            // 셀 전체 설정
            new SpreadHelper.SpreadDesign(sheet).ReadOnly();
            new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);            

            // 컬럼 명칭
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "No";
            sheet.ColumnHeader.Cells.Get(0, column_MD).Text = "노출모델";
            sheet.ColumnHeader.Cells.Get(0, column_SN).Text = "노출 시나리오";
            sheet.ColumnHeader.Cells.Get(0, column_VC).Text = "노출농도(mg/m³)";
            sheet.ColumnHeader.Cells.Get(0, column_VD).Text = "노출량(mg/kg-day)";
            sheet.ColumnHeader.Cells.Get(0, column_TP).Text = "위해도 결정 방법";
            sheet.ColumnHeader.Cells.Get(0, column_VU).Text = "독성참고치(mg/kg-day)";
            sheet.ColumnHeader.Cells.Get(0, column_RS).Text = "위해도";

            // 컬럼 속성
            sheet.Columns.Get(column_CK).Visible = false;
            
            sheet.Columns.Get(column_NO).Width = 40F;
            sheet.Columns.Get(column_MD).Width = 100F;
            sheet.Columns.Get(column_SN).Width = 250F;
            sheet.Columns.Get(column_VC).Width = 100F;
            sheet.Columns.Get(column_VD).Width = 100F;
            sheet.Columns.Get(column_TP).Width = 100F;
            sheet.Columns.Get(column_VU).Width = 100F;
            sheet.Columns.Get(column_RS).Width = 60F;


            // 컬럼 너비 고정
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_MD).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_SN).Tag = Variable.FIX_COLUMN;


            // CELL 속성
            sheet.Rows.Default.CellPadding = new CellPadding(0, 0, 0, 0);
            sheet.Rows.Default.VerticalAlignment = CellVerticalAlignment.Center;
            sheet.Columns.Get(column_NO).AllowAutoSort = true; // 정렬            
            sheet.Columns.Get(column_MD).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_SN).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_TP, column_VU).Locked = false;
            
            FarPoint.Win.Spread.CellType.ComboBoxCellType combo = new FarPoint.Win.Spread.CellType.ComboBoxCellType();
            string[] items = new string[] { "MOE", "HQ" };
            combo.Items = items;
            sheet.Columns.Get(column_TP).CellType = combo;

            // 셀타입 적용(퍼센트: 무조건 소수 2자리까지 표기)
            FarPoint.Win.Spread.CellType.NumberCellType pct = new FarPoint.Win.Spread.CellType.NumberCellType();
            pct.DecimalPlaces = 3;
            pct.FixedPoint = true;
            //sheet.Columns.Get(column_VC).CellType = pct;
            //sheet.Columns.Get(column_VD).CellType = pct;
            //sheet.Columns.Get(column_VU).CellType = pct;
            sheet.Columns.Get(column_RS).CellType = pct;

            // 지수표기법 적용
            //ExponentPoint(sheet, column_VC, column_VD, 0);
            new SpreadHelper.SpreadFunc().ExponentPoint(sheet, column_VC, column_VD, 0);
            new SpreadHelper.SpreadFunc().ExponentPoint(sheet, column_VU, column_RS, 0);
            //new SpreadHelper.SpreadFunc().ExponentPoint(sheet, column_VU, column_RS, 0);


            // SHEET 너비에 따른 컬럼 자동정렬
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Init_SheetDecor2(SheetView sheet)
        {
            // 셀 전체 설정
            new SpreadHelper.SpreadDesign(sheet).ReadOnly();
            //new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_CEM_NO);

            // 컬럼 명칭
            sheet.ColumnHeader.Cells.Get(0, column_CEM_NO).Text = "No";
            sheet.ColumnHeader.Cells.Get(0, column_CEM_MD).Text = "노출모델";
            sheet.ColumnHeader.Cells.Get(0, column_CEM_SN).Text = "노출 시나리오";
            sheet.ColumnHeader.Cells.Get(0, column_CEM_ST).Text = "거리";
            sheet.ColumnHeader.Cells.Get(0, column_CEM_VC).Text = "노출농도(mg/m³)";
            sheet.ColumnHeader.Cells.Get(0, column_CEM_VD).Text = "노출량(mg/kg-day)";
            sheet.ColumnHeader.Cells.Get(0, column_CEM_TP).Text = "위해도 결정 방법";
            sheet.ColumnHeader.Cells.Get(0, column_CEM_VU).Text = "독성참고치(mg/kg-day)";
            sheet.ColumnHeader.Cells.Get(0, column_CEM_RS).Text = "위해도";

            // 컬럼 속성
            sheet.Columns.Get(column_CK).Visible = false;

            sheet.Columns.Get(column_CEM_NO).Width = 40F;
            sheet.Columns.Get(column_CEM_MD).Width = 100F;
            sheet.Columns.Get(column_CEM_SN).Width = 150F;
            sheet.Columns.Get(column_CEM_ST).Width = 250F;
            sheet.Columns.Get(column_CEM_VC).Width = 100F;
            sheet.Columns.Get(column_CEM_VD).Width = 100F;
            sheet.Columns.Get(column_CEM_TP).Width = 100F;
            sheet.Columns.Get(column_CEM_VU).Width = 100F;
            sheet.Columns.Get(column_CEM_RS).Width = 60F;

            // 컬럼 너비 고정
            sheet.Columns.Get(column_CEM_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_CEM_MD).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_CEM_SN).Tag = Variable.FIX_COLUMN;


            // CELL 속성
            sheet.Rows.Default.CellPadding = new CellPadding(0, 0, 0, 0);
            sheet.Rows.Default.VerticalAlignment = CellVerticalAlignment.Center;
            sheet.Columns.Get(column_CEM_NO).AllowAutoSort = true; // 정렬            
            sheet.Columns.Get(column_CEM_MD).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_CEM_SN).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_CEM_TP, column_CEM_VU).Locked = false;

            FarPoint.Win.Spread.CellType.ComboBoxCellType combo = new FarPoint.Win.Spread.CellType.ComboBoxCellType();
            string[] items = new string[] { "MOE", "HQ" };
            combo.Items = items;
            sheet.Columns.Get(column_CEM_TP).CellType = combo;

            // 셀타입 적용(퍼센트: 무조건 소수 2자리까지 표기)
            FarPoint.Win.Spread.CellType.NumberCellType pct = new FarPoint.Win.Spread.CellType.NumberCellType();
            pct.DecimalPlaces = 3;
            pct.FixedPoint = true;
            //sheet.Columns.Get(column_VC).CellType = pct;
            //sheet.Columns.Get(column_VD).CellType = pct;
            //sheet.Columns.Get(column_VU).CellType = pct;
            sheet.Columns.Get(column_CEM_RS).CellType = pct;

            // 지수표기법 적용
            //ExponentPoint(sheet, column_VC, column_VD, 0);
            new SpreadHelper.SpreadFunc().ExponentPoint(sheet, column_CEM_VC, column_CEM_VD, 0);
            new SpreadHelper.SpreadFunc().ExponentPoint(sheet, column_CEM_VU, column_CEM_RS, 0);
            //new SpreadHelper.SpreadFunc().ExponentPoint(sheet, column_VU, column_RS, 0);


            // SHEET 너비에 따른 컬럼 자동정렬
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);

            sheet.AddSpanCell(0, column_CEM_NO, 3, 1);
            sheet.AddSpanCell(0, column_CEM_MD, 3, 1);
            sheet.AddSpanCell(0, column_CEM_SN, 3, 1);
        }


        private bool ValidationCheck()
        {
            string str_err = "";
            SheetView sheet = fpSpread_ModelList_Sheet1;            

            for(int row = 0; row < sheet.RowCount; row++)
            {
                var exp = sheet.Cells.Get(row, column_VD).Value;
                var tox = sheet.Cells.Get(row, column_VU).Value;
                var type = sheet.Cells.Get(row, column_TP).Value;

                if (exp == null || exp.ToString().Trim().Length == 0) { str_err += "노출량(mg/kg-day),"; }
                if (tox == null || tox.ToString().Trim().Length == 0) { str_err += "독성참고치(mg/kg-day),"; }
                if (type ==null || type.ToString().Trim().Length == 0) { str_err += "위해도 결정 방법,"; }
            }


            SheetView sheet2 = fpSpread_ModelList2_Sheet1;

            for(int row = 0; row < sheet2.RowCount; row++)
            {
                var tox1 = sheet2.Cells.Get(0, column_CEM_VU).Value;
                var rsk_cd1 = sheet2.Cells.Get(0, column_CEM_TP).Value;

                var tox2 = sheet2.Cells.Get(1, column_CEM_VU).Value;
                var rsk_cd2 = sheet2.Cells.Get(1, column_CEM_TP).Value;

                var tox3 = sheet2.Cells.Get(2, column_CEM_VU).Value;
                var rsk_cd3 = sheet2.Cells.Get(2, column_CEM_TP).Value;


                if (tox1 == null || tox1.ToString().Trim().Length == 0) { str_err += "독성참고치(mg/kg-day),"; }
                if (rsk_cd1 == null || rsk_cd1.ToString().Trim().Length == 0) { str_err += "위해도 결정 방법,"; }
                if (tox2 == null || tox1.ToString().Trim().Length == 0) { str_err += "독성참고치(mg/kg-day),"; }
                if (rsk_cd2 == null || rsk_cd1.ToString().Trim().Length == 0) { str_err += "위해도 결정 방법,"; }
                if (tox3 == null || tox1.ToString().Trim().Length == 0) { str_err += "독성참고치(mg/kg-day),"; }
                if (rsk_cd3 == null || rsk_cd1.ToString().Trim().Length == 0) { str_err += "위해도 결정 방법,"; }

            }

            if (str_err.Trim().Length > 0)
            {

                str_err = "입력되지 않은 항목이 있습니다. 그래도 진행하시겠습니까?";
                var returnMsg = MessageBox.Show(str_err, "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (returnMsg == DialogResult.Yes)
                    return true;
                else
                    return false;
            }


            return true;
        }

        private double CalcRiskLevel(string type, string exp_val, string tox_val)
        {
            double level = 0;
            double exp = double.Parse(exp_val);
            double tox = double.Parse(tox_val);

            if (type == "MOE")
                level = tox / exp;
            else if (type == "HQ")
                level = exp / tox;

            return level;
        }

        private void StartDecision(SheetView sheet, int columnVD, int columnVU, int columnTP, int columnRS)
        {           

            for (int row = 0; row < sheet.RowCount; row++)
            {
                var exp = sheet.Cells.Get(row, columnVD).Value;
                var tox = sheet.Cells.Get(row, columnVU).Value;
                var type = sheet.Cells.Get(row, columnTP).Value;

                if (tox == null || type == null)
                    continue;

                if (exp == null || exp.ToString().Trim().Length == 0)
                    exp = "0";

                if (tox == null || tox.ToString().Trim().Length == 0)
                    tox = "0";

                double result = CalcRiskLevel(type.ToString(), exp.ToString(), tox.ToString());

                if (result.ToString().Length > 3 && result != 0)
                {
                    sheet.Cells.Get(row, columnRS).Value = string.Format("{0:0.000E+0}", result);
                }
                else
                    sheet.Cells.Get(row, columnRS).Value = result.ToString();
            }

        }

        internal bool Save()
        {
            //if (!ValidationCheck()) { return false; }

            SheetView sheet = fpSpread_ModelList_Sheet1;

            string sql_result = " INSERT OR REPLACE INTO " + Variable.EXP_RSLT + " "
                  + " ( EXP_SEQ, SCNR_CD, VAL_CAIR, VAL_CINH, VAL_DINH, TOX_VAL, RSK_CD, RSK_LVL, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USER, LAST_UPDT_DT, LAST_UPDT_USER ) VALUES ";
            try
            {
                for (int row = 0; row < sheet.RowCount; row++)
                {
                    var scnr = sheet.Cells.Get(row, column_CK).Value;
                    var cinh = sheet.Cells.Get(row, column_VC).Value;
                    var dinh = sheet.Cells.Get(row, column_VD).Value;
                    var tox = sheet.Cells.Get(row, column_VU).Value;
                    var rsk_cd = sheet.Cells.Get(row, column_TP).Value;
                    var rsk_lvl = sheet.Cells.Get(row, column_RS).Value;

                    if (tox == null)
                        tox = "";
                    if (rsk_cd == null)
                        rsk_cd = "";
                    if (rsk_lvl == null)
                        rsk_lvl = "";


                    sql_result += "("
                                + " '" + exp_seq + "', " //EXP_SEQ
                                + " '" + scnr.ToString() + "', "
                                + " IFNULL((SELECT VAL_CAIR FROM " + Variable.EXP_RSLT + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr + "' ), '0'), "
                                + " '" + cinh.ToString() + "', "
                                + " '" + dinh.ToString() + "', "
                                + " '" + tox.ToString() + "', "
                                + " '" + rsk_cd.ToString() + "', "
                                + " '" + rsk_lvl.ToString() + "', "
                                + " '" + (row + 1).ToString() + "', "
                                + " 'N', "
                                + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.EXP_RSLT + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr.ToString() + "' ), DATE()), "
                                + " IFNULL((SELECT FRST_REG_USER FROM " + Variable.EXP_RSLT + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr.ToString() + "'), '" + Variable.SYS_USER_NAME + "'), "
                                + " DATE()," // LAST_UPDT_DT
                                + " '" + Variable.SYS_USER_NAME + "'" // LAST_UPDT_USER
                                + "),";
                }

                sql_result = sql_result.Substring(0, sql_result.Length - 1);
                conn.SaveQuery(sql_result);
            }
            catch(Exception ex)
            {
                return false;
            }


            return true;
        }

        internal bool Box2Save()
        {
            //if (!ValidationCheck()) { return false; }

            SheetView sheet = fpSpread_ModelList2_Sheet1;

            string sql_result = " UPDATE " + Variable.EXP_RSLT + " SET ";
            try
            {
                var tox1 = sheet.Cells.Get(0, column_CEM_VU).Value;
                var rsk_cd1 = sheet.Cells.Get(0, column_CEM_TP).Value;
                var rsk_lvl1 = sheet.Cells.Get(0, column_CEM_RS).Value;
                var tox2 = sheet.Cells.Get(1, column_CEM_VU).Value;
                var rsk_cd2 = sheet.Cells.Get(1, column_CEM_TP).Value;
                var rsk_lvl2 = sheet.Cells.Get(1, column_CEM_RS).Value;
                var tox3 = sheet.Cells.Get(2, column_CEM_VU).Value;
                var rsk_cd3 = sheet.Cells.Get(2, column_CEM_TP).Value;
                var rsk_lvl3 = sheet.Cells.Get(2, column_CEM_RS).Value;

                if (tox1 == null)
                    tox1 = "";
                if (rsk_cd1 == null)
                    rsk_cd1 = "";
                if (rsk_lvl1 == null)
                    rsk_lvl1 = "";

                if (tox2 == null)
                    tox2 = "";
                if (rsk_cd2 == null)
                    rsk_cd2 = "";
                if (rsk_lvl2 == null)
                    rsk_lvl2 = "";

                if (tox3 == null)
                    tox3 = "";
                if (rsk_cd3 == null)
                    rsk_cd3 = "";
                if (rsk_lvl3 == null)
                    rsk_lvl3 = "";


                sql_result += " CEM_RSK_CD1 = '"+ rsk_cd1.ToString()+ "', CEM_TOX_VAL1 = '" + tox1.ToString() + "', CEM_RSK_LVL1 = '" + rsk_lvl1.ToString() + "', "
                           + " CEM_RSK_CD2 = '" + rsk_cd2.ToString() + "', CEM_TOX_VAL2 = '" + tox2.ToString() + "', CEM_RSK_LVL2 = '" + rsk_lvl2.ToString() + "', "
                           + " CEM_RSK_CD3 = '" + rsk_cd3.ToString() + "', CEM_TOX_VAL3 = '" + tox3.ToString() + "', CEM_RSK_LVL3 = '" + rsk_lvl3.ToString() + "' "
                           + " WHERE EXP_SEQ = '"+exp_seq+"' AND SCNR_CD = 'C01' ";

                conn.SaveQuery(sql_result);
            }
            catch (Exception ex)
            {
                return false;
            }


            return true;
        }

        private void Btn_Decision_Click(object sender, EventArgs e)
        {
            if (!ValidationCheck()) { return; }

            SheetView sheet1 = fpSpread_ModelList_Sheet1;
            SheetView sheet2 = fpSpread_ModelList2_Sheet1;

            StartDecision(sheet1, column_VD, column_VU, column_TP, column_RS);
            StartDecision(sheet2, column_CEM_VD, column_CEM_VU, column_CEM_TP, column_CEM_RS);

            //저장
            Save();
            Box2Save();
        }

        private async void Btn_ExcelDown_Click(object sender, EventArgs e)
        {
            string sql = " SELECT E.EXP_PROD_NM "
                                   + " FROM " + Variable.EXP_INF + " E "
                                   + " WHERE E.EXP_SEQ = '" + exp_seq + "' ";
            DataSet ds = (DataSet)conn.LoadQuery(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                string file_nmae = ds.Tables[0].Rows[0]["EXP_PROD_NM"].ToString() + "_" + DateTime.Now.ToString("MMddHHmm");

                FpSpread spread = new FpSpread();
                spread.Sheets.Count = 2;
                //spread.Sheets[0] = fpSpread_ModelList.Sheets[0];
                //spread.Sheets[1] = fpSpread_ModelList2.Sheets[0];

                // 각 시트를 반복하여 복사
                // 첫 번째 시트를 복사
                SheetView sheetView1 = fpSpread_ModelList.Sheets[0];
                SheetView newSheet1 = new SheetView();
                newSheet1.SheetName = "1-box";
                newSheet1 = CopySheet(sheetView1);
                spread.Sheets[0] = newSheet1;

                // 두 번째 시트를 복사
                SheetView sheetView2 = fpSpread_ModelList2.Sheets[0];
                SheetView newSheet2 = new SheetView();
                newSheet2.SheetName = "2-box";
                newSheet2 = CopySheet(sheetView2);
                spread.Sheets[1] = newSheet2;

                new SpreadHelper.ExportHelper().ExcelSaveDialog(spread, file_nmae);
            }
        }
      
        public FarPoint.Win.Spread.SheetView CopySheet(FarPoint.Win.Spread.SheetView sheet)
        {
            FarPoint.Win.Spread.SheetView newSheet = null;
            if (sheet != null)
            {
                newSheet = (FarPoint.Win.Spread.SheetView)FarPoint.Win.Serializer.LoadObjectXml(sheet.GetType(), FarPoint.Win.Serializer.GetObjectXml(sheet, "CopySheet"), "CopySheet");
            }
            return newSheet;
        }

        private void Btn_Preview_Click(object sender, EventArgs e)
        {

        }
    }
}
