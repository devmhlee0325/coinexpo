using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoinExpo._5_Evaluation
{
    class ChartDataSetting
    {
        DataTable originalData = null;

        public ChartDataSetting(DataTable dataTable)
        {
            originalData = dataTable;
        }

        public List<DataTable> DistDataGrouping(DataTable prodExpInfo, string expInfoId, byte mtpType)
        {
            List<DataTable> dataList = new List<DataTable>();

            //누적
            if(mtpType == 0x00)
            {
                if (prodExpInfo != null)
                {
                    DataTable groupTable = new DataTable();

                    groupTable = originalData.AsEnumerable()
                                .Where(row => row.Field<string>("EXP_INFO_ID") == expInfoId && row.Field<string>("SMP_TYPE") != "BLANK")
                                .GroupBy(row => new { ExpId = row.Field<string>("EXP_INFO_ID"), Ctgr = row.Field<string>("MEAS_CTGR_CM"), Smp = row.Field<string>("SMP_TYPE") })
                                .Select(group => group.First())
                                .CopyToDataTable();

                    
                    if (groupTable != null && groupTable.Rows.Count > 0)
                    {
                        for (int rowCnt = 0; rowCnt < groupTable.Rows.Count; rowCnt++)
                        {
                            DataTable data = originalData.AsEnumerable()
                                            .Where(row => row.Field<string>("EXP_INFO_ID") == groupTable.Rows[rowCnt]["EXP_INFO_ID"].ToString()
                                                && row.Field<string>("SMP_TYPE") == groupTable.Rows[rowCnt]["SMP_TYPE"].ToString())
                                            .CopyToDataTable();
                            //data.Columns["CONC"].DataType = typeof(double);
                            string tableName = data.Rows[0]["SMP_TYPE"].ToString();
                            data.TableName = tableName;
                            dataList.Add(data);
                        }
                    }
                }
            }
            //실시간
            else if(mtpType == 0x01)
            {
                if (prodExpInfo != null)
                {
                    DataTable groupTable = new DataTable();

                    groupTable = originalData.AsEnumerable()
                                .Where(row => row.Field<string>("EXP_INFO_ID") == expInfoId)
                                .GroupBy(row => new { ExpId = row.Field<string>("EXP_INFO_ID"), Ctgr = row.Field<string>("MEAS_CTGR_CM"), Aero = row.Field<string>("AERO_GRP_CM"), Smp = row.Field<string>("SMP_TYPE") })
                                .Select(group => group.First())
                                .CopyToDataTable();


                    if (groupTable != null && groupTable.Rows.Count > 0)
                    {
                        for (int rowCnt = 0; rowCnt < groupTable.Rows.Count; rowCnt++)
                        {
                            //DataTable data = originalData.AsEnumerable()
                            //        .Where(row => row.Field<string>("EXP_INFO_ID") == groupTable.Rows[rowCnt]["EXP_INFO_ID"].ToString())
                            //        .CopyToDataTable();

                            //var coldata = prodExpInfo.AsEnumerable()
                            //    .Where(row => row.Field<string>("EXP_INFO_ID") == groupTable.Rows[rowCnt]["EXP_INFO_ID"].ToString())
                            //    .CopyToDataTable();

                            //string tableName = coldata.Rows[0]["DIST"].ToString() + "m";
                            //data.TableName = tableName;
                            DataTable data = originalData.AsEnumerable()
                                            .Where(row => row.Field<string>("EXP_INFO_ID") == groupTable.Rows[rowCnt]["EXP_INFO_ID"].ToString()
                                                && row.Field<string>("SMP_TYPE") == groupTable.Rows[rowCnt]["SMP_TYPE"].ToString())
                                            .CopyToDataTable();
                            //data.Columns["CONC"].DataType = typeof(double);
                            string tableName = data.Rows[0]["SMP_TYPE"].ToString();
                            data.TableName = tableName;
                            dataList.Add(data);
                        }
                    }
                }
            }


            return dataList;
        }

        public List<DataTable> TotalDataGrouping(DataTable prodExpInfo, byte mtpType)
        {
            List<DataTable> dataList = new List<DataTable>();

            //누적
            if(mtpType == 0x00)
            {
                if (prodExpInfo != null)
                {
                    DataTable groupTable = new DataTable();

                    groupTable = originalData.AsEnumerable()
                                .Where(row => row.Field<string>("SMP_TYPE") != "BLANK")
                                .GroupBy(row => new { ExpId = row.Field<string>("EXP_INFO_ID"), Ctgr = row.Field<string>("MEAS_CTGR_CM"), Smp = row.Field<string>("SMP_TYPE") })
                                .Select(group => group.First())
                                .CopyToDataTable();

                    if (groupTable != null && groupTable.Rows.Count > 0)
                    {
                        for (int rowCnt = 0; rowCnt < groupTable.Rows.Count; rowCnt++)
                        {
                            DataTable data = originalData.AsEnumerable()
                                            .Where(row => row.Field<string>("EXP_INFO_ID") == groupTable.Rows[rowCnt]["EXP_INFO_ID"].ToString()
                                                && row.Field<string>("SMP_TYPE") == groupTable.Rows[rowCnt]["SMP_TYPE"].ToString())
                                            .CopyToDataTable();
                            //data.Columns["CONC"].DataType = typeof(double);
                            string tableName = data.Rows[0]["SMP_TYPE"].ToString();
                            data.TableName = tableName;
                            dataList.Add(data);
                        }
                    }
                }
            }
            //실시간
            else if(mtpType == 0x01)
            {
                if (prodExpInfo != null)
                {
                    DataTable groupTable = new DataTable();

                    groupTable = originalData.AsEnumerable()
                                .GroupBy(row => new { ExpId = row.Field<string>("EXP_INFO_ID"), Ctgr = row.Field<string>("MEAS_CTGR_CM"), Aero = row.Field<string>("AERO_GRP_CM"), Smp = row.Field<string>("SMP_TYPE") })
                                .Select(group => group.First())
                                .CopyToDataTable();

                    if (groupTable != null && groupTable.Rows.Count > 0)
                    {
                        for (int rowCnt = 0; rowCnt < groupTable.Rows.Count; rowCnt++)
                        {
                            DataTable data = originalData.AsEnumerable()
                                            .Where(row => row.Field<string>("EXP_INFO_ID") == groupTable.Rows[rowCnt]["EXP_INFO_ID"].ToString()
                                                && row.Field<string>("SMP_TYPE") == groupTable.Rows[rowCnt]["SMP_TYPE"].ToString())
                                            .CopyToDataTable();
                            //data.Columns["CONC"].DataType = typeof(double);
                            string tableName = data.Rows[0]["SMP_TYPE"].ToString();
                            data.TableName = tableName;
                            dataList.Add(data);
                        }
                    }
                }
            }

            return dataList;
        }

        public List<DataTable> CreateRTChartData(List<DataTable> dataList)
        {
            var chartData = new List<DataTable>();

            for(int listCnt = 0; listCnt < dataList.Count; listCnt++)
            {
                if (!dataList[listCnt].AsEnumerable().Any(row => row.Field<string>("MEAS_CTGR_CM") == "MTP0103"))
                {
                    //각각 그룹별 STP01~STP02 평균 계산
                    double average = AverageCal(dataList[listCnt]);

                    //STP3~STP4 데이터 계산 (CONC - 평균CONC)하여 차트 데이터 생성
                    var concData = ConcDataCal(dataList[listCnt], average);

                    //Smoothing처리(이동평균선 3)
                    var smoothingData = SmoothingDataCal(concData, 50);

                    //X축 00:00 부터 1분단위 씩

                    chartData.Add(smoothingData);
                }
                else
                {
                    var data = ChangeDataType(dataList[listCnt]);

                    string firstTime = "";

                    if(data != null && data.Rows.Count > 0)
                    {
                        DataTable chartTable = new DataTable();
                        chartTable.Columns.Add("CONC", typeof(double));
                        chartTable.Columns.Add("MEAS_TIME", typeof(DateTime));
                        chartTable.TableName = data.TableName;

                        int maxCnt = data.Rows.Count;

                        if (maxCnt > 180)
                            maxCnt = 180;

                        for (int rowCnt = 0; rowCnt < maxCnt; rowCnt++)
                        {
                            if (rowCnt == 0)
                                firstTime = data.Rows[rowCnt]["MEAS_TIME"].ToString();

                            DataRow newRow = chartTable.NewRow();
                            newRow["CONC"] = data.Rows[rowCnt]["CONC"];
                            newRow["MEAS_TIME"] = DateTimeSetCal(firstTime, data.Rows[rowCnt]["MEAS_TIME"].ToString());

                            chartTable.Rows.Add(newRow);
                        }

                        chartData.Add(chartTable);

                    }

                }
            }

            return chartData;
        }

        public List<DataTable> CreateCUMChartData(List<DataTable> dataList)
        {
            var chartData = new List<DataTable>();

            // SMP_TYPE별 - BLANK 계산
            for (int listCnt = 0; listCnt < dataList.Count; listCnt++)
            {
                var table = dataList[listCnt];

                DataTable blankTable = new DataTable();

                blankTable = originalData.AsEnumerable()
                            .Where(row => row.Field<string>("SMP_TYPE") == "BLANK" 
                                        && row.Field<string>("EXP_INFO_ID") == table.Rows[0]["EXP_INFO_ID"].ToString())
                            .CopyToDataTable();

                for(int blankRow = 0; blankRow < blankTable.Rows.Count; blankRow++)
                {
                    double ori_val = double.Parse(table.Rows[blankRow]["RSLT_VALUE"].ToString()) - double.Parse(blankTable.Rows[blankRow]["RSLT_VALUE"].ToString());

                    if (ori_val < 0)
                        ori_val = 0;

                    table.Rows[blankRow]["RSLT_VALUE"] = ori_val;
                }
            }

            string[] uniqueNames = dataList.Select(table => table.TableName).Distinct().ToArray();
            DataTable table_1m = new DataTable("1m");
            table_1m.Columns.Add("ARGUMENT", typeof(string));
            table_1m.Columns.Add("MIN", typeof(double));
            table_1m.Columns.Add("MAX", typeof(double));
            table_1m.Columns.Add("G1", typeof(double));
            table_1m.Columns.Add("G2", typeof(double));
            table_1m.Columns.Add("G3", typeof(double));
            table_1m.Columns.Add("MEAN", typeof(double));

            DataTable table_3m = table_1m.Clone();
            table_3m.TableName = "3m";
            DataTable table_5m = table_1m.Clone();
            table_5m.TableName = "5m";

            foreach (var groupName in uniqueNames)
            {
                // 적절한 table에 결과를 추가합니다.
                DataTable targetTable;
                if (groupName == "1m") targetTable = table_1m;
                else if (groupName == "3m") targetTable = table_3m;
                else if (groupName == "5m") targetTable = table_5m;
                else continue; // 다른 테이블은 무시합니다.

                // groupName을 사용하여 해당하는 테이블들을 추출합니다.
                var groupTables = dataList.Where(table => table.TableName == groupName).ToList();

                // groupTables 중 row count가 제일 낮은 개수를 추출하여 rowCnt에 담음
                int rowCnt = groupTables.Min(table => table.Rows.Count);

                List<double[]> values = new List<double[]>();


                for(int smpCnt = 0; smpCnt < rowCnt; smpCnt++)
                {
                    double[] value = new double[groupTables.Count];

                    try
                    {
                        for (int arrCnt = 0; arrCnt < groupTables.Count; arrCnt++)
                        {
                            value[arrCnt] = double.Parse(groupTables[arrCnt].Rows[smpCnt]["RSLT_VALUE"].ToString());

                        }
                    }
                    catch(Exception ex)
                    {
                        ;
                    }
                    

                    //정렬
                    Array.Sort(value);
                    values.Add(value);                    
                }

                // rowCnt 번 반복하는 for 문 실행
                for (int i = 0; i < rowCnt; i++)
                {
                    // groupTables의 각각 행에서 conc 컬럼의 값을 비교하고 max, min, avg 값을 계산합니다.
                    double max = groupTables.Max(table => table.Rows[i].Field<double>("RSLT_VALUE"));
                    double min = groupTables.Min(table => table.Rows[i].Field<double>("RSLT_VALUE"));
                    double avg = groupTables.Average(table => table.Rows[i].Field<double>("RSLT_VALUE"));

                    // 새로운 행을 생성하고 값을 설정합니다.
                    DataRow newRow = targetTable.NewRow();
                    newRow["ARGUMENT"] = groupTables[0].Rows[i]["CHEM_NM"];
                    newRow["MAX"] = max;
                    newRow["MIN"] = min;                    
                    newRow["MEAN"] = avg; // 적절한 값을 설정해주세요.

                    int count = groupTables.Count;

                    var quartile = values[i];
                    // 1분위수 계산
                    int indexQ1 = (int)(count * 0.25);

                    // 2분위수(중앙값) 계산
                    int indexQ2 = (int)(count * 0.5);

                    // 3분위수 계산
                    int indexQ3 = (int)(count * 0.75);

                    newRow["G1"] = quartile[indexQ1];
                    newRow["G2"] = quartile[indexQ2];
                    newRow["G3"] = quartile[indexQ3];

                    // targetTable에 행을 추가합니다.
                    targetTable.Rows.Add(newRow);
                }
            }

            if (table_1m.Rows.Count > 0)
                chartData.Add(table_1m);

            if (table_3m.Rows.Count > 0)
                chartData.Add(table_3m);

            if (table_5m.Rows.Count > 0)
                chartData.Add(table_5m);

            return chartData;
        }

        public List<DataTable> CreateBolingerBandData(List<DataTable> dataList)
        {
            var chartData = new List<DataTable>();

            string[] uniqueNames = dataList.Select(table => table.TableName).Distinct().ToArray();
            DataTable table_1m = new DataTable("1m");
            table_1m.Columns.Add("MAX", typeof(double));
            table_1m.Columns.Add("MIN", typeof(double));
            table_1m.Columns.Add("AVG", typeof(double));
            table_1m.Columns.Add("MEAS_TIME", typeof(DateTime));

            DataTable table_3m = table_1m.Clone();
            table_3m.TableName = "3m";
            DataTable table_5m = table_1m.Clone();
            table_5m.TableName = "5m";

            foreach (var groupName in uniqueNames)
            {
                // 적절한 table에 결과를 추가합니다.
                DataTable targetTable;
                if (groupName == "1m") targetTable = table_1m;
                else if (groupName == "3m") targetTable = table_3m;
                else if (groupName == "5m") targetTable = table_5m;
                else continue; // 다른 테이블은 무시합니다.

                // groupName을 사용하여 해당하는 테이블들을 추출합니다.
                var groupTables = dataList.Where(table => table.TableName == groupName).ToList();

                // groupTables 중 row count가 제일 낮은 개수를 추출하여 rowCnt에 담음
                int rowCnt = groupTables.Min(table => table.Rows.Count);

                // rowCnt 번 반복하는 for 문 실행
                for (int i = 0; i < rowCnt; i++)
                {
                    // groupTables의 각각 행에서 conc 컬럼의 값을 비교하고 max, min, avg 값을 계산합니다.
                    double max = groupTables.Max(table => table.Rows[i].Field<double>("CONC"));
                    double min = groupTables.Min(table => table.Rows[i].Field<double>("CONC"));
                    double avg = groupTables.Average(table => table.Rows[i].Field<double>("CONC"));

                    // 새로운 행을 생성하고 값을 설정합니다.
                    DataRow newRow = targetTable.NewRow();
                    newRow["MAX"] = max;
                    newRow["MIN"] = min;
                    newRow["AVG"] = avg;
                    newRow["MEAS_TIME"] = groupTables[0].Rows[i]["MEAS_TIME"]; // 적절한 값을 설정해주세요.

                    // targetTable에 행을 추가합니다.
                    targetTable.Rows.Add(newRow);
                }
            }

            if (table_1m.Rows.Count > 0)
                chartData.Add(table_1m);

            if (table_3m.Rows.Count > 0)
                chartData.Add(table_3m);

            if (table_5m.Rows.Count > 0)
                chartData.Add(table_5m);

            return chartData;
        }

        private double AverageCal(DataTable dataList)
        {
            double average = 0;

            // "TYPE" 컬럼이 "STP01" 또는 "STP02"인 데이터 필터링 및 "CONC" 값의 평균 계산
            average = dataList.AsEnumerable()
                                      .Where(row => row.Field<string>("SPRAY_TYPE_CM") == "SPT01" || row.Field<string>("SPRAY_TYPE_CM") == "SPT02")
                                      .Average(row => row.Field<double>("CONC"));

            return average;
        }

        private DataTable ConcDataCal(DataTable dataTable, double average)
        {
            DataTable concTable = new DataTable();

            if(dataTable != null)
            {
                var copyTable = dataTable.AsEnumerable()
                    .Where(row => row.Field<string>("SPRAY_TYPE_CM") == "SPT03" || row.Field<string>("SPRAY_TYPE_CM") == "SPT04")
                    .CopyToDataTable();                

                concTable = copyTable.Copy();

                concTable.TableName = dataTable.TableName;

                int maxCnt = copyTable.Rows.Count;

                if (maxCnt > 180)
                    maxCnt = 180;

                for (int rowCnt = 0; rowCnt < maxCnt; rowCnt++)
                {

                    double calval = double.Parse(copyTable.Rows[rowCnt]["CONC"].ToString()) - average;

                    concTable.Rows[rowCnt]["CONC"] = calval;
                }
            }

            return concTable;
        }

        private DataTable SmoothingDataCal(DataTable dataTable, int windowSize)
        {
            DataTable chartTable = new DataTable();
            chartTable.Columns.Add("CONC", typeof(double));
            chartTable.Columns.Add("MEAS_TIME", typeof(DateTime));
            chartTable.TableName = dataTable.TableName;

            double[] movingAverages = new double[dataTable.Rows.Count];

            string firstTime = "";

            for (int rowCnt = 0; rowCnt < dataTable.Rows.Count; rowCnt++)
            {
                int startIdx = Math.Max(0, rowCnt - windowSize + 1);
                int endIdx = rowCnt + 1;

                double sum = 0;

                for (int j = startIdx; j < endIdx; j++)
                {
                    sum += double.Parse(dataTable.Rows[j]["CONC"].ToString());
                }

                if (rowCnt == 0)
                    firstTime = dataTable.Rows[rowCnt]["MEAS_TIME"].ToString();

                DataRow newRow = chartTable.NewRow();

                double concVal = sum / (endIdx - startIdx);

                if (concVal < 0)
                    concVal = 0;

                newRow["CONC"] = concVal;
                newRow["MEAS_TIME"] = DateTimeSetCal(firstTime, dataTable.Rows[rowCnt]["MEAS_TIME"].ToString());

                chartTable.Rows.Add(newRow);
            }

            return chartTable;
        }

        //private DataTable ChangeDataType(DataTable data)
        //{
        //    DataTable copy = data.Clone();

        //    copy.Columns["MEAS_TIME"].DataType = typeof(DateTime);
        //    copy.Columns["CONC"].DataType = typeof(double);

        //    for (int row = 0; row < data.Rows.Count; row++)
        //    {
        //        DataRow dataRow = copy.NewRow();

        //        dataRow["MEAS_TIME"] = data.Rows[row]["MEAS_TIME"];
        //        dataRow["CONC"] = data.Rows[row]["CONC"];

        //        copy.Rows.Add(dataRow);
        //    }

        //    return copy;
        //}

        private DataTable ChangeDataType(DataTable data)
        {
            DataTable copy = data.Clone();

            copy.Columns["MEAS_TIME"].DataType = typeof(DateTime);
            copy.Columns["CONC"].DataType = typeof(double);

            // 현재 기준 날짜 저장
            DateTime curDateTime = DateTime.Today;

            for (int row = 0; row < data.Rows.Count; row++)
            {
                DataRow dataRow = copy.NewRow();

                string timeString = data.Rows[row]["MEAS_TIME"].ToString();

                // 시간과 날짜를 함께 고려하여 DateTime 객체 생성
                DateTime combinedDateTime = curDateTime.Add(TimeSpan.Parse(timeString));

                dataRow["MEAS_TIME"] = combinedDateTime;
                dataRow["CONC"] = data.Rows[row]["CONC"];

                copy.Rows.Add(dataRow);

                // 시간 정보만 추출하여 파싱하지 않고, 문자열 그대로 비교
                if (timeString.CompareTo("23:59") == 0)
                {
                    curDateTime = curDateTime.AddDays(1); // 시간이 23:59를 넘어가면 다음 날짜로 변경
                }
            }

            return copy;
        }

        private DateTime DateTimeSetCal(string firstTime, string dataTime)
        {
            DateTime first = DateTime.Parse(firstTime);
            DateTime data = DateTime.Parse(dataTime);

            long result = data.Ticks - first.Ticks;

            if (result < 0)
            { 
                first = DateTime.Parse(firstTime);
                data = DateTime.Parse(dataTime);
                data = data.AddDays(1);

                result = data.Ticks - first.Ticks;
            }


            TimeSpan timeDifference = TimeSpan.FromTicks(result);

            DateTime newDateTime = DateTime.Now.Date.Add(timeDifference);

            return newDateTime;
        }

        //private DateTime DateTimeSetCal(string firstTime, string dataTime)
        //{
        //    DateTime first = DateTime.Parse(firstTime);
        //    DateTime data = DateTime.Parse(dataTime);

        //    TimeSpan returnTime = first - data;

        //    DateTime result = new DateTime(returnTime.);

        //    // 만약 시간이 음수가 되면, 다음 날로 넘어간 것이므로 조정합니다.
        //    if (result.TimeOfDay.TotalSeconds < 0)
        //    {
        //        result = result.AddDays(1); // 다음 날로 이동
        //    }

        //    return result; // 날짜 부분만 반환 (시간 부분 제외)
        //}

        public List<DataTable> ChartDataLogCal(List<DataTable> dataList)
        {
            var chartData = new List<DataTable>();

            foreach (DataTable dataTable in dataList)
            {
                DataTable logDataTable = new DataTable();

                // 기존 DataTable의 구조를 유지하고, RSLT_VALUE 컬럼의 값에 로그 적용하여 새로운 DataTable 생성
                logDataTable = dataTable.Clone(); // 기존 DataTable의 구조 복사

                // RSLT_VALUE 컬럼의 값을 수학 로그로 계산하여 새로운 DataTable에 추가
                foreach (DataRow row in dataTable.Rows)
                {
                    DataRow newRow = logDataTable.NewRow();
                    foreach (DataColumn column in dataTable.Columns) // dataTable의 모든 컬럼 순회
                    {
                        if (column.ColumnName == "RSLT_VALUE")
                        {
                            double value = Convert.ToDouble(row[column]);
                            double logValue = Math.Log10(value);
                            //if (logValue > 0)                                                           
                            //    newRow[column.ColumnName] = logValue; // 컬럼 이름으로 접근하여 값을 설정                            
                            //else
                            //    newRow[column.ColumnName] = 0;
                            newRow[column.ColumnName] = logValue; // 컬럼 이름으로 접근하여 값을 설정  
                        }
                        else
                        {
                            newRow[column.ColumnName] = row[column];
                        }
                    }
                    logDataTable.Rows.Add(newRow);
                }

                chartData.Add(logDataTable);
            }

            return chartData;
        }
    }
}
