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
        public int AvailabilityType { get; set; } //marking for now as 1
        #endregion
        #region Constructor
        public AODTaskType(DataRow Record)
        {
            IdTaskType = (!Record.Table.Columns.Contains("IdTaskType") || Record["IdTaskType"] is DBNull) ? 0 : Convert.ToInt32(Record["IdTaskType"]);
            Category = (Record.Table.Columns.Contains("Category")) ? Convert.ToString(Record["Category"]) : "";
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            Cost = (Record.Table.Columns.Contains("Cost")) ? Convert.ToString(Record["Cost"]) : "";
            Type = (Record.Table.Columns.Contains("Type")) ? Convert.ToString(Record["Type"]) : "";
            AvailabilityType = (!Record.Table.Columns.Contains("AvailabilityType") || Record["AvailabilityType"] is DBNull) ? 1 : Convert.ToInt32(Record["AvailabilityType"]);
        }
        #endregion
    }  

}