using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using FarPoint.Win.Spread;

namespace CoinExpo
{
    public partial class P_ProductList : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0; // 체크박스      
        private int column_NO = 1; // NO
        private int column_PS = 2; // 제품 고유번호
        private int column_PG = 3; // 제품 유형
        private int column_PN = 4; // 제품명
        private int column_MN = 5; // 제조사명
        private int column_CT = 6; // 물질 정보
        private int column_RD = 7; // 등록일
        private int column_BT1 = 8; // 보기 버튼
        private int column_BT2 = 9; // 삭제 버튼        

        private List<MaterialModel> material_items = null;

        public P_ProductList()
        {
            InitializeComponent();
        }

        private void P_ProductList_Load(object sender, EventArgs e)
        {
            Setup();

            // 데이터 초기화
            Init_Control();
            Init_ProductList();

            //PanelManager.SetPanel.TAB3_1.GET_PARAM = null;
            PanelManager.SetPanel.TAB3_2.GET_PARAM = null;

            // 버튼 이미지 초기화
            new WinFormHelper.Control.ImageButtonHelper(Btn_Search, Resource.SRCH_B.basic, Resource.SRCH_B.mouse, Resource.SRCH_B.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_Register, Resource.REG.basic, Resource.REG.mouse, Resource.REG.press);
            
        }

        private void Setup()
        {
            material_items = new List<MaterialModel>();

            Setup_TextTip();

            if (Variable.ADMIN_LOGIN_STATE)
                Btn_Register.Visible = true;
            else
                Btn_Register.Visible = false;

            WireViewEvents();
        }

        private void Setup_TextTip()
        {
            FarPoint.Win.Spread.TipAppearance app = new TipAppearance();
            app.BackColor = Color.White;
            app.Font = new Font("맑은 고딕", 9);

            fpSpread_ProductList.TextTipPolicy = FarPoint.Win.Spread.TextTipPolicy.Floating;
            fpSpread_ProductList.TextTipAppearance = app;
        }
        private void WireViewEvents()
        {
            // 이벤트 정의
            Btn_Register.Click += new EventHandler(Btn_Register_Click);
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            tb_SUB_SEARCH.KeyDown += new KeyEventHandler(TextBox_Search_Enter);
            fpSpread_ProductList.TextTipFetch += new TextTipFetchEventHandler(Sheet_TextTipFetch);

            // Control 이벤트 추가
            new WinFormHelper.Control.TextBoxHelper().Hint(tb_SUB_SEARCH, Variable.HINT_METERIAL);

            // SHEET 이벤트 추가
            new SpreadHelper.SpreadEvent(fpSpread_ProductList);
            new SpreadHelper.HyperLinkHelper(fpSpread_ProductList).Event_Init();
            fpSpread_ProductList.CellClick += new CellClickEventHandler(fpSpread_ProductList_CellClick);
            fpSpread_ProductList.HyperLinkClicked += new HyperLinkClickedEventHandler(fpSpread_ProductList_HyperLinkClicked);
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

        private void Init_ProductList()
        {
            string sql_list = "SELECT NULL, NULL,   P.PROD_SEQ, (CM1.CD_DESC_RPRS || '>' || CM2.CD_DESC_RPRS) AS PROD_CLASS_TYPE, P.PROD_NM, P.MANUFAC_NM, "
                + " (SELECT (count(SUB_SEQ) || '건') FROM PROD_SUB WHERE PROD_SEQ = P.PROD_SEQ) AS COUNT, P.LAST_UPDT_DT,  '[보기]', '[삭제]' "
                + " FROM " + Variable.PD_INF + " P "
                //+ " INNER JOIN " + Variable.PD_SUB + " PS ON P.PROD_SEQ = PS.PROD_SEQ "
                //+ " INNER JOIN " + Variable.SB_INF + " S ON PS.SUB_SEQ = S.SUB_SEQ "
                + " INNER JOIN " + Variable.CD_MST + " CM1 ON CM1.CD = P.PROD_CLASS_CM "
                + " INNER JOIN " + Variable.CD_MST + " CM2 ON CM2.CD = P.PROD_TYPE_CM  "
                + " WHERE 1=1 " ;

            string prod = tb_PROD_NM.Text;
            string sub = tb_SUB_SEARCH.Text;

            if (prod.Replace(" ", "") != "")
                sql_list += " AND P.PROD_NM LIKE '%" + prod + "%' ";

            if(cb_PROD_CLASS.SelectedIndex > 0)            
                sql_list += " AND P.PROD_CLASS_CM = '" + cb_PROD_CLASS.SelectedValue.ToString() + "' " ;
            if (cb_PROD_TYPE.SelectedIndex > 0)
                sql_list += " AND P.PROD_TYPE_CM = '" + cb_PROD_TYPE.SelectedValue.ToString() + "' ";

            if (sub.Replace(" ", "") != "" && sub != Variable.HINT_METERIAL)
                sql_list += " AND (S.CAS_NO LIKE '%" + sub + "%' OR S.SUB_KOR LIKE '%" + sub + "%' ) OR (S.SUB_ENG LIKE '%" + sub + "%' ) ";

            sql_list += " GROUP BY P.PROD_SEQ ORDER BY P.LAST_UPDT_DT DESC, P.PROD_SEQ DESC ";
            //sql_list += " GROUP BY P.PROD_SEQ, PS.PROD_SEQ ORDER BY P.PROD_SEQ "; 

            DevExpressHelper.Loading.Open();
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);
            fpSpread_ProductList_Sheet1.Rows.Clear();
            fpSpread_ProductList_Sheet1.DataSource = dt_list;

            label_Count.Text = dt_list.Rows.Count.ToString();
            Init_SheetDecor(fpSpread_ProductList_Sheet1);

            Init_MaterialItems();

            DevExpressHelper.Loading.Close();
        }

