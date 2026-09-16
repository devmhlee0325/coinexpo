using DevExpress.XtraCharts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace CoinExpo._5_Evaluation
{
    class FileDownLoad
    {

        public FileDownLoad()
        {

        }

        private void Setup()
        {

        }

        public void ExcelFileDown(DataSet data)
        {
            // DataSet에 예시 데이터를 추가합니다.
            DataSet dataSet = data.Copy();

            // SaveFileDialog를 생성하여 사용자가 원하는 경로 및 파일 이름을 선택하도록 합니다.
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel 파일|*.xlsx";
            saveFileDialog.Title = "Save Excel File";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 선택한 경로와 파일 이름을 가져옵니다.
                string filePath = saveFileDialog.FileName;

                // DataSet을 Excel 파일로 저장합니다.
                SaveDataSetToExcel(dataSet, filePath);

                Console.WriteLine("Excel 파일이 다운로드되었습니다.");
            }
        }
        
        void SaveDataSetToExcel(DataSet dataSet, string filePath)
        {
            // Excel Application 객체 생성
            Excel.Application excelApp = new Excel.Application();
            // 새로운 워크북 생성
            Excel.Workbook workbook = excelApp.Workbooks.Add();
            // 워크시트 가져오기
            Excel.Worksheet worksheet = workbook.ActiveSheet as Excel.Worksheet;
            try
            {
                // 컬럼명 입력 및 스타일 설정
                int col = 1;
                foreach (DataColumn column in dataSet.Tables[0].Columns)
                {
                    worksheet.Cells[1, col].Value = column.ColumnName;
                    Excel.Range columnRange = worksheet.Cells[1, col] as Excel.Range;
                    columnRange.Interior.Color = Excel.XlRgbColor.rgbLightGray;
                    col++;
                }

                // 데이터 입력
                int row = 2;
                foreach (DataRow dataRow in dataSet.Tables[0].Rows)
                {
                    col = 1;
                    foreach (var item in dataRow.ItemArray)
                    {
                        worksheet.Cells[row, col].Value = item.ToString();
                        col++;
                    }
                    row++;
                }

                // 파일 저장
                workbook.SaveAs(filePath);

                // 파일 닫기
                workbook.Close();
                excelApp.Quit();

                MessageBox.Show("Excel 파일이 다운로드되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Excel 파일 다운로드중 오류 발생했습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                // COM 오브젝트 해제
                System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
            }
        }

        public void ImageDownLoad(ChartControl chart)
        {
            // SaveFileDialog를 생성하여 이미지 파일 경로 및 이름을 선택합니다.
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG Files|*.png";
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string filePath = saveFileDialog.FileName;

            // ChartControl의 그래프를 이미지로 저장합니다.
            SaveChartImage(chart, filePath);

            MessageBox.Show("이미지 파일이 저장되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveChartImage(ChartControl chartControl, string filePath)
        {
            // ChartControl의 그래프를 Bitmap 이미지로 렌더링합니다.
            Bitmap chartImage = new Bitmap(chartControl.Width, chartControl.Height);
            chartControl.DrawToBitmap(chartImage, new Rectangle(0, 0, chartControl.Width, chartControl.Height));

            // 이미지 파일로 저장합니다.
            chartImage.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
