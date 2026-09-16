using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoinExpo._5_Evaluation
{
    class BoxPlotDataPoint
    {
        //public List<BoxPlotDataPoint> chartData { get; set; }
        //public string Argument { get; set; }
        //public double Min { get; set; }
        //public double Max { get; set; }
        //public double Quartile1 { get; set; }
        //public double Quartile3 { get; set; }
        //public double Median { get; set; }
        //public double Mean { get; set; }
        //public double[] Outliers { get; set; }

        //public BoxPlotDataPoint()
        //{
        //    Setup();
        //}        

        //private void Setup()
        //{
        //    chartData = new List<BoxPlotDataPoint>();            
        //}

        //public void SetDataPoints(DataTable dataTable)
        //{
        //    for (int row = 0; row < dataTable.Rows.Count; row++)
        //    {
        //        this.Argument = dataTable.Rows[row]["ARGUMENT"].ToString();
        //        this.Min = double.Parse(dataTable.Rows[row]["MIN"].ToString());
        //        this.Max = double.Parse(dataTable.Rows[row]["MAX"].ToString());
        //        this.Quartile1 = double.Parse(dataTable.Rows[row]["G1"].ToString());
        //        this.Quartile3 = double.Parse(dataTable.Rows[row]["G3"].ToString());
        //        this.Median = double.Parse(dataTable.Rows[row]["G2"].ToString());
        //        this.Mean = double.Parse(dataTable.Rows[row]["MEAN"].ToString());               

        //        chartData.Add(this);
        //    }
        //}

        //public List<BoxPlotDataPoint> GetDataPoints()
        //{
        //    return chartData;
        //}
        public string Argument { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public double Quartile1 { get; set; }
        public double Quartile3 { get; set; }
        public double Median { get; set; }
        public double Mean { get; set; }
        public double[] Outliers { get; set; }
        public BoxPlotDataPoint(string argument, double min, double max, double q1, double q3, double median, double mean, double[] outliers)
        {
            this.Argument = argument;
            this.Min = min;
            this.Max = max;
            this.Quartile1 = q1;
            this.Quartile3 = q3;
            this.Median = median;
            this.Mean = mean;
            this.Outliers = outliers;
        }
        public static List<BoxPlotDataPoint> GetDataPoints(DataTable dataTable)
        {
            List<BoxPlotDataPoint> data = new List<BoxPlotDataPoint>();

            for (int row = 0; row < dataTable.Rows.Count; row++)
            {
                string argument = dataTable.Rows[row]["ARGUMENT"].ToString();
                double min = double.Parse(dataTable.Rows[row]["MIN"].ToString());
                double max = double.Parse(dataTable.Rows[row]["MAX"].ToString());
                double quartile1 = double.Parse(dataTable.Rows[row]["G1"].ToString());
                double quartile3 = double.Parse(dataTable.Rows[row]["G3"].ToString());
                double median = double.Parse(dataTable.Rows[row]["G2"].ToString());
                double mean = double.Parse(dataTable.Rows[row]["MEAN"].ToString());

                data.Add(new BoxPlotDataPoint(argument, min, max, quartile1, quartile3, median, mean, null));
            }

            return data;
        }
    }
}
