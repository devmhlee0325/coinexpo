using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

using System.Data;

namespace CoinExpo
{
    public partial class R0_Bdy_Report : DevExpress.XtraReports.UI.XtraReport
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        private string ra_id, seq_no, sc_group;
        
        private const int PANEL_WIDTH = 650;
        private const int PANEL_HEIGHT = 250;
        private const int PANEL_HEIGHT_GAP = 260;

        public R0_Bdy_Report(string id, string seq)
        {
            InitializeComponent();
            ra_id = id; seq_no = seq; sc_group = "";

            //Init_InputTitle();
            //Init_InputPD();
            //Init_InputBC();
            //Init_InputTX();
            //Init_InputSC();
        }

        //private void Init_InputTitle()
        //{
        //    // 초기화
        //    string sql_list = "";
        //    DataSet ds_list;
            
        //    xrLabel_Annex.Text = "";
        //    string str_annex = "";
        //    int num_annex = 1;
        //    int num_annex_sub = 1;
        //    bool flag_annex = false;

        //    // 회사명, 출력일 출력
        //    sql_list = " SELECT O.ORGAN_NAME, O.DELEGATOR_NAME, CM1.CODE_DESC_KOR || ' ' || CM2.CODE_DESC_KOR || ' ' || O.ADDRESS ADDRESS, O.AREA_CODE || ') ' || O.TEL TEL, O.COMMENT_INFO "
        //             + " FROM " + Variable.T_ORGAN + " O "
        //             + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM1 ON CM1.MODULE = 'SIDO' AND O.SIDO_CODE = CM1.CODE "
        //             + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM2 ON CM2.MODULE = 'SIGUNGU' AND O.SIGUNGU_CODE = CM2.CODE ";
        //    ds_list = (DataSet)conn.LoadQuery(sql_list);
        //    try { xrTableCell_DName.Text = ds_list.Tables[0].Rows[0]["ORGAN_NAME"].ToString() + ", " + ds_list.Tables[0].Rows[0]["TEL"].ToString(); } catch { }
        //    try { xrTableCell_DateInfo.Text = DateTime.Now.ToString("yyyy") + " " + new Set_XtraReport().fn_ConvertMonth(DateTime.Now.Month) + " " + DateTime.Now.ToString("dd"); } catch { }

        //    // 별첨 추가: 물리화학적특성
        //    sql_list = " SELECT CM.CODE_DESC_KOR AS NAME, "
        //             + "  BD.ATTRIBUTE1 AS U1, BD.ATTRIBUTE2 AS U2, BD.ATTRIBUTE3 AS U3, "
        //             + "  BS.ATTRIBUTE1 AS S1, BS.ATTRIBUTE2 AS S2, BS.ATTRIBUTE3 AS S3 "
        //             + " FROM " + Variable.T_BC_INFO + " B "
        //             + " LEFT OUTER JOIN " + Variable.T_BC_DETAIL + " BD ON BD.MODULE = '" + Variable.BC_STEP2 + "' AND B.BIOCIDE_ID = BD.BIOCIDE_ID "
        //             + " LEFT OUTER JOIN " + Variable.S_BC_DESC + " BS ON BS.MODULE = '" + Variable.BC_STEP2 + "' AND B.CAS_NO = BS.CAS_NO AND BD.CODE = BS.CODE "
        //             + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM ON CM.MODULE = 'BIOCIDE_CHAR' AND BD.CODE = CM.CODE "
        //             + " WHERE B.BIOCIDE_ID = '" + new Fn_CodeManager().Find_BCKey(ra_id) + "' ";
        //    ds_list = (DataSet)conn.LoadQuery(sql_list);
        //    str_annex = "[별첨" + num_annex + "] 물리화학적특성 변경값에 대한 출처\n";
        //    num_annex_sub = 1;
        //    for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
        //    {
        //        if (!(ds_list.Tables[0].Rows[row]["U1"].ToString() == ds_list.Tables[0].Rows[row]["S1"].ToString()))
        //        {
        //            str_annex += " 별첨" + num_annex + "-" + num_annex_sub + ". " + ds_list.Tables[0].Rows[row]["NAME"].ToString() + "\n";// + ": " + ds_list.Tables[0].Rows[row]["U3"].ToString()
        //            num_annex_sub++;
        //            flag_annex = true;
        //        }
        //    }
        //    if (flag_annex) { xrLabel_Annex.Text += str_annex + "\n"; str_annex = ""; num_annex++; }

        //    // 별첨 추가: 노출계수
        //    sql_list = " SELECT CM.CODE_DESC_KOR AS ROUTE_NAME, SI.NAME_KOR AS SC_NAME, FI.NAME_KOR AS FC_NAME, "
        //             + "  SF.FACTOR_VALUE AS VALUE, Sf.FACTOR_REFVALUE AS REFVALUE "
        //             + " FROM " + Variable.T_RA_INFO + " RA "
        //             + " LEFT OUTER JOIN " + Variable.T_SC_FACTOR + " SF ON RA.ASSESSMENT_ID = SF.ASSESSMENT_ID "
        //             + " LEFT OUTER JOIN " + Variable.S_SC_BDY_GROUP + " SI ON SI.MODULE = 'SC_INFO' AND SF.SC_CODE = SI.SC_CODE "
        //             + " LEFT OUTER JOIN " + Variable.S_SC_BDY_GROUP + " FI ON FI.MODULE = 'FC_INFO' AND SF.FACTOR_CODE = FI.FACTOR_CODE "
        //             + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM ON CM.MODULE = 'EXPOSURE_ROUTE' AND SUBSTR(SF.SC_CODE, 1, 1) = CM.CODE "
        //             + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND SF.FACTOR_CODE NOT LIKE '%00'";
        //    ds_list = (DataSet)conn.LoadQuery(sql_list);
        //    str_annex = "[별첨" + num_annex + "] 노출계수 변경값에 대한 출처\n";
        //    num_annex_sub = 1;
        //    for (int row = 0; row < ds_list.Tables[0].Rows.Count; row++)
        //    {
        //        if (!(ds_list.Tables[0].Rows[row]["VALUE"].ToString() == ds_list.Tables[0].Rows[row]["REFVALUE"].ToString()))
        //        {
        //            str_annex += " 별첨" + num_annex + "-" + num_annex_sub + ". " + ds_list.Tables[0].Rows[row]["ROUTE_NAME"].ToString() + " " + ds_list.Tables[0].Rows[row]["SC_NAME"].ToString() + " " + ds_list.Tables[0].Rows[row]["FC_NAME"].ToString() + "\n";
        //            num_annex_sub++;
        //            flag_annex = true;
        //        }
        //    }
        //    if (flag_annex) { xrLabel_Annex.Text += str_annex; num_annex++; }
        //}

