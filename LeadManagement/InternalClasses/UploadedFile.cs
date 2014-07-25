

using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{

    public class UploadedFile
    {
        

        //var data = [{ "FileId": 1, 
        //"FileName": "Floormap.pdf", "FileSize": 1000, "DateCreated": 123456789, 
        //"Link": "http://placehold.it/240x100" }, 
        
        #region Fields and Properties

        public int IdFile { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set;  }
        public string DateCreated { get; set; }
        public bool PasswordProtected { get; set; }

        #endregion
        #region Constructor
        public UploadedFile(DataRow Record)
        {
            IdFile = (Record.Table.Columns.Contains("IdFile")) ? Convert.ToInt32(Record["IdFile"]) : -1;
            FileName = (Record.Table.Columns.Contains("FileName")) ? Convert.ToString(Record["FileName"]) : "";
            FileSize = (Record.Table.Columns.Contains("FileSize")) ? Convert.ToInt64(Record["FileSize"]) : -1;
            DateCreated = (Record.Table.Columns.Contains("DateCreated")) ? Convert.ToString(Record["DateCreated"]) : "";
            PasswordProtected =  (Record.Table.Columns.Contains("PasswordProtected")) && (Convert.ToString(Record["PasswordProtected"])=="Y" ? true:false);
        }
        #endregion
    }
}