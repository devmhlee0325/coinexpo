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
    public partial class P_MaterialList : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private int column_CK = 0; // 체크박스      
        private int column_NO = 1; // NO
        private int column_CD = 2; // 물질 SEQ
        private int column_CN = 3; // CAS No
        private int column_NE = 4; // 물질명 영문
        private int column_NK = 5; // 물질명 국문
        private int column_RD = 6; // 등록일
        private int column_BT1 = 7; // 보기 버튼
        private int column_BT2 = 8; // 삭제 버튼

        //private string HINT_SEARCHBOX = "CAS No., 물질명(영문/국문)을 입력하세요";

        public P_MaterialList()
        {
            InitializeComponent();

            Setup();
        }

        private void Setup()
        {
            if (Variable.ADMIN_LOGIN_STATE)
                Btn_Register.Visible = true;
            else
                Btn_Register.Visible = false;
        }

        private void P_MaterialList_Load(object sender, EventArgs e)
        {
            // 데이터 초기화
            Panel_Title.Visible = false;
            Init_Control();
            Init_MaterialList();
            Panel_Title.Visible = true;

            PanelManager.SetPanel.TAB2_1.GET_PARAM = null;
            PanelManager.SetPanel.TAB2_2.GET_PARAM = null;

            // 버튼 이미지 초기화
            new WinFormHelper.Control.ImageButtonHelper(Btn_Search, Resource.SRCH_B.basic, Resource.SRCH_B.mouse, Resource.SRCH_B.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_Register, Resource.REG.basic, Resource.REG.mouse, Resource.REG.press);

            // 이벤트 정의
            Btn_Register.Click += new EventHandler(Btn_Register_Click);
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            textBox1.KeyDown += new KeyEventHandler(TextBox_Search_Enter);
            
            // Control 이벤트 추가
            new WinFormHelper.Control.TextBoxHelper().Hint(textBox1, Variable.HINT_METERIAL);

            // SHEET 이벤트 추가
            new SpreadHelper.SpreadEvent(fpSpread_MaterialList);
            new SpreadHelper.HyperLinkHelper(fpSpread_MaterialList).Event_Init();
            fpSpread_MaterialList.CellClick += new CellClickEventHandler(fpSpread_MaterialList_CellClick);
            fpSpread_MaterialList.HyperLinkClicked += new HyperLinkClickedEventHandler(fpSpread_MaterialList_HyperLinkClicked);
            this.fpSpread_MaterialList.AutoSortingColumn += new FarPoint.Win.Spread.AutoSortingColumnEventHandler(this.fpSpread_MaterialList_AutoSortingColumn);
            this.fpSpread_MaterialList.AutoSortedColumn += new FarPoint.Win.Spread.AutoSortedColumnEventHandler(this.fpSpread_MaterialList_AutoSortedColumn);
        }

        private void Init_Control()
        {
            
        }

        private void Init_MaterialList()
        {
            string sql_list = "SELECT NULL, NULL, "
                            + " S.SUB_SEQ, S.CAS_NO, S.SUB_ENG, S.SUB_KOR, S.LAST_UPDT_DT, "
                            + " '[보기]', '[삭제]' "
                            + "FROM " + Variable.SB_INF + " S "
                            + "WHERE 1=1 ";
            if (textBox1.Text.Trim().Length > 0 && !textBox1.Text.Equals(Variable.HINT_METERIAL))
            {
                sql_list += "AND (S.SUB_ENG LIKE '%" + textBox1.Text + "%' "
                          + "  OR S.SUB_KOR LIKE '%" + textBox1.Text + "%' "
                          + "  OR S.ENG_SYNONYM LIKE '%" + textBox1.Text + "%' "
                          + "  OR S.KOR_SYNONYM LIKE '%" + textBox1.Text + "%' "
                          + "  OR S.CAS_NO LIKE '%" + textBox1.Text + "%') ";
            }
            sql_list += "ORDER BY S.LAST_UPDT_DT DESC, SUB_ENG IS NULL, SUB_KOR IS NULL, CAS_NO ASC ";

            DevExpressHelper.Loading.Open();
            DataTable dt_list = (DataTable)conn.LoadQueryTable(sql_list);
            fpSpread_MaterialList_Sheet1.Rows.Clear();
            fpSpread_MaterialList_Sheet1.DataSource = dt_list;

            label_Count.Text = dt_list.Rows.Count.ToString();
            Init_SheetDecor(fpSpread_MaterialList_Sheet1);
            DevExpressHelper.Loading.Close();
        }

        private void Init_SheetDecor(SheetView sheet)
        {
            // 셀 전체 설정
            new SpreadHelper.SpreadDesign(sheet).ReadOnly();
            new SpreadHelper.SpreadFunc().AddCheckBoxColumn(sheet, column_CK);
            new SpreadHelper.SpreadFunc().InputRowNumber(sheet, column_NO);
            new SpreadHelper.HyperLinkHelper(sheet, column_NE); // 하이퍼링크 설정
            new SpreadHelper.HyperLinkHelper(sheet, column_BT2); // 하이퍼링크 설정
            new SpreadHelper.PagingHelper(TablePanel_Paging).PagePanel(sheet, 15); // 페이징 설정

            // 컬럼 명칭
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "No";
            sheet.ColumnHeader.Cells.Get(0, column_CN).Text = "CAS No.";
            sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "물질명(영문)";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "물질명(국문)";
            sheet.ColumnHeader.Cells.Get(0, column_RD).Text = "등록일";
            sheet.ColumnHeader.Cells.Get(0, column_BT1).Text = "보기";
            sheet.ColumnHeader.Cells.Get(0, column_BT2).Text = "삭제";

            // 컬럼 속성
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_CD).Visible = false;
            sheet.Columns.Get(column_NO).Width = 40F;
            sheet.Columns.Get(column_CN).Width = 100F;
            sheet.Columns.Get(column_NE).Width = 270F;
            sheet.Columns.Get(column_NK).Width = 230F;
            sheet.Columns.Get(column_RD).Width = 150F;
            //sheet.Columns.Get(column_BT1).Width = 60F;
            sheet.Columns.Get(column_BT1).Visible = false;
            sheet.Columns.Get(column_BT2).Width = 60F;

            // 컬럼 너비 고정
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_CN).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_RD).Tag = Variable.FIX_COLUMN;
            //sheet.Columns.Get(column_BT1).Tag = Variable.FIX_COLUMN;


            if (Variable.ADMIN_LOGIN_STATE == false)             
                sheet.Columns.Get(column_BT2).Visible = false;            
            else
                sheet.Columns.Get(column_BT2).Tag = Variable.FIX_COLUMN;

            // CELL 속성
            sheet.Rows.Default.CellPadding = new CellPadding(5, 0, 5, 0);
            sheet.Rows.Default.VerticalAlignment = CellVerticalAlignment.Center;
            sheet.Columns.Get(column_NE).HorizontalAlignment = CellHorizontalAlignment.Left;
            sheet.Columns.Get(column_NK).HorizontalAlignment = CellHorizontalAlignment.Left;
            sheet.Columns.Get(column_CN).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_NE).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_NK).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_RD).AllowAutoSort = true; // 정렬

            // SHEET 너비에 따른 컬럼 자동정렬
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void Btn_Register_Click(object sender, EventArgs e)
        {
            PanelManager.SetPanel.Move(Variable.PAGE2, Variable.MENU_REG);
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            Init_MaterialList();
        }

        private void TextBox_Search_Enter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Init_MaterialList();
            }
        }

        private void fpSpread_MaterialList_CellClick(object sender, CellClickEventArgs e)
        {
            if (e.ColumnHeader) { return; }
        }

        private void fpSpread_MaterialList_HyperLinkClicked(object sender, HyperLinkClickedEventArgs e)
        {
            if (e.Column == column_NE)
            {
                PanelManager.SetPanel.TAB2_1.GET_PARAM = new string[] { fpSpread_MaterialList_Sheet1.Cells.Get(e.Row, column_CD).Text };
                PanelManager.SetPanel.TAB2_2.GET_PARAM = new string[] { fpSpread_MaterialList_Sheet1.Cells.Get(e.Row, column_CD).Text };
                PanelManager.SetPanel.TAB2_1.GET_STEP = Variable.STEP1;
                PanelManager.SetPanel.TAB2_2.GET_STEP = Variable.STEP1;
                PanelManager.SetPanel.Move(Variable.PAGE2, Variable.MENU_VUE);
            }
            if (e.Column == column_BT2)
            {
                DialogResult dr = FluentForm.FluentMessageBox.Show("삭제하시겠습니까?", "알림", FluentForm.MessageTypes.YesNo);
                if (dr == DialogResult.Yes)
                {
                    //FluentForm.FluentMessageBox.Show("삭제", "테스트");

                    SheetView sheet = fpSpread_MaterialList_Sheet1;

                    string sub_seq = sheet.Cells.Get(e.Row, column_CD).Text;
                    string sql_del_info = " DELETE FROM " + Variable.SB_INF + " WHERE SUB_SEQ = '" + sub_seq + "' ";
                    string sql_del_sub = " DELETE FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + sub_seq + "' ";

                    conn.SaveQuery(sql_del_sub);
                    conn.SaveQuery(sql_del_info);

                    Init_MaterialList();
                }
            }
        }

        private void fpSpread_MaterialList_AutoSortingColumn(object sender, AutoSortingColumnEventArgs e)
        {
            // AutoSorting 시작 전 모든 컬럼 Visible 처리
            for (int row = 0; row < fpSpread_MaterialList_Sheet1.Rows.Count; row++) { fpSpread_MaterialList_Sheet1.Rows.Get(row).Visible = true; }
        }
        private void fpSpread_MaterialList_AutoSortedColumn(object sender, AutoSortedColumnEventArgs e)
        {
            // AutoSorting 종료 후 SheetDecor 재설정
            Init_SheetDecor(fpSpread_MaterialList_Sheet1);
        }

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