        //private void Init_InputPD()
        //{
        //    string sql_info = " SELECT "
        //                    + "  (SELECT PRODUCT_NAME FROM " + Variable.T_PD_INFO + " WHERE RA.PRODUCT_ID = PRODUCT_ID) AS PRODUCT_NAME, "
        //                    + "  (SELECT REGISTER_NAME FROM " + Variable.T_PD_INFO + " WHERE RA.PRODUCT_ID = PRODUCT_ID) AS REGISTER_NAME, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'PA' AND RA.CODE_PA = CODE_PA) AS NAME_PA, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'PB' AND RA.CODE_PB = CODE_PB) AS NAME_PB, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'SA' AND RA.CODE_SA = VALUE_A AND CODE_U = RA.CODE_U) AS NAME_SA, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'SB' AND RA.CODE_SB = VALUE_B AND CODE_U = RA.CODE_U) AS NAME_SB, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'UA' AND RA.CODE_UA = VALUE_A AND CODE_U = RA.CODE_U) AS NAME_UA, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'UB' AND RA.CODE_UB = VALUE_B AND CODE_U = RA.CODE_U) AS NAME_UB, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'JA' AND (RA.CODE_JA = VALUE_A OR RA.CODE_JB = VALUE_A) AND CODE_U = RA.CODE_U) AS NAME_JA, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'JB' AND (RA.CODE_JB = VALUE_B OR RA.CODE_JC = VALUE_B) AND CODE_U = RA.CODE_U) AS NAME_JB, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'JC' AND RA.CODE_JA = VALUE_A AND CODE_U = RA.CODE_U) AS NAME_JC, "
        //                    + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'UM' AND RA.CODE_UM = VALUE_B AND CODE_U = RA.CODE_U) AS NAME_UM, "
        //                    + "  (SELECT PRODUCT_VOLUME FROM " + Variable.T_PD_INFO + " WHERE RA.PRODUCT_ID = PRODUCT_ID) AS PRODUCT_VOLUME, "
        //                    + "  (SELECT PRODUCT_STANDARD FROM " + Variable.T_PD_INFO + " WHERE RA.PRODUCT_ID = PRODUCT_ID) AS PRODUCT_STANDARD, "
        //                    + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'A1' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS USE_METHOD, "
        //                    + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'V1' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS USE_AMOUNT, "
        //                    + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'V2' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS USE_AMOUNT2, "
        //                    + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'V3' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS USE_TIME, "
        //                    + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'V4' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS USE_FREQUENCY, "
        //                    + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'V5' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS USE_CYCLE, "
        //                    + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'R2' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS REF2, "
        //                    + "  (SELECT (SELECT CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'PRODUCT_UNIT' AND CODE = PD.ATTRIBUTE1) FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'R5' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS REF5, "
        //                    + "  (SELECT (SELECT CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'PRODUCT_UNIT' AND CODE = PD.ATTRIBUTE1) FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'U1' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS UNIT1, "
        //                    + "  (SELECT (SELECT CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'PRODUCT_UNIT' AND CODE = PD.ATTRIBUTE1) FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'U2' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS UNIT2, "
        //                    + "  (SELECT (SELECT CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'PRODUCT_UNIT' AND CODE = PD.ATTRIBUTE1) FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'U3' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS UNIT3, "
        //                    + "  (SELECT (SELECT CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'PRODUCT_UNIT' AND CODE = PD.ATTRIBUTE1) FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'U4' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS UNIT4, "
        //                    + "  (SELECT (SELECT CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'PRODUCT_UNIT' AND CODE = PD.ATTRIBUTE1) FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'U5' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS UNIT5, "
        //                    + "  (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " PD WHERE PD.MODULE = 'METHOD' AND PD.CODE = 'M1' AND RA.PRODUCT_ID = PD.PRODUCT_ID) AS CONTENT_RATIO, "
        //                    + "   (SELECT BIOCIDE_ENG FROM " + Variable.T_BC_INFO + " WHERE BIOCIDE_ID = RA.BIOCIDE_ID) AS BIOCIDE_ENG, "
        //                    + "   (SELECT BIOCIDE_KOR FROM " + Variable.T_BC_INFO + " WHERE BIOCIDE_ID = RA.BIOCIDE_ID) AS BIOCIDE_KOR, "
        //                    + "   (SELECT CAS_NO FROM " + Variable.T_BC_INFO + " WHERE BIOCIDE_ID = RA.BIOCIDE_ID) AS CAS_NO, "
        //                    + "   (SELECT COMPONENT_ETC FROM " + Variable.T_PD_INFO + " WHERE RA.PRODUCT_ID = PRODUCT_ID) AS COMPONENT_ETC, "
        //                    + "   (SELECT COMMENT_INFO FROM " + Variable.T_PD_INFO + " WHERE RA.PRODUCT_ID = PRODUCT_ID) AS COMMENT_INFO "
        //                    + " FROM ( "
        //                    + "  SELECT RA.ASSESSMENT_ID, RA.PRODUCT_ID, RA.BIOCIDE_ID, "
        //                    + "   (SELECT CODE FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE LIKE 'BDY%' GROUP BY CODE) AS CODE_U, "
        //                    + "   (SELECT PRODUCT_GROUP_A FROM " + Variable.T_PD_INFO + " WHERE RA.PRODUCT_ID = PRODUCT_ID) AS CODE_PA, "
        //                    + "   (SELECT PRODUCT_GROUP_B FROM " + Variable.T_PD_INFO + " WHERE RA.PRODUCT_ID = PRODUCT_ID) AS CODE_PB, "
        //                    + "   (SELECT ATTRIBUTE2 FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE = 'BDY_SHAPE') AS CODE_SA, "
        //                    + "   (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE = 'BDY_SHAPE') AS CODE_SB, "
        //                    + "   (SELECT ATTRIBUTE2 FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE = 'BDY_USER') AS CODE_UA, "
        //                    + "   (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE = 'BDY_USER') AS CODE_UB, "
        //                    + "   (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE = 'BDY_JOB') AS CODE_JA, "
        //                    + "   (SELECT ATTRIBUTE2 FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE = 'BDY_JOB') AS CODE_JB, "
        //                    + "   (SELECT ATTRIBUTE3 FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE = 'BDY_JOB') AS CODE_JC, "
        //                    + "   (SELECT ATTRIBUTE1 FROM " + Variable.T_PD_DETAIL + " WHERE RA.PRODUCT_ID = PRODUCT_ID AND MODULE = 'BDY_METHOD') AS CODE_UM "
        //                    + "  FROM " + Variable.T_RA_INFO + " RA "
        //                    + " ) RA "
        //                    + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' ";
        //    DataSet ds_info = (DataSet)conn.LoadQuery(sql_info);

        //    // 1.1. 살생물제품 시나리오 정보
        //    xrLabel_TITLE_PDName.Text = ds_info.Tables[0].Rows[0]["PRODUCT_NAME"].ToString();
        //    xrTableCell_Name.Text = "담당자: " + ds_info.Tables[0].Rows[0]["REGISTER_NAME"].ToString();
        //    xrTable_D1V1.Text = ds_info.Tables[0].Rows[0]["PRODUCT_NAME"].ToString();
        //    xrTable_D1V2.Text = ds_info.Tables[0].Rows[0]["NAME_PA"].ToString() + " > " + ds_info.Tables[0].Rows[0]["NAME_PB"].ToString();
        //    xrTable_D1V3.Text = ds_info.Tables[0].Rows[0]["PRODUCT_VOLUME"].ToString();
        //    xrTable_D1V4.Text = ds_info.Tables[0].Rows[0]["PRODUCT_STANDARD"].ToString();
        //    xrTable_D1V5.Text = ds_info.Tables[0].Rows[0]["USE_METHOD"].ToString();
        //    xrTable_D1V6.Text = "";
        //    if (ds_info.Tables[0].Rows[0]["USE_AMOUNT"].ToString() != "" || ds_info.Tables[0].Rows[0]["UNIT1"].ToString() != "") { xrTable_D1V6.Text += "사용량: 1회 사용시 " + ds_info.Tables[0].Rows[0]["USE_AMOUNT"].ToString() + ds_info.Tables[0].Rows[0]["UNIT1"].ToString() + " 사용\n"; }
        //    if (ds_info.Tables[0].Rows[0]["USE_AMOUNT2"].ToString() != "" || ds_info.Tables[0].Rows[0]["REF2"].ToString() != "" || ds_info.Tables[0].Rows[0]["UNIT2"].ToString() != "") { xrTable_D1V6.Text += "사용량: " + ds_info.Tables[0].Rows[0]["REF2"].ToString() + "㎥ 당 " + ds_info.Tables[0].Rows[0]["USE_AMOUNT2"].ToString() + ds_info.Tables[0].Rows[0]["UNIT2"].ToString() + " 사용\n"; }
        //    if (ds_info.Tables[0].Rows[0]["USE_TIME"].ToString() != "" || ds_info.Tables[0].Rows[0]["UNIT3"].ToString() != "") { xrTable_D1V6.Text += "사용횟수: 1회 사용시 " + ds_info.Tables[0].Rows[0]["USE_TIME"].ToString() + ds_info.Tables[0].Rows[0]["UNIT3"].ToString() + " 사용\n"; }
        //    if (ds_info.Tables[0].Rows[0]["USE_FREQUENCY"].ToString() != "" || ds_info.Tables[0].Rows[0]["UNIT4"].ToString() != "") { xrTable_D1V6.Text += "사용빈도: 1회 사용시 " + ds_info.Tables[0].Rows[0]["USE_FREQUENCY"].ToString() + ds_info.Tables[0].Rows[0]["UNIT4"].ToString() + " 사용\n"; }
        //    if (ds_info.Tables[0].Rows[0]["USE_CYCLE"].ToString() != "" || ds_info.Tables[0].Rows[0]["REF5"].ToString() != "" || ds_info.Tables[0].Rows[0]["UNIT5"].ToString() != "") { xrTable_D1V6.Text += "사용주기: " + ds_info.Tables[0].Rows[0]["REF5"].ToString() + "에 " + ds_info.Tables[0].Rows[0]["USE_CYCLE"].ToString() + ds_info.Tables[0].Rows[0]["UNIT5"].ToString() + " 사용\n"; }
        //    xrTableRow_D1T1V1.Text = ds_info.Tables[0].Rows[0]["BIOCIDE_ENG"].ToString();
        //    xrTableRow_D1T1V2.Text = ds_info.Tables[0].Rows[0]["BIOCIDE_KOR"].ToString();
        //    xrTableRow_D1T1V3.Text = ds_info.Tables[0].Rows[0]["CAS_NO"].ToString();
        //    xrTableRow_D1T1V4.Text = ds_info.Tables[0].Rows[0]["CONTENT_RATIO"].ToString()+ "%";
        //    xrTable_D1V8.Text = ds_info.Tables[0].Rows[0]["COMPONENT_ETC"].ToString();
        //    xrTable_D1V9.Text = ds_info.Tables[0].Rows[0]["COMMENT_INFO"].ToString();

        //    //xrTable_D1L4.Visible = false;
        //    //xrTable_D1V4.Visible = false;
        //    xrTable_D11.Rows.RemoveAt(3);
        //}

        //private void Init_InputBC()
        //{
        //    string sql_info = "";
        //    DataSet ds_info;

