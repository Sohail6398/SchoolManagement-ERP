using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Logger
{
    public static class LogWriter
    {
        private static string filePath = @"LodDetails/";
        private static string messageType = string.Empty;
        public static void WriteLog(string message, int messageCode)
        {
            FileStream fileStream;
            string fileName = "AppLog_" + DateTime.Now.ToString("MM_dd_yyyy") + ".txt";
            if (!Directory.Exists(filePath)) 
            {
                Directory.CreateDirectory(filePath);
            }
            if (!File.Exists(filePath+fileName))
            {
                fileStream = File.Create(filePath + fileName);
            }
            else
            {
                fileStream = new FileStream(filePath+fileName, FileMode.Append,FileAccess.Write);
            }

            // Code to write the log.
            using (StreamWriter writer = new StreamWriter(fileStream))
            {
                switch (messageCode)
                {
                    case 1:
                        messageType = "Warning ===>";
                        break;
                    case 2:
                        messageType = "Error ===>";
                        break;
                    case 3:
                        messageType = "Info ===>";
                        break;
                    case 4:
                        messageType = "Success ===>";
                        break;
                }

                writer.WriteLine(DateTime.Now);
                writer.WriteLine(messageType+" "+message);
                writer.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------------------");
                writer.Close();
            }
        }
    }
}
