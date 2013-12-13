using System;
using System.Data;


namespace Gabriels.CRM.LeadManagement
{
    public class SavedEntry
    {
        public string Channel { get; set; }
        public string CallString { get; set; }
        public string DateCreated { get; set; }
        public string Title { get; set; }
        public string LastModified { get; set; }
        public bool IsAlert { get; set; }
        public int AlertType { get; set; }
        public string SearchLocation { get; set; }
        public EntryType EntryType { get; set; }

        public SavedEntry(DataRow Record, EntryType Type)
        {
            this.Channel = Convert.ToString(Record["Channel"]);
            this.CallString = Convert.ToString(Record["CallString"]);
            this.DateCreated = Convert.ToString(Record["DateCreated"]);
            this.Title = Convert.ToString(Record["Title"]);
            this.LastModified = Convert.ToString(Record["LastModified"]);
            this.IsAlert = Convert.ToBoolean(Record["IsAlert"]);
            this.AlertType = Convert.ToInt32(Record["AlertType"]);
            this.SearchLocation = Convert.ToString(Record["SearchLocation"]);
            this.EntryType = Type;
        }
    }
}