        //    sql_info = " SELECT B.BIOCIDE_ENG, B.BIOCIDE_KOR, B.CAS_NO, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP1 + "' AND BD.CODE = '01') IUPAC_NAME, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP1 + "' AND BD.CODE = '02') KE_NO, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP1 + "' AND BD.CODE = '03') MOLE_FORMULA, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP1 + "' AND BD.CODE = '04') MOLE_WEIGHT, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP1 + "' AND BD.CODE = '05') STRUCT_FORMULA, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP1 + "' AND BD.CODE = '06') PURITY, "
        //             + " (SELECT (SELECT CODE_DESC_SHT || '-' || CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'BIOCIDE_IARC' AND CODE = BD.ATTRIBUTE1) FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP1 + "' AND BD.CODE = '07') IARC_CODE, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS01') GHS01, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS02') GHS02, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS03') GHS03, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS04') GHS04, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS05') GHS05, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS06') GHS06, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS07') GHS07, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS08') GHS08, "
        //             + " (SELECT ATTRIBUTE1 FROM " + Variable.T_BC_DETAIL + " BD WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP4 + "' AND BD.CODE = 'GHS09') GHS09, "
        //             + " (SELECT CM.CODE_DESC_KOR FROM " + Variable.T_BC_DETAIL + " BD INNER JOIN " + Variable.Z_CODE_MASTER + " CM ON CM.MODULE = 'BIOCIDE_SIGN' AND CM.CODE = BD.ATTRIBUTE1 WHERE B.BIOCIDE_ID = BD.BIOCIDE_ID AND BD.MODULE = '" + Variable.BC_STEP3 + "' AND BD.CODE = 'SIGN') SIGN_CODE "
        //             + " FROM " + Variable.T_RA_INFO + " RA "
        //             + " INNER JOIN " + Variable.T_BC_INFO + " B ON RA.BIOCIDE_ID = B.BIOCIDE_ID "
        //             + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' ";
        //    ds_info = (DataSet)conn.LoadQuery(sql_info);

        //    // 2.1.1. 기본 정보
        //    xrTable_D21V1.Text = ds_info.Tables[0].Rows[0]["BIOCIDE_ENG"].ToString();
        //    xrTable_D21V2.Text = ds_info.Tables[0].Rows[0]["BIOCIDE_KOR"].ToString();
        //    xrTable_D21V3.Text = ds_info.Tables[0].Rows[0]["CAS_NO"].ToString();
        //    xrTable_D21V4.Text = ds_info.Tables[0].Rows[0]["IUPAC_NAME"].ToString();
        //    xrTable_D21V5.Text = ds_info.Tables[0].Rows[0]["KE_NO"].ToString();
        //    xrTable_D21V6.Text = ds_info.Tables[0].Rows[0]["MOLE_FORMULA"].ToString();
        //    xrTable_D21V7.Text = ds_info.Tables[0].Rows[0]["MOLE_WEIGHT"].ToString() + " g/mol";
        //    xrTable_D21V9.Text = ds_info.Tables[0].Rows[0]["PURITY"].ToString() + " %";
        //    xrTable_D21V10.Text = ds_info.Tables[0].Rows[0]["IARC_CODE"].ToString();

        //    // Image 및 파일이름 출력
        //    new Fn_InputFormulaImage(xrPictureBox_D21P1, Program.SYSUPLOAD_DIR + "/Structral/" + ds_info.Tables[0].Rows[0]["STRUCT_FORMULA"].ToString());
        //    if (ds_info.Tables[0].Rows[0]["STRUCT_FORMULA"].ToString() == "") { xrPictureBox_D21P1.Visible = false; }

        //    // 2.1.2. 분류
        //    fn_InputPB_Categorize();

        //    // 2.1.3. 표시
        //    sql_info = " SELECT BD.CODE, "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'BIOCIDE_SIGN' AND CODE = BD.ATTRIBUTE2 AND DEL_YN = 'N') "
        //             + " FROM " + Variable.T_RA_INFO + " RA "
        //             + " INNER JOIN " + Variable.T_BC_DETAIL + " BD ON BD.MODULE = '" + Variable.BC_STEP4 + "' AND RA.BIOCIDE_ID = BD.BIOCIDE_ID "
        //             + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND BD.ATTRIBUTE1 = '1' "
        //             + " ORDER BY BD.SORT_ORDER ";
        //    ds_info = (DataSet)conn.LoadQuery(sql_info);
        //    if (ds_info.Tables[0].Rows.Count > 0) { new Set_XtraReport().fn_XRTableDataInput(xrTable_D214, ds_info); }
        //    else { new Set_XtraReport().fn_XRTTableBlank(xrTable_D214); } // 값이 없을 경우

        //    // 2.1.4. 물리 화학적 특성
        //    fn_InputPB_Character();
        //}

        //private void Init_InputTX()
        //{
        //    string sql_toxref = " SELECT NULL, (CASE WHEN TB.FLAG_MAIN = '" + Variable.TRUE + "' THEN 'O' ELSE 'X' END), "
        //                      + " TB.TESTKIND_INFO, TB.TOXEFFECT_INFO, TB.TESTRESULT_INFO, TB.ENDPOINT_INFO, TB.TOX_VALUE, CM1.CODE_DESC_KOR, "
        //                      + " TB.UNCLEAR_FACTOR, TB.SOURCE "
        //                      + " FROM " + Variable.T_RA_INFO + " RA "
        //                      + " INNER JOIN " + Variable.T_TX_BDY_INFO + " TB ON RA.BIOCIDE_ID = TB.BIOCIDE_ID "
        //                      + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM1 ON CM1.MODULE = 'HAZARD_UNIT' AND TB.UNIT_CODE = CM1.CODE AND CM1.DEL_YN = 'N' "
        //                      + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND RA.SEQ_NO = '" + seq_no + "' AND TB.FLAG_TOXREF = '" + Variable.TRUE + "' ";
        //    DataSet ds_info_D31 = (DataSet)conn.LoadQuery(sql_toxref + "AND SUBSTR(EXPROUTE_CODE, 1, 1) = 'I'");
        //    DataSet ds_info_D33 = (DataSet)conn.LoadQuery(sql_toxref + "AND SUBSTR(EXPROUTE_CODE, 1, 1) = 'N'");
        //    DataSet ds_info_D35 = (DataSet)conn.LoadQuery(sql_toxref + "AND SUBSTR(EXPROUTE_CODE, 1, 1) = 'O'");

        //    string sql_inh = " SELECT NULL, (CASE WHEN TB.FLAG_MAIN = '" + Variable.TRUE + "' THEN 'O' ELSE 'X' END), CM1.CODE_DESC_KOR, "
        //                   + " TB.TESTKIND_INFO, TB.TOXEFFECT_INFO, TB.TESTRESULT_INFO, "
        //                   + " TB.TOX_VALUE, CM7.CODE_DESC_KOR, TB.BIOUSE_RATIO, TB.TEST_HOUR, TB.SOURCE, "
        //                   + " CM4.CODE_DESC_KOR, CM2.CODE_DESC_KOR, CM5.CODE_DESC_KOR, TB.TEST_DAY ";
        //    string sql_der = " SELECT NULL, (CASE WHEN TB.FLAG_MAIN = '" + Variable.TRUE + "' THEN 'O' ELSE 'X' END), CM1.CODE_DESC_KOR, "
        //                   + " TB.TESTKIND_INFO, TB.TOXEFFECT_INFO, TB.TESTRESULT_INFO, "
        //                   + " TB.TOX_VALUE, CM7.CODE_DESC_KOR, TB.BIOUSE_RATIO, TB.SOURCE, "
        //                   + " CM4.CODE_DESC_KOR, CM2.CODE_DESC_KOR, CM5.CODE_DESC_KOR ";
        //    string sql_toxval = " FROM " + Variable.T_RA_INFO + " RA "
        //                      + " INNER JOIN " + Variable.T_TX_BDY_INFO + " TB ON RA.BIOCIDE_ID = TB.BIOCIDE_ID "
        //                      + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM1 ON CM1.MODULE = 'HAZARD_ROUTE' AND TB.EXPROUTE_CODE = CM1.CODE AND CM1.DEL_YN = 'N' "
        //                      + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM2 ON CM2.MODULE = 'HAZARD_SPECIES' AND TB.TESTSPECIES_CODE = CM2.CODE AND CM2.DEL_YN = 'N' "
        //                      + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM3 ON CM3.MODULE = 'HAZARD_RELIABLE' AND TB.RELIABLE_CODE = CM3.CODE AND CM3.DEL_YN = 'N' "
        //                      + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM4 ON CM4.MODULE = 'HAZARD_ENDPOINT' AND TB.ENDPOINT_CODE = CM4.CODE AND CM4.DEL_YN = 'N' "
        //                      + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM5 ON CM5.MODULE = 'HAZARD_EXPOSURE' AND TB.EXPTERM_CODE = CM5.CODE AND CM5.DEL_YN = 'N' "
        //                      + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM6 ON CM6.MODULE = 'PRODUCT_USER' AND RA.USER_CODE = CM6.CODE AND CM6.DEL_YN = 'N' "
        //                      + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM7 ON CM7.MODULE = 'HAZARD_UNIT' AND TB.UNIT_CODE = CM7.CODE AND CM7.DEL_YN = 'N' "
        //                      + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND RA.SEQ_NO = '" + seq_no + "' AND TB.FLAG_TOXREF = '" + Variable.FALSE + "' ";
        //    DataSet ds_info_D32 = (DataSet)conn.LoadQuery(sql_inh + sql_toxval + "AND SUBSTR(EXPROUTE_CODE, 1, 1) = 'I'");
        //    DataSet ds_info_D34 = (DataSet)conn.LoadQuery(sql_der + sql_toxval + "AND SUBSTR(EXPROUTE_CODE, 1, 1) = 'N'");
        //    DataSet ds_info_D36 = (DataSet)conn.LoadQuery(sql_der + sql_toxval + "AND SUBSTR(EXPROUTE_CODE, 1, 1) = 'O'");

