using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class MessageQueueItem
    {
        #region Fields and Properties

        public int IdLogMessageCenter { get; set; }
        public string FromIdAgent { get; set; }
        public string ToIdAgent { get; set; }
        public string Body { get; set; }
        public int MessageVia { get; set; }
        public string DateCreated { get; set; }
       

        #endregion
        #region constructor
        public MessageQueueItem(DataRow Record)
        {
            IdLogMessageCenter = (Record.Table.Columns.Contains("IdLogMessageCenter")) ? Convert.ToInt32(Record["IdLogMessageCenter"]) : 0;
            FromIdAgent = (Record.Table.Columns.Contains("FromIdAgent")) ? Convert.ToString(Record["FromIdAgent"]) : null;
            ToIdAgent = (Record.Table.Columns.Contains("ToIdAgent")) ? Convert.ToString(Record["ToIdAgent"]) : null;
            Body = (Record.Table.Columns.Contains("Body")) ? Convert.ToString(Record["Body"]) : "";
            MessageVia = (Record.Table.Columns.Contains("MessageVia")) ? Convert.ToInt32(Record["MessageVia"]) : 10;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? String.Empty;            
        }

        #endregion
    }
}