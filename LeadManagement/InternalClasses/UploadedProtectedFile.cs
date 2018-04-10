

using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{

    public class UploadedProtectedFile
    {
        
        #region Fields and Properties

        public int IdFile { get; set; }
        public string FileName { get; set; }
        public int IdDocumentType { get; set; }
        public long FileSize { get; set;  }
        public string DateCreated { get; set; }
        public bool PasswordProtected { get; set; }
        public string Url { get; set; }
        

        #endregion
        #region Constructor
        public UploadedProtectedFile(DataRow Record)
        {
            IdFile = (Record.Table.Columns.Contains("IdFile")) ? Convert.ToInt32(Record["IdFile"]) : -1;
            FileName = (Record.Table.Columns.Contains("FileName")) ? Convert.ToString(Record["FileName"]) : "";
            FileSize = (Record.Table.Columns.Contains("FileSize")) ? Convert.ToInt64(Record["FileSize"]) : -1;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? String.Empty;
            PasswordProtected = (Record.Table.Columns.Contains("PasswordProtected") && Convert.ToString(Record["PasswordProtected"]) == "Y") ? true : false;
            Url = (Record.Table.Columns.Contains("Url")) ? Convert.ToString(Record["Url"]) : "";
            IdDocumentType = (Record.Table.Columns.Contains("IdDocumentType")) ? (Convert.IsDBNull(Record["IdDocumentType"]) ? -1: Convert.ToInt32(Record["IdDocumentType"])) : -1;
        }
        #endregion
    }
}