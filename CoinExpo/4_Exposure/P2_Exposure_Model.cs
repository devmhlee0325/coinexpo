using System;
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
    public partial class P2_Exposure_Model : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        P1_ExposureEdit p_parent;

        private string exp_seq = "";

        public P2_Exposure_Model(object control)
        {
            InitializeComponent();

            p_parent = (P1_ExposureEdit)control;
        }

        private void Setup()
        {
            WireViewEvents();

            Setup_ButtonImage();
            Set_ComboBox();
            Set_CheckBox();
        }

        private void WireViewEvents()
        {
            cb_NIER_MODEL.SelectionChangeCommitted += new EventHandler(NIER_MODEL_SelectionChangeCommitted);
            cb_CONSEXPO_MODEL.SelectionChangeCommitted += new EventHandler(CONSEXPO_MODEL_SelectionChangeCommitted);
            cb_CEM_MODEL.SelectionChangeCommitted += new EventHandler(CEM_MODEL_SelectionChangeCommitted);
            Btn_Refresh.Click += new EventHandler(Btn_Refresh_Click);

            ck_NIER.CheckedChanged += new EventHandler(ck_NIER_CheckedChanged);
            ck_CONSEXPO.CheckedChanged += new EventHandler(ck_CONSEXPO_CheckedChanged);
            ck_CEM.CheckedChanged += new EventHandler(ck_CEM_CheckedChanged);
            ck_SPRAYEXPO.CheckedChanged += new EventHandler(ck_SPRAYEXPO_CheckedChanged);
        }
        private void Setup_ButtonImage()
        {
            new WinFormHelper.Control.ImageButtonHelper(Btn_Refresh, Resource.REF.basic, Resource.REF.mouse, Resource.REF.press);
            
        }

        private void Set_ComboBox()
        {
            // ComboBox 속성
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_NIER_MODEL, "EXP_SCNR", "AND PAR_CD = 'N' AND DEL_YN = 'N'");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_CONSEXPO_MODEL, "EXP_SCNR", "AND PAR_CD = 'I' AND DEL_YN = 'N'");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_CEM_MODEL, "EXP_SCNR", "AND PAR_CD = 'C' AND DEL_YN = 'N'");
        }

        private void Set_CheckBox()
        {
            ck_NIER.Checked = false;
            ck_CONSEXPO.Checked = false;
            ck_CEM.Checked = false;
            ck_SPRAYEXPO.Checked = true;
        }

        private void Init_Control()
        {
            // 수정모드 설정
            //if (p_parent.GET_STATE == Variable.MENU_EDT || p_parent.GET_STATE == Variable.MENU_VUE)
            //{
            //    exp_seq = p_parent.GET_PARAM[0].PadLeft(6, '0');
            //}
            //else if (p_parent.GET_STATE == Variable.MENU_REG)
            //{
            //    p_parent.GET_PARAM = null;
            //    //제품 ID 자동 생성
            //    DataSet ds_exp = (DataSet)conn.LoadQuery("SELECT COUNT(*)+1 AS NEWID FROM " + Variable.EXP_INF);
            //    exp_seq = ds_exp.Tables[0].Rows[0]["NEWID"].ToString().PadLeft(6, '0');
            //}
        }

        public void Init_ExpModel()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { return; }

            string sql_list = " SELECT SCNR_CD FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND DEL_YN = 'N' GROUP BY SCNR_CD ";

            DevExpressHelper.Loading.Open();

            DataTable dt_group = (DataTable)conn.LoadQueryTable(sql_list);

            if(dt_group != null && dt_group.Rows.Count > 0)
            {
                var obj = dt_group.Select().Select(x => x["SCNR_CD"]).ToArray();

                if (obj != null)
                {
                    string[] str_obj = obj.Cast<string>().ToArray();

                    //Default
                    ck_NIER.Checked = true;
                    ck_CONSEXPO.Checked = true;
                    ck_CEM.Checked = true;
                    ck_SPRAYEXPO.Checked = true;

                    if (str_obj != null && str_obj.Length > 0)
                    {
                        for (int cnt = 0; cnt < str_obj.Length; cnt++)
                        {
                            if (str_obj[cnt].Contains("N"))
                                ck_NIER.Checked = false;
                            else if (str_obj[cnt].Contains("I"))
                                ck_CONSEXPO.Checked = false;
                            else if (str_obj[cnt].Contains("C"))
                                ck_CEM.Checked = false;
                            else if (str_obj[cnt].Contains("S"))
                                ck_SPRAYEXPO.Checked = false;
                        }
                    }
                }
            }

            if (dt_group != null && dt_group.Rows.Count > 0)
            {
                for(int row = 0; row < dt_group.Rows.Count; row++)
                {
                    string code = dt_group.Rows[row]["SCNR_CD"].ToString();

                    if(code.Contains("N"))
                    {
                        cb_NIER_MODEL.SelectedValue = code;
                        // 수식이미지 설정
                        try { new Fn_InputFormulaImage(pb_NIER, code); } catch { }
                    }
                    else if(code.Contains("I"))
                    {
                        cb_CONSEXPO_MODEL.SelectedValue = code;
                        // 수식이미지 설정
                        try { new Fn_InputFormulaImage(pb_CONSEXPO, code); } catch { }
                    }
                    else if (code.Contains("C"))
                    {
                        cb_CEM_MODEL.SelectedValue = code;
                        // 수식이미지 설정
                        try { new Fn_InputFormulaImage(pb_CEM, code); } catch { }
                    }
                    else if (code.Contains("S"))
                    {
                        cb_SPRAY_MODEL.SelectedValue = code;
                        // 수식이미지 설정
                        //try { new Fn_InputFormulaImage(pb_NIER, code); } catch { }
                    }
                }
            }

            DevExpressHelper.Loading.Close();
        }

        internal bool Save()
        {
            // 예외처리
            if (!Validation_Save()) { return false; }

            // FACTOR 선택 초기화
            conn.SaveQuery("UPDATE " + Variable.EXP_SCNR + " SET DEL_YN = 'Y' WHERE EXP_SEQ = '" + exp_seq + "'");

            string sql_save = "";
            if(!ck_NIER.Checked)
            {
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
            }
            else
            {
                sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'N%'";
                conn.SaveQuery(sql_save);
            }

            if (!ck_CONSEXPO.Checked)
            {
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
            }
            else
            {
                sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'I%'";
                conn.SaveQuery(sql_save);
            }

            if (!ck_CEM.Checked)
            {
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
            }
            else
            {
                sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'C%'";
                conn.SaveQuery(sql_save);
            }

            if (!ck_SPRAYEXPO.Checked)
            {
                if (cb_SPRAY_MODEL.SelectedIndex > 0)
                {
                    string code = cb_SPRAY_MODEL.SelectedValue.ToString();
                    sql_save = Query.Exposure.SaveFactor(exp_seq, code);

                    conn.SaveQuery(sql_save);
                }
                else
                {
                    sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'S%'";
                    conn.SaveQuery(sql_save);
                }
            }
            else
            {
                sql_save = "DELETE FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD LIKE 'S%'";
                conn.SaveQuery(sql_save);
            }

            return true;
        }

        private bool Validation_Save()
        {
            string str_err = "";

            // 임시: 물질분류/코드 행 숨김
            if (ck_NIER.Checked && ck_CONSEXPO.Checked && ck_CEM.Checked)
            {
                FluentForm.FluentMessageBox.Show("노출모델을 선택하세요.", "알림");
                return false;
            }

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

            return true;
        }

        private void P2_Exposure_Model_Load(object sender, EventArgs e)
        {
            exp_seq = p_parent.GET_PARAM[0];

            Setup();

            Init_Control();
            Init_ExpModel();
        }

        private void NIER_MODEL_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(cb_NIER_MODEL.SelectedIndex > 0)
            {
                // 수식이미지 설정
                try { new Fn_InputFormulaImage(pb_NIER, cb_NIER_MODEL.SelectedValue.ToString()); } catch { }
            }
            else       
                pb_NIER.Image = null;
        }

        private void CONSEXPO_MODEL_SelectionChangeCommitted(object sender, EventArgs e)
        {

            if (cb_CONSEXPO_MODEL.SelectedIndex > 0)
            {
                // 수식이미지 설정
                try { new Fn_InputFormulaImage(pb_CONSEXPO, cb_CONSEXPO_MODEL.SelectedValue.ToString()); } catch { }
            }
            else
                pb_CONSEXPO.Image = null;

        }

        private void CEM_MODEL_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cb_CEM_MODEL.SelectedIndex > 0)
            {
                // 수식이미지 설정
                try { new Fn_InputFormulaImage(pb_CEM, cb_CEM_MODEL.SelectedValue.ToString()); } catch { }
            }
            else
                pb_CEM.Image = null;
        }

        private void Btn_Refresh_Click(object sender, EventArgs e)
        {
            Set_ComboBox();
            Set_CheckBox();
            pb_NIER.Image = null;
            pb_CONSEXPO.Image = null;
            pb_CEM.Image = null;
            pb_SPRAYEXPO.Image = null;
        }

        private void ck_NIER_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_NIER.Checked)
            {
                tableLayoutPanel1.Enabled = false;

                cb_NIER_MODEL.SelectedIndex = 0;
                pb_NIER.Image = null;
            }
            else
            {
                tableLayoutPanel1.Enabled = true;
            }
        }

        private void ck_CONSEXPO_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_CONSEXPO.Checked)
            {
                tableLayoutPanel2.Enabled = false;

                cb_CONSEXPO_MODEL.SelectedIndex = 0;
                pb_CONSEXPO.Image = null;
            }
            else
            {
                tableLayoutPanel2.Enabled = true;
            }
        }

        private void ck_CEM_CheckedChanged(object sender, EventArgs e)
        {
            if(ck_CEM.Checked)
            {
                tableLayoutPanel5.Enabled = false;

                cb_CEM_MODEL.SelectedIndex = 0;
                pb_CEM.Image = null;
            }
            else
            {
                tableLayoutPanel5.Enabled = true;
            }
        }

        private void ck_SPRAYEXPO_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_SPRAYEXPO.Checked)
            {
                tableLayoutPanel7.Enabled = false;

                pb_SPRAYEXPO.Image = null;
            }
            else
            {
                tableLayoutPanel7.Enabled = true;
            }
        }
    }
}
