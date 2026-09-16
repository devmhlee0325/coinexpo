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
    public struct MaterialModel
    {
        public int index { get; set; }
        public string meterials_info { get; set; }        
    }

    public partial class P_ExposureList : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0; // 체크박스      
        private int column_NO = 1; // NO
        private int column_CD = 2; // 노출평가 SEQ
        private int column_PG = 3; // 제품 분류/유형        
        private int column_CN = 4; // 제품명
        private int column_NE = 5; // 물질 정보
        private int column_NK = 6; // 평가 상태
        private int column_RD = 7; // 최근 수정일
        private int column_BT1 = 8; // 보기 버튼
        private int column_BT2 = 9; // 삭제 버튼

        private List<MaterialModel> material_items = null;

        public P_ExposureList()
        {
            InitializeComponent();
        }

        private void Setup()
        {
            material_items = new List<MaterialModel>();

            Setup_DateTime();
            Setup_ButtonImage();
            Setup_TextTip();

            WireViewEvents();
        }

        private void Setup_TextTip()
        {
            FarPoint.Win.Spread.TipAppearance app = new TipAppearance();
            app.BackColor = Color.White;
            app.Font = new Font("맑은 고딕", 9);

            fpSpread_ExposureList.TextTipPolicy = FarPoint.Win.Spread.TextTipPolicy.Floating;
            fpSpread_ExposureList.TextTipAppearance = app;
        }

        private void Setup_ButtonImage()
        {            
            new WinFormHelper.Control.ImageButtonHelper(Btn_Search, Resource.SRCH_B.basic, Resource.SRCH_B.mouse, Resource.SRCH_B.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_Start, Resource.STA.basic, Resource.STA.mouse, Resource.STA.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_DateTime_Del1, Resource.DTD.basic, Resource.DTD.mouse, Resource.DTD.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_DateTime_Del2, Resource.DTD.basic, Resource.DTD.mouse, Resource.DTD.press);
        }
        private void Setup_DateTime()
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = " ";

            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = " ";
        }

        private void WireViewEvents()
        {
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            Btn_Start.Click += new EventHandler(Btn_Start_Click);
            dateTimePicker1.ValueChanged += new EventHandler(dateTimePicker1_ValueChanged);
            dateTimePicker2.ValueChanged += new EventHandler(dateTimePicker2_ValueChanged);
            Btn_DateTime_Del1.Click += new EventHandler(Btn_DateTime_Del1_Click);
            Btn_DateTime_Del2.Click += new EventHandler(Btn_DateTime_Del2_Click);
            fpSpread_ExposureList.TextTipFetch += new TextTipFetchEventHandler(Sheet_TextTipFetch);

            // Control 이벤트 추가
            new WinFormHelper.Control.TextBoxHelper().Hint(tb_SUB_SEARCH, Variable.HINT_METERIAL);
            new WinFormHelper.Control.TextBoxHelper().Hint(tb_PROD_NAME, Variable.HINT_PRODNAME);

            // SHEET 이벤트 추가
            new SpreadHelper.SpreadEvent(fpSpread_ExposureList);
            new SpreadHelper.HyperLinkHelper(fpSpread_ExposureList).Event_Init();
            fpSpread_ExposureList.HyperLinkClicked += new HyperLinkClickedEventHandler(fpSpread_ExposureList_HyperLinkClicked);
        }

        private void P_ExposureList_Load(object sender, EventArgs e)
        {
            Setup();
            Init_Control();

            Init_ExposureList();
        }

        private void Init_Control()
        {            
            //ComboBox Item 추가
            Init_ComboBox();
        }

        private void Init_ComboBox()
        {
            // ComboBox 속성
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_PROD_CLASS, "PRDR_CTGR", "CD_DESC_RPRS", "선택");
            new WinFormHelper.Control.ComboBoxHelper(cb_PROD_TYPE, "선택");

            cb_PROD_CLASS.SelectionChangeCommitted += (sender, e) => { new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_PROD_TYPE, "PRDT_TYPE", " AND PAR_CD='" + cb_PROD_CLASS.SelectedValue + "'"); };
        }

        private void Init_ExposureList()
        {
            string sql_list = " SELECT NULL, NULL, E.EXP_SEQ, (CM1.CD_DESC_RPRS || '>' || CM2.CD_DESC_RPRS) AS PROD_CLASS_TYPE, " 
                            + " E.EXP_PROD_NM, (S.SUB_ENG || char(10) || ' (' || S.CAS_NO || ')') AS SUB_NAME_CAS, CASE WHEN E.STATE = 'STEP4' THEN '완료' ELSE '진행 중' END AS STATE, E.LAST_UPDT_DT, '[보기]', '[삭제]' "
                            + " FROM " + Variable.EXP_INF + " E "
                            + " LEFT OUTER JOIN " + Variable.CD_MST + " CM1 ON CM1.CD = E.PROD_CLASS_CM "
                            + " LEFT OUTER JOIN " + Variable.CD_MST + " CM2 ON CM2.CD = E.PROD_TYPE_CM  "
                            + " LEFT OUTER JOIN " + Variable.SB_INF + " S ON E.SUB_SEQ = S.SUB_SEQ "
                            + "WHERE 1=1 ";

            if (tb_PROD_NAME.Text.Trim().Length > 0 && !tb_PROD_NAME.Text.Equals(Variable.HINT_PRODNAME))            
                sql_list += " AND E.EXP_PROD_NM LIKE '%" + tb_PROD_NAME.Text + "%' ";

            if(cb_PROD_CLASS.SelectedIndex > 0)
                sql_list += " AND E.PROD_CLASS_CM = '" + cb_PROD_CLASS.SelectedValue.ToString() + "' ";

            if (cb_PROD_TYPE.SelectedIndex > 0)
                sql_list += " AND E.PROD_TYPE_CM = '" + cb_PROD_TYPE.SelectedValue.ToString() + "' ";

            var date1 = dateTimePicker1.Text;
            var date2 = dateTimePicker2.Text;

            if (date1.Trim().Length > 0 && date2.Trim().Length > 0)
                sql_list += " AND E.LAST_UPDT_DT BETWEEN '" + date1 + "' AND '" + date2 + "' ";

            sql_list += " GROUP BY E.EXP_SEQ ORDER BY E.EXP_SEQ DESC ";

            DevExpressHelper.Loading.Open();
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);
            fpSpread_ExposureList_Sheet1.Rows.Clear();
            fpSpread_ExposureList_Sheet1.DataSource = dt_list;

            label_Count.Text = dt_list.Rows.Count.ToString();
            Init_SheetDecor(fpSpread_ExposureList_Sheet1);

            Init_MaterialItems();
            DevExpressHelper.Loading.Close();
        }

        private void Init_SheetDecor(SheetView sheet)
        {
            // 셀 전체 설정
            new SpreadHelper.SpreadDesign(sheet).ReadOnly();
            new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);            
            new SpreadHelper.HyperLinkHelper(sheet, column_CN); // 하이퍼링크 설정
            //new SpreadHelper.HyperLinkHelper(sheet, column_BT1); // 하이퍼링크 설정
            new SpreadHelper.HyperLinkHelper(sheet, column_BT2); // 하이퍼링크 설정

            new SpreadHelper.PagingHelper(TablePanel_Paging).PagePanel(sheet, 15); // 페이징 설정

            // 컬럼 명칭
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "No";
            sheet.ColumnHeader.Cells.Get(0, column_PG).Text = "제품분류/유형";
            sheet.ColumnHeader.Cells.Get(0, column_CN).Text = "제품명";
            sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "물질 정보";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "평가 상태";
            sheet.ColumnHeader.Cells.Get(0, column_RD).Text = "최근 평가일";
            sheet.ColumnHeader.Cells.Get(0, column_BT1).Text = "보기";
            sheet.ColumnHeader.Cells.Get(0, column_BT2).Text = "삭제";

            // 컬럼 속성
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_CD).Visible = false;
            sheet.Columns.Get(column_NO).Width = 40F;
            sheet.Columns.Get(column_PG).Width = 120F;
            sheet.Columns.Get(column_CN).Width = 200F;
            sheet.Columns.Get(column_NE).Width = 260F;
            sheet.Columns.Get(column_NK).Width = 60F;
            sheet.Columns.Get(column_RD).Width = 70F;
            //sheet.Columns.Get(column_BT1).Width = 60F;
            sheet.Columns.Get(column_BT1).Visible = false;
            sheet.Columns.Get(column_BT2).Width = 60F;

            //if(sheet.Rows.Count > 0)
            //    sheet.Rows[0, sheet.Rows.Count-1].Height = 40;

            // 컬럼 너비 고정
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            //sheet.Columns.Get(column_BT1).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BT2).Tag = Variable.FIX_COLUMN;

            // CELL 속성
            sheet.Rows.Default.CellPadding = new CellPadding(0, 0, 0, 0);
            sheet.Rows.Default.VerticalAlignment = CellVerticalAlignment.Center;
            sheet.Columns.Get(column_CN).AllowAutoSort = true; // 정렬
            //sheet.Columns.Get(column_NE).AllowAutoSort = true; // 정렬
            //sheet.Columns.Get(column_NK).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_RD).AllowAutoSort = true; // 정렬

            // SHEET 너비에 따른 컬럼 자동정렬
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Init_MaterialItems()
        {
            material_items.Clear();

            SheetView sheet = fpSpread_ExposureList_Sheet1;

            for(int row = 0; row < sheet.RowCount; row++)
            {
                var seq = sheet.Cells.Get(row, column_CD).Value;

                string sql = " SELECT S.SUB_ENG, S.CAS_NO FROM " + Variable.EXP_INF + " E "
                           + " LEFT OUTER JOIN " + Variable.SB_INF + " S ON E.SUB_SEQ = S.SUB_SEQ " + " WHERE E.EXP_SEQ = '" + seq.ToString() + "' ";

                DataSet ds_items = (DataSet)conn.LoadQuery(sql);

                int cnt = ds_items.Tables[0].Rows.Count;
                string sub_name = "";

                if (ds_items != null && cnt > 0)
                {
                    for(int item_row = 0; item_row < cnt; item_row++)
                    {
                        sub_name += "- " + ds_items.Tables[0].Rows[item_row]["SUB_ENG"].ToString() + "\n"
                                 + "(" + ds_items.Tables[0].Rows[item_row]["CAS_NO"].ToString() + ")";

                        if (item_row + 1 < cnt)
                            sub_name += "\n";
                    }

                    MaterialModel model = new MaterialModel
                    {
                        index = row,
                        meterials_info = sub_name
                    };

                    material_items.Add(model);
                }
                else
                    continue;
            }
        }

        private bool dateTimeValidation()
        {
            //dateTimePicker1의 날짜가 dateTimePicker2의 날짜보다 과거이거나 같지 않다면 예외 발생하는 코드
            DateTime date1 = dateTimePicker1.Value;
            DateTime date2 = dateTimePicker2.Value;

            if (date1 > date2)
            {
                MessageBox.Show("시작일은 종료일보다 빨라야합니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        private void Btn_Search_Click(object sender, EventArgs e)
        {
            if(dateTimeValidation())
                Init_ExposureList();
        }

        private void Btn_Start_Click(object sender, EventArgs e)
        {
            PanelManager.SetPanel.TAB4_1.GET_PARAM = null;
            PanelManager.SetPanel.Move(Variable.PAGE4, Variable.MENU_REG);
        }

        private void fpSpread_ExposureList_HyperLinkClicked(object sender, HyperLinkClickedEventArgs e)
        {
            if (e.Column == column_CN)
            {
                PanelManager.SetPanel.TAB4_1.GET_PARAM = new string[] { fpSpread_ExposureList_Sheet1.Cells.Get(e.Row, column_CD).Text };
                PanelManager.SetPanel.TAB4_1.GET_STEP = Variable.STEP1;                
                PanelManager.SetPanel.Move(Variable.PAGE4, Variable.MENU_EDT);
            }
            if (e.Column == column_BT2)
            {
                DialogResult dr = FluentForm.FluentMessageBox.Show("삭제하시겠습니까?", "알림", FluentForm.MessageTypes.YesNo);
                if (dr == DialogResult.Yes)
                {
                    string exp_seq = fpSpread_ExposureList_Sheet1.Cells.Get(e.Row, column_CD).Text;
                    string sql_del_info = " DELETE FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + exp_seq + "' ";
                    string sql_del_scnr = " DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' ";
                    string sql_del_rslt = " DELETE FROM " + Variable.EXP_RSLT + " WHERE EXP_SEQ = '" + exp_seq + "' ";

                    conn.SaveQuery(sql_del_rslt);
                    conn.SaveQuery(sql_del_scnr);
                    conn.SaveQuery(sql_del_info);

                    Init_ExposureList();
                }
            }
        }

        private void Sheet_TextTipFetch(object sender, TextTipFetchEventArgs e)
        {
            if(e.RowHeader == false && e.ColumnHeader == false && e.Column == column_NE)
            {
                e.ShowTip = true;
                e.TipText = material_items[e.Row].meterials_info;
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "yyyy-MM-dd";
            dateTimeValidation();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker2.CustomFormat = "yyyy-MM-dd";
            dateTimeValidation();
        }

        private void Btn_DateTime_Del1_Click(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = " ";
        }

        private void Btn_DateTime_Del2_Click(object sender, EventArgs e)
        {
            dateTimePicker2.CustomFormat = " ";
        }
    }
}