        //    // 2.2.1. 흡입 독성
        //    new Set_XtraReport().fn_XRTableDataInput(xrTable_D2211, ds_info_D31, 1);
        //    new Set_XtraReport().fn_XRTableDataInput2row(xrTable_D2212, ds_info_D32, 6, 11, 1);

        //    // 2.2.2. 경피 독성
        //    new Set_XtraReport().fn_XRTableDataInput(xrTable_D2221, ds_info_D33, 1);
        //    new Set_XtraReport().fn_XRTableDataInput2row(xrTable_D2222, ds_info_D34, 6, 10, 1);

        //    // 2.2.3. 경구 독성
        //    new Set_XtraReport().fn_XRTableDataInput(xrTable_D2231, ds_info_D35, 1);
        //    new Set_XtraReport().fn_XRTableDataInput2row(xrTable_D2232, ds_info_D36, 6, 10, 1);

        //    // 값이 없을 경우
        //    if (ds_info_D31.Tables[0].Rows.Count == 0) { new Set_XtraReport().fn_XRTTableBlank(xrTable_D2211); }
        //    if (ds_info_D32.Tables[0].Rows.Count == 0) { new Set_XtraReport().fn_XRTTableBlank(xrTable_D2212); }
        //    if (ds_info_D33.Tables[0].Rows.Count == 0) { new Set_XtraReport().fn_XRTTableBlank(xrTable_D2221); }
        //    if (ds_info_D34.Tables[0].Rows.Count == 0) { new Set_XtraReport().fn_XRTTableBlank(xrTable_D2222); }
        //    if (ds_info_D35.Tables[0].Rows.Count == 0) { new Set_XtraReport().fn_XRTTableBlank(xrTable_D2231); }
        //    if (ds_info_D36.Tables[0].Rows.Count == 0) { new Set_XtraReport().fn_XRTTableBlank(xrTable_D2232); }
            
        //    string sql_info_D411 = " SELECT "
        //                         + "  B.BIOCIDE_ENG, " // 살생물물질명
        //                         + "  CM1.ATTRIBUTE1, " // 노출경로
        //                         + "  CM1.CODE_DESC_KOR||'→'||CM1.ATTRIBUTE1, " // 외삽
        //                         + "  (CASE WHEN PH.FLAG_TOXREF = '" + Variable.TRUE + "' THEN PH.TOX_VALUE ELSE '-' END), " // 독성참고치
        //                         + "  (CASE WHEN PH.FLAG_TOXREF = '" + Variable.FALSE + "' THEN PH.TOX_VALUE ELSE '-' END), " // 독성값
        //                         + "  CM2.CODE_DESC_KOR, " // 단위
        //                         + "  (CASE WHEN PH.FLAG_TOXREF = '" + Variable.FALSE + "' THEN CM3.CODE_DESC_KOR||'→만성' ELSE '-' END), " // 노출기간
        //                         + "  CMA1.ATTRIBUTE1, " // 노출기간
        //                         + "  (CASE WHEN PH.FLAG_TOXREF = '" + Variable.FALSE + "' THEN CM4.CODE_DESC_KOR ELSE '-' END), " // 용량반응관계
        //                         + "  CMA2.ATTRIBUTE1, " // 용량반응관계
        //                         + "  (CASE WHEN PH.FLAG_TOXREF = '" + Variable.FALSE + "' THEN CM5.CODE_DESC_KOR ELSE '-' END), " // 실험종
        //                         + "  (CASE WHEN PH.FLAG_TOXREF = '" + Variable.FALSE + "' THEN (2.5 * CMA3.ATTRIBUTE1) END) " // 종간다양성
        //                         + " FROM " + Variable.T_RA_INFO + " RA "
        //                         + " LEFT OUTER JOIN " + Variable.T_BC_INFO + " B ON RA.BIOCIDE_ID = B.BIOCIDE_ID "
        //                         + " LEFT OUTER JOIN " + Variable.T_TX_BDY_INFO + " PH ON B.BIOCIDE_ID = PH.BIOCIDE_ID "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM1 ON CM1.MODULE = 'HAZARD_ROUTE' AND PH.EXPROUTE_CODE = CM1.CODE "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM2 ON CM2.MODULE = 'HAZARD_UNIT' AND PH.UNIT_CODE = CM2.CODE "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM3 ON CM3.MODULE = 'HAZARD_EXPOSURE' AND PH.EXPTERM_CODE = CM3.CODE "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM4 ON CM4.MODULE = 'HAZARD_ENDPOINT' AND PH.ENDPOINT_CODE = CM4.CODE "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM5 ON CM5.MODULE = 'HAZARD_SPECIES' AND PH.TESTSPECIES_CODE = CM5.CODE "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CMA1 ON CMA1.MODULE = 'HAZARD_EXPOSURE' AND PH.EXPTERM_CODE = CMA1.CODE "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CMA2 ON CMA2.MODULE = 'HAZARD_ENDPOINT' AND PH.ENDPOINT_CODE = CMA2.CODE "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CMA3 ON CMA3.MODULE = 'HAZARD_SPECIES' AND PH.TESTSPECIES_CODE = CMA3.CODE "
        //                         + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND PH.FLAG_MAIN = '" + Variable.TRUE + "' "
        //                         + " ORDER BY CM1.SORT_ORDER ";
        //    DataSet ds_info_D411 = (DataSet)conn.LoadQuery(sql_info_D411);
            
        //    string sql_info_D413 = " SELECT B.BIOCIDE_ENG, " // 살생물물질명
        //                         + "  CM1.ATTRIBUTE1, " // 노출경로
        //                         + "  (CASE WHEN PH.FLAG_TOXREF = '" + Variable.FALSE + "' THEN CAST(PHR.TOX_REFERENCE_VALUE AS TEXT) ELSE '-' END), " // 만성NOAEL
        //                         + "  (SELECT CODE_DESC_SHT FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'PRODUCT_USER' AND CODE = PHR.USER_CODE), " // 평가대상자
        //                         + "  CAST((CASE WHEN PH.FLAG_TOXREF = '" + Variable.FALSE + "' THEN PHR.FACTOR_SPECIES_GAP * PHR.FACTOR_SPECIES_IN ELSE '-' END) AS TEXT), " // 목표MOE
        //                         + "  (CASE WHEN PH.FLAG_TOXREF = '" + Variable.TRUE + "' THEN CAST(PH.TOX_VALUE AS TEXT) "
        //                         + "        WHEN PH.FLAG_TOXREF = '" + Variable.FALSE + "' THEN CAST((PHR.TOX_REFERENCE_VALUE/PHR.TOX_TARGET_MOE) AS TEXT) "
        //                         + "        ELSE NULL END), " // 독성참고치
        //                         + "  (SELECT CODE_DESC_KOR FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'HAZARD_UNIT' AND CODE = PH.UNIT_CODE) " // 단위
        //                         + " FROM " + Variable.T_RA_INFO + " RA "
        //                         + " LEFT OUTER JOIN " + Variable.T_BC_INFO + " B ON RA.BIOCIDE_ID = B.BIOCIDE_ID "
        //                         + " LEFT OUTER JOIN " + Variable.T_TX_BDY_INFO + " PH ON B.BIOCIDE_ID = PH.BIOCIDE_ID "
        //                         + " LEFT OUTER JOIN " + Variable.T_TX_BDY_RESULT + " PHR ON PH.BIOCIDE_ID = PHR.BIOCIDE_ID AND PH.HAZARD_ID = PHR.HAZARD_ID "
        //                         + " LEFT OUTER JOIN " + Variable.Z_CODE_MASTER + " CM1 ON CM1.MODULE = 'HAZARD_ROUTE' AND PH.EXPROUTE_CODE = CM1.CODE "
        //                         + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND PH.FLAG_MAIN = '" + Variable.TRUE + "' "
        //                         + " ORDER BY CM1.SORT_ORDER ";
        //    DataSet ds_info_D413 = (DataSet)conn.LoadQuery(sql_info_D413);

