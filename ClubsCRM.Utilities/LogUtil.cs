using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Utilities
{
    public class LogUtil
    {
        public void WriteLog(string folder, string content)
        {
            string UpLoadPathWeb = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString() + "\\" + folder + "\\";
            int day = DateTime.Now.Day;
            string dayString = day.ToString();
            if (10 > day)
            {
                dayString = "0" + dayString;
            }
            int month = DateTime.Now.Month;
            string monthString = month.ToString();
            if (10 > month)
            {
                monthString = "0" + monthString;
            }
            string fileName = DateTime.Now.Year.ToString() + monthString + dayString + ".txt";
            string filePath = UpLoadPathWeb + fileName;

            //string writeString = "Record Time : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ", IP : " + myIP + ", Event_id : " + Im_file.event_id + ", P_id : " + Im_file.p_id + ", IMEI : " + Im_file.IMEI + ", Type : " + Im_file.type + ", Data : " + Im_file.data;

            string writeString = content;
            if (File.Exists(filePath))
            {

                using (StreamWriter sw = File.AppendText(filePath))
                {
                    sw.WriteLine(writeString);
                    sw.WriteLine("-------------------------------------------------------------------------");
                }

            }
            else
            {
                using (StreamWriter sw = File.CreateText(filePath))
                {
                    sw.WriteLine(writeString);
                    sw.WriteLine("-------------------------------------------------------------------------");
                }
            }
        }
    }
}
