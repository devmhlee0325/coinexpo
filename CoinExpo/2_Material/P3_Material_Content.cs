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
    public partial class P3_Material_Content : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 부모 Control 참조
        P_MaterialEdit p_parent;

        private string S_SEQ = "";
        private string D_SEQ = "";
        private object[] arr_content = new object[5];

        public P3_Material_Content(UserControl uc_parent, string sub_seq, string dtl_seq)
        {
            InitializeComponent();

            // 부모 Control 참조
            p_parent = (P_MaterialEdit)uc_parent;

            // 변수 설정
            S_SEQ = sub_seq;
            D_SEQ = dtl_seq;

            Init_Control();
            Init_ContentList();
        }

        private void P3_Material_Content_Load(object sender, EventArgs e)
        {
            // 보기모드 설정
            if (p_parent.GET_STATE == Variable.MENU_VUE)
            {
                new Function.TableHelper().ControlReadOnly(TablePanel_Main);
                //checkBox1.Appearance = Appearance.Button;
                //checkBox1.FlatStyle = FlatStyle.Flat;
                //checkBox1.FlatAppearance.BorderSize = 0;

                pictureBox_TableLine22.BackColor = Color.SlateGray;
            }
            else
            {
                //checkBox1.Appearance = Appearance.Normal;
                //checkBox1.FlatStyle = FlatStyle.Standard;
                new Function.TableHelper().CheckBoxEnable(TablePanel_Main);
            }

            // 수정모드 설정
            if (p_parent.GET_STATE == Variable.MENU_EDT)
            {
                pictureBox_TableLine22.BackColor = Color.DarkOrange;
            }
        }

        private void Init_Control()
        {
            // CheckBox 설정
            checkBox1.Text = D_SEQ;

            // Array 설정
            arr_content = new object[] { comboBox_T22V01, textBox_T22V02, textBox_T22V03, textBox_T22V04, textBox_T22V05 };

            // ComboBox 설정
            DataTable dt_cm = (DataTable)conn.LoadQueryTable("SELECT * FROM " + Variable.CD_MST + "");
            var dr_subtype = dt_cm.Select("MODULE = 'SUB_TYPE'");
            new WinFormHelper.Control.ComboBoxHelper(comboBox_T22V01, dr_subtype, "CD", "CD_DESC_RPRS", "선택");
        }

        private void Init_ContentList()
        {
            // 물질함량정보
            string sql_list = Query.Material.LoadDetail("SUB_NO_CONTENT", S_SEQ, D_SEQ);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { return; }

            // 데이터 입력
            comboBox_T22V01.SelectedValue = ds_list.Tables[0].Rows[0]["DTL_VAL"].ToString();
            textBox_T22V02.Text = ds_list.Tables[0].Rows[1]["DTL_VAL"].ToString();
            textBox_T22V03.Text = ds_list.Tables[0].Rows[2]["DTL_VAL"].ToString();
            textBox_T22V04.Text = ds_list.Tables[0].Rows[3]["DTL_VAL"].ToString();
            textBox_T22V05.Text = ds_list.Tables[0].Rows[4]["DTL_VAL"].ToString();
        }

        private bool Validation_Save()
        {
            return true;
        }

        internal bool Save(int idx)
        {
            // 예외처리
            if (!Validation_Save()) { return false; }

            // 저장 쿼리문 작성
            string sql_save = Query.Material.SaveDetail("SUB_NO_CONTENT", S_SEQ, (idx + 1).ToString(), arr_content);
            conn.SaveQuery(sql_save);
            return true;
        }
    }
}
