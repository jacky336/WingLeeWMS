using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace ClubsAPI.Common
{
    public class WriteLog
    {
        private string log_folder = ConfigurationManager.AppSettings["logs_folder"].ToString();
        public void CwLog(string folder_name, string fileBody)
        {
            string logPath = log_folder + folder_name;
            if (!Directory.Exists(logPath))
            {
                DirectoryInfo di1 = Directory.CreateDirectory(logPath);
            }

            if (!String.IsNullOrEmpty(fileBody))
            {
                Console.WriteLine(DateTime.Now + " : " + fileBody);
            }
            else
            {
                Console.WriteLine("");
            }

            using (StreamWriter sw = new StreamWriter(Path.Combine(logPath + @"\", DateTime.Now.ToString("yyyyMMdd") + ".log"), true, Encoding.UTF8))
            {
                sw.Write(fileBody + "\r\n");
                sw.Close();
            }

        }
    }
}