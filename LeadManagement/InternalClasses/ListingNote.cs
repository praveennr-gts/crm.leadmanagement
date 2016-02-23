
using System;
using System.Collections.Generic;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class ListingNote
    {
        #region Fields and Properties


        public string Note { get; set; }
        public string DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public string IdAgent { get; set; }
        public int IdNote { get; set; }

        #endregion

        public ListingNote()
        {
        }

        public ListingNote(DataRow Record)
        {
            Note = Convert.ToString(Record["Note"]);
            DateCreated = Convert.ToDateTime(Record["DateCreated"]).ToShortDateString() + " " + Convert.ToDateTime(Record["DateCreated"]).ToShortTimeString();
            IdNote = Convert.ToInt32(Record["IdNote"]);
            IdAgent = Convert.ToString(Record["IdAgent"]);
            CreatedBy = "";

        }
    }
}