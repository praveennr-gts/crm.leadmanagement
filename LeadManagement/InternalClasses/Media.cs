using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{

    public class Media
    {

        #region Fields and Properties

        public int IdMediaFile { get; set; }
        public string Url { get; set; }
        public string DateCreated { get; set; }

        #endregion
        #region Constructor
        public Media(DataRow Record)
        {
            IdMediaFile = (Record.Table.Columns.Contains("IdMediaFile")) ? Convert.ToInt32(Record["IdMediaFile"]) : 0;
            Url = (Record.Table.Columns.Contains("Url")) ? Convert.ToString(Record["Url"]) : "";
            DateCreated = (Record.Table.Columns.Contains("DateCreated")) ? Convert.ToString(Record["DateCreated"]) : "";
        }
        #endregion
    }
}