        //    // 2.3.1. 노출량-반응 평가
        //    new Set_XtraReport().fn_XRTableDataInputRowSpan(xrTable_D231, ds_info_D411, new int[] { 0 });
        //    new Set_XtraReport().fn_XRTableDataInputRowSpan(xrTable_D232, ds_info_D413, new int[] { 0, 1, 2, 6 }, 3);

        //    // 지수표현식 변환
        //    new Set_XtraReport().fn_XRTableExponentPoint(xrTable_D231, ds_info_D411, 4);
        //    new Set_XtraReport().fn_XRTableExponentPoint(xrTable_D232, ds_info_D413, 2, 0);
        //    new Set_XtraReport().fn_XRTableExponentPoint(xrTable_D232, ds_info_D413, 5, 0);
        //}

        //private void Init_InputSC()
        //{
        //    string sql_list = "";
        //    DataSet ds_list;

        //    // 3.1. 평가 대상자 및 제품용도
        //    sql_list = " SELECT USER_CODE, "
        //             + "  (SELECT CODE_DESC_SHT FROM " + Variable.Z_CODE_MASTER + " WHERE MODULE = 'PRODUCT_USER' AND CODE = RA.USER_CODE) AS 'USER_NAME', "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'UA' AND CODE_U = RA.USER_CODE AND VALUE_A = splitdesc(US_DESC,0)) AS 'UA', "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'UB' AND CODE_U = RA.USER_CODE AND VALUE_B = splitdesc(US_DESC,1)) AS 'UB', "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'SA' AND CODE_U = RA.USER_CODE AND VALUE_A = splitdesc(SP_DESC,0)) AS 'SA', "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'SB' AND CODE_U = RA.USER_CODE AND VALUE_B = splitdesc(SP_DESC,1)) AS 'SB', "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'JA' AND CODE_U = RA.USER_CODE AND VALUE_A = splitdesc(JB_DESC,0)) AS 'JA', "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'JB' AND CODE_U = RA.USER_CODE AND VALUE_B = splitdesc(JB_DESC,1)) AS 'JB', "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'JC' AND CODE_U = RA.USER_CODE AND VALUE_C = splitdesc(JB_DESC,2)) AS 'JC', "
        //             + "  (SELECT CODE_DESC_KOR FROM " + Variable.S_PD_GROUP + " WHERE MODULE = 'UM' AND CODE_U = RA.USER_CODE AND VALUE_A = split(UM_DESC,0)) AS 'UM' "
        //             + " FROM " + Variable.T_RA_INFO + " RA WHERE RA.ASSESSMENT_ID = '" + ra_id + "'";
        //    ds_list = (DataSet)conn.LoadQuery(sql_list);
        //    xrTable_D31V1.Text = ds_list.Tables[0].Rows[0]["USER_NAME"].ToString();

        //    switch (ds_list.Tables[0].Rows[0]["USER_CODE"].ToString())
        //    {
        //        case Variable.USER_A:
        //            xrTable_D31L2.Text = "제품 용도";
        //            xrTable_D31L3.Text = "제품 형태";
        //            xrTable_D31L4.Visible = false;
        //            xrTable_D31L5.Visible = false;
        //            xrTable_D31V2.Text = ds_list.Tables[0].Rows[0]["UA"].ToString() + " > " + ds_list.Tables[0].Rows[0]["UB"].ToString();
        //            xrTable_D31V3.Text = ds_list.Tables[0].Rows[0]["SA"].ToString() + " > " + ds_list.Tables[0].Rows[0]["SB"].ToString();
        //            xrTable_D31V4.Visible = false;
        //            xrTable_D31V5.Visible = false;
        //            break;
        //        case Variable.USER_B:
        //            xrTable_D31L2.Text = "업종";
        //            xrTable_D31L3.Text = "직종";
        //            xrTable_D31L4.Text = "제품 용도";
        //            xrTable_D31L5.Text = "제품 형태";
        //            xrTable_D31V2.Text = ds_list.Tables[0].Rows[0]["JA"].ToString();
        //            xrTable_D31V3.Text = ds_list.Tables[0].Rows[0]["JB"].ToString();
        //            xrTable_D31V4.Text = ds_list.Tables[0].Rows[0]["UB"].ToString();
        //            xrTable_D31V5.Text = ds_list.Tables[0].Rows[0]["SA"].ToString() + " > " + ds_list.Tables[0].Rows[0]["SB"].ToString();
        //            break;
        //        case Variable.USER_C:
        //            //xrTable_D31L2.Text = "방역 업종";
        //            //xrTable_D31L3.Text = "방역 장소";
        //            //xrTable_D31L4.Text = "제품 사용형태";
        //            //xrTable_D31L5.Text = "제품 사용 방식";
        //            //xrTable_D31V2.Text = ds_list.Tables[0].Rows[0]["JA"].ToString();
        //            //xrTable_D31V3.Text = ds_list.Tables[0].Rows[0]["JB"].ToString() + " > " + ds_list.Tables[0].Rows[0]["JC"].ToString();
        //            //xrTable_D31V4.Text = ds_list.Tables[0].Rows[0]["SA"].ToString();
        //            //xrTable_D31V5.Text = ds_list.Tables[0].Rows[0]["UM"].ToString();
        //            xrTable_D31L2.Text = "사용 방식";
        //            xrTable_D31L3.Visible = false;
        //            xrTable_D31L4.Visible = false;
        //            xrTable_D31L5.Visible = false;
        //            xrTable_D31V2.Text = ds_list.Tables[0].Rows[0]["SB"].ToString();
        //            xrTable_D31V3.Visible = false;
        //            xrTable_D31V4.Visible = false;
        //            xrTable_D31V5.Visible = false;
        //            break;
        //        default:
        //            xrTable_D31L2.Visible = false;
        //            xrTable_D31L3.Visible = false;
        //            xrTable_D31L4.Visible = false;
        //            xrTable_D31L5.Visible = false;
        //            xrTable_D31V2.Visible = false;
        //            xrTable_D31V3.Visible = false;
        //            xrTable_D31V4.Visible = false;
        //            xrTable_D31V5.Visible = false;
        //            break;
        //    }

        //    // 3.2. 노출 시나리오
        //    sql_list = " SELECT CM.CODE_DESC_KOR, "
        //             + "  (SELECT NAME_KOR FROM " + Variable.S_SC_BDY_GROUP + " WHERE MODULE = 'SC_INFO' AND SC_CODE = SC.SC_STR_INH) AS INH_NAME, "
        //             + "  (SELECT NAME_KOR FROM " + Variable.S_SC_BDY_GROUP + " WHERE MODULE = 'SC_INFO' AND SC_CODE = SC.SC_STR_DER) AS DER_NAME, "
        //             + "  (SELECT NAME_KOR FROM " + Variable.S_SC_BDY_GROUP + " WHERE MODULE = 'SC_INFO' AND SC_CODE = SC.SC_STR_ORA) AS ORA_NAME, "
        //             + " SC.SC_INFO "
        //             + " FROM " + Variable.T_SC_INFO + " SC "
        //             + " INNER JOIN " + Variable.Z_CODE_MASTER + " CM ON CM.MODULE = 'SCENARIO_TIME' AND SC.TM_CODE = CM.CODE AND CM.DEL_YN = 'N' "
        //             + " WHERE SC.ASSESSMENT_ID = '" + ra_id + "' AND SC.SEQ_NO = '" + seq_no + "' ";
        //    ds_list = (DataSet)conn.LoadQuery(sql_list);
        //    new Set_XtraReport().fn_XRTableDataInput(xrTable_D32, ds_list, null);

