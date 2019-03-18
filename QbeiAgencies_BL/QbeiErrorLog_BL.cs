using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QbeiAgencies_DL;
using QbeiAgencies_Common;
using System.Data;

namespace QbeiAgencies_BL
{
    public class QbeiErrorLog_BL
    {

        public DataTable Qbei_ErrorListSelect(Qbei_ErrorList qer)
        {
            QbeiErrorLog_DL qudl = new QbeiErrorLog_DL();
            return qudl.GetDataFromError_Log(qer);
        }

        public DataTable Qbei_ErrorListBackup(Qbei_ErrorList qer)
        {
            QbeiErrorLog_DL qudl = new QbeiErrorLog_DL();
            return qudl.GetDataFromError_LogBackup(qer);
        }

        public DataTable GetErrorSiteList(Qbei_ErrorList qer)
        {
            QbeiErrorLog_DL qudl = new QbeiErrorLog_DL();
            return qudl.GetErrorSiteList(qer);
        }
        
        public DataTable FindError(int errortype)
        {
            QbeiErrorLog_DL qudl = new QbeiErrorLog_DL();
            return qudl.FindError(errortype);
        }

        public DataTable BindError()
        {
            QbeiErrorLog_DL qudl = new QbeiErrorLog_DL();
            return qudl.BindError();
        }
    }
}