        private void Init_SheetDecor(SheetView sheet)
        {
            // 셀 전체 설정
            new SpreadHelper.SpreadDesign(sheet).ReadOnly();
            new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.HyperLinkHelper(sheet, column_PN); // 하이퍼링크 설정
            new SpreadHelper.HyperLinkHelper(sheet, column_BT2); // 하이퍼링크 설정
            new SpreadHelper.PagingHelper(TablePanel_Paging).PagePanel(sheet, 15); // 페이징 설정

            // 컬럼 명칭
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "No";
            sheet.ColumnHeader.Cells.Get(0, column_PG).Text = "제품 분류/유형";
            sheet.ColumnHeader.Cells.Get(0, column_PN).Text = "제품명";
            sheet.ColumnHeader.Cells.Get(0, column_MN).Text = "제조사명";
            sheet.ColumnHeader.Cells.Get(0, column_CT).Text = "물질 정보";
            //sheet.ColumnHeader.Cells.Get(0, column_CN).Text = "CAS No.";
            //sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "물질명(영문)";
            sheet.ColumnHeader.Cells.Get(0, column_RD).Text = "등록일";
            sheet.ColumnHeader.Cells.Get(0, column_BT1).Text = "보기";
            sheet.ColumnHeader.Cells.Get(0, column_BT2).Text = "삭제";

            // 컬럼 속성
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_NO).Width = 40F;
            sheet.Columns.Get(column_PS).Visible = false;
            sheet.Columns.Get(column_PG).Width = 140F;
            sheet.Columns.Get(column_PN).Width = 200F;
            sheet.Columns.Get(column_MN).Width = 120F;
            sheet.Columns.Get(column_CT).Width = 50F;
            //sheet.Columns.Get(column_CN).Width = 100F;
            //sheet.Columns.Get(column_NE).Width = 200F;
            sheet.Columns.Get(column_RD).Width = 50F;
            //sheet.Columns.Get(column_BT1).Width = 60F;
            sheet.Columns.Get(column_BT1).Visible = false;
            sheet.Columns.Get(column_BT2).Width = 60F;

            // 컬럼 너비 고정
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            //sheet.Columns.Get(column_BT1).Tag = Variable.FIX_COLUMN;
            