        //    // 3.2. 노출 시나리오 변경사항 강조
        //    sql_list = " SELECT INH_A, INH_B, INH_C, DER_A, DER_B, DER_C, ORA_A, ORA_B, ORA_C, "
        //             + "  (SELECT SC_STR_INH FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_A + "') AS STRINH_A, "
        //             + "  (SELECT SC_STR_INH FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_B + "') AS STRINH_B, "
        //             + "  (SELECT SC_STR_INH FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_C + "') AS STRINH_C, "
        //             + "  (SELECT SC_STR_DER FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_A + "') AS STRDER_A, "
        //             + "  (SELECT SC_STR_DER FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_B + "') AS STRDER_B, "
        //             + "  (SELECT SC_STR_DER FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_C + "') AS STRDER_C, "
        //             + "  (SELECT SC_STR_ORA FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_A + "') AS STRORA_A, "
        //             + "  (SELECT SC_STR_ORA FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_B + "') AS STRORA_B, "
        //             + "  (SELECT SC_STR_ORA FROM " + Variable.T_SC_INFO + " WHERE ASSESSMENT_ID = RA.ASSESSMENT_ID AND TM_CODE = '" + Variable.SCENARIO_TM_CODE_C + "') AS STRORA_C "
        //             + " FROM " + Variable.T_RA_INFO + " RA "
        //             + " INNER JOIN " + Variable.T_PD_INFO + " P ON RA.PRODUCT_ID = P.PRODUCT_ID"
        //             + " INNER JOIN " + Variable.S_SC_BDY_DESC + " BD ON BD.MODULE = 'SC_CODE' AND BD.UR_CODE = RA.USER_CODE "
        //             + "  AND IFNULL(BD.UR_DESC, '') = IFNULL(split(RA.JB_DESC, 0), '') "
        //             + "  AND (CASE WHEN IFNULL(BD.PD_CODE, '') <> '' THEN IFNULL(BD.PD_CODE, '') = IFNULL(P.PRODUCT_GROUP_B, '') ELSE TRUE END) "
        //             + "  AND IFNULL(BD.SP_CODE, '') = IFNULL(split(RA.SP_DESC, 0), '') "
        //             + "  AND IFNULL(BD.US_CODE, '') = IFNULL(split(RA.US_DESC, 0), '') "
        //             + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' ";
        //    ds_list = (DataSet)conn.LoadQuery(sql_list);
        //    if (!(ds_list.Tables[0].Rows[0]["INH_A"].ToString() == ds_list.Tables[0].Rows[0]["STRINH_A"].ToString())) { xrTable_D32.Rows[1].Cells[1].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[1].Cells[1].BackColor = Variable.Color_BackPoint; }
        //    if (!(ds_list.Tables[0].Rows[0]["INH_B"].ToString() == ds_list.Tables[0].Rows[0]["STRINH_B"].ToString())) { xrTable_D32.Rows[2].Cells[1].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[2].Cells[1].BackColor = Variable.Color_BackPoint; }
        //    if (!(ds_list.Tables[0].Rows[0]["INH_C"].ToString() == ds_list.Tables[0].Rows[0]["STRINH_C"].ToString())) { xrTable_D32.Rows[3].Cells[1].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[3].Cells[1].BackColor = Variable.Color_BackPoint; }
        //    if (!(ds_list.Tables[0].Rows[0]["DER_A"].ToString() == ds_list.Tables[0].Rows[0]["STRDER_A"].ToString())) { xrTable_D32.Rows[1].Cells[2].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[1].Cells[2].BackColor = Variable.Color_BackPoint; }
        //    if (!(ds_list.Tables[0].Rows[0]["DER_B"].ToString() == ds_list.Tables[0].Rows[0]["STRDER_B"].ToString())) { xrTable_D32.Rows[2].Cells[2].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[2].Cells[2].BackColor = Variable.Color_BackPoint; }
        //    if (!(ds_list.Tables[0].Rows[0]["DER_C"].ToString() == ds_list.Tables[0].Rows[0]["STRDER_C"].ToString())) { xrTable_D32.Rows[3].Cells[2].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[3].Cells[2].BackColor = Variable.Color_BackPoint; }
        //    if (!(ds_list.Tables[0].Rows[0]["ORA_A"].ToString() == ds_list.Tables[0].Rows[0]["STRORA_A"].ToString())) { xrTable_D32.Rows[1].Cells[3].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[1].Cells[3].BackColor = Variable.Color_BackPoint; }
        //    if (!(ds_list.Tables[0].Rows[0]["ORA_B"].ToString() == ds_list.Tables[0].Rows[0]["STRORA_B"].ToString())) { xrTable_D32.Rows[2].Cells[3].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[2].Cells[3].BackColor = Variable.Color_BackPoint; }
        //    if (!(ds_list.Tables[0].Rows[0]["ORA_C"].ToString() == ds_list.Tables[0].Rows[0]["STRORA_C"].ToString())) { xrTable_D32.Rows[3].Cells[3].ForeColor = Variable.Color_ForeRed; xrTable_D32.Rows[3].Cells[3].BackColor = Variable.Color_BackPoint; }

        //    // 3.3. 노출 평가
        //    fn_InputPTR_Scenario();

        //    // 3.4. 위해성 평가 결과
        //    sql_list = " SELECT CM2.CODE_DESC_KOR, CM1.ATTRIBUTE1, "
        //             + "  (CASE WHEN SR.FACTOR_USER_YN = 'Y' THEN SB.NAME_KOR || '(타 알고리즘)' ELSE SB.NAME_KOR END), "
        //             + "  CAST((SELECT EXPC_VALUE FROM T_SCENARIO_RESULT WHERE SR.ASSESSMENT_ID = ASSESSMENT_ID AND SR.TM_CODE = TM_CODE AND SR.SC_CODE = SC_CODE AND VALUE_GROUP = '0101') AS TEXT) CONC_A, "
        //             + "  CAST((SELECT EXPD_VALUE FROM T_SCENARIO_RESULT WHERE SR.ASSESSMENT_ID = ASSESSMENT_ID AND SR.TM_CODE = TM_CODE AND SR.SC_CODE = SC_CODE AND VALUE_GROUP = '0101') AS TEXT) AMT_A, "
        //             + "  CAST((CASE WHEN TB.FLAG_TOXREF = '" + Variable.TRUE + "' THEN TB.TOX_VALUE "
        //             + "             WHEN TB.FLAG_TOXREF = '" + Variable.FALSE + "' THEN (TB.TOX_VALUE * TBR.TOX_CORRECTION_VALUE) / (TBR.FACTOR_EXPTERM * TBR.FACTOR_DR_RELATION) END) AS TEXT), "
        //             + "  CAST(SR.HQ_VALUE AS TEXT), SR.HZ_LEVEL, "
        //             + "  CAST((CASE WHEN SR.REVERSE_VALUE = '' THEN NULL WHEN SR.REVERSE_VALUE > 1 THEN 1 ELSE SR.REVERSE_VALUE END) AS DOUBLE) "
        //             + " FROM " + Variable.T_RA_INFO + " RA "
        //             + " INNER JOIN " + Variable.T_SC_RESULT + " SR ON RA.ASSESSMENT_ID = SR.ASSESSMENT_ID "
        //             + " INNER JOIN " + Variable.T_TX_BDY_INFO + " TB ON RA.BIOCIDE_ID = TB.BIOCIDE_ID AND SUBSTR(SR.SC_CODE, 1, 1) = SUBSTR(TB.EXPROUTE_CODE, 1, 1) AND TB.FLAG_MAIN = '" + Variable.TRUE + "'  "
        //             + " INNER JOIN " + Variable.T_TX_BDY_RESULT + " TBR ON TB.HAZARD_ID = TBR.HAZARD_ID AND TBR.USER_CODE = (CASE WHEN RA.USER_CODE IN ('01', '04', '05', '06', '07') THEN '01' ELSE RA.USER_CODE END) " // 일반소비자 분류 추가
        //             + " INNER JOIN " + Variable.Z_CODE_MASTER + " CM1 ON CM1.MODULE = 'EXPOSURE_ROUTE' AND SUBSTR(TB.EXPROUTE_CODE, 1, 1) = CM1.CODE AND CM1.DEL_YN = 'N' "
        //             + " INNER JOIN " + Variable.Z_CODE_MASTER + " CM2 ON CM2.MODULE = 'SCENARIO_TIME' AND SR.TM_CODE = CM2.CODE AND CM2.DEL_YN = 'N' "
        //             + " INNER JOIN " + Variable.S_SC_BDY_GROUP + " SB ON SB.MODULE = 'SC_INFO' AND SR.SC_CODE = SB.SC_CODE AND SB.DEL_YN = 'N' "
        //             + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND SR.ACTIVE_YN = 'Y' AND SR.VALUE_GROUP = '" + Variable.VALUE_GROUP_A + "' AND SR.SEQ_NO = '" + Variable.SEQ_A + "' "
        //             + " ORDER BY CM2.SORT_ORDER, SB.SORT_ORDER, CM1.SORT_ORDER, SR.SC_GROUP ";
        //    ds_list = (DataSet)conn.LoadQuery(sql_list);
        //    new Set_XtraReport().fn_XRTableDataInput(xrTable_D342, ds_list, null);

        //    // 지수표현식 변환
        //    new Set_XtraReport().fn_XRTableExponentPoint(xrTable_D342, ds_list, 3, 0);
        //    new Set_XtraReport().fn_XRTableExponentPoint(xrTable_D342, ds_list, 4, 0);
        //    new Set_XtraReport().fn_XRTableExponentPoint(xrTable_D342, ds_list, 5, 0);
        //    new Set_XtraReport().fn_XRTableExponentPoint(xrTable_D342, ds_list, 6, 0);
        //    new Set_XtraReport().fn_XRTableExponentPoint(xrTable_D342, ds_list, 8, 0);
        //    new Set_XtraReport().fn_XRTableConvertPercent(xrTable_D342, 8);

        //    // 대국민배포용 승인허용함유량 비공개
        //    if (!Properties.Settings.Default.ADMIN_FLAG) { xrTable_D342.DeleteColumn(xrTable_D342L9); }
        //}

