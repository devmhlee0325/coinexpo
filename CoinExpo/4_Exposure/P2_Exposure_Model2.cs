using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoinExpo._4_Exposure
{
    public partial class P2_Exposure_Model2 : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        P1_ExposureEdit p_parent;

        private string exp_seq = "";

        public P2_Exposure_Model2(object control)
        {
            InitializeComponent();

            p_parent = (P1_ExposureEdit)control;

        }

        private void Setup()
        {
            Setup_ButtonImage();

            Set_ComboBox();
            //Set_CheckBox();
        }

        private void Setup_ButtonImage()
        {
            new WinFormHelper.Control.ImageButtonHelper(Btn_Refresh, Resource.REF.basic, Resource.REF.mouse, Resource.REF.press);

        }

        private void Set_ComboBox()
        {
            // ComboBox 속성
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_NIER_MODEL, "EXP_SCNR", "AND PAR_CD = 'N' AND DEL_YN = 'N'", "CD_DESC_RPRS", "선택 안함");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_CONSEXPO_MODEL, "EXP_SCNR", "AND PAR_CD = 'I' AND DEL_YN = 'N'", "CD_DESC_RPRS", "선택 안함");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_CEM_MODEL, "EXP_SCNR", "AND PAR_CD = 'C' AND DEL_YN = 'N'", "CD_DESC_RPRS", "선택 안함");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_COINEXPO_MODEL, "EXP_SCNR", "AND PAR_CD = 'E' AND DEL_YN = 'N'", "CD_DESC_RPRS", "선택 안함");
        }

        private void Set_Algorithms()
        {
            //제형1/제형2 선택된 값 찾기
            string sql = " SELECT PROD_FORM1_CM, PROD_FORM2_CM FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' ";

            var data = (DataSet)conn.LoadQuery(sql);
            //조건에 맞는 알고리즘 자동 선택

            if(data != null && data.Tables[0].Rows.Count > 0)
            {
                string form1 = data.Tables[0].Rows[0]["PROD_FORM1_CM"].ToString();
                string form2 = data.Tables[0].Rows[0]["PROD_FORM2_CM"].ToString();

                if(form1 == "PF01" && form2 == "PF0101")
                {
                    if(cb_NIER_MODEL.SelectedIndex <= 0)
                    {
                        cb_NIER_MODEL.SelectedValue = "N04";
                    }

                    if (cb_CONSEXPO_MODEL.SelectedIndex <= 0 )
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = "I04";
                    }

                    if (cb_CEM_MODEL.SelectedIndex <= 0 )
                    {
                        cb_CEM_MODEL.SelectedValue = "C01";
                    }

                    if (cb_COINEXPO_MODEL.SelectedIndex <= 0 )
                    {
                        cb_COINEXPO_MODEL.SelectedValue = "E01";
                    }
                }
                else if (form1 == "PF01" && form2 == "PF0109")
                {
                    if (cb_NIER_MODEL.SelectedIndex <= 0)
                    {
                        cb_NIER_MODEL.SelectedValue = "N04";
                    }

                    if (cb_CONSEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = "I04";
                    }

                    if (cb_CEM_MODEL.SelectedIndex <= 0)
                    {
                        cb_CEM_MODEL.SelectedValue = "C01";
                    }

                    if (cb_COINEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_COINEXPO_MODEL.SelectedValue = "E01";
                    }
                }
                else if(form1 == "PF01" && form2 == "PF0102")
                {
                    if (cb_NIER_MODEL.SelectedIndex <= 0 )
                    {
                        cb_NIER_MODEL.SelectedValue = "N05";
                    }

                    if (cb_CONSEXPO_MODEL.SelectedIndex <= 0 )
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = "I05";
                    }

                    if (cb_CEM_MODEL.SelectedIndex <= 0)
                    {
                        cb_CEM_MODEL.SelectedValue = "C01";
                    }

                    if (cb_COINEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_COINEXPO_MODEL.SelectedValue = "E01";
                    }
                }
                else if (form1 == "PF01" && form2 == "PF0110")
                {
                    if (cb_NIER_MODEL.SelectedIndex <= 0)
                    {
                        cb_NIER_MODEL.SelectedValue = "N05";
                    }

                    if (cb_CONSEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = "I05";
                    }

                    if (cb_CEM_MODEL.SelectedIndex <= 0)
                    {
                        cb_CEM_MODEL.SelectedValue = "C01";
                    }

                    if (cb_COINEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_COINEXPO_MODEL.SelectedValue = "E01";
                    }
                }
                else if (form1 == "PF01" && (form2 == "PF0103" || form2 == "PF0104" || form2 == "PF0105" || form2 == "PF0106"))
                {
                    if (cb_NIER_MODEL.SelectedIndex <= 0)
                    {
                        cb_NIER_MODEL.SelectedValue = "N03";
                    }

                    if (cb_CONSEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = "I03";
                    }                    

                    if (cb_COINEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_COINEXPO_MODEL.SelectedValue = "E03";
                    }
                }

                else if (form1 == "PT02" 
                    && (form2 == "PF0201" || form2 == "PF0202" || form2 == "PF0203" || form2 == "PF0205" || form2 == "PF0206" || form2 == "PF0207" || form2 == "PF0201"
                        || form2 == "PF0210" || form2 == "PF0211" || form2 == "PF0214"))
                {
                    if (cb_NIER_MODEL.SelectedIndex <= 0)
                    {
                        cb_NIER_MODEL.SelectedValue = "N03";
                    }

                    if (cb_CONSEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = "I03";
                    }

                    if (cb_COINEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_COINEXPO_MODEL.SelectedValue = "E03";
                    }
                }
                else if (form1 == "PT02" && (form2 == "PF0204" || form2 == "PF0208" || form2 == "PF0209" || form2 == "PF0212" || form2 == "PF0213" || form2 == "PF0215"))
                {
                    if (cb_NIER_MODEL.SelectedIndex <= 0)
                    {
                        cb_NIER_MODEL.SelectedValue = "N08";
                    }

                    if (cb_CONSEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = "I08";
                    }

                    if (cb_COINEXPO_MODEL.SelectedIndex <= 0)
                    {
                        cb_COINEXPO_MODEL.SelectedValue = "E04";
                    }
                }
            }
        }

        private void Refresh_Algorithms()
        {
            //제형1/제형2 선택된 값 찾기
            string sql = " SELECT PROD_FORM1_CM, PROD_FORM2_CM FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + p_parent.GET_PARAM[0] + "' ";

            var data = (DataSet)conn.LoadQuery(sql);
            //조건에 맞는 알고리즘 자동 선택

            if (data != null && data.Tables[0].Rows.Count > 0)
            {
                string form1 = data.Tables[0].Rows[0]["PROD_FORM1_CM"].ToString();
                string form2 = data.Tables[0].Rows[0]["PROD_FORM2_CM"].ToString();

                if (form1 == "PF01" && form2 == "PF0101")
                {
                    cb_NIER_MODEL.SelectedValue = "N04";
                    cb_CONSEXPO_MODEL.SelectedIndex = 0;
                    cb_CEM_MODEL.SelectedValue = "C01";
                    cb_COINEXPO_MODEL.SelectedValue = "E01";
                }
                else if (form1 == "PF01" && form2 == "PF0102")
                {
                    cb_NIER_MODEL.SelectedValue = "N05";
                    cb_CONSEXPO_MODEL.SelectedIndex = 0;
                    cb_CEM_MODEL.SelectedIndex = 0;
                    cb_COINEXPO_MODEL.SelectedValue = "E01";
                }
                else if (form1 == "PT02" && form2 == "PF0201")
                {
                    cb_NIER_MODEL.SelectedValue = "N03";
                    cb_CONSEXPO_MODEL.SelectedIndex = 0;
                    cb_CEM_MODEL.SelectedIndex = 0;
                    cb_COINEXPO_MODEL.SelectedIndex = 0;
                }
                else if (form1 == "PT02" && form2 == "PF0204")
                {
                    cb_NIER_MODEL.SelectedValue = "N08";
                    cb_CONSEXPO_MODEL.SelectedIndex = 0;
                    cb_CEM_MODEL.SelectedIndex = 0;
                    cb_COINEXPO_MODEL.SelectedIndex = 0;
                }
                else
                {
                    cb_NIER_MODEL.SelectedIndex = 0;
                    cb_CONSEXPO_MODEL.SelectedIndex = 0;
                    cb_CEM_MODEL.SelectedIndex = 0;
                    cb_COINEXPO_MODEL.SelectedIndex = 0;
                }
            }
        }

        private void Set_CheckBox()
        {
            ck_NIER.Checked = false;
            ck_CONSEXPO.Checked = false;
            ck_CEM.Checked = false;
            //ck_SPRAYEXPO.Checked = true;
            ck_COINEXPO.Checked = false;
        }



        public void Init_ExpModel()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { return; }

            string sql_list = " SELECT SCNR_CD FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND DEL_YN = 'N' GROUP BY SCNR_CD ";

            DevExpressHelper.Loading.Open();

            DataTable dt_group = (DataTable)conn.LoadQueryTable(sql_list);

            //if (dt_group != null && dt_group.Rows.Count > 0)
            //{
            //    var obj = dt_group.Select().Select(x => x["SCNR_CD"]).ToArray();

            //    if (obj != null)
            //    {
            //        string[] str_obj = obj.Cast<string>().ToArray();

            //        //Default
            //        ck_NIER.Checked = true;
            //        ck_CONSEXPO.Checked = true;
            //        ck_CEM.Checked = true;
            //        ck_SPRAYEXPO.Checked = true;
            //        ck_COINEXPO.Checked = true;

            //        if (str_obj != null && str_obj.Length > 0)
            //        {
            //            for (int cnt = 0; cnt < str_obj.Length; cnt++)
            //            {
            //                if (str_obj[cnt].Contains("N"))
            //                    ck_NIER.Checked = false;
            //                else if (str_obj[cnt].Contains("I"))
            //                    ck_CONSEXPO.Checked = false;
            //                else if (str_obj[cnt].Contains("C"))
            //                    ck_CEM.Checked = false;
            //                else if (str_obj[cnt].Contains("S"))
            //                    ck_SPRAYEXPO.Checked = false;
            //                else if (str_obj[cnt].Contains("E"))
            //                    ck_COINEXPO.Checked = false;
            //            }
            //        }
            //    }
            //}

            if (dt_group != null && dt_group.Rows.Count > 0)
            {
                for (int row = 0; row < dt_group.Rows.Count; row++)
                {
                    string code = dt_group.Rows[row]["SCNR_CD"].ToString();

                    if (code.Contains("N"))
                    {
                        cb_NIER_MODEL.SelectedValue = code;
                        // 수식이미지 설정
                        //try { new Fn_InputFormulaImage(pb_NIER, code); } catch { }
                    }
                    else if (code.Contains("I"))
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = code;
                        // 수식이미지 설정
                        //try { new Fn_InputFormulaImage(pb_CONSEXPO, code); } catch { }
                    }
                    else if (code.Contains("C"))
                    {
                        cb_CEM_MODEL.SelectedValue = code;
                        // 수식이미지 설정
                        //try { new Fn_InputFormulaImage(pb_CEM, code); } catch { }
                    }
                    else if (code.Contains("E"))
                    {
                        cb_COINEXPO_MODEL.SelectedValue = code;
                    }
                }
            }

            Set_Algorithms();

            DevExpressHelper.Loading.Close();
        }
        private bool Validation_Save()
        {
            string str_err = "";

            //// 임시: 물질분류/코드 행 숨김
            //if (ck_NIER.Checked && ck_CONSEXPO.Checked && ck_CEM.Checked && ck_COINEXPO.Checked)
            //{
            //    FluentForm.FluentMessageBox.Show("노출모델을 선택하세요.", "알림");
            //    return false;
            //}

            if (!ck_NIER.Checked && cb_NIER_MODEL.SelectedIndex <= 0)
            {
                FluentForm.FluentMessageBox.Show("NIER 모델을 선택하세요.", "알림");
                return false;
            }

            if (!ck_CONSEXPO.Checked && cb_CONSEXPO_MODEL.SelectedIndex <= 0)
            {
                FluentForm.FluentMessageBox.Show("ConsExpo 모델을 선택하세요.", "알림");
                return false;
            }

            if (!ck_CEM.Checked && cb_CEM_MODEL.SelectedIndex <= 0)
            {
                FluentForm.FluentMessageBox.Show("CEM 모델을 선택하세요.", "알림");
                return false;
            }

            if (!ck_COINEXPO.Checked && cb_COINEXPO_MODEL.SelectedIndex <= 0)
            {
                FluentForm.FluentMessageBox.Show("CoInExpo 모델을 선택하세요.", "알림");
                return false;
            }

            return true;
        }
        internal bool Save()
        {
            // 예외처리
            //if (!Validation_Save()) { return false; }

            // FACTOR 선택 초기화
            conn.SaveQuery("UPDATE " + Variable.EXP_SCNR + " SET DEL_YN = 'Y' WHERE EXP_SEQ = '" + exp_seq + "'");

            string sql_save = "";

            if (cb_NIER_MODEL.SelectedIndex > 0)
            {
                string code = cb_NIER_MODEL.SelectedValue.ToString();
                sql_save = Query.Exposure.SaveFactor(exp_seq, code);

                conn.SaveQuery(sql_save);
            }
            else
            {
                sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'N%'";
                conn.SaveQuery(sql_save);
            }

            if (cb_CONSEXPO_MODEL.SelectedIndex > 0)
            {
                string code = cb_CONSEXPO_MODEL.SelectedValue.ToString();
                sql_save = Query.Exposure.SaveFactor(exp_seq, code);

                conn.SaveQuery(sql_save);
            }
            else
            {
                sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'I%'";
                conn.SaveQuery(sql_save);
            }

            if (cb_CEM_MODEL.SelectedIndex > 0)
            {
                string code = cb_CEM_MODEL.SelectedValue.ToString();
                sql_save = Query.Exposure.SaveFactor(exp_seq, code);

                conn.SaveQuery(sql_save);
            }
            else
            {
                sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'C%'";
                conn.SaveQuery(sql_save);
            }

            if (cb_COINEXPO_MODEL.SelectedIndex > 0)
            {
                string code = cb_COINEXPO_MODEL.SelectedValue.ToString();
                sql_save = Query.Exposure.SaveFactor(exp_seq, code);

                conn.SaveQuery(sql_save);
            }
            else
            {
                sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'E%'";
                conn.SaveQuery(sql_save);
            }

            //if (!ck_NIER.Checked)
            //{
            //    if (cb_NIER_MODEL.SelectedIndex > 0)
            //    {
            //        string code = cb_NIER_MODEL.SelectedValue.ToString();
            //        sql_save = Query.Exposure.SaveFactor(exp_seq, code);

            //        conn.SaveQuery(sql_save);
            //    }
            //    else
            //    {
            //        sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'N%'";
            //        conn.SaveQuery(sql_save);
            //    }
            //}
            //else
            //{
            //    sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'N%'";
            //    conn.SaveQuery(sql_save);
            //}

            //if (!ck_CONSEXPO.Checked)
            //{
            //    if (cb_CONSEXPO_MODEL.SelectedIndex > 0)
            //    {
            //        string code = cb_CONSEXPO_MODEL.SelectedValue.ToString();
            //        sql_save = Query.Exposure.SaveFactor(exp_seq, code);

            //        conn.SaveQuery(sql_save);
            //    }
            //    else
            //    {
            //        sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'I%'";
            //        conn.SaveQuery(sql_save);
            //    }
            //}
            //else
            //{
            //    sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'I%'";
            //    conn.SaveQuery(sql_save);
            //}

            //if (!ck_CEM.Checked)
            //{
            //    if (cb_CEM_MODEL.SelectedIndex > 0)
            //    {
            //        string code = cb_CEM_MODEL.SelectedValue.ToString();
            //        sql_save = Query.Exposure.SaveFactor(exp_seq, code);

            //        conn.SaveQuery(sql_save);
            //    }
            //    else
            //    {
            //        sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'C%'";
            //        conn.SaveQuery(sql_save);
            //    }
            //}
            //else
            //{
            //    sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'C%'";
            //    conn.SaveQuery(sql_save);
            //}

            //if (!ck_SPRAYEXPO.Checked)
            //{
            //    if (cb_SPRAY_MODEL.SelectedIndex > 0)
            //    {
            //        string code = cb_SPRAY_MODEL.SelectedValue.ToString();
            //        sql_save = Query.Exposure.SaveFactor(exp_seq, code);

            //        conn.SaveQuery(sql_save);
            //    }
            //    else
            //    {
            //        sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'S%'";
            //        conn.SaveQuery(sql_save);
            //    }
            //}
            //else
            //{
            //    sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'S%'";
            //    conn.SaveQuery(sql_save);
            //}

            //if (!ck_COINEXPO.Checked)
            //{
            //    if (cb_COINEXPO_MODEL.SelectedIndex > 0)
            //    {
            //        string code = cb_COINEXPO_MODEL.SelectedValue.ToString();
            //        sql_save = Query.Exposure.SaveFactor(exp_seq, code);

            //        conn.SaveQuery(sql_save);
            //    }
            //    else
            //    {
            //        sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'E%'";
            //        conn.SaveQuery(sql_save);
            //    }
            //}
            //else
            //{
            //    sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'E%'";
            //    conn.SaveQuery(sql_save);
            //}

            return true;
        }

        private void ck_NIER_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_NIER.Checked)
            {
                cb_NIER_MODEL.Enabled = false;

                cb_NIER_MODEL.SelectedIndex = 0;
                //pb_NIER.Image = null;
            }
            else
            {
                cb_NIER_MODEL.Enabled = true;                
            }
        }

        private void ck_CONSEXPO_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_CONSEXPO.Checked)
            {
                cb_CONSEXPO_MODEL.Enabled = false;

                cb_CONSEXPO_MODEL.SelectedIndex = 0;
                //pb_CONSEXPO.Image = null;
            }
            else
            {
                cb_CONSEXPO_MODEL.Enabled = true;
            }
        }

        private void ck_CEM_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_CEM.Checked)
            {
                cb_CEM_MODEL.Enabled = false;


                cb_CEM_MODEL.SelectedIndex = 0;
                //pb_CEM.Image = null;
            }
            else
            {
                cb_CEM_MODEL.Enabled = true;
            }
        }

        private void ck_COINEXPO_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_COINEXPO.Checked)
            {
                cb_COINEXPO_MODEL.Enabled = false;

                cb_COINEXPO_MODEL.SelectedIndex = 0;
                //pb_NIER.Image = null;
            }
            else
            {
                cb_COINEXPO_MODEL.Enabled = true;
            }
        }

        private void cb_NIER_MODEL_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cb_NIER_MODEL.SelectedIndex > 0)
            {
                // 수식이미지 설정
                try { new Fn_InputFormulaImage(pb_PREVIEW, cb_NIER_MODEL.SelectedValue.ToString()); } catch { }
            }
        }

        private void cb_CONSEXPO_MODEL_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cb_CONSEXPO_MODEL.SelectedIndex > 0)
            {
                // 수식이미지 설정
                try { new Fn_InputFormulaImage(pb_PREVIEW, cb_CONSEXPO_MODEL.SelectedValue.ToString()); } catch { }
            }
        }

        private void cb_CEM_MODEL_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cb_CEM_MODEL.SelectedIndex > 0)
            {
                // 수식이미지 설정
                try { new Fn_InputFormulaImage(pb_PREVIEW, cb_CEM_MODEL.SelectedValue.ToString()); } catch { }
            }
        }

        private void Btn_Refresh_Click(object sender, EventArgs e)
        {
            //Set_ComboBox();
            Refresh_Algorithms();
            //Set_CheckBox();
            pb_PREVIEW.Image = null;
        }

        private void P2_Exposure_Model2_Load(object sender, EventArgs e)
        {
            exp_seq = p_parent.GET_PARAM[0];

            Setup();
            Init_ExpModel();
        }

        private void cb_COINEXPO_MODEL_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cb_COINEXPO_MODEL.SelectedIndex > 0)
            {
                // 수식이미지 설정
                try { new Fn_InputFormulaImage(pb_PREVIEW, cb_COINEXPO_MODEL.SelectedValue.ToString()); } catch { }
            }
        }
    }
}
