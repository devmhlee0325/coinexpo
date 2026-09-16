using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoinExpo._5_Evaluation
{
    class EvaluationChartManager
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        DataTable prodInfo { get; set; }
        DataTable prodExpInfo { get; set; }
        DataTable prodRtRslt { get; set; }
        DataTable prodCumRslt { get; set; }

        public EvaluationChartManager()
        {
            Setup();
        }

        private void Setup()
        {
            if (prodInfo == null)
            { 
                //거동평가 제품 정보
                var data = (DataSet)conn.LoadQuery("SELECT * FROM " + Variable.BH_PD_INF);

                if (data != null)
                    prodInfo = data.Tables[0];
            }

            if (prodExpInfo == null)
            {
                //제품 실험 정보
                var data = (DataSet)conn.LoadQuery("SELECT * FROM " + Variable.PD_EXP_INF);

                if (data != null)
                    prodExpInfo = data.Tables[0];
            }

            if (prodRtRslt == null)
            { 
                //제품 실시간 측정 결과
                var data = (DataSet)conn.LoadQuery("SELECT * FROM " + Variable.PROD_RT_RSLT);

                if (data != null)
                    prodRtRslt = data.Tables[0];
            }

            if (prodCumRslt == null)
            {
                //제품 누적 측정 결과
                var data = (DataSet)conn.LoadQuery("SELECT * FROM " + Variable.PROD_CUM_RSLT);

                if (data != null)
                    prodCumRslt = data.Tables[0];
            }

        }

        public DataTable Init(byte tableType, string strWhere)
        {
            DataTable dataTable = new DataTable();

            if(tableType == 0x00)
            {
                //누적
                var rowData = prodCumRslt.Select(strWhere).CopyToDataTable();
                if (rowData.Rows.Count > 0)
                {
                    dataTable = rowData.Copy();
                }
            }
            else if(tableType == 0x01)
            {
                //실시간
                var rowData = prodRtRslt.Select(strWhere).CopyToDataTable();
                if(rowData.Rows.Count > 0)
                {
                    dataTable = rowData.Copy();
                }
            }

            return dataTable;
        }

        public DataTable GetData(byte tableType, string strWhere)
        {
            DataTable dataTable = new DataTable();

            if(tableType == 0x00)
            {
                try
                {
                    //거동평가 제품 정보
                    var rowData = prodInfo.Select(strWhere).CopyToDataTable();
                    if (rowData.Rows.Count > 0)
                    {
                        dataTable = rowData.Copy();
                    }
                }
                catch(Exception ex)
                {
                    dataTable = null;
                }

            }
            else if(tableType == 0x01)
            {
                try
                {
                    //제품 실험 정보
                    var rowData = prodExpInfo.Select(strWhere).CopyToDataTable();
                    if (rowData.Rows.Count > 0)
                    {
                        dataTable = rowData.Copy();
                    }
                }
                catch(Exception e)
                {
                    dataTable = null;
                }

            }
            else if (tableType == 0x02)
            {
                try
                {
                    //누적
                    var rowData = prodCumRslt.Select(strWhere).CopyToDataTable();
                    if (rowData.Rows.Count > 0)
                    {
                        dataTable = rowData.Copy();
                    }
                }
                catch (Exception e)
                {
                    dataTable = null;
                }

            }
            else if (tableType == 0x03)
            {
                try
                {
                    //실시간
                    var rowData = prodRtRslt.Select(strWhere).CopyToDataTable();
                    if (rowData.Rows.Count > 0)
                    {
                        dataTable = rowData.Copy();
                    }
                }
                catch (Exception e)
                {
                    dataTable = null;
                }
            }

            return dataTable;
        }

        public List<DataTable> CreateRTChart(DataTable dataTable, string prodInfoId)
        {
            if (dataTable != null)
            {
                ChartDataSetting setClass = new ChartDataSetting(dataTable);
                //데이터 그룹 구분 1m, 3m, 5m
                List<DataTable> dataList = new List<DataTable>();

                //차트 데이터 생성
                List<DataTable> chartList = new List<DataTable>();

                //전체 데이터
                if (prodInfoId == "")
                {
                    //볼린저 밴드 데이터 생성

                    //데이터 그룹 구분 1m, 3m, 5m
                    dataList = setClass.TotalDataGrouping(prodExpInfo, 0x01);

                    //스무딩 데이터 처리
                    var smoothingList = setClass.CreateRTChartData(dataList);

                    //m별 최대, 최소, 평균값
                    chartList = setClass.CreateBolingerBandData(smoothingList);
                }
                //하나의 데이터
                else
                {
                    //FastLine 데이터 생성 

                    //데이터 그룹 구분 1m, 3m, 5m
                    dataList = setClass.DistDataGrouping(prodExpInfo, prodInfoId, 0x01);

                    //차트 데이터 생성
                    chartList = setClass.CreateRTChartData(dataList);
                }

                return chartList;
            }
            else
                return null;
        }

        public List<DataTable> CreateCUMChart(DataTable dataTable, bool logVal, string prodInfoId)
        {
            if (dataTable != null)
            {
                ChartDataSetting setClass = new ChartDataSetting(dataTable);

                //데이터 그룹 구분 1m, 3m, 5m
                List<DataTable> dataList = new List<DataTable>();

                //로그 처리
                List<DataTable> chartList = new List<DataTable>();

                //여러 데이터
                if(prodInfoId == "")
                {
                    //박스플롯 뎅터 생성

                    //데이터 그룹 구분 BLANK, 1m, 3m, 5m
                    dataList = setClass.TotalDataGrouping(prodExpInfo, 0x00);

                    //
                    chartList = setClass.CreateCUMChartData(dataList);
                }
                //단일 데이터
                else
                {
                    //dataList = setClass.DistDataGrouping(prodExpInfo, prodInfoId, 0x00);

                    //if (logVal)
                    //    chartList = setClass.ChartDataLogCal(dataList);
                    //else
                    //    chartList = dataList;

                    chartList = setClass.DistDataGrouping(prodExpInfo, prodInfoId, 0x00);
                }



                return chartList;
            }
            else
                return null;
        }

        public void Update()
        {

        }

        public void Refresh()
        {

        }

        public void Delete()
        {

        }
    }
}