        //private void fn_InputPB_Categorize()
        //{
        //    string sql_info = " SELECT "
        //                    + " CG1.CODE_DESC_KOR AS GHS_NAME, "
        //                    + " CG2.CODE_DESC_KOR AS SUBCLASS_NAME, "
        //                    + " BD.ATTRIBUTE3 "
        //                    + " FROM " + Variable.T_RA_INFO + " RA "
        //                    + " LEFT OUTER JOIN " + Variable.T_BC_DETAIL + " BD ON RA.BIOCIDE_ID = BD.BIOCIDE_ID "
        //                    + " LEFT OUTER JOIN " + Variable.S_BC_CATE_GROUP + " CG1 ON CG1.MODULE = 'GHS' AND BD.ATTRIBUTE1 = CG1.CODE_C "
        //                    + " LEFT OUTER JOIN " + Variable.S_BC_CATE_GROUP + " CG2 ON CG2.MODULE = 'SUBCLASS' AND BD.ATTRIBUTE2 = CG2.CODE_D "
        //                    + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND BD.MODULE = '" + Variable.BC_STEP3 + "' "
        //                    + " ORDER BY BD.CODE ";
        //    DataSet ds_info = (DataSet)conn.LoadQuery(sql_info);

        //    xrTable_D22C1V1.Text = ds_info.Tables[0].Rows[0]["GHS_NAME"].ToString();
        //    xrTable_D22C1V2.Text = ds_info.Tables[0].Rows[1]["GHS_NAME"].ToString();
        //    xrTable_D22C1V3.Text = ds_info.Tables[0].Rows[2]["GHS_NAME"].ToString();
        //    xrTable_D22C1V4.Text = ds_info.Tables[0].Rows[3]["GHS_NAME"].ToString();

        //    xrTable_D22C2V1.Text = ds_info.Tables[0].Rows[0]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V2.Text = ds_info.Tables[0].Rows[1]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V3.Text = ds_info.Tables[0].Rows[2]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V4.Text = ds_info.Tables[0].Rows[3]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V5.Text = ds_info.Tables[0].Rows[4]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V6.Text = ds_info.Tables[0].Rows[5]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V7.Text = ds_info.Tables[0].Rows[6]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V8.Text = ds_info.Tables[0].Rows[7]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V9.Text = ds_info.Tables[0].Rows[8]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V10.Text = ds_info.Tables[0].Rows[9]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V11.Text = ds_info.Tables[0].Rows[10]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V12.Text = ds_info.Tables[0].Rows[11]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V13.Text = ds_info.Tables[0].Rows[12]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V14.Text = ds_info.Tables[0].Rows[13]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V15.Text = ds_info.Tables[0].Rows[14]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V16.Text = ds_info.Tables[0].Rows[15]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V17.Text = ds_info.Tables[0].Rows[16]["SUBCLASS_NAME"].ToString();
        //    xrTable_D22C2V18.Text = ds_info.Tables[0].Rows[17]["SUBCLASS_NAME"].ToString();

        //    xrTable_D22C3V1.Text = ds_info.Tables[0].Rows[0]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V2.Text = ds_info.Tables[0].Rows[1]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V3.Text = ds_info.Tables[0].Rows[2]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V4.Text = ds_info.Tables[0].Rows[3]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V5.Text = ds_info.Tables[0].Rows[4]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V6.Text = ds_info.Tables[0].Rows[5]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V7.Text = ds_info.Tables[0].Rows[6]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V8.Text = ds_info.Tables[0].Rows[7]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V9.Text = ds_info.Tables[0].Rows[8]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V10.Text = ds_info.Tables[0].Rows[9]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V11.Text = ds_info.Tables[0].Rows[10]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V12.Text = ds_info.Tables[0].Rows[11]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V13.Text = ds_info.Tables[0].Rows[12]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V14.Text = ds_info.Tables[0].Rows[13]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V15.Text = ds_info.Tables[0].Rows[14]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V16.Text = ds_info.Tables[0].Rows[15]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V17.Text = ds_info.Tables[0].Rows[16]["ATTRIBUTE3"].ToString();
        //    xrTable_D22C3V18.Text = ds_info.Tables[0].Rows[17]["ATTRIBUTE3"].ToString();
        //}

        //private void fn_InputPB_Character()
        //{
        //    string sql_info = " SELECT BD.CODE, BD.ATTRIBUTE1, BD.ATTRIBUTE2, BD.ATTRIBUTE3 "
        //                    + " FROM " + Variable.T_RA_INFO + " RA "
        //                    + " INNER JOIN " + Variable.T_BC_DETAIL + " BD ON RA.BIOCIDE_ID = BD.BIOCIDE_ID "
        //                    + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND BD.MODULE = '" + Variable.BC_STEP2 + "' AND BD.ATTRIBUTE4 = 'N' ";
        //    DataSet ds_info = (DataSet)conn.LoadQuery(sql_info);

        //    xrTable_D24C1V1.Text = ds_info.Tables[0].Rows[0]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V2.Text = ds_info.Tables[0].Rows[1]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V3.Text = ds_info.Tables[0].Rows[2]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V4.Text = ds_info.Tables[0].Rows[3]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V5.Text = ds_info.Tables[0].Rows[4]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V6.Text = ds_info.Tables[0].Rows[5]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V7.Text = ds_info.Tables[0].Rows[6]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V8.Text = ds_info.Tables[0].Rows[7]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V9.Text = ds_info.Tables[0].Rows[8]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V10.Text = ds_info.Tables[0].Rows[9]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V11.Text = ds_info.Tables[0].Rows[10]["ATTRIBUTE1"].ToString();
        //    xrTable_D24C1V12.Text = ds_info.Tables[0].Rows[11]["ATTRIBUTE1"].ToString();
            
        //    xrTable_D24C2V1.Text = ds_info.Tables[0].Rows[0]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V2.Text = ds_info.Tables[0].Rows[1]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V3.Text = ds_info.Tables[0].Rows[2]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V4.Text = ds_info.Tables[0].Rows[3]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V5.Text = ds_info.Tables[0].Rows[4]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V6.Text = ds_info.Tables[0].Rows[5]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V7.Text = ds_info.Tables[0].Rows[6]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V8.Text = ds_info.Tables[0].Rows[7]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V9.Text = ds_info.Tables[0].Rows[8]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V10.Text = ds_info.Tables[0].Rows[9]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V11.Text = ds_info.Tables[0].Rows[10]["ATTRIBUTE2"].ToString();
        //    xrTable_D24C2V12.Text = ds_info.Tables[0].Rows[11]["ATTRIBUTE2"].ToString();
            
        //    xrTable_D24C3V1.Text = ds_info.Tables[0].Rows[0]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V2.Text = ds_info.Tables[0].Rows[1]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V3.Text = ds_info.Tables[0].Rows[2]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V4.Text = ds_info.Tables[0].Rows[3]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V5.Text = ds_info.Tables[0].Rows[4]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V6.Text = ds_info.Tables[0].Rows[5]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V7.Text = ds_info.Tables[0].Rows[6]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V8.Text = ds_info.Tables[0].Rows[7]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V9.Text = ds_info.Tables[0].Rows[8]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V10.Text = ds_info.Tables[0].Rows[9]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V11.Text = ds_info.Tables[0].Rows[10]["ATTRIBUTE3"].ToString();
        //    xrTable_D24C3V12.Text = ds_info.Tables[0].Rows[11]["ATTRIBUTE3"].ToString();

        //    // 보고서에 단위 추가
        //    if (xrTable_D24C1V2.Text != "" && !xrTable_D24C1V2.Text.Contains("℃")) { xrTable_D24C1V2.Text += " ℃"; }
        //    if (xrTable_D24C1V3.Text != "" && !xrTable_D24C1V3.Text.Contains("℃")) { xrTable_D24C1V3.Text += " ℃"; }
        //    if (xrTable_D24C1V4.Text != "" && !xrTable_D24C1V4.Text.Contains("g/㎤")) { xrTable_D24C1V4.Text += " g/㎤"; }
        //    if (xrTable_D24C1V5.Text != "" && !xrTable_D24C1V5.Text.Contains("Pa")) { xrTable_D24C1V5.Text += " Pa"; }
        //    if (xrTable_D24C1V6.Text != "" && !xrTable_D24C1V6.Text.Contains("mg/L")) { xrTable_D24C1V6.Text += " mg/L"; }
        //    if (xrTable_D24C1V9.Text != "" && !xrTable_D24C1V9.Text.Contains("L/kg")) { xrTable_D24C1V9.Text += " L/kg"; }
        //    if (xrTable_D24C2V5.Text != "" && !xrTable_D24C2V5.Text.Contains("℃")) { xrTable_D24C2V5.Text += " ℃"; }
        //    if (xrTable_D24C2V6.Text != "" && !xrTable_D24C2V6.Text.Contains("℃")) { xrTable_D24C2V6.Text += " ℃"; }
            
        //    string sql_add = " SELECT BD.CODE, BD.ATTRIBUTE1, BD.ATTRIBUTE2, BD.ATTRIBUTE3 "
        //                    + " FROM " + Variable.T_RA_INFO + " RA "
        //                    + " INNER JOIN " + Variable.T_BC_DETAIL + " BD ON RA.BIOCIDE_ID = BD.BIOCIDE_ID "
        //                    + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND BD.MODULE = '" + Variable.BC_STEP2 + "' AND BD.ATTRIBUTE4 = 'Y' ";
        //    DataSet ds_add = (DataSet)conn.LoadQuery(sql_add);