            if (Variable.ADMIN_LOGIN_STATE == false)
                sheet.Columns.Get(column_BT2).Visible = false;
            else
                sheet.Columns.Get(column_BT2).Tag = Variable.FIX_COLUMN;

            // CELL 속성
            sheet.Rows.Default.CellPadding = new CellPadding(0, 0, 0, 0);
            sheet.Rows.Default.VerticalAlignment = CellVerticalAlignment.Center;
            sheet.Columns.Get(column_PG).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_PN).AllowAutoSort = true; // 정렬
            //sheet.Columns.Get(column_NE).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_RD).AllowAutoSort = true; // 정렬

            // SHEET 너비에 따른 컬럼 자동정렬
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Init_MaterialItems()
        {
            material_items.Clear();

            SheetView sheet = fpSpread_ProductList_Sheet1;

            for (int row = 0; row < sheet.RowCount; row++)
            {
                var seq = sheet.Cells.Get(row, column_PS).Value;

                string sql = " SELECT S.SUB_ENG, S.CAS_NO FROM " + Variable.PD_SUB + " P "
                           + " LEFT OUTER JOIN " + Variable.SB_INF + " S ON P.SUB_SEQ = S.SUB_SEQ " + " WHERE P.PROD_SEQ = '" + seq.ToString() + "' ";

                DataSet ds_items = (DataSet)conn.LoadQuery(sql);

                int cnt = ds_items.Tables[0].Rows.Count;
                string sub_name = "";

                if (ds_items != null && cnt > 0)
                {
                    for (int item_row = 0; item_row < cnt; item_row++)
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
                { 
                    MaterialModel model = new MaterialModel
                    {
                        index = row,
                        meterials_info = sub_name
                    };

                    material_items.Add(model);
                    continue; 
                }
            }
        }

        private void Btn_Register_Click(object sender, EventArgs e)
        {
            PanelManager.SetPanel.Move(Variable.PAGE3, Variable.MENU_REG);
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            Init_ProductList();
        }

        private void TextBox_Search_Enter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Init_ProductList();
            }
        }

        private void Sheet_TextTipFetch(object sender, TextTipFetchEventArgs e)
        {
            if (e.RowHeader == false && e.ColumnHeader == false && e.Column == column_CT)
            {
                e.ShowTip = true;
                e.TipText = material_items[e.Row].meterials_info;
            }
        }

        private void fpSpread_ProductList_CellClick(object sender, CellClickEventArgs e)
        {
            if (e.ColumnHeader) { return; }
        }

        private void fpSpread_ProductList_HyperLinkClicked(object sender, HyperLinkClickedEventArgs e)
        {
            if (e.Column == column_PN)
            {
                SheetView sheet = fpSpread_ProductList_Sheet1;

                PanelManager.SetPanel.TAB3_1.GET_PARAM = new string[] { sheet.Cells.Get(e.Row, column_PS).Text };
                PanelManager.SetPanel.TAB3_2.GET_PARAM = new string[] { sheet.Cells.Get(e.Row, column_PS).Text };

                //Panel 이동
                PanelManager.SetPanel.Move(Variable.PAGE3, Variable.MENU_VUE);
            }
            if (e.Column == column_BT2)
            {
                DialogResult dr = FluentForm.FluentMessageBox.Show("삭제하시겠습니까?", "알림", FluentForm.MessageTypes.YesNo);
                if (dr == DialogResult.Yes)
                {
                    SheetView sheet = fpSpread_ProductList_Sheet1;

                    string prod_seq = sheet.Cells.Get(e.Row, column_PS).Text;
                    string sql_del_info = " DELETE FROM " + Variable.PD_INF + " WHERE PROD_SEQ = '" + prod_seq + "' ";
                    string sql_del_sub= " DELETE FROM " + Variable.PD_SUB + " WHERE PROD_SEQ = '" + prod_seq + "' ";
                    
                    conn.SaveQuery(sql_del_sub);
                    conn.SaveQuery(sql_del_info);

                    Init_ProductList();
                }
            }
        }

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
