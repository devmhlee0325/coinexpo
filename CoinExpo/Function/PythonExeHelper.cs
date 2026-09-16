using System;
using System.Diagnostics;
using System.IO;

namespace CoinExpo.Function
{
    class PythonExeHelper
    {
        private const string PYTHON_TARGET_PATH = @"..\System\PythonExe\dist";
        private const string FILE_NAME = "cemModel.exe";
        //private string strFileName { get; set; }
        private string strArguments { get; set; }

        public PythonExeHelper(string arg)
        {
            strArguments = arg;
        }

        public void Setup()
        {
            
        }

        public string Run()
        {
            ProcessStartInfo start = new ProcessStartInfo
            {
                WorkingDirectory = PYTHON_TARGET_PATH,
                FileName = PYTHON_TARGET_PATH + @"\" + FILE_NAME,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                //WindowStyle = ProcessWindowStyle.Normal,
                Arguments = strArguments
            };

            using (Process process = Process.Start(start))
            {
                using (StreamReader reader = process.StandardOutput)
                {
                    string result = reader.ReadToEnd();
                    Console.WriteLine(result);
                    return result;
                }
            }
        }
    }
}
