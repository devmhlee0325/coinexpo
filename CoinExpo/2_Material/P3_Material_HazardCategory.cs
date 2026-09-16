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
    public partial class P3_Material_HazardCategory : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);
        DataTable CODE_MODEL = null;
        string SubSeq = "";
        int RowIndex = -1;
        public P3_Material_HazardCategory(string seq, int rowindex)
        {
            InitializeComponent();
            SubSeq = seq;
            RowIndex = rowindex;
            Setup();
        }

        private void Setup()
        {
            if(CODE_MODEL == null)
            {
                DataSet model = (DataSet)conn.LoadQuery("SELECT * FROM " + Variable.CD_MST);

                if (model != null)
                    CODE_MODEL = model.Tables[0].Copy();
            }

            Set_ComboBox();
            Set_Value();

            this.Dock = DockStyle.Fill;
            //this.Padding = new Padding(0);
            //this.Margin = new Padding(-1, -1, -1, -1);
            //this.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
        }

        private void Set_ComboBox()
        {
            // ComboBox 속성
            var dr_module = CODE_MODEL.Select("MODULE = 'TEST_TYPE'").CopyToDataTable();
            new WinFormHelper.Control.ComboBoxHelper(cb_TEST_TYPE, dr_module, "CD", "CD_DESC_RPRS", "선택");

            dr_module = CODE_MODEL.Select("MODULE = 'ENDPOINT'").CopyToDataTable();
            new WinFormHelper.Control.ComboBoxHelper(cb_ENDPOINT, dr_module, "CD", "CD_DESC_RPRS", "선택");

            dr_module = CODE_MODEL.Select("MODULE = 'UP_SPECIES'").CopyToDataTable();
            new WinFormHelper.Control.ComboBoxHelper(cb_UP_SPECIES, dr_module, "CD", "CD_DESC_RPRS", "선택");

            //dr_module = CODE_MODEL.Select("MODULE = 'SPECIES'").CopyToDataTable();
            //new WinFormHelper.Control.ComboBoxHelper(cb_SPECIES, dr_module, "CD", "CD_DESC_RPRS", "선택");

            dr_module = CODE_MODEL.Select("MODULE = 'SPECIES_SEX'").CopyToDataTable();
            new WinFormHelper.Control.ComboBoxHelper(cb_SPECIES_SEX, dr_module, "CD", "CD_DESC_RPRS", "선택");

            dr_module = CODE_MODEL.Select("MODULE = 'EXP_ROUTE'").CopyToDataTable();
            new WinFormHelper.Control.ComboBoxHelper(cb_EXP_ROUTE, dr_module, "CD", "CD_DESC_RPRS", "선택");

            dr_module = CODE_MODEL.Select("MODULE = 'EXP_SIGN'").CopyToDataTable();
            new WinFormHelper.Control.ComboBoxHelper(cb_EXP_SIGN, dr_module, "CD", "CD_DESC_RPRS", "선택");

            dr_module = CODE_MODEL.Select("MODULE = 'DOSE_UNIT'").CopyToDataTable();
            new WinFormHelper.Control.ComboBoxHelper(cb_DOSE_UNIT, dr_module, "CD", "CD_DESC_RPRS", "선택");

            // ComboBox 이벤트
            //cb_UP_SPECIES.SelectedValueChanged += (sender, e) => { new Function.ComboBoxHelper().Init_ComboBox_CDMST_UPCD(cb_SPECIES, "SPECIES", cb_UP_SPECIES.SelectedValue.ToString()); };
        }

        private void Set_Value()
        {
            string query = " SELECT * FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + SubSeq + "' AND DTL_CLS_A_CM = 'SUB_TOXICITY' AND DTL_SEQ = '" + RowIndex.ToString() + "' ORDER BY ORDR ";

            var data = (DataSet)conn.LoadQuery(query);

            if(data != null)
            {
                if (data.Tables[0].Rows.Count > 0)
                {
                    cb_TEST_TYPE.SelectedValue = data.Tables[0].Rows[0]["DTL_VAL"].ToString();
                    cb_ENDPOINT.SelectedValue = data.Tables[0].Rows[1]["DTL_VAL"].ToString();
                    cb_UP_SPECIES.SelectedValue = data.Tables[0].Rows[2]["DTL_VAL"].ToString();
                    tb_SPECIES.Text = data.Tables[0].Rows[3]["DTL_VAL"].ToString();
                    cb_SPECIES_SEX.SelectedValue = data.Tables[0].Rows[4]["DTL_VAL"].ToString();
                    cb_EXP_ROUTE.SelectedValue = data.Tables[0].Rows[5]["DTL_VAL"].ToString();
                    tb_COND.Text = data.Tables[0].Rows[6]["DTL_VAL"].ToString();
                    cb_EXP_SIGN.SelectedValue = data.Tables[0].Rows[7]["DTL_VAL"].ToString();
                    tb_DOSE.Text = data.Tables[0].Rows[8]["DTL_VAL"].ToString();
                    //tb_MAX.Text = data.Tables[0].Rows[9]["DTL_VAL"].ToString();
                    cb_DOSE_UNIT.SelectedValue = data.Tables[0].Rows[9]["DTL_VAL"].ToString();
                    tb_REMARK.Text = data.Tables[0].Rows[10]["DTL_VAL"].ToString();
                    tb_REF.Text = data.Tables[0].Rows[11]["DTL_VAL"].ToString();
                }
            }
        }

        public string Save()
        {
            string sql_save = "";
            int group_cnt = 12;

            for (int row = 0; row < group_cnt; row++)
            {
                if (row > 0) { sql_save += "UNION ALL "; }
                sql_save
                    += "SELECT '" + SubSeq + "',"
                     + " CM1.CD, CM2.CD, '" + (RowIndex).ToString() + "', ";

                switch(row)
                {
                    case 0:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(cb_TEST_TYPE)) + "',";
                        break;
                    case 1:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(cb_ENDPOINT)) + "',";
                        break;
                    case 2:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(cb_UP_SPECIES)) + "',";
                        break;
                    case 3:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(tb_SPECIES)) + "',";
                        break;
                    case 4:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(cb_SPECIES_SEX)) + "',";
                        break;
                    case 5:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(cb_EXP_ROUTE)) + "',";
                        break;
                    case 6:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(tb_COND)) + "',";
                        break;
                    case 7:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(cb_EXP_SIGN)) + "',";
                        break;
                    case 8:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(tb_DOSE)) + "',";
                        break;
                    case 9:
                        //sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(tb_MAX)) + "',";
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(cb_DOSE_UNIT)) + "',";
                        break;
                    case 10:
                        //sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(cb_DOSE_UNIT)) + "',";
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(tb_REMARK)) + "',";
                        break;
                    case 11:
                        sql_save += " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(tb_REF)) + "',";
                        break;
                }

                sql_save += " '',"
                     + " '',"
                     + " '',"
                     + " " + ((row % group_cnt) + 1).ToString() + ","
                     + " 'N',"
                     + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + SubSeq + "' AND DTL_CLS_A_CM = CM1.MODULE AND DTL_CLS_B_CM = CM2.MODULE), DATE()),"
                     + " IFNULL((SELECT FRST_REG_USR FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + SubSeq + "' AND DTL_CLS_A_CM = CM1.MODULE AND DTL_CLS_B_CM = CM2.MODULE), '" + Variable.SYS_USER_NAME + "'),"
                     + " DATE(),"
                     + " '" + Variable.SYS_USER_NAME + "' "
                     + "FROM " + Variable.CD_MST + " CM1 "
                     + "INNER JOIN " + Variable.CD_MST + " CM2 ON CM1.CD = CM2.PAR_CD "
                     + "WHERE CM1.MODULE = 'DTL_CLS_A' AND CM1.CD = 'SUB_TOXICITY' AND CM2.ORDR = '" + ((row % group_cnt) + 1).ToString() + "' ";
            }

            return sql_save;
        }

        private void cb_DOSE_UNIT_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox == null || e.Index < 0) return;

            // 선택된 항목의 텍스트와 백그라운드 색상
            string text = comboBox.GetItemText(comboBox.Items[e.Index]);
            Color backColor = ((e.State & DrawItemState.Selected) == DrawItemState.Selected) ? SystemColors.Highlight : SystemColors.Window;

            // 텍스트의 크기와 위치 계산
            Size textSize = TextRenderer.MeasureText(text, comboBox.Font);
            Rectangle textRect = new Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);

            // ComboBox의 드롭다운 버튼 크기 계산
            int buttonWidth = SystemInformation.VerticalScrollBarWidth;
            if (comboBox.RightToLeft == RightToLeft.Yes)
                textRect.X += buttonWidth;
            textRect.Width -= buttonWidth;

            // 텍스트가 너무 길 경우 줄바꿈 처리
            int lineHeight = TextRenderer.MeasureText("A", comboBox.Font).Height;
            int lineCount = (int)Math.Ceiling((double)textSize.Width / textRect.Width);
            if (lineCount > 1)
            {
                text = text.Replace(" ", "\n");
                lineHeight = textSize.Height;
                textSize = TextRenderer.MeasureText(text, comboBox.Font);
            }

            // 백그라운드 색상으로 채우기
            using (Brush brush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            // 텍스트 그리기
            TextRenderer.DrawText(e.Graphics, text, comboBox.Font, textRect, comboBox.ForeColor, TextFormatFlags.WordBreak);

            // 포커스 된 경우 박스 그리기
            if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
            {
                ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, Color.Black, backColor);
            }
        }
    }
}
