using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Data;
using System.Drawing;

namespace CoinExpo.Function
{
    internal class ComboBoxHelper
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        internal void Init_ComboBox_CDMST(ComboBox box, string module, string col_desc = "CD_DESC_RPRS", string str_default = "선택")
        {
            DataTable dt_cm = (DataTable)conn.LoadQueryTable("SELECT * FROM " + Variable.CD_MST + "");
            var dr_module = dt_cm.Select("MODULE = '" + module + "' AND DEL_YN = 'N'").CopyToDataTable();

            if(module == "HZ_RISK_SENTENCE")
                new WinFormHelper.Control.ComboBoxHelper(box, dr_module, "CD_DESC_RPRS", "CD", str_default);
            else
                new WinFormHelper.Control.ComboBoxHelper(box, dr_module, "CD", col_desc, str_default);
        }

        internal void Init_ComboBox_CDMST(ComboBox box, string where)
        {
            DataTable dt_cm = (DataTable)conn.LoadQueryTable(where);

            new WinFormHelper.Control.ComboBoxHelper(box, dt_cm, "CD", "CD_DESC_RPRS", "선택");
        }

        internal void Init_ComboBox_CDMST(ComboBox box, string module, string col_desc = "CD_DESC_RPRS")
        {
            DataTable dt_cm = (DataTable)conn.LoadQueryTable("SELECT * FROM " + Variable.CD_MST + "");
            var dr_module = dt_cm.Select("MODULE = '" + module + "'");
            new WinFormHelper.Control.ComboBoxHelper(box, dr_module, "CD", col_desc, "선택");
        }

        internal void Init_ComboBox_CDMST_CONDITION(ComboBox box, string module, string conditions, string col_desc = "CD_DESC_RPRS", string defaultTxt = "선택")
        {
            DataTable dt_cm = (DataTable)conn.LoadQueryTable("SELECT * FROM " + Variable.CD_MST + "");
            var dr_module = dt_cm.Select("MODULE = '" + module + "'" + conditions);
            new WinFormHelper.Control.ComboBoxHelper(box, dr_module, "CD", col_desc, defaultTxt);
        }


        internal void Init_ComboBox_PROD_NAME(ComboBox box, string prodclass, string prodtype, string prodform1, string prodform2, string col_desc = "CD_DESC_RPRS")
        {
            DataTable dt_cm = (DataTable)conn.LoadQueryTable("SELECT * FROM " + Variable.BH_PD_INF + "");
            var dr_module = dt_cm.Select("PROD_CLASS_CM = '" + prodclass + "' AND PROD_TYPE_CM = '" + prodtype + "' AND PROD_FORM1_CM = '" + prodform1 + "' AND PROD_FORM2_CM = '" + prodform2 + "' AND NOT LABEL_NM IN ('', NULL) ");
            new WinFormHelper.Control.ComboBoxHelper(box, dr_module, "PROD_SEQ", col_desc, "선택");
        }

        internal void Init_ComboBox_CDMST_UPCD(ComboBox box, string module, string up_cd, string col_desc = "CD_DESC_RPRS")
        {
            // 부모 코드 확인
            string up_code = up_cd.Replace("0", "");

            DataTable dt_cm = (DataTable)conn.LoadQueryTable("SELECT * FROM " + Variable.CD_MST + "");
            var dr_module = dt_cm.Select("MODULE = '" + module + "' AND CD LIKE '" + up_code + "%'");
            new WinFormHelper.Control.ComboBoxHelper(box, dr_module, "CD", col_desc, "선택");
        }

        internal void Init_ComboBox_CDMST_SENTENCE(ComboBox box, string module, string codes)
        {
            // SENTENCE 코드 확인
            string str_cd = "";
            DataTable dt_cd = (DataTable)conn.LoadQueryTable("SELECT ATTR1 FROM " + Variable.CD_MST + " WHERE MODULE = 'HAZAR_CLASS' AND CD = '" + codes + "'");
            if (dt_cd.Rows.Count == 0) { return; }

            foreach (var item in dt_cd.Rows[0]["ATTR1"].ToString().Split(';')) { str_cd += "'" + item + "',"; }
            str_cd = str_cd.Substring(0, str_cd.Length - 1);

            DataTable dt_cm = (DataTable)conn.LoadQueryTable("SELECT * FROM " + Variable.CD_MST + "");
            var dr_module = dt_cm.Select("MODULE = '" + module + "' AND CD IN (" + str_cd + ") ");
            new WinFormHelper.Control.ComboBoxHelper(box, dr_module, "CD", "CD_DESC_RPRS");
        }

        internal void Init_ComboBox_CDMST_SENTENCE(TextBox[] box, string module, string codes)
        {
            // SENTENCE 코드 확인
            string str_cd = "";
            DataTable dt_cd = (DataTable)conn.LoadQueryTable("SELECT ATTR1 FROM " + Variable.CD_MST + " WHERE MODULE = 'HAZAR_CLASS' AND CD = '" + codes + "'");
            if (dt_cd.Rows.Count == 0) { return; }

            foreach (var item in dt_cd.Rows[0]["ATTR1"].ToString().Split(';')) { str_cd += "'" + item + "',"; }
            str_cd = str_cd.Substring(0, str_cd.Length - 1);

            DataTable dt_cm = (DataTable)conn.LoadQueryTable("SELECT * FROM " + Variable.CD_MST + "");
            var dr_module = dt_cm.Select("MODULE = '" + module + "' AND CD IN (" + str_cd + ") ");

            // TextBox 생성
            //box[0].Text = dr_module[0].ItemArray[2].ToString();
            box[1].Text = dr_module[0].ItemArray[3].ToString();
            box[1].Multiline = true; // 여러 줄 입력 가능하도록 설정
            //box[1].ScrollBars = ScrollBars.Vertical; // 수직 스크롤바 설정
            box[1].Dock = DockStyle.Fill;
            box[1].Enabled = false;

            //// TextBox의 글꼴과 크기를 가져와서 글자 길이를 계산
            //Font font = box[1].Font;
            //Size textSize = TextRenderer.MeasureText(box[1].Text, font);

            //// TextBox에 입력한 문자열이 넓이를 초과하는 경우 개행하여 출력
            //if (textSize.Width > box[1].Width)
            //{
            //    string[] lines = box[1].Text.Split('\n'); // 개행 문자로 문자열 분리
            //    box[1].Clear(); // 기존 문자열 삭제

            //    foreach (string line in lines)
            //    {
            //        textSize = TextRenderer.MeasureText(line, font);

            //        if (textSize.Width > box[1].Width)
            //        {
            //            // TextBox의 넓이를 초과하는 문자열인 경우 개행하여 출력
            //            string[] words = line.Split(' ');

            //            foreach (string word in words)
            //            {
            //                string temp = box[1].Text + word + " ";
            //                textSize = TextRenderer.MeasureText(temp, font);

            //                if (textSize.Width > box[1].Width)
            //                {
            //                    box[1].AppendText(Environment.NewLine);
            //                }

            //                box[1].AppendText(word + " ");
            //            }
            //        }
            //        else
            //        {
            //            box[1].AppendText(line);
            //        }

            //        box[1].AppendText(Environment.NewLine); // 다음 줄로 개행
            //    }
            //}
            //else
            //{
            //    box[1].AppendText(box[1].Text);
            //}
        }

    }
}
