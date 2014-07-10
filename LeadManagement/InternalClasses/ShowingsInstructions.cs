using System;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
   public class Instructions
    {
        #region Fields and Properties
            public string IdListing { get; set; }
            public string IfActive { get; set; }
            public string IfVacant { get; set; }
            public string ShowingInstruct { get; set; }
            public string EntryInstruct { get; set; }
            public string InstructDetails { get; set; }
            public string Note { get; set; }
        #endregion

        #region Constructor
        public Instructions()
        {
        }
        public Instructions(DataRow Record)
        {
            IdListing = Convert.ToString(Record["IdListing"]);
            IfActive = Convert.ToChar(Record["ActivelyShown"]) == 'N' ? "No" : "Yes";
            IfVacant = Convert.ToChar(Record["Vacant"]) == 'N' ? "No" : "Yes";
            ShowingInstruct = Convert.ToString(Record["IdShowingInstructionOption"]);
            EntryInstruct = Convert.ToString(Record["IdEntryInstructionOption"]);
            InstructDetails = Convert.ToString(Record["InstructionDetail"]);
            Note = Convert.ToString(Record["SpecialNotes"]);
        }


        #endregion
    }

   public class Showing
    {
        #region Fields and Properties
        public string Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }
        public string ShowingAgent { get; set; }
        
        #endregion

        #region Constructor
        public Showing()
        {
        }

       public Showing(DataRow Record)
        {
            Date = Convert.ToString(Record["Date"]);
            Status = Convert.ToChar(Record["Status"]) == 'N' ? "Active" : "Inactive";
            StartTime = Convert.ToString(Record["StartTime"]);
            EndTime = Convert.ToString(Record["EndTime"]);
            Note = Convert.ToString(Record["Note"]);
            ShowingAgent = Convert.ToString(Record["ShowingAgent"]);
           
        }


        #endregion
    }
}