        //    new Set_XtraReport().fn_XRTableDataInput(xrTable_D212, ds_add);
        //}

        //private void fn_InputPTR_Scenario()
        //{
        //    string sql_info = " SELECT RA.ASSESSMENT_ID, "
        //                    + " (SELECT SC_FLAG FROM " + Variable.T_SC_INFO + " SC WHERE RA.ASSESSMENT_ID = SC.ASSESSMENT_ID AND RA.SEQ_NO = '" + seq_no + "' AND SC.TM_CODE = '" + Variable.SCENARIO_TM_CODE_A + "') SCENARIO_A_CODE, "
        //                    + " (SELECT SC_FLAG FROM " + Variable.T_SC_INFO + " SC WHERE RA.ASSESSMENT_ID = SC.ASSESSMENT_ID AND RA.SEQ_NO = '" + seq_no + "' AND SC.TM_CODE = '" + Variable.SCENARIO_TM_CODE_B + "') SCENARIO_B_CODE, "
        //                    + " (SELECT SC_FLAG FROM " + Variable.T_SC_INFO + " SC WHERE RA.ASSESSMENT_ID = SC.ASSESSMENT_ID AND RA.SEQ_NO = '" + seq_no + "' AND SC.TM_CODE = '" + Variable.SCENARIO_TM_CODE_C + "') SCENARIO_C_CODE, "
        //                    + " (SELECT SC_INFO FROM " + Variable.T_SC_INFO + " SC WHERE RA.ASSESSMENT_ID = SC.ASSESSMENT_ID AND RA.SEQ_NO = '" + seq_no + "' AND SC.TM_CODE = '" + Variable.SCENARIO_TM_CODE_A + "') SCENARIO_A_INFO, "
        //                    + " (SELECT SC_INFO FROM " + Variable.T_SC_INFO + " SC WHERE RA.ASSESSMENT_ID = SC.ASSESSMENT_ID AND RA.SEQ_NO = '" + seq_no + "' AND SC.TM_CODE = '" + Variable.SCENARIO_TM_CODE_B + "') SCENARIO_B_INFO, "
        //                    + " (SELECT SC_INFO FROM " + Variable.T_SC_INFO + " SC WHERE RA.ASSESSMENT_ID = SC.ASSESSMENT_ID AND RA.SEQ_NO = '" + seq_no + "' AND SC.TM_CODE = '" + Variable.SCENARIO_TM_CODE_C + "') SCENARIO_C_INFO "
        //                    + " FROM " + Variable.T_RA_INFO + " RA "
        //                    + " WHERE RA.ASSESSMENT_ID = '" + ra_id + "' AND RA.SEQ_NO = '" + seq_no + "' ";
        //    DataSet ds_info = (DataSet)conn.LoadQuery(sql_info);

        //    // 3.3. 노출평가: 라벨 먼저 입력
        //    xrLabel_V321_1.Text = "ㆍ";
        //    xrLabel_V322_1.Text = "ㆍ";
        //    xrLabel_V323_1.Text = "ㆍ";
        //    if (ds_info.Tables[0].Rows[0]["SCENARIO_A_CODE"].ToString() == "True") { xrLabel_V321_1.Text += "해당 없음: " + ds_info.Tables[0].Rows[0]["SCENARIO_A_INFO"].ToString(); } else { if (ds_info.Tables[0].Rows[0]["SCENARIO_A_INFO"].ToString() == "") { xrLabel_V321_1.Text += "내용 없음"; } else { xrLabel_V321_1.Text += ds_info.Tables[0].Rows[0]["SCENARIO_A_INFO"].ToString(); } }
        //    if (ds_info.Tables[0].Rows[0]["SCENARIO_B_CODE"].ToString() == "True") { xrLabel_V322_1.Text += "해당 없음: " + ds_info.Tables[0].Rows[0]["SCENARIO_B_INFO"].ToString(); } else { if (ds_info.Tables[0].Rows[0]["SCENARIO_B_INFO"].ToString() == "") { xrLabel_V322_1.Text += "내용 없음"; } else { xrLabel_V322_1.Text += ds_info.Tables[0].Rows[0]["SCENARIO_B_INFO"].ToString(); } }
        //    if (ds_info.Tables[0].Rows[0]["SCENARIO_C_CODE"].ToString() == "True") { xrLabel_V323_1.Text += "해당 없음: " + ds_info.Tables[0].Rows[0]["SCENARIO_C_INFO"].ToString(); } else { if (ds_info.Tables[0].Rows[0]["SCENARIO_C_INFO"].ToString() == "") { xrLabel_V323_1.Text += "내용 없음"; } else { xrLabel_V323_1.Text += ds_info.Tables[0].Rows[0]["SCENARIO_C_INFO"].ToString(); } }

        //    // 3.3.0 사용 시나리오 검색
        //    string sql_scenario = " SELECT SR.TM_CODE, SR.SC_CODE, SR.SC_GROUP "
        //                        + " FROM " + Variable.T_SC_RESULT + " SR "
        //                        + " WHERE SR.ASSESSMENT_ID = '" + ra_id + "' AND SR.SEQ_NO = '" + Variable.SEQ_A + "' AND SR.ACTIVE_YN = 'Y' "
        //                        + " AND SR.SC_GROUP LIKE '%" + sc_group + "%' ";
        //    DataSet ds_scenarioA = (DataSet)conn.LoadQuery(sql_scenario + "AND SR.TM_CODE = '01' GROUP BY SR.TM_CODE, SR.SC_CODE, SR.SC_GROUP");
        //    DataSet ds_scenarioB = (DataSet)conn.LoadQuery(sql_scenario + "AND SR.TM_CODE = '02' GROUP BY SR.TM_CODE, SR.SC_CODE, SR.SC_GROUP");
        //    DataSet ds_scenarioC = (DataSet)conn.LoadQuery(sql_scenario + "AND SR.TM_CODE = '03' GROUP BY SR.TM_CODE, SR.SC_CODE, SR.SC_GROUP");

        //    // 3.3.1. 사용 시나리오(사용 전, 준비단계)
        //    for (int row = 0; row < ds_scenarioA.Tables[0].Rows.Count; row++)
        //    {
        //        string sc_code = ds_scenarioA.Tables[0].Rows[row]["SC_CODE"].ToString();
        //        string sc_group = ds_scenarioA.Tables[0].Rows[row]["SC_GROUP"].ToString();

        //        XRPanel panel = new XRPanel();
        //        R1_Bdy_ReportFactor ReportFactor = new R1_Bdy_ReportFactor(ra_id, Variable.SCENARIO_TM_CODE_A, sc_code, sc_group);

        //        panel.LocationF = new PointF(0, (row * PANEL_HEIGHT_GAP));
        //        panel.SizeF = new SizeF(PANEL_WIDTH, PANEL_HEIGHT);
        //        panel.Controls.Add(ReportFactor.xrTable_MAIN);
                
        //        xrPanel_P331.Controls.Add(panel);
        //    }

        //    // 3.3.2. 사용 시나리오(사용 중)
        //    for (int row = 0; row < ds_scenarioB.Tables[0].Rows.Count; row++)
        //    {
        //        string sc_code = ds_scenarioB.Tables[0].Rows[row]["SC_CODE"].ToString();
        //        string sc_group = ds_scenarioB.Tables[0].Rows[row]["SC_GROUP"].ToString();

        //        XRPanel panel = new XRPanel();
        //        R1_Bdy_ReportFactor ReportFactor = new R1_Bdy_ReportFactor(ra_id, Variable.SCENARIO_TM_CODE_B, sc_code, sc_group);

        //        panel.LocationF = new PointF(0, (row * PANEL_HEIGHT_GAP));
        //        panel.SizeF = new SizeF(PANEL_WIDTH, PANEL_HEIGHT);
        //        panel.Controls.Add(ReportFactor.xrTable_MAIN);

        //        xrPanel_P332.Controls.Add(panel);
        //    }

        //    // 3.3.3. 사용 시나리오(사용 후, 2차노출)
        //    for (int row = 0; row < ds_scenarioC.Tables[0].Rows.Count; row++)
        //    {
        //        string sc_code = ds_scenarioC.Tables[0].Rows[row]["SC_CODE"].ToString();
        //        string sc_group = ds_scenarioC.Tables[0].Rows[row]["SC_GROUP"].ToString();

        //        XRPanel panel = new XRPanel();
        //        R1_Bdy_ReportFactor ReportFactor = new R1_Bdy_ReportFactor(ra_id, Variable.SCENARIO_TM_CODE_C, sc_code, sc_group);

        //        panel.LocationF = new PointF(0, (row * PANEL_HEIGHT_GAP));
        //        panel.SizeF = new SizeF(PANEL_WIDTH, PANEL_HEIGHT);
        //        panel.Controls.Add(ReportFactor.xrTable_MAIN);

        //        xrPanel_P333.Controls.Add(panel);
        //    }
        //}

    }
}
