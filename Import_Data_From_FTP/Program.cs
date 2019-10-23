using System;
using System.Configuration;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using Ionic.Zip;

namespace Import_Data_From_FTP
{
    /// <summary>
    /// Constructor
    /// </summary>
    /// <remark>
    /// Create to string of parameter.
    /// </remark>
    class Program
    {
        static string LocalFilePath = ConfigurationManager.AppSettings["LocalFilePath"].ToString();
        static string FTP_Host = ConfigurationManager.AppSettings["FTP_Host"].ToString();
        static string Username = ConfigurationManager.AppSettings["Username"].ToString();
        static string Password = ConfigurationManager.AppSettings["Password"].ToString();
        static string strFileNm = DateTime.Now.ToString("yyyyMMdd") + "_maker_status.zip";
        static FtpWebRequest reqFTP;
        static void Main(string[] args)
        {
            Download();
        }

        /// <summary>
        /// FTP
        /// </summary>
        /// <remark>
        /// Download and Import Data From FTP.
        /// </remark>
        static void Download()
        {
            try
            {
                ZipFile objZip;
                reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(FTP_Host + strFileNm));
                reqFTP.Credentials = new NetworkCredential(Username, Password);
                reqFTP.KeepAlive = false;
                reqFTP.Method = WebRequestMethods.Ftp.DownloadFile;
                reqFTP.UseBinary = true;
                FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
                Stream responseStream = response.GetResponseStream();
                FileStream writeStream = new FileStream(LocalFilePath + strFileNm, FileMode.Create);
                int Length = 2048;
                Byte[] buffer = new Byte[Length];
                int bytesRead = responseStream.Read(buffer, 0, Length);
                while (bytesRead > 0)
                {
                    writeStream.Write(buffer, 0, bytesRead);
                    bytesRead = responseStream.Read(buffer, 0, Length);
                }
                writeStream.Close();
                response.Close();
                if (File.Exists(LocalFilePath + strFileNm))
                {
                    objZip = new ZipFile(LocalFilePath + strFileNm, UTF8Encoding.UTF8);
                    objZip.ExtractAll(LocalFilePath, ExtractExistingFileAction.OverwriteSilently);
                    objZip.Dispose();
                    File.Delete(LocalFilePath + strFileNm);
                    File.SetLastWriteTime(LocalFilePath + "maker_status.csv", File.GetLastAccessTime(LocalFilePath + "maker_status.csv"));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Download Fail");
            }
        }
    }
}
