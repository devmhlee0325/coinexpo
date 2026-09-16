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
    public partial class P2_Material_Toxic : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 부모 Control 참조
        P_MaterialEdit p_parent;

        private static object[] arr_tox = new object[] { };

        private const int TABLE_ROW_HEIGHT = 253;

        public P2_Material_Toxic(UserControl uc_parent)
        {
            InitializeComponent();

            // 부모 Control 참조
            p_parent = (P_MaterialEdit)uc_parent;

            //Panel_Sub51.Visible = false;
            DevExpressHelper.Loading.Text("인체유해성-독성수치 처리중");
            Init_ToxicList();
            DevExpressHelper.Loading.Text();
            //Panel_Sub51.Visible = true;
        }

        private void P2_Material_Toxic_Load(object sender, EventArgs e)
        {
            // 보기모드 설정
            if (p_parent.GET_STATE == Variable.MENU_VUE)
            {
                new Function.TableHelper().ControlReadOnly(tablePanel51);
                flowPanel_Btn51.Visible = false;

                pictureBox_TableLine51.BackColor = Color.SlateGray;
            }
            else
                new Function.TableHelper().CheckBoxEnable(tablePanel51);

            // 수정모드 설정
            if (p_parent.GET_STATE == Variable.MENU_EDT)
            {
                pictureBox_TableLine51.BackColor = Color.DarkOrange;
            }
            // 유해성 분류 테이블 초기값
            //AddTableLastRows(Panel_Sub51, tablePanel51);

            // 이벤트 정의
            this.Btn_Add.Click += new System.EventHandler(this.Btn_Add_Click);
            this.Btn_Delete.Click += new System.EventHandler(this.Btn_Delete_Click);
            this.Btn_DeleteAll.Click += new System.EventHandler(this.Btn_DeleteAll_Click);
        }

        private void Init_ToxicList()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { label_NoContents.Visible = true; return; }

            // 모드 전환대비 배열 초기화
            arr_tox = new object[] { };

            // 독성수치
            string sql_list = Query.Material.LoadDetail("SUB_TOXICITY", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { label_NoContents.Visible = true; return; }

            var dr_list = ds_list.Tables[0].AsEnumerable().GroupBy(r => r.Field<string>("DTL_SEQ"));
            for (int row = 0; row < dr_list.Count(); row++)
            {
                //AddTableLastRows(Panel_Sub51, tablePanel51);
                AddHazardCategoryPanel(Panel_Sub51, tablePanel51);
            }

            //for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
            //{
            //    int rows = (row / 12) + 2, cols = row % 12;

            //    switch (cols)
            //    {
            //        case 0: case 1: case 2: case 3: case 4: case 5: case 7: case 10:
            //            ((ComboBox)tablePanel51.GetControlFromPosition(cols + 1, rows)).SelectedValue = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString();
            //            break;
            //        case 6: case 8: case 9: case 11:
            //            ((TextBox)tablePanel51.GetControlFromPosition(cols + 1, rows)).Text = ds_list.Tables[0].Rows[row]["DTL_VAL"].ToString();
            //            break;
            //    }
            //}

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel51, 1, 0);
        }

        private void AddHazardCategoryPanel(Panel panel, TableLayoutPanel table)
        {
            panel.Height += TABLE_ROW_HEIGHT + 1;
            table.Height += TABLE_ROW_HEIGHT + 1;
            table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, TABLE_ROW_HEIGHT));
            table.RowStyles[table.RowCount - 1].Height = TABLE_ROW_HEIGHT;

            CheckBox checkbox = new CheckBox();
            checkbox.Text = (table.RowCount - 1).ToString();
            checkbox.Checked = true;
            checkbox.Parent = table;
            checkbox.Dock = DockStyle.Fill;
            table.SetCellPosition(checkbox, new TableLayoutPanelCellPosition(0, table.RowCount - 1));

            P3_Material_HazardCategory view = new P3_Material_HazardCategory(p_parent.GET_PARAM[0], table.RowCount - 1);
            view.Parent = table;
            view.Dock = DockStyle.Fill;
            //view.Padding = new Padding(0);
            //if (p_parent.GET_STATE == Variable.MENU_VUE)
            //    view.Enabled = false;

            table.SetCellPosition(view, new TableLayoutPanelCellPosition(1, table.RowCount - 1));

            // TextBox MultiLine 이벤트
            new Function.ControlHelper().AutoConvertSize(view.tb_COND, this);
            new Function.ControlHelper().AutoConvertSize(view.tb_REF, this);
        }

        private void AddTableLastRows(Panel panel, TableLayoutPanel table)
        {
            ComboBox[] comboboxs = new ComboBox[] { new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox(), new ComboBox() };
            List<Control> ctrls = new List<Control> { new CheckBox(), comboboxs[0], comboboxs[1], comboboxs[2], comboboxs[3], comboboxs[4], comboboxs[5], new TextBox(), comboboxs[6], new TextBox(), new TextBox(), comboboxs[7], new TextBox() };

            new Function.TableHelper().AddLastRow(panel, table, ctrls, TABLE_ROW_HEIGHT);
            
            // ComboBox 속성
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[0], "TEST_TYPE", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[1], "ENDPOINT", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[2], "UP_SPECIES", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[3], "SPECIES", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[4], "SPECIES_SEX", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[5], "EXP_ROUTE", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[6], "EXP_SIGN", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(comboboxs[7], "DOSE_UNIT", "CD_DESC_RPRS", "선택");

            // ComboBox 이벤트
            comboboxs[2].SelectedValueChanged += (sender, e) => { new Function.ComboBoxHelper().Init_ComboBox_CDMST_UPCD(comboboxs[3], "SPECIES", comboboxs[2].SelectedValue.ToString()); };

            // TOXIC 배열 처리
            Array.Resize<object>(ref arr_tox, arr_tox.Length + 12);
            arr_tox[arr_tox.Length - 12] = ctrls[1];
            arr_tox[arr_tox.Length - 11] = ctrls[2];
            arr_tox[arr_tox.Length - 10] = ctrls[3];
            arr_tox[arr_tox.Length - 9] = ctrls[4];
            arr_tox[arr_tox.Length - 8] = ctrls[5];
            arr_tox[arr_tox.Length - 7] = ctrls[6];
            arr_tox[arr_tox.Length - 6] = ctrls[7];
            arr_tox[arr_tox.Length - 5] = ctrls[8];
            arr_tox[arr_tox.Length - 4] = ctrls[9];
            arr_tox[arr_tox.Length - 3] = ctrls[10];
            arr_tox[arr_tox.Length - 2] = ctrls[11];
            arr_tox[arr_tox.Length - 1] = ctrls[12];

            // ControlBox Decor
            foreach (var item in ctrls) { new Function.TableHelper().ControlBoxDecor(item); }

            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel51, 2, 0);
        }

        private void DelTableCheckRows(Panel panel, TableLayoutPanel table, bool flag_all = false)
        {
            for (int row = table.RowStyles.Count - 1; row >= 1; row--)
            {
                CheckBox box = (CheckBox)table.GetControlFromPosition(0, row);
                if (box.Checked || flag_all)
                {
                    new WinFormHelper.Control.TableHelper().DeleteRow(table, row);
                    panel.Height -= TABLE_ROW_HEIGHT;


                }
            }
            
            // Hazard CheckBox 초기화 설정
            new Function.TableHelper().CheckRowNumber(tablePanel51, 1, 0);
        }

        private bool Validation_Save()
        {
            return true;
        }

        internal bool Save()
        {
            // 예외처리
            if (!Validation_Save()) { return false; }

            // 이미 존재하는 값 초기화(삭제Y 처리)
            conn.SaveQuery(Query.Material.DeleteDetail("SUB_TOXICITY", p_parent.GET_PARAM[0]));

            // 저장 쿼리문 작성
            //string sql_tox = Query.Material.SaveDetail("SUB_TOXICITY", p_parent.GET_PARAM[0], 12, arr_tox);
            //conn.SaveQuery(sql_tox);

    //        string sql_tox = "INSERT OR REPLACE INTO " + Variable.SB_DTL + " "
    //                      + "(SUB_SEQ, DTL_CLS_A_CM, DTL_CLS_B_CM, DTL_SEQ, DTL_VAL, DTL_UNIT, DTL_REF, REMARK, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) ";

    //        if (tablePanel51.RowCount > 1)
    //        {
    //            for (int row = 1; row < tablePanel51.RowCount; row++)
    //            {
    //                var obj = (P3_Material_HazardCategory)tablePanel51.GetControlFromPosition(1, row);

    //                if (row != 1)
    //                    sql_tox += "UNION ALL ";

    //                sql_tox += obj.Save();
    //            }
    //        }
    //        else
    //            sql_tox = "";

    //        conn.SaveQuery(sql_tox);

            string sql_tox = "INSERT OR REPLACE INTO " + Variable.SB_DTL + " "
                + "(SUB_SEQ, DTL_CLS_A_CM, DTL_CLS_B_CM, DTL_SEQ, DTL_VAL, DTL_UNIT, DTL_REF, REMARK, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) ";

            if (tablePanel51.RowCount > 1)
            {
                int batchSize = 15; // 나눌 데이터 양을 조절합니다.
                int totalRows = tablePanel51.RowCount - 1;
                int rowsProcessed = 0;

                while (rowsProcessed < totalRows)
                {
                    int remainingRows = totalRows - rowsProcessed;
                    int rowsToProcess = Math.Min(batchSize, remainingRows);

                    StringBuilder sqlBatch = new StringBuilder();
                    for (int row = 1 + rowsProcessed; row <= rowsProcessed + rowsToProcess; row++)
                    {
                        var obj = (P3_Material_HazardCategory)tablePanel51.GetControlFromPosition(1, row);

                        if (row != 1 + rowsProcessed)
                            sqlBatch.Append(" UNION ALL ");

                        sqlBatch.Append(obj.Save());
                    }

                    // 나눠진 데이터를 삽입합니다.
                    conn.SaveQuery(sql_tox + sqlBatch.ToString());

                    rowsProcessed += rowsToProcess;
                }
            }

            return true;
        }

        private void Btn_Add_Click(object sender, EventArgs e)
        {
            DevExpressHelper.Loading.Open();
            DevExpressHelper.Loading.Text("인체유해성-독성수치 추가중");
            Panel_Sub51.Visible = false;
            //AddTableLastRows(Panel_Sub51, tablePanel51);
            AddHazardCategoryPanel(Panel_Sub51, tablePanel51);
            Panel_Sub51.Visible = true;
            DevExpressHelper.Loading.Text();
            DevExpressHelper.Loading.Close();

            if (tablePanel51.RowCount > 1) { label_NoContents.Visible = false; }
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            //  선택 된 정보가 있는지 확인
            if (!new Function.TableHelper().CheckRowFlag(tablePanel51, 1)) { FluentForm.FluentMessageBox.Show("선택 된 정보가 없습니다", "알림"); return; }

            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("선택 된 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelTableCheckRows(Panel_Sub51, tablePanel51); }

            if (tablePanel51.RowCount <= 1) { label_NoContents.Visible = true; }
        }

        private void Btn_DeleteAll_Click(object sender, EventArgs e)
        {
            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("모든 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelTableCheckRows(Panel_Sub51, tablePanel51, true); }

            if (tablePanel51.RowCount <= 1) { label_NoContents.Visible = true; }
        }
    }
}
