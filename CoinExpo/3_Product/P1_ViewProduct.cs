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
    public partial class P_ViewProduct : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0; // 체크박스      
        private int column_NO = 1; // NO
        private int column_CN = 2; // CAS No
        private int column_NE = 3; // 물질명(영문)
        private int column_CR = 4; // 함유량(%)
        private int column_RM = 5; // 비고(분류)

        //private string productSeq = null;
        //public string product_seq { get { return productSeq; } set { productSeq = value; } }
        internal string[] GET_PARAM { get { return param; } set { param = value; } }
        private static string[] param = new string[1];

        private string label_nm = "";

        public P_ViewProduct()
        {
            InitializeComponent();

            Setup();
            WireViewEvents();
        }

        private void Setup()
        {            
            Panel_Sub1.Visible = false;
        }

        private void WireViewEvents()
        {

        }

        private void P_ViewProduct_Load(object sender, EventArgs e)
        {
            DevExpressHelper.Loading.Open();
            Init_Control();
            //제품 정보 생성
            Init_ProductInfo();
            // 데이터 초기화            
            Init_IngredientList();
            //원액 검출 정보
            Init_ProdConcList();
            Panel_Sub1.Visible = true;
            DevExpressHelper.Loading.Close();
        }

        private void Init_Control()
        {
            // 보기모드 설정
            new Function.TableHelper().ControlReadOnly(tablePanel11);
        }

        //제품 정보
        private void Init_ProductInfo()
        {
            // 예외처리 설정
            if (this.GET_PARAM == null) { return; }


            string sql_product = " SELECT P.PROD_SEQ, P.PROD_NM, P.MANUFAC_NM, CM1.CD_DESC_RPRS AS PROD_CLASS, CM2.CD_DESC_RPRS AS PROD_TYPE_CM, CM3.CD_DESC_RPRS AS PROD_USG_CM, P.PROD_USG_ETC, "
                + " CM4.CD_DESC_RPRS AS PROD_FORM1_CM, CM5.CD_DESC_RPRS AS PROD_FORM2_CM, P.PROD_FORM_ETC, P.LABEL_PROD_FORM, P.USE_METHOD, P.LABEL_NM, P.REMARK "
                + " FROM " + Variable.PD_INF + " P "
                + " LEFT OUTER JOIN " + Variable.CD_MST + " CM1 ON CM1.CD = P.PROD_CLASS_CM "
                + " LEFT OUTER JOIN " + Variable.CD_MST + " CM2 ON CM2.CD = P.PROD_TYPE_CM "
                + " LEFT OUTER JOIN " + Variable.CD_MST + " CM3 ON CM3.CD = P.PROD_USG_CM "
                + " LEFT OUTER JOIN " + Variable.CD_MST + " CM4 ON CM4.CD = P.PROD_FORM1_CM "
                + " LEFT OUTER JOIN " + Variable.CD_MST + " CM5 ON CM5.CD = P.PROD_FORM2_CM "
                + " WHERE P.PROD_SEQ = '" + this.GET_PARAM[0] + "' ";
                //+ " ORDER BY P.ORDR ";

            
            try
            {
                DataTable dt_product = (DataTable)conn.LoadQueryTable(sql_product);

                if (dt_product != null && dt_product.Rows.Count > 0)
                {
                    string str_seq = dt_product.Rows[0]["PROD_SEQ"].ToString();
                    //string str_productclass = dt_product.Rows[0]["PROD_CLASS_CM"].ToString();
                    string str_prodnm = dt_product.Rows[0]["PROD_NM"].ToString();
                    string str_manufacnm = dt_product.Rows[0]["MANUFAC_NM"].ToString();
                    string str_class = dt_product.Rows[0]["PROD_CLASS"].ToString();
                    string str_type = dt_product.Rows[0]["PROD_TYPE_CM"].ToString();
                    string str_usg = dt_product.Rows[0]["PROD_USG_CM"].ToString();
                    string str_usgetc = dt_product.Rows[0]["PROD_USG_ETC"].ToString();
                    string str_form1 = dt_product.Rows[0]["PROD_FORM1_CM"].ToString();  
                    string str_form2 = dt_product.Rows[0]["PROD_FORM2_CM"].ToString();
                    string str_formetc = dt_product.Rows[0]["PROD_FORM_ETC"].ToString();
                    string str_labelform = dt_product.Rows[0]["LABEL_PROD_FORM"].ToString();
                    string str_usemethod = dt_product.Rows[0]["USE_METHOD"].ToString();
                    //string str_labelnm = dt_product.Rows[0]["LABEL_NM"].ToString();
                    string str_remark = dt_product.Rows[0]["REMARK"].ToString();
                    string str_labelnm = dt_product.Rows[0]["LABEL_NM"].ToString();

                    //tb_PROD_SEQ.Text = str_productclass + str_seq;
                    label_nm = str_labelnm;
                    tb_PROD_NM.Text = str_prodnm;
                    tb_MANUFAC_NM.Text = str_manufacnm;
                    cb_PROD_CLASS.Text = str_class;

                    //제품유형
                    if (str_type != null && str_type != "" && str_type != "NA")                    
                        cb_PROD_CLASS.Text += " / " + str_type;

                    cb_USG_CM.Text = str_usg;

                    if (str_usgetc != null && str_usgetc != "" && str_usgetc != "NA")
                        cb_USG_CM.Text += " / " + str_usgetc;

                    cb_FORM_CM.Text = str_form1;
                    if (str_form2 != null && str_form2 != "" && str_form2 != "NA")
                        cb_FORM_CM.Text += " / " + str_form2;
                    if (str_formetc != null && str_formetc != "" && str_formetc != "NA")
                        cb_FORM_CM.Text += " / " + str_formetc;

                    //tb_LABEL_PROD_FORM.Text = str_labelform;
                    tb_USE_METHOD.Text = str_usemethod;
                    //tb_LABEL_NM.Text = str_labelnm;
                    tb_REMARK.Text = str_remark;
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void Init_IngredientList()
        {
            string sql_list = " SELECT NULL, NULL, S.CAS_NO, S.SUB_ENG, PS.SUB_CONTENT_RATIO, PS.REMARK "
                            + " FROM " + Variable.PD_SUB + " PS "
                            + " INNER JOIN " + Variable.SB_INF + " S ON PS.SUB_SEQ = S.SUB_SEQ "
                            + " WHERE PS.PROD_SEQ = '" + GET_PARAM[0] + "' "
                            + " ORDER BY PS.SUB_SEQ ";

            
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);
            fpSpread_IngredientList_Sheet1.Rows.Clear();
            fpSpread_IngredientList_Sheet1.DataSource = dt_list;

            Init_SheetDecor(fpSpread_IngredientList_Sheet1);
            
        }

        private void Init_ProdConcList()
        {
            if (label_nm == null || label_nm == "")
            {
                TableLayoutRowStyleCollection styles = this.tablePanel11.RowStyles;

                styles[3].Height = 100;
                styles[4].Height = 0;

                return;
            }

            //라벨이 있는 Prod_Info 찾기
            string sql_list = " SELECT ";

            string sql_conclist = " SELECT NULL, CM.CD_DESC_RPRS, PC.CHEM_NM, PC.RSLT_VALUE "
                            + " FROM " + Variable.PD_CONC + " PC "
                            + " LEFT OUTER JOIN CD_MASTER CM ON CM.MODULE = 'MEAS_CTGR' AND CM.CD = PC.MEAS_CTGR_CM "
                            + " WHERE PC.PROD_SEQ = '" + GET_PARAM[0] + "' "
                            + " ORDER BY PC.PROD_SEQ ";

            
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_conclist);
            fpSpread_ProdConcList_Sheet1.Rows.Clear();
            fpSpread_ProdConcList_Sheet1.DataSource = dt_list;

            Init_ConcSheetDecor(fpSpread_ProdConcList_Sheet1);
            
        }

        private void Init_SheetDecor(SheetView sheet)
        {
            // 셀 전체 설정
            new SpreadHelper.SpreadDesign(sheet).ReadOnly();
            new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);

            // 컬럼 명칭
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "No";
            sheet.ColumnHeader.Cells.Get(0, column_CN).Text = "CAS No.";
            sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "물질명(영문)";
            sheet.ColumnHeader.Cells.Get(0, column_CR).Text = "함유량(%)";
            sheet.ColumnHeader.Cells.Get(0, column_RM).Text = "비고(분류)";

            // 컬럼 속성
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_NO).Width = 40F;
            sheet.Columns.Get(column_CN).Width = 100F;
            sheet.Columns.Get(column_NE).Width = 200F;
            sheet.Columns.Get(column_CR).Width = 70F;
            sheet.Columns.Get(column_RM).Width = 100F;

            // SHEET 너비에 따른 컬럼 자동정렬
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Init_ConcSheetDecor(SheetView sheet)
        {
            // 셀 전체 설정
            new SpreadHelper.SpreadDesign(sheet).ReadOnly();
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, 0);

            // 컬럼 명칭
            sheet.ColumnHeader.Cells.Get(0, 0).Text = "No";
            sheet.ColumnHeader.Cells.Get(0, 1).Text = "물질그룹";
            sheet.ColumnHeader.Cells.Get(0, 2).Text = "물질명(영문)";
            sheet.ColumnHeader.Cells.Get(0, 3).Text = "농도(ppm)";            

            // 컬럼 속성            
            sheet.Columns.Get(0).Width = 40F;
            sheet.Columns.Get(1).Width = 100F;
            sheet.Columns.Get(2).Width = 200F;
            sheet.Columns.Get(3).Width = 70F;

            sheet.Columns.Get(0).HorizontalAlignment = CellHorizontalAlignment.Center;
            sheet.Columns.Get(1).HorizontalAlignment = CellHorizontalAlignment.Center;
            sheet.Columns.Get(2).HorizontalAlignment = CellHorizontalAlignment.Left;
            sheet.Columns.Get(3).HorizontalAlignment = CellHorizontalAlignment.Left;

            // SHEET 너비에 따른 컬럼 자동정렬
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);

            CellGrouping(sheet);
        }

        private void CellGrouping(SheetView sheet)
        {
            int rearNum = 0;
            int curNum = 0;
            //sheet에 1번 컬럼에 데이터가 같으면 addspancell을 사용하여 병합하는 코드
            for (int row = 1; row < sheet.RowCount; row++)
            {
                // 이전 행과 현재 행의 1번 컬럼 데이터 비교
                if (sheet.Cells[row, 1].Value.Equals(sheet.Cells[row - 1, 1].Value))
                {
                    curNum++;
                }
                else
                {
                    // 이전 행과 현재 행의 1번 컬럼 데이터가 같으면 병합
                    sheet.AddSpanCell(rearNum, 1, curNum + 1, 1);
                    rearNum = row;
                    curNum = 0;
                }

                if(row == sheet.RowCount - 1 && curNum > 0)
                {
                    // 이전 행과 현재 행의 1번 컬럼 데이터가 같으면 병합
                    sheet.AddSpanCell(rearNum, 1, curNum + 1, 1);
                    rearNum = row;
                    curNum = 0;
                }
            }

        }
    }
}
