using System.Data;
using System;

namespace Gabriels.CRM.LeadManagement
{
   
    public class AODAssistant
    {
        #region fields and properties
        public int IdAppUser { get; set; }
        public string AssistantName { get; set; }
        public bool IsAvailable { get; set;}
        #endregion
        #region Constructors
        public AODAssistant() { }

        public AODAssistant(DataRow Record) {
            IdAppUser = (!Record.Table.Columns.Contains("IdAppUser") || Record["IdAppUser"] is DBNull) ? 0 : Convert.ToInt32(Record["IdAppUser"]);
            AssistantName = (Record.Table.Columns.Contains("AssistantName")) ? Convert.ToString(Record["AssistantName"]) : "";
            IsAvailable = (Record.Table.Columns.Contains("IsAvailable")) ? Convert.ToChar(Record["IsAvailable"])=='Y' : false;
        }
        #endregion
    }
}