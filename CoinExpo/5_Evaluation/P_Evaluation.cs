using DevExpress.XtraCharts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


namespace CoinExpo._5_Evaluation
{
    public partial class P_Evaluation : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);
        EvaluationChartManager chartManager = null;

        public P_Evaluation()
        {
            InitializeComponent();

            Setup();
        }

        private void Setup()
        {
            cb_LogChange.Visible = false;
            cb_LogChange.Checked = false;
            btn_ProdDetailInfo.Visible = false;
            cb_PROD_NM.Visible = false;
            label7.Visible = false;            

            if (chartManager == null)
                chartManager = new EvaluationChartManager();

            Setup_ButtonImage();

            WireViewEvents();
        }

        private void Setup_ButtonImage()
        {
            new WinFormHelper.Control.ImageButtonHelper(Btn_Start, Resource.STA.basic, Resource.STA.mouse, Resource.STA.press);
        }

        private void Init_ComboBox()
        {
            // ComboBox 속성
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_PROD_CLASS, "PRDR_CTGR", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_PROD_FORM1, "PRDT_FORM1", " AND CD = 'S05'");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_COMPRSS_TYPE, "COMPRSS_TYPE", "CD_DESC_RPRS", "선택");
            new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_NOZL_TYPE, "NOZL_TYPE", "CD_DESC_RPRS", "선택");
        }

        private void WireViewEvents()
        {
            this.Load += new EventHandler(P_Evaluation_Load);            
            cb_PROD_CLASS.SelectionChangeCommitted += new EventHandler(cb_PROD_CLASS_SelectionChangeComitted);
            cb_PROD_TYPE.SelectionChangeCommitted += new EventHandler(cb_PROD_TYPE_SelectionChangeComitted);
            cb_PROD_FORM1.SelectionChangeCommitted += new EventHandler(cb_PROD_FORM1_SelectionChangeComitted);
            //cb_PROD_FORM2.SelectionChangeCommitted += new EventHandler(cb_PROD_FORM2_SelectionChangeComitted);
            rb_MTP01.Click += new EventHandler(rb_MTP_Click);
            rb_MTP02.Click += new EventHandler(rb_MTP_Click);
            cb_MEAS_CTGR.SelectionChangeCommitted += new EventHandler(cb_MEAS_CTGR_SelectionChangeCommitted);
            Btn_Start.Click += new EventHandler(Btn_Start_Click);
            cb_LogChange.Click += new EventHandler(cb_LogChange_Click);
            Btn_ExcelDown.Click += new EventHandler(Btn_ExcelDown_Click);
            Btn_ImageDown.Click += new EventHandler(Btn_ImageDown_Click);
            cb_PROD_NM.SelectionChangeCommitted += new EventHandler(cb_PROD_NM_Click);
            chartControl1.LegendItemChecked += OnLegendItemChecked;
        }

        bool initializationFlag = false;

        void OnLegendItemChecked(object sender, LegendItemCheckedEventArgs e)
        {
            if (initializationFlag == true)
                return;
            initializationFlag = true;
            {
                Series checkedSeries = e.CheckedElement as Series;

                if (checkedSeries == null)
                    throw new Exception("Expected series only");

                foreach (Series series in chartControl1.Series)
                {
                    if (checkedSeries.Name == series.Name)
                    { 
                        if(!checkedSeries.CheckedInLegend)
                            series.CheckedInLegend = false; 
                        else
                            series.CheckedInLegend = true;
                        //series.CheckedInLegend = true;
                    }
                }
                //chartControl.Titles[0].Text = checkedSeries.Name;
            }
            initializationFlag = false;
        }

        private void P_Evaluation_Load(object sender, EventArgs e)
        {
            Init_ComboBox();
        }

        private void cb_PROD_CLASS_SelectionChangeComitted(object sender, EventArgs e)
        {
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_PROD_TYPE, "PRDT_TYPE", " AND PAR_CD='" + cb_PROD_CLASS.SelectedValue + "'");
        }

        private void cb_PROD_TYPE_SelectionChangeComitted(object sender, EventArgs e)
        {
            //Init_LabelNameItem();
        }

        private void cb_PROD_FORM1_SelectionChangeComitted(object sender, EventArgs e)
        {
            new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_PROD_FORM2, "PRDT_FORM2", " AND PAR_CD='" + cb_PROD_FORM1.SelectedValue + "'");
        }

        private void cb_PROD_FORM2_SelectionChangeComitted(object sender, EventArgs e)
        {
            //Init_LabelNameItem();

        }

        //private void Init_LabelNameItem()
        //{
        //    string prod_class = null;
        //    if (cb_PROD_CLASS.SelectedValue != null)
        //        prod_class = cb_PROD_CLASS.SelectedValue.ToString();

        //    string prod_type = null;
        //    if (cb_PROD_TYPE.SelectedValue != null)
        //        prod_type = cb_PROD_TYPE.SelectedValue.ToString();

        //    string prod_form1 = null;
        //    if (cb_PROD_FORM1.SelectedValue != null)
        //        prod_form1 = cb_PROD_FORM1.SelectedValue.ToString();

        //    string prod_form2 = null;
        //    if (cb_PROD_FORM2.SelectedValue != null)
        //        prod_form2 = cb_PROD_FORM2.SelectedValue.ToString();

        //    if (prod_class != null && prod_type != null && prod_form1 != null && prod_form2 != null)
        //        new Function.ComboBoxHelper().Init_ComboBox_PROD_NAME(cb_LABEL_NM, prod_class, prod_type, prod_form1, prod_form2, "LABEL_NM");
        //}

        private void rb_MTP_Click(object sender, EventArgs e)
        {
            if(rb_MTP01.Checked)
            {
                string module = "MEAS_CTGR";
                string conditions = " AND PAR_CD = 'MTP02' ";

                //MTP02
                new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_MEAS_CTGR, module, conditions);
                cb_AERO_GRP.Enabled = false;
            }
            else if(rb_MTP02.Checked)
            {
                string module = "MEAS_CTGR";
                string conditions = " AND PAR_CD = 'MTP01' ";

                //MTP01
                new Function.ComboBoxHelper().Init_ComboBox_CDMST_CONDITION(cb_MEAS_CTGR, module, conditions);
                cb_AERO_GRP.Enabled = false;
            }
        }

        private void cb_MEAS_CTGR_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string ctgr = cb_MEAS_CTGR.SelectedValue.ToString();
            string module = "AERO_GRP";

            if (ctgr == "MTP0101") { cb_AERO_GRP.Enabled = true; new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_AERO_GRP, module, "CD_DESC_RPRS", "선택"); }
            else { cb_AERO_GRP.Enabled = false; new Function.ComboBoxHelper().Init_ComboBox_CDMST(cb_AERO_GRP, module, "CD_DESC_RPRS", ""); }
        }

        private bool fn_ValidationCheck()
        {
            bool stop_flag = false;

            //if (cb_PROD_CLASS.SelectedValue == null || cb_PROD_CLASS.SelectedIndex <= 0) { MessageBox.Show("제품 분류를 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true; }
            //if (cb_PROD_TYPE.SelectedValue == null || cb_PROD_TYPE.SelectedIndex <= 0) { MessageBox.Show("제품 유형을 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true; }
            //if (cb_PROD_FORM1.SelectedValue == null || cb_PROD_FORM1.SelectedIndex <= 0) { MessageBox.Show("제형 1를 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true; }
            //if (cb_PROD_FORM2.SelectedValue == null || cb_PROD_FORM2.SelectedIndex <= 0) { MessageBox.Show("제형 2를 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true; }
            //if (cb_COMPRSS_TYPE.SelectedValue == null || cb_COMPRSS_TYPE.SelectedIndex <= 0) { MessageBox.Show("분사 유형을 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true; }
            //if (cb_NOZL_TYPE.SelectedValue == null || cb_NOZL_TYPE.SelectedIndex <= 0) { MessageBox.Show("노줄 유형을 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true; }
            if( (cb_PROD_CLASS.SelectedValue == null || cb_PROD_CLASS.SelectedIndex <= 0)
                && (cb_PROD_TYPE.SelectedValue == null || cb_PROD_TYPE.SelectedIndex <= 0)
                && (cb_PROD_FORM1.SelectedValue == null || cb_PROD_FORM1.SelectedIndex <= 0)
                && (cb_PROD_FORM2.SelectedValue == null || cb_PROD_FORM2.SelectedIndex <= 0)
                && (cb_COMPRSS_TYPE.SelectedValue == null || cb_COMPRSS_TYPE.SelectedIndex <= 0)
                && (cb_NOZL_TYPE.SelectedValue == null || cb_NOZL_TYPE.SelectedIndex <= 0) )
            {
                MessageBox.Show("제품분류군을 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true;
            }
            if(!rb_MTP01.Checked && !rb_MTP02.Checked) { MessageBox.Show("측정 구분을 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true; }
            if (cb_MEAS_CTGR.SelectedValue == null || cb_MEAS_CTGR.SelectedIndex <= 0) { MessageBox.Show("분석 대상을 선택하지 않았습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning); return true; }
            return stop_flag;
        }

        private void Btn_Start_Click(object sender, EventArgs e)
        {            
            if (fn_ValidationCheck())            
                return;

            DevExpressHelper.Loading.Open();
            fn_ControlRefresh();
            fn_EvaluationStart();
            fn_ControlVisibleSet();
            DevExpressHelper.Loading.Close();
        }

        private void cb_LogChange_Click(object sender, EventArgs e)
        {
            //fn_CreateCUMChartData();
            fn_EvaluationStart();
            fn_ControlVisibleSet();

            if (cb_LogChange.Checked)
                cb_LogChange.Text = "복구";
            else            
                cb_LogChange.Text = "log변환";             
        }

        // 1. 제품 분류/유형 | 제형 | 분사 유형 | 노줄 유형 의 선택으로 BH_PROD_INFO 테이블에서 BH_PROD_SEQ 추출
        // 2. BH_PROD_SEQ로 PROD_EXP_INFO 테이블에서 EXP_INFO_ID 추출
        // 3. 실시간이면 PROD_RT_RSLT 테이블 | 누적이면 RPOD_CUM_RSLT 테이블
        // 4. 분석 대상
        // 5. 제품별 조회 조건 (전체 | 개별)
        // 6. Log 변환 조건
        //private void fn_EvaluationStart()
        //{
        //    chartControl1.Titles.Clear();
        //    chartControl1.Controls.Clear();
        //    chartControl1.Series.Clear();

        //    // 1. 제품 분류/유형 | 제형 | 분사 유형 | 노줄 유형 의 선택으로 BH_PROD_INFO 테이블에서 BH_PROD_SEQ 추출
        //    string strWhere = fn_InitWhereQuery();

        //    var data = chartManager.GetData(0x00, strWhere);

        //    if(data != null)
        //    {
        //        string title = "";
        //        string unit = "";

        //        // 2. BH_PROD_SEQ로 PROD_EXP_INFO 테이블에서 EXP_INFO_ID 추출
        //        strWhere = "";
        //        string bh_prod_seq = "";
        //        string meas_type = "";

        //        for (int row = 0; row < data.Rows.Count; row++)
        //        {
        //            bh_prod_seq = data.Rows[row]["BH_PROD_SEQ"].ToString();

        //            if (rb_MTP01.Checked)
        //                meas_type = "MTP02";
        //            else if (rb_MTP02.Checked)
        //                meas_type = "MTP01";

        //            if(row == data.Rows.Count - 1)
        //                strWhere += string.Format("(BH_PROD_SEQ = '{0}' AND MEAS_TYPE_CM = '{1}')", bh_prod_seq, meas_type);
        //            else
        //                strWhere += string.Format("(BH_PROD_SEQ = '{0}' AND MEAS_TYPE_CM = '{1}') OR", bh_prod_seq, meas_type);
        //        }

        //        if(strWhere.Length > 0)
        //        {
        //            var expData = chartManager.GetData(0x01, strWhere);

        //            if(expData != null)
        //            {
        //                // 3. 실시간이면 PROD_RT_RSLT 테이블 | 누적이면 RPOD_CUM_RSLT 테이블
        //                strWhere = "";

        //                //누적
        //                if (meas_type == "MTP02")
        //                {
        //                    cb_PROD_NM.Visible = true;
        //                    label7.Visible = true;

        //                    try
        //                    {
        //                        string strMeasCtgr = cb_MEAS_CTGR.SelectedValue.ToString(); //노줄유형

        //                        string strExpInfoId = "";

        //                        for (int row = 0; row < expData.Rows.Count; row++)
        //                        {
        //                            strExpInfoId = expData.Rows[row]["EXP_INFO_ID"].ToString();
        //                            strWhere += string.Format("(EXP_INFO_ID = '{0}' AND MEAS_CTGR_CM = '{1}') OR", strExpInfoId, strMeasCtgr);
        //                        }

        //                        if (strWhere.Length > 0)
        //                            strWhere = strWhere.Substring(0, strWhere.Length - 2);

        //                        var cumData = chartManager.GetData(0x02, strWhere);

        //                        if (cumData != null)
        //                        {
        //                            //제품별 조회 comboBox Item 추가
        //                            fn_PROD_NM_ItemAdd(cumData);

        //                            if (cb_MEAS_CTGR.SelectedValue != null && cb_MEAS_CTGR.SelectedIndex >= 0)
        //                            {
        //                                fn_CreateCUMChartData();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            //[Error] 제품 실헝정보 GetData 실패
        //                            MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                        }
        //                    }
        //                    catch(Exception ex)
        //                    {
        //                        //[Error] 제품 실헝정보 GetData 실패
        //                        MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                    }
        //                }
        //                //실시간
        //                else if (meas_type == "MTP01")
        //                {
        //                    cb_PROD_NM.Visible = true;
        //                    label7.Visible = true;

        //                    title += "시간 및 거리별 ";

        //                    try
        //                    {
        //                        string strMeasCtgr = cb_MEAS_CTGR.SelectedValue.ToString(); //노줄유형
        //                        string strAeroGrp = cb_AERO_GRP.SelectedValue.ToString(); //노줄유형
        //                        string strExpInfoId = "";

        //                        for (int row = 0; row < expData.Rows.Count; row++)
        //                        {
        //                            strExpInfoId = expData.Rows[row]["EXP_INFO_ID"].ToString();
        //                            if (strMeasCtgr == "MTP0101")
        //                                strWhere += string.Format("(EXP_INFO_ID = '{0}' AND MEAS_CTGR_CM = '{1}' AND AERO_GRP_CM = '{2}') OR", strExpInfoId, strMeasCtgr, strAeroGrp);
        //                            else if (strMeasCtgr == "MTP0103")
        //                                strWhere += string.Format("(EXP_INFO_ID = '{0}' AND MEAS_CTGR_CM = '{1}') OR", strExpInfoId, strMeasCtgr);
        //                        }

        //                        if (strWhere.Length > 0)
        //                            strWhere = strWhere.Substring(0, strWhere.Length - 2);

        //                        var rtData = chartManager.GetData(0x03, strWhere);

        //                        if (rtData != null)
        //                        {
        //                            //제품별 조회 comboBox Item 추가
        //                            fn_PROD_NM_ItemAdd(rtData);

        //                            if (cb_MEAS_CTGR.SelectedValue != null && cb_MEAS_CTGR.SelectedIndex > 0)
        //                            {
        //                                //fn_CreateRTChartData();
        //                                var chartdata = chartManager.CreateRTChart(rtData, "");

        //                                if (cb_MEAS_CTGR.SelectedValue.ToString() == "MTP0101")
        //                                {
        //                                    if (cb_AERO_GRP.SelectedValue.ToString() == "AG05")
        //                                        title = "시간 및 거리별 총입자 수농도";
        //                                    else
        //                                        title = string.Format("시간 및 거리별 {0}입자 수농도", cb_AERO_GRP.SelectedText);
        //                                    unit = "#/cm3";
        //                                }
        //                                else if (cb_MEAS_CTGR.SelectedValue.ToString() == "MTP0103")
        //                                {
        //                                    title = "시간 및 거리별 TVOC 농도";
        //                                    unit = "mg/m3";
        //                                }

        //                                DrawTotalRTChart(chartdata, title, unit);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            //[Error] 제품 실헝정보 GetData 실패
        //                            MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                        }
        //                    }
        //                    catch(Exception ex)
        //                    {
        //                        //[Error] 제품 실헝정보 GetData 실패
        //                        MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                //[Error] 제품 실헝정보 GetData 실패
        //                MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        //[Error] 거동평가 제품정보 GetData 실패
        //        MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    }
        //}

        private void fn_ControlRefresh()
        {
            if (cb_PROD_NM.Items.Count > 0)
                cb_PROD_NM.SelectedIndex = -1;


            cb_LogChange.Checked = false;
            cb_LogChange.Text = "log변환";
            cb_LogChange.Visible = false;
            btn_ProdDetailInfo.Visible = false;
        }

        private void fn_EvaluationStart()
        {
            chartControl1.Titles.Clear();
            chartControl1.Controls.Clear();
            chartControl1.Series.Clear();


            // 1. 제품 분류/유형 | 제형 | 분사 유형 | 노줄 유형 의 선택으로 BH_PROD_INFO 테이블에서 BH_PROD_SEQ 추출
            string strWhere = fn_InitProdInfoQuery();

            var data = chartManager.GetData(0x00, strWhere);

            if (data == null)
            {
                //[Error] 거동평가 제품정보 GetData 실패
                MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = "";
            string unit = "";

            // 2. BH_PROD_SEQ로 PROD_EXP_INFO 테이블에서 EXP_INFO_ID 추출
            string meas_type = "";
            if (rb_MTP01.Checked)
                meas_type = "MTP02";
            else if (rb_MTP02.Checked)
                meas_type = "MTP01";

            strWhere = fn_InitExpInfoQuery(data, meas_type);           

            var expData = chartManager.GetData(0x01, strWhere);

            if(expData == null)
            {
                //[Error] 제품 실헝정보 GetData 실패
                MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // 3. 실시간이면 PROD_RT_RSLT 테이블 | 누적이면 RPOD_CUM_RSLT 테이블
            //누적
            if (meas_type == "MTP02")
            {
                cb_PROD_NM.Visible = true;
                label7.Visible = true;

                try
                {
                    strWhere = fn_InitCumRsltQuery(expData);                   

                    var cumData = chartManager.GetData(0x02, strWhere);

                    if (cumData != null)
                    {
                        //제품별 조회 comboBox Item 추가
                        if (cb_PROD_NM.SelectedIndex <= 0)
                            fn_PROD_NM_ItemAdd(cumData);

                        fn_CreateCUMChartData(cumData);
                    }
                    else
                    {
                        //[Error] 제품 실헝정보 GetData 실패
                        MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    //[Error] 제품 실헝정보 GetData 실패
                    MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            //실시간
            else if (meas_type == "MTP01")
            {
                cb_PROD_NM.Visible = true;
                label7.Visible = true;

                try
                {
                    strWhere = fn_InitRtRsltQuery(expData);

                    var rtData = chartManager.GetData(0x03, strWhere);

                    if (rtData != null)
                    {
                        //제품별 조회 comboBox Item 추가
                        if (cb_PROD_NM.SelectedIndex <= 0)
                            fn_PROD_NM_ItemAdd(rtData);

                        fn_CreateRTChartData(rtData);
                    }
                    else
                    {
                        //[Error] 제품 실헝정보 GetData 실패
                        MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    //[Error] 제품 실헝정보 GetData 실패
                    MessageBox.Show("평가할 제품에 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

        }

        private string fn_InitProdInfoQuery()
        {
            string strWhere = "";

            string strProdClass = ""; //제품분류
            if (cb_PROD_CLASS.SelectedValue != null && cb_PROD_CLASS.SelectedValue.ToString() != "")
                strWhere += "AND PROD_CLASS_CM = '" + cb_PROD_CLASS.SelectedValue.ToString() + "'";

            string strProdType = ""; //제품유형
            if (cb_PROD_TYPE.SelectedValue != null && cb_PROD_TYPE.SelectedValue.ToString() != "")
                strWhere += "AND PROD_TYPE_CM = '" + cb_PROD_TYPE.SelectedValue.ToString() + "'";

            string strProdForm1 = ""; //제형1
            if (cb_PROD_FORM1.SelectedValue != null && cb_PROD_FORM1.SelectedValue.ToString() != "")
                strWhere += "AND PROD_FORM1_CM = '" + cb_PROD_FORM1.SelectedValue.ToString() + "'";

            string strProdForm2 = ""; //제형2
            if (cb_PROD_FORM2.SelectedValue != null && cb_PROD_FORM2.SelectedValue.ToString() != "")
                strWhere += "AND PROD_FORM2_CM = '" + cb_PROD_FORM2.SelectedValue.ToString() + "'";

            string strCompType = ""; //분사유형
            if (cb_COMPRSS_TYPE.SelectedValue != null && cb_COMPRSS_TYPE.SelectedValue.ToString() != "")
                strWhere += "AND COMPRSS_TYPE_CM = '" + cb_COMPRSS_TYPE.SelectedValue.ToString() + "'";

            string strNozlType = ""; //노줄유형
            if (cb_NOZL_TYPE.SelectedValue != null && cb_NOZL_TYPE.SelectedValue.ToString() != "")
                strWhere += "AND NOZL_TYPE_CM = '" + cb_NOZL_TYPE.SelectedValue.ToString() + "'";

            if (strWhere.Length > 0)
                strWhere = strWhere.Substring(3, strWhere.Length - 3);

            return strWhere;
        }

        private string fn_InitExpInfoQuery(DataTable data, string meas_type)
        {
            string strWhere = "";
            string bh_prod_seq = "";

            if(data != null)
            {
                for (int row = 0; row < data.Rows.Count; row++)
                {
                    bh_prod_seq = data.Rows[row]["BH_PROD_SEQ"].ToString();

                    if (row == data.Rows.Count - 1)
                        strWhere += string.Format("(BH_PROD_SEQ = '{0}' AND MEAS_TYPE_CM = '{1}')", bh_prod_seq, meas_type);
                    else
                        strWhere += string.Format("(BH_PROD_SEQ = '{0}' AND MEAS_TYPE_CM = '{1}') OR", bh_prod_seq, meas_type);
                }
            }


            return strWhere;
        }

        private string fn_InitCumRsltQuery(DataTable expData)
        {
            string strWhere = "";
            string strMeasCtgr = cb_MEAS_CTGR.SelectedValue.ToString(); //노줄유형

            string strExpInfoId = "";

            for (int row = 0; row < expData.Rows.Count; row++)
            {
                strExpInfoId = expData.Rows[row]["EXP_INFO_ID"].ToString();
                strWhere += string.Format("(EXP_INFO_ID = '{0}' AND MEAS_CTGR_CM = '{1}') OR", strExpInfoId, strMeasCtgr);
            }

            if (strWhere.Length > 0)
                strWhere = strWhere.Substring(0, strWhere.Length - 2);

            return strWhere;
        }

        private string fn_InitRtRsltQuery(DataTable expData)
        {
            string strWhere = "";

            string strMeasCtgr = cb_MEAS_CTGR.SelectedValue.ToString(); //노줄유형
            string strAeroGrp = cb_AERO_GRP.SelectedValue.ToString(); //노줄유형
            string strExpInfoId = "";

            for (int row = 0; row < expData.Rows.Count; row++)
            {
                strExpInfoId = expData.Rows[row]["EXP_INFO_ID"].ToString();

                if (strMeasCtgr == "MTP0101")
                    strWhere += string.Format("(EXP_INFO_ID = '{0}' AND MEAS_CTGR_CM = '{1}' AND AERO_GRP_CM = '{2}') OR", strExpInfoId, strMeasCtgr, strAeroGrp);
                else 
                    strWhere += string.Format("(EXP_INFO_ID = '{0}' AND MEAS_CTGR_CM = '{1}') OR", strExpInfoId, strMeasCtgr);
            }

            if (strWhere.Length > 0)
                strWhere = strWhere.Substring(0, strWhere.Length - 2);

            return strWhere;
        }

        private void fn_CreateCUMChartData(DataTable cumRsltData)
        {
            if(cumRsltData != null && cumRsltData.Rows.Count > 0)
            {
                string prodName = "";
                string title = "";
                string unit = "";

                if (cb_PROD_NM.SelectedIndex > 0)
                    prodName = cb_PROD_NM.SelectedValue.ToString();

                var chartdata = chartManager.CreateCUMChart(cumRsltData, cb_LogChange.Checked, prodName);

                if (cb_MEAS_CTGR.SelectedValue.ToString() == "MTP0201")                    
                    title = "거리별 VOC 농도";                    
                else if (cb_MEAS_CTGR.SelectedValue.ToString() == "MTP0202")                    
                    title = "거리별 중금속 농도";
                    
                if (cb_LogChange.Checked)
                    unit = "log(mg/m3)";
                else
                    unit = "mg/m3";

                if (prodName == "")
                    DrawTotalCUMChart(chartdata, title, unit);
                else
                    DrawCUMChart(chartdata, title, unit);
            }                    
        }

        private void fn_CreateRTChartData(DataTable rtRsltData)
        {
            string title = "";
            string unit = "";

            if (rtRsltData != null && rtRsltData.Rows.Count > 0)
            {
                string prodName = "";
                if (cb_PROD_NM.SelectedIndex > 0)
                    prodName = cb_PROD_NM.SelectedValue.ToString();

                var chartdata = chartManager.CreateRTChart(rtRsltData, prodName);

                if (cb_MEAS_CTGR.SelectedValue.ToString() == "MTP0101")
                {
                    if (cb_AERO_GRP.SelectedValue.ToString() == "AG05")
                        title = "시간 및 거리별 총입자 수농도";
                    else
                        title = string.Format("시간 및 거리별 {0}입자 수농도", cb_AERO_GRP.SelectedText);
                    unit = "#/cm3";
                }
                else
                {
                    title = $"시간 및 거리별 {cb_MEAS_CTGR.SelectedText} 농도";
                    unit = "mg/m3";
                }

                if (prodName == "")
                    DrawTotalRTChart(chartdata, title, unit);
                else
                    DrawRTChart(chartdata, title, unit);
            }
        }

        private void fn_PROD_NM_ItemAdd(DataTable dataTable)
        {
            string strWhere = "";

            var expIdGroup = dataTable.AsEnumerable()
                .GroupBy(row => new { ExpId = row.Field<string>("EXP_INFO_ID") })
                .Select(group => group.First())
                .CopyToDataTable();
            strWhere = " SELECT EI.EXP_INFO_ID AS CD, PI.LABEL_NM AS CD_DESC_RPRS "
                     + " FROM BH_PROD_INFO PI LEFT OUTER JOIN PROD_EXP_INFO EI ON EI.BH_PROD_SEQ = PI.BH_PROD_SEQ WHERE ";
            for (int row = 0; row < expIdGroup.Rows.Count; row++)
            {
                strWhere += string.Format(" EI.EXP_INFO_ID = '{0}' OR", expIdGroup.Rows[row]["EXP_INFO_ID"].ToString());
            }
            strWhere = strWhere.Substring(0, strWhere.Length - 2);

            var comboItem = (DataSet)conn.LoadQuery(strWhere);

            if(comboItem != null)
                new WinFormHelper.Control.ComboBoxHelper(cb_PROD_NM, comboItem, "CD", "CD_DESC_RPRS", "전체");
        }

        private void fn_ControlVisibleSet()
        {
            if (cb_PROD_NM != null && cb_PROD_NM.SelectedIndex > 0)
            {
                btn_ProdDetailInfo.Visible = true;
            }
            else
                btn_ProdDetailInfo.Visible = false;

            if (cb_PROD_NM.SelectedIndex >= 0 && rb_MTP01.Checked)
                cb_LogChange.Visible = true;
            else
                cb_LogChange.Visible = false;
        }

        public void DrawRTChart(List<DataTable> dataTables, string strTitle, string unit)
        {
            //차트 초기화
            chartControl1.Titles.Clear();
            chartControl1.Controls.Clear();
            chartControl1.Series.Clear();

            // 데이터 시리즈 추가
            foreach (DataTable table in dataTables)
            {
                // Create a line series.
                Series _lineSeries = new Series(table.TableName, ViewType.Spline);
                _lineSeries.ArgumentScaleType = ScaleType.DateTime;
                _lineSeries.ArgumentDataMember = "MEAS_TIME";
                _lineSeries.ValueDataMembers[0] = "CONC";

                _lineSeries.DataSource = table;
                //_lineSeries.View.Color = color;
                _lineSeries.ShowInLegend = true;

                chartControl1.Series.Add(_lineSeries);
            }            

            //다이어그램 설정
            XYDiagram diagram = chartControl1.Diagram as XYDiagram;

            if (diagram != null)
            {
                diagram.AxisX.Label.TextPattern = "{A: HH:mm}";
                diagram.AxisX.Label.Font = new System.Drawing.Font("나눔고딕", 9, FontStyle.Regular);
                diagram.AxisX.DateTimeScaleOptions.ScaleMode = ScaleMode.Manual;
                //diagram.AxisX.DateTimeScaleOptions.GridSpacing = 5;
                diagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Minute;
                diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Minute;

                diagram.AxisY.Title.Text = unit;
                diagram.AxisY.Title.Font = new System.Drawing.Font("나눔고딕", 12, FontStyle.Bold);
                diagram.AxisY.Label.Font = new System.Drawing.Font("나눔고딕", 9, FontStyle.Regular);

                diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.Title.Alignment = StringAlignment.Center;


                DateTime minTime = DateTime.MaxValue;
                DateTime maxTime = DateTime.MinValue;

                foreach (DataRow row in dataTables[0].Rows)
                {
                    DateTime time = (DateTime)row["MEAS_TIME"];

                    if (time < minTime)
                        minTime = time;

                    if (time > maxTime)
                        maxTime = time;
                }

                diagram.AxisX.WholeRange.SetMinMaxValues(minTime, maxTime);
                diagram.AxisX.WholeRange.SideMarginsValue = 0;
                

                //다이어그램 Zoom 기능 추가
                diagram.EnableAxisXZooming = true;
                diagram.EnableAxisYZooming = true;
                diagram.ZoomingOptions.UseMouseWheel = true;
                //diagram.ZoomingOptions.UseKeyboard = true;
                //diagram.ZoomingOptions.UseKeyboardWithMouse = true;
                //diagram.ZoomingOptions.UseTouchDevice = true;
                //diagram.ZoomIn(diagram.DefaultPane);
                //diagram.ZoomOut(diagram.DefaultPane);

                //다이어그램 Scroll 기능 추가
                diagram.EnableAxisXScrolling = true;
                diagram.EnableAxisYScrolling = true;
            }

            //Series Legend 표시 설정
            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartControl1.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            chartControl1.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartControl1.Legend.Direction = LegendDirection.LeftToRight;

            //Chart Title 설정
            ChartTitle title = new ChartTitle();
            title.Text = strTitle;
            title.Alignment = StringAlignment.Center;
            title.Dock = ChartTitleDockStyle.Top;
            title.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            title.Font = new System.Drawing.Font("나눔고딕", 12, FontStyle.Bold);
            chartControl1.Titles.Add(title);
        }

        public void DrawTotalCUMChart(List<DataTable> dataTables, string strTitle, string unit)
        {
            //차트 초기화
            chartControl1.Titles.Clear();
            chartControl1.Controls.Clear();
            chartControl1.Series.Clear();

            //BoxPlotDataPoint boxplotData = new BoxPlotDataPoint();

            foreach (DataTable dataTable in dataTables)
            {
                Series series = new Series(dataTable.TableName, ViewType.BoxPlot);
                series.DataSource = BoxPlotDataPoint.GetDataPoints(dataTable);
                series.SetBoxPlotDataMembersWithOutliers("Argument", "Min", "Quartile1", "Median", "Quartile3", "Max", "Mean", "Outliers");
                chartControl1.Series.Add(series);

                chartControl1.Legend.UseCheckBoxes = true;
                chartControl1.Series[dataTable.TableName].CheckedInLegend = true;
            }

            XYDiagram diagram = chartControl1.Diagram as XYDiagram;
            diagram.AxisX.Tickmarks.MinorVisible = false;

            diagram.AxisY.Title.Text = unit;
            diagram.AxisY.Title.Font = new System.Drawing.Font("나눔고딕", 12, FontStyle.Bold);
            diagram.AxisY.Label.Font = new System.Drawing.Font("나눔고딕", 9, FontStyle.Regular);

            diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisY.Title.Alignment = StringAlignment.Center;
            //diagram.AxisY.WholeRange.MinValue = 

            if (cb_LogChange.Checked)
            {
                diagram.AxisY.Logarithmic = true;
                diagram.AxisY.LogarithmicBase = 10;
                //diagram.AxisY.Label.TextPattern = "{1:E0}";
            }
            else
            {
                diagram.AxisY.Logarithmic = false;
                diagram.AxisY.NumericScaleOptions.AutoGrid = true;
                diagram.AxisY.Label.TextPattern = "";
            }

            //다이어그램 Zoom 기능 추가
            diagram.EnableAxisXZooming = true;
            diagram.EnableAxisYZooming = true;
            diagram.ZoomingOptions.UseMouseWheel = true;
            //diagram.ZoomingOptions.UseKeyboard = true;
            //diagram.ZoomingOptions.UseKeyboardWithMouse = true;
            //diagram.ZoomingOptions.UseTouchDevice = true;
            //diagram.ZoomIn(diagram.DefaultPane);
            //diagram.ZoomOut(diagram.DefaultPane);

            //다이어그램 Scroll 기능 추가
            diagram.EnableAxisXScrolling = true;
            diagram.EnableAxisYScrolling = true;

            //Series Legend 표시 설정
            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartControl1.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            chartControl1.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartControl1.Legend.Direction = LegendDirection.LeftToRight;

            //Chart Title 설정
            ChartTitle title = new ChartTitle();
            title.Text = strTitle;
            title.Alignment = StringAlignment.Center;
            title.Dock = ChartTitleDockStyle.Top;
            title.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            title.Font = new System.Drawing.Font("나눔고딕", 12, FontStyle.Bold);

            chartControl1.Titles.Add(title);
        }

        public void DrawTotalRTChart(List<DataTable> dataTables, string strTitle, string unit)
        {
            //차트 초기화
            chartControl1.Titles.Clear();
            chartControl1.Controls.Clear();
            chartControl1.Series.Clear();

            // 사용할 색상을 배열로 정의
            Color[] areaColors = { Color.FromArgb(255, 200, 200), Color.FromArgb(200, 255, 200), Color.FromArgb(200, 200, 255), Color.FromArgb(250, 215, 192), Color.FromArgb(255, 255, 170) };
            Color[] seriesColors = { Color.FromArgb(255, 50, 50), Color.FromArgb(50, 255, 50), Color.FromArgb(50, 50, 255), Color.FromArgb(237, 117, 50), Color.FromArgb(255, 255, 50) };
            int colorCnt = 0;
            // Add data to the series
            foreach (DataTable dataTable in dataTables)
            {
                // 데이터 테이블별로 색상 선택
                Color seriesColor = seriesColors[colorCnt % seriesColors.Length];
                Color areaColor = areaColors[colorCnt % areaColors.Length];
                // Create a new series
                Series seriesArea = new Series(dataTable.TableName, ViewType.RangeArea);
                Series seriesAvg = new Series(dataTable.TableName, ViewType.Spline);

                //SeriesPoint[] points = new SeriesPoint[dataTable.Rows.Count];
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DataRow row = dataTable.Rows[i];
                    DateTime measTime = (DateTime)row["MEAS_TIME"];
                    double max = (double)row["MAX"];
                    double min = (double)row["MIN"];
                    double avg = (double)row["AVG"];
                    //points[i] = new SeriesPoint(measTime, max, min, avg);
                    seriesArea.Points.Add(new SeriesPoint(measTime, max, min));
                    seriesAvg.Points.Add(new SeriesPoint(measTime, avg));

                    //seriesArea.View.Color = seriesColor;
                    seriesArea.View.Color = areaColor;
                    seriesAvg.View.Color = seriesColor;
                }

                // Access the view-type-specific options of the series.
                ((LineSeriesView)seriesAvg.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
                ((LineSeriesView)seriesAvg.View).LineMarkerOptions.Size = 7;
                ((LineSeriesView)seriesAvg.View).LineMarkerOptions.Kind = MarkerKind.Circle;
                ((LineSeriesView)seriesAvg.View).LineMarkerOptions.Color = Color.White;

                //((LineSeriesView)seriesAvg.View).LineStyle.DashStyle = DashStyle.Dash;
                seriesArea.ShowInLegend = false;

                // Add the series to the chart
                chartControl1.Series.Add(seriesArea);
                chartControl1.Series.Add(seriesAvg);

                chartControl1.Legend.UseCheckBoxes = true;
                chartControl1.Series[dataTable.TableName].CheckedInLegend = true;

                colorCnt++;
            }
            
            //다이어그램 설정
            XYDiagram diagram = chartControl1.Diagram as XYDiagram;

            if (diagram != null)
            {
                diagram.AxisX.Label.TextPattern = "{A: HH:mm}";
                diagram.AxisX.Label.Font = new System.Drawing.Font("나눔고딕", 9, FontStyle.Regular);
                diagram.AxisX.DateTimeScaleOptions.ScaleMode = ScaleMode.Manual;
                //diagram.AxisX.DateTimeScaleOptions.GridSpacing = 5;
                diagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Minute;
                diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Minute;
                
                

                diagram.AxisY.Title.Text = unit;
                diagram.AxisY.Title.Font = new System.Drawing.Font("나눔고딕", 12, FontStyle.Bold);
                diagram.AxisY.Label.Font = new System.Drawing.Font("나눔고딕", 9, FontStyle.Regular);

                diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.Title.Alignment = StringAlignment.Center;


                DateTime minTime = DateTime.MaxValue;
                DateTime maxTime = DateTime.MinValue;

                foreach (DataRow row in dataTables[0].Rows)
                {
                    DateTime time = (DateTime)row["MEAS_TIME"];

                    if (time < minTime)
                        minTime = time;

                    if (time > maxTime)
                        maxTime = time;
                }

                diagram.AxisX.WholeRange.SetMinMaxValues(minTime, maxTime);
                diagram.AxisX.WholeRange.SideMarginsValue = 0;

                //다이어그램 Zoom 기능 추가
                diagram.EnableAxisXZooming = true;
                diagram.EnableAxisYZooming = true;
                diagram.ZoomingOptions.UseMouseWheel = true;
                //diagram.ZoomingOptions.UseKeyboard = true;
                //diagram.ZoomingOptions.UseKeyboardWithMouse = true;
                //diagram.ZoomingOptions.UseTouchDevice = true;
                //diagram.ZoomIn(diagram.DefaultPane);
                //diagram.ZoomOut(diagram.DefaultPane);

                //다이어그램 Scroll 기능 추가
                diagram.EnableAxisXScrolling = true;
                diagram.EnableAxisYScrolling = true;
            }

            //Series Legend 표시 설정
            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartControl1.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            chartControl1.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartControl1.Legend.Direction = LegendDirection.LeftToRight;

            //Crosshair 설정
            chartControl1.CrosshairOptions.GroupHeaderPattern = "시간 {A: HH:mm}";

            //Chart Title 설정
            ChartTitle title = new ChartTitle();
            title.Text = strTitle;
            title.Alignment = StringAlignment.Center;
            title.Dock = ChartTitleDockStyle.Top;
            title.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            title.Font = new System.Drawing.Font("나눔고딕", 12, FontStyle.Bold);

            chartControl1.Titles.Add(title);
        }

        public void DrawCUMChart(List<DataTable> dataTables, string strTitle, string unit)
        {
            //차트 초기화
            chartControl1.Titles.Clear();
            chartControl1.Controls.Clear();
            chartControl1.Series.Clear();

            // 데이터 시리즈 추가
            foreach (DataTable table in dataTables)
            {
                // Create a line series.
                Series _barSeries = new Series(table.TableName, ViewType.Bar);
                //_lineSeries.ArgumentScaleType = ScaleType.DateTime;
                _barSeries.ArgumentDataMember = "CHEM_NM";
                _barSeries.ValueDataMembers[0] = "RSLT_VALUE";
                _barSeries.DataSource = table;
                //_lineSeries.View.Color = color;
                _barSeries.ShowInLegend = true;

                chartControl1.Series.Add(_barSeries);
            }

            //다이어그램 설정
            XYDiagram diagram = chartControl1.Diagram as XYDiagram;

            if (diagram != null)
            {
                //diagram.AxisX.Label.TextPattern = "{A: HH:mm}";
                diagram.AxisX.NumericScaleOptions.AggregateFunction = AggregateFunction.Histogram;
                
                diagram.AxisX.Label.Font = new System.Drawing.Font("나눔고딕", 9, FontStyle.Regular);
                diagram.AxisX.DateTimeScaleOptions.ScaleMode = ScaleMode.Interval;
                //diagram.AxisX.DateTimeScaleOptions.GridSpacing = 1;
                //diagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Minute;
                //diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Minute;

                diagram.AxisY.Title.Text = unit;
                diagram.AxisY.Title.Font = new System.Drawing.Font("나눔고딕", 12, FontStyle.Bold);
                diagram.AxisY.Label.Font = new System.Drawing.Font("나눔고딕", 9, FontStyle.Regular);

                diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.Title.Alignment = StringAlignment.Center;

                if (cb_LogChange.Checked)
                {
                    diagram.AxisY.Logarithmic = true;
                    diagram.AxisY.LogarithmicBase = 10;
                    //diagram.AxisY.Label.TextPattern = "{1:E0}";
                }
                else
                {
                    diagram.AxisY.Logarithmic = false;
                    diagram.AxisY.NumericScaleOptions.AutoGrid = true;
                    diagram.AxisY.Label.TextPattern = "";
                }

                //다이어그램 Zoom 기능 추가
                diagram.EnableAxisXZooming = true;
                diagram.EnableAxisYZooming = true;
                diagram.ZoomingOptions.UseMouseWheel = true;
                //diagram.ZoomingOptions.UseKeyboard = true;
                //diagram.ZoomingOptions.UseKeyboardWithMouse = true;
                //diagram.ZoomingOptions.UseTouchDevice = true;
                //diagram.ZoomIn(diagram.DefaultPane);
                //diagram.ZoomOut(diagram.DefaultPane);

                //다이어그램 Scroll 기능 추가
                diagram.EnableAxisXScrolling = true;
                diagram.EnableAxisYScrolling = true;
            }

            //Series Legend 표시 설정
            chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartControl1.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            chartControl1.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartControl1.Legend.Direction = LegendDirection.LeftToRight;

            //Chart Title 설정
            ChartTitle title = new ChartTitle();
            title.Text = strTitle;
            title.Alignment = StringAlignment.Center;
            title.Dock = ChartTitleDockStyle.Top;
            title.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            title.Font = new System.Drawing.Font("나눔고딕", 12, FontStyle.Bold);
            chartControl1.Titles.Add(title);
        }

        private void Init_ExcelDownData(DataSet excelDataSet)
        {
            // 1. 제품 분류/유형 | 제형 | 분사 유형 | 노줄 유형 의 선택으로 BH_PROD_INFO 테이블에서 BH_PROD_SEQ 추출
            string strWhere = fn_InitProdInfoQuery();

            var data = chartManager.GetData(0x00, strWhere);

            if (data == null)            
                return;
            

            string title = "";
            string unit = "";

            // 2. BH_PROD_SEQ로 PROD_EXP_INFO 테이블에서 EXP_INFO_ID 추출
            string meas_type = "";
            if (rb_MTP01.Checked)
                meas_type = "MTP02";
            else if (rb_MTP02.Checked)
                meas_type = "MTP01";

            strWhere = fn_InitExpInfoQuery(data, meas_type);

            var expData = chartManager.GetData(0x01, strWhere);

            if (expData == null)
                return;

            // 3. 실시간이면 PROD_RT_RSLT 테이블 | 누적이면 RPOD_CUM_RSLT 테이블
            //누적
            if (meas_type == "MTP02")
            {
                try
                {
                    strWhere = fn_InitCumRsltQuery(expData);

                    var cumData = chartManager.GetData(0x02, strWhere);

                    if (cumData != null)
                    {
                        //LabelNm 
                        cumData.Columns.Add("LABEL_NM");

                        for (int row = 0; row < cumData.Rows.Count; row++)
                        {
                            var selectExpData = expData.Select($"EXP_INFO_ID = '{cumData.Rows[row]["EXP_INFO_ID"]}'");
                            var selectData = data.Select($"BH_PROD_SEQ = '{selectExpData[0].ItemArray[1]}'");

                            if (selectData != null & selectData.Length > 0)
                            {
                                cumData.Rows[row]["Label_NM"] = selectData[0].ItemArray[1].ToString();
                            }
                        }

                        excelDataSet.Tables.Add(cumData);
                    }
                    else
                        return;
                }
                catch (Exception ex)
                {
                    //[Error] 제품 실헝정보 GetData 실패
                    return;
                }
            }
            //실시간
            else if (meas_type == "MTP01")
            {
                try
                {
                    strWhere = fn_InitRtRsltQuery(expData);

                    var rtData = chartManager.GetData(0x03, strWhere);

                    if (rtData != null)
                    {
                        //LabelNm 
                        rtData.Columns.Add("LABEL_NM");

                        for(int row = 0; row < rtData.Rows.Count; row++)
                        {
                            var selectExpData = expData.Select($"EXP_INFO_ID = '{rtData.Rows[row]["EXP_INFO_ID"]}'");
                            var selectData = data.Select($"BH_PROD_SEQ = '{selectExpData[0].ItemArray[1]}'");

                            if (selectData != null & selectData.Length > 0)
                            {
                                rtData.Rows[row]["Label_NM"] = selectData[0].ItemArray[1].ToString();
                            }
                        }

                        excelDataSet.Tables.Add(rtData);
                    }
                    else
                        return;
                }
                catch (Exception ex)
                {
                    return;
                }
            }
        }

        private DataTable fn_InitExcelProdInfo()
        {
            DataTable dt = new DataTable("제품 정보");
            dt.Columns.Add("Category");
            dt.Columns.Add("Value");

            string query = " SELECT * FROM CD_MASTER ";
            var table = (DataTable)conn.LoadQueryTable(query);

            if (cb_PROD_CLASS.SelectedValue?.ToString() != "")
            { 
                var selectData = table.Select($"MODULE = 'PRDR_CTGR' AND CD = '{cb_PROD_CLASS.SelectedValue?.ToString()}'");

                if(selectData != null & selectData.Length > 0)                
                    // 제품 분류 추가
                    dt.Rows.Add("제품분류", selectData[0].ItemArray[3]);
                else
                    dt.Rows.Add("제품분류", "-");
            }
            else
                dt.Rows.Add("제품분류", "-");

            if (cb_PROD_TYPE.SelectedValue?.ToString() != "")
            {
                var selectData = table.Select($"MODULE = 'PRDT_TYPE' AND CD = '{cb_PROD_TYPE.SelectedValue?.ToString()}'");

                if (selectData != null & selectData.Length > 0)
                    // 제품 분류 추가
                    dt.Rows.Add("제품유형", selectData[0].ItemArray[3]);
                else
                    dt.Rows.Add("제품유형", "-");
            }
            else
                dt.Rows.Add("제품유형", "-");

            if (cb_PROD_FORM1.SelectedValue?.ToString() != "")
            {
                var selectData = table.Select($"MODULE = 'PRDT_FORM1' AND CD = '{cb_PROD_FORM1.SelectedValue?.ToString()}'");

                if (selectData != null & selectData.Length > 0)
                    // 제품 분류 추가
                    dt.Rows.Add("제형1", selectData[0].ItemArray[3]);
                else
                    dt.Rows.Add("제형1", "-");
            }
            else
                dt.Rows.Add("제형1", "-");


            if (cb_PROD_FORM2.SelectedValue?.ToString() != "")
            {
                var selectData = table.Select($"MODULE = 'PRDT_FORM2' AND CD = '{cb_PROD_FORM2.SelectedValue?.ToString()}'");

                if (selectData != null & selectData.Length > 0)
                    // 제품 분류 추가
                    dt.Rows.Add("제형2", selectData[0].ItemArray[3]);
                else
                    dt.Rows.Add("제형2", "-");
            }
            else
                dt.Rows.Add("제형2", "-");

            if (cb_COMPRSS_TYPE.SelectedValue?.ToString() != "")
            {
                var selectData = table.Select($"MODULE = 'COMPRSS_TYPE' AND CD = '{cb_COMPRSS_TYPE.SelectedValue?.ToString()}'");

                if (selectData != null & selectData.Length > 0)
                    // 제품 분류 추가
                    dt.Rows.Add("분사유형", selectData[0].ItemArray[3]);
                else
                    dt.Rows.Add("분사유형", "-");
            }
            else
                dt.Rows.Add("분사유형", "-");

            if (cb_NOZL_TYPE.SelectedValue?.ToString() != "")
            {
                var selectData = table.Select($"MODULE = 'NOZL_TYPE' AND CD = '{cb_NOZL_TYPE.SelectedValue?.ToString()}'");

                if (selectData != null & selectData.Length > 0)
                    dt.Rows.Add("노즐유형", selectData[0].ItemArray[3]);
                else
                    dt.Rows.Add("노즐유형", "-");
            }
            else
                dt.Rows.Add("노즐유형", "-");

            if (rb_MTP01.Checked)
                dt.Rows.Add("측정구분", "누적");
            else if (rb_MTP02.Checked)             
                dt.Rows.Add("측정구분", "실시간");            
            else
                dt.Rows.Add("측정구분", "-");

            if (cb_MEAS_CTGR.SelectedValue?.ToString() != "")
            {
                var selectData = table.Select($"MODULE = 'MEAS_CTGR' AND CD = '{cb_MEAS_CTGR.SelectedValue?.ToString()}'");

                if (selectData != null & selectData.Length > 0)
                    dt.Rows.Add("분석대항", selectData[0].ItemArray[3]);
                else
                    dt.Rows.Add("분석대항", "-");
            }
            else
                dt.Rows.Add("분석대항", "-");

            if(rb_MTP02.Checked)
            {
                if (cb_AERO_GRP.SelectedValue?.ToString() != "")
                {
                    var selectData = table.Select($"MODULE = 'AERO_GRP' AND CD = '{cb_AERO_GRP.SelectedValue?.ToString()}'");

                    if (selectData != null & selectData.Length > 0)
                        dt.Rows.Add("입자크기", selectData[0].ItemArray[3]);
                    else
                        dt.Rows.Add("입자크기", "-");
                }
                else
                    dt.Rows.Add("입자크기", "-");
            }

            return dt;
        }
        private DataTable fn_InitExcelData(DataTable orignalData)
        {
            DataTable dt = new DataTable("결과");

            if (rb_MTP01.Checked)
            {
                dt.Columns.Add("제품번호");
                dt.Columns.Add("거리");
                dt.Columns.Add("화학물질명");
                dt.Columns.Add("값(ppb)");

                foreach (DataRow row in orignalData.Rows)
                {
                    string labelNm = row["LABEL_NM"].ToString();
                    string smpType = row["SMP_TYPE"].ToString();
                    string cehmNm = row["CHEM_NM"].ToString();
                    string rsltValue = row["RSLT_VALUE"].ToString();

                    dt.Rows.Add(labelNm, smpType, cehmNm, rsltValue);
                }
            }
            else if (rb_MTP02.Checked)
            {
                dt.Columns.Add("제품번호");
                dt.Columns.Add("거리");
                dt.Columns.Add("시간");
                dt.Columns.Add("값(dN (#/cm3))");

                foreach (DataRow row in orignalData.Rows)
                {
                    string labelNm = row["LABEL_NM"].ToString();
                    string smpType = row["SMP_TYPE"].ToString();
                    string measTime = row["MEAS_TIME"].ToString(); // 시간 데이터가 없으므로 빈 문자열을 사용합니다.
                    string conc = row["CONC"].ToString();

                    dt.Rows.Add(labelNm, smpType, measTime, conc);
                }
            }

            return dt;
        }
        private void Btn_ExcelDown_Click(object sender, EventArgs e)
        {
            DataSet dataSet = new DataSet();

            Init_ExcelDownData(dataSet);

            if (dataSet != null && dataSet.Tables.Count > 0)
            {
                DevExpressHelper.Loading.Open();
                //1.제품 정보
                var prodInfo = fn_InitExcelProdInfo();

                //2.데이터 추출
                var data = fn_InitExcelData(dataSet.Tables[0]);

                //3.다운로드
                DataSet excelDataSet = new DataSet();
                excelDataSet.Tables.Add(data);
                excelDataSet.Tables.Add(prodInfo);                

                DownloadExcel(excelDataSet);
                DevExpressHelper.Loading.Close();
            }
            else
                MessageBox.Show("내려 받을 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void DownloadExcel(DataSet dataSet)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
                saveFileDialog.RestoreDirectory = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Excel 애플리케이션 생성
                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook workbook = excelApp.Workbooks.Add();

                    try
                    {
                        int sheetNumber = 1;
                        foreach (DataTable table in dataSet.Tables)
                        {
                            // 새로운 워크시트 생성
                            Microsoft.Office.Interop.Excel.Worksheet worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Worksheets.Add();
                            worksheet.Name = table.TableName;

                            // 헤더 작성
                            for (int i = 0; i < table.Columns.Count; i++)
                            {
                                worksheet.Cells[1, i + 1] = table.Columns[i].ColumnName;
                            }

                            // 데이터 작성
                            for (int i = 0; i < table.Rows.Count; i++)
                            {
                                for (int j = 0; j < table.Columns.Count; j++)
                                {
                                    worksheet.Cells[i + 2, j + 1] = table.Rows[i][j];
                                }
                            }

                            sheetNumber++;
                        }

                        // 파일 저장
                        workbook.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Excel 파일이 성공적으로 저장되었습니다.", "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    finally
                    {
                        // 리소스 정리
                        workbook.Close();
                        excelApp.Quit();
                    }
                }
            }
        }

        private void Btn_ImageDown_Click(object sender, EventArgs e)
        {
            if(chartControl1.Series.Count > 0)
            {
                FileDownLoad down = new FileDownLoad();
                down.ImageDownLoad(chartControl1);
            }
            else
                MessageBox.Show("내려 받을 데이터가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void cb_PROD_NM_Click(object sender, EventArgs e)
        {
            fn_EvaluationStart();
            fn_ControlVisibleSet();
        }

        private void btn_ProdDetailInfo_Click(object sender, EventArgs e)
        {
            var expInfoId = cb_PROD_NM.SelectedValue;

            if(expInfoId != null)
            {
                string strWhere = "";
                strWhere = "EXP_INFO_ID = '" + cb_PROD_NM.SelectedValue.ToString() + "'";
                //PROD_EXP_INFO -> BH_PROD_SEQ
                var bhProdSeq = chartManager.GetData(0x01, strWhere);

                if(bhProdSeq != null)
                {                    
                    strWhere = "BH_PROD_SEQ = '" + bhProdSeq.Rows[0]["BH_PROD_SEQ"].ToString() + "' ";
                    //BH_PROD_INFO -> BH_PROD_SEQ -> PROD_SEQ
                    var prodSeq = chartManager.GetData(0x00, strWhere);

                    if(prodSeq != null)
                    {
                        string seq = prodSeq.Rows[0]["PROD_SEQ"].ToString();

                        if(seq != null && seq != "")
                        {
                            F_ViewProduct _view = new F_ViewProduct(seq);
                            _view.ShowDialog();
                        }
                        else
                            MessageBox.Show("선택한 제품의 상세정보가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                        MessageBox.Show("선택한 제품의 상세정보가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                    MessageBox.Show("선택한 제품의 상세정보가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else            
                MessageBox.Show("선택한 제품의 상세정보가 없습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
        }
    }
}
