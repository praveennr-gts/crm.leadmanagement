using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{

    public class UploadedFile
    {

        #region Fields and Properties

        public int IdFile { get; set; }
        public string FileName { get; set; }
        public string Url { get; set; }
        public string DateCreated { get; set; }

        #endregion
        #region Constructor
        public UploadedFile(DataRow Record)
        {
            IdFile = (Record.Table.Columns.Contains("IdFile")) ? Convert.ToInt32(Record["IdFile"]) : 0;
            FileName = (Record.Table.Columns.Contains("FileName")) ? Convert.ToString(Record["FileName"]) : "";
            Url = (Record.Table.Columns.Contains("Url")) ? Convert.ToString(Record["Url"]) : "";
            DateCreated = (Record.Table.Columns.Contains("DateCreated")) ? Convert.ToString(Record["DateCreated"]) : "";
        }
        #endregion
    }
}