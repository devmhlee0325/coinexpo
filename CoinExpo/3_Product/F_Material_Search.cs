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
    public partial class F_Material_Search : Form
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
        private int column_BT1 = 7; // 선택 버튼
        //private int column_BT2 = 8; // 삭제 버튼

        //private string HINT_SEARCHBOX = "CAS No., 물질명(영문/국문)을 입력하세요";

        Action<string, int> callBackSeq { get; set; }
        int rowNumber = 0;

        public F_Material_Search(Action<string, int> callback, int rownumber)
        {
            InitializeComponent();
            callBackSeq = callback;
            rowNumber = rownumber;

            Setup();
        }

        private void Setup()
        {
            WireViewEvents();
        }

        private void WireViewEvents()
        {
            // 이벤트 정의
            Btn_Search.Click += new EventHandler(Btn_Search_Click);
            textBox1.KeyDown += new KeyEventHandler(TextBox_Search_Enter);

            // Control 이벤트 추가
            new WinFormHelper.Control.TextBoxHelper().Hint(textBox1, Variable.HINT_METERIAL);

            // SHEET 이벤트 추가
            new SpreadHelper.SpreadEvent(fpSpread_MaterialList);
            new SpreadHelper.HyperLinkHelper(fpSpread_MaterialList).Event_Init();
            fpSpread_MaterialList.HyperLinkClicked += new HyperLinkClickedEventHandler(fpSpread_MaterialList_HyperLinkClicked);
        }

        private void F_Material_Search_Load(object sender, EventArgs e)
        {
            // 데이터 초기화
            Init_Control();
            Init_MaterialList();

            // 버튼 이미지 초기화
            new WinFormHelper.Control.ImageButtonHelper(Btn_Search, Resource.SRCH_B.basic, Resource.SRCH_B.mouse, Resource.SRCH_B.press);
        }

        private void Init_Control()
        {

        }

        private void Init_MaterialList()
        {
            string sql_list = "SELECT NULL, NULL, "
                            + " S.SUB_SEQ, S.CAS_NO, S.SUB_ENG, S.SUB_KOR, S.LAST_UPDT_DT, "
                            + " '[선택]' "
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
            new SpreadHelper.HyperLinkHelper(sheet, column_BT1); // 하이퍼링크 설정
            //new SpreadHelper.HyperLinkHelper(sheet, column_BT2); // 하이퍼링크 설정
            new SpreadHelper.PagingHelper(TablePanel_Paging).PagePanel(sheet, 15); // 페이징 설정

            // 컬럼 명칭
            sheet.ColumnHeader.Cells.Get(0, column_NO).Text = "No";
            sheet.ColumnHeader.Cells.Get(0, column_CN).Text = "CAS No.";
            sheet.ColumnHeader.Cells.Get(0, column_NE).Text = "물질명(영문)";
            sheet.ColumnHeader.Cells.Get(0, column_NK).Text = "물질명(국문)";
            sheet.ColumnHeader.Cells.Get(0, column_RD).Text = "등록일";
            sheet.ColumnHeader.Cells.Get(0, column_BT1).Text = "선택";
            //sheet.ColumnHeader.Cells.Get(0, column_BT2).Text = "삭제";

            // 컬럼 속성
            sheet.Columns.Get(column_CK).Visible = false;
            sheet.Columns.Get(column_CD).Visible = false;
            sheet.Columns.Get(column_NO).Width = 40F;
            sheet.Columns.Get(column_CN).Width = 120F;
            sheet.Columns.Get(column_NE).Width = 220F;
            sheet.Columns.Get(column_NK).Width = 220F;
            sheet.Columns.Get(column_RD).Width = 100F;
            sheet.Columns.Get(column_BT1).Width = 60F;
            //sheet.Columns.Get(column_BT2).Width = 60F;

            // 컬럼 너비 고정
            sheet.Columns.Get(column_NO).Tag = Variable.FIX_COLUMN;
            sheet.Columns.Get(column_BT1).Tag = Variable.FIX_COLUMN;
            //sheet.Columns.Get(column_BT2).Tag = Variable.FIX_COLUMN;

            // CELL 속성
            sheet.Rows.Default.CellPadding = new CellPadding(0, 0, 0, 0);
            sheet.Rows.Default.VerticalAlignment = CellVerticalAlignment.Center;
            sheet.Columns.Get(column_CN).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_NE).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_NK).AllowAutoSort = true; // 정렬
            sheet.Columns.Get(column_RD).AllowAutoSort = true; // 정렬

            sheet.Columns.Get(column_NE, column_NK).HorizontalAlignment = CellHorizontalAlignment.Left;
            
            // SHEET 너비에 따른 컬럼 자동정렬
            new SpreadHelper.SpreadDesign().SheetColumnWidth(sheet);
            new SpreadHelper.SpreadDesign().SheetVScroll14(sheet);
        }

        private void TextBox_Search_Enter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Init_MaterialList();
            }
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            Init_MaterialList();
        }

        private void fpSpread_MaterialList_HyperLinkClicked(object sender, HyperLinkClickedEventArgs e)
        {
            if (e.Column == column_BT1)
            {
                //물질 SEQ 전달
                var sub_seq = fpSpread_MaterialList_Sheet1.Cells.Get(e.Row, column_CD).Text;
                callBackSeq(sub_seq, rowNumber);
                this.Close();
            }
        }
    }
}
