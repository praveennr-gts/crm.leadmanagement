using System;
using System.Collections.Generic;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class AODTaskType
    {
        #region Fields and Properties
        public int IdTaskType { get; set; }
        public string Category { get; set; }
        public string Name { get; set; }
        public string Cost { get; set; }
        public string Type { get; set; }
        public string AddressRequirement { get; set; }

        #endregion
        #region Constructor
        public AODTaskType(DataRow Record)
        {
            IdTaskType = (!Record.Table.Columns.Contains("IdTaskType") || Record["IdTaskType"] is DBNull) ? 0 : Convert.ToInt32(Record["IdTaskType"]);
            Category = (Record.Table.Columns.Contains("Category")) ? Convert.ToString(Record["Category"]) : "";
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            Cost = (Record.Table.Columns.Contains("Cost")) ? Convert.ToString(Record["Cost"]) : "";
            Type = (Record.Table.Columns.Contains("Type")) ? Convert.ToString(Record["Type"]) : "";
            AddressRequirement = (Record.Table.Columns.Contains("AddressRequirement")) ? Convert.ToString(Record["AddressRequirement"]) : "";
        }
        #endregion
    }

    /// <summary>
    /// used for getting assistants availability - as structured parameter
    /// </summary>
    public class AODTaskRequest
    {
        //[IdTaskType] INT NOT NULL,
        //[StartDate] DATETIME NULL,
        //[EndDate] DATETIME NOT NULL

        public int IdTaskType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
       

        public AODTaskRequest()
        {
        }
       
    }

}