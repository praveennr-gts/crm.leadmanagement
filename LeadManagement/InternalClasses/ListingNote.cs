
using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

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
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
            IdNote = Convert.ToInt32(Record["IdNote"]);
            IdAgent = Convert.ToString(Record["IdAgent"]);
            CreatedBy = "";

        }
    }
}