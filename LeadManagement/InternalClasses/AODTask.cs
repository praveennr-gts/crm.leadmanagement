using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;

namespace Gabriels.CRM.LeadManagement
{
    public class AODTaskType {
        #region Fields and Properties
        public int IdTaskType { get; set; }
        public string Category { get; set; }
        public string Name { get; set; }
        public string Cost { get; set; }
        public string Type { get; set; }
       
        #endregion
        #region Constructor
        public AODTaskType(DataRow Record)
        {
            IdTaskType = (!Record.Table.Columns.Contains("IdTaskType") || Record["IdTaskType"] is DBNull) ? 0 : Convert.ToInt32(Record["IdTaskType"]);
            Category = (Record.Table.Columns.Contains("Category")) ? Convert.ToString(Record["Category"]) : "";
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            Cost = (Record.Table.Columns.Contains("Cost")) ? Convert.ToString(Record["Cost"]) : "";
            Type = (Record.Table.Columns.Contains("Type")) ? Convert.ToString(Record["Type"]) : "";
        }
        #endregion
    }

    public class AODTask
    {
        #region Fields and Properties
        public int IdTask { get; set; }
        public string IdTaskRef { get; set; }       
        public int IdWebsite { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public string DateCreated { get; set; }
        public string DateUpdated { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int UpdatedBy { get; set; }
        public int Assignee { get; set; }
        public string AssigneeName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        #endregion
        #region Constructor
        public AODTask(DataRow Record)
        {
            
            IdTask = (!Record.Table.Columns.Contains("IdTask") || Record["IdTask"] is DBNull) ?  0: Convert.ToInt32(Record["IdTask"]);
            IdTaskRef = (!Record.Table.Columns.Contains("IdTaskRef") || Record["IdTaskRef"] is DBNull) ? "": Convert.ToString(Record["IdTaskRef"]);            
            IdWebsite = (!Record.Table.Columns.Contains("IdWebsite") || Record["IdWebsite"] is DBNull) ? 0 : Convert.ToInt32(Record["IdWebsite"]);
            Name = (!Record.Table.Columns.Contains("Name") || Record["Name"] is DBNull) ? "" : Convert.ToString(Record["Name"]);
            Description = (!Record.Table.Columns.Contains("Description") || Record["Description"] is DBNull) ? "": Convert.ToString(Record["Description"]);
            Status = (!Record.Table.Columns.Contains("Status") || Record["Status"] is DBNull) ? 0: Convert.ToInt32(Record["Status"]) ;
            DateUpdated = (!Record.Table.Columns.Contains("DateUpdated")) ? "":  Convert.ToString(Record["DateUpdated"]);
            DateCreated = (!Record.Table.Columns.Contains("DateCreated") || Record["DateCreated"] is DBNull) ? "": Convert.ToString(Record["DateCreated"]);
            CreatedBy = (!Record.Table.Columns.Contains("CreatedBy") || Record["CreatedBy"] is DBNull) ? 0: Convert.ToInt32(Record["CreatedBy"]);
            CreatedByName = (!Record.Table.Columns.Contains("CreatedBy_Name") || Record["CreatedBy_Name"] is DBNull) ? "": Convert.ToString(Record["CreatedBy_Name"]) ;
            UpdatedBy = (!Record.Table.Columns.Contains("UpdatedBy") || Record["UpdatedBy"] is DBNull) ? 0:Convert.ToInt32(Record["UpdatedBy"]);
            Assignee = (!Record.Table.Columns.Contains("Assignee") || Record["Assignee"] is DBNull) ? 0:Convert.ToInt32(Record["Assignee"]);
            AssigneeName = (!Record.Table.Columns.Contains("Assignee_Name") || Record["Assignee_Name"] is DBNull) ? "": Convert.ToString(Record["Assignee_Name"]);
            StartDate = (!Record.Table.Columns.Contains("StartDate") || Record["StartDate"] is DBNull) ? "" : Convert.ToDateTime(Record["StartDate"]).ToShortDateString()  + " " +  Convert.ToDateTime(Record["StartDate"]).ToShortTimeString();
            EndDate = (!Record.Table.Columns.Contains("EndDate") || Record["EndDate"] is DBNull) ? "" : Convert.ToDateTime(Record["EndDate"]).ToShortDateString() + " " + Convert.ToDateTime(Record["EndDate"]).ToShortTimeString();

        }
        #endregion
    }
   
}