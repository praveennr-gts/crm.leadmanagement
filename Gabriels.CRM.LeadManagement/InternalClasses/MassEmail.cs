using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
	using Gabriels.CRM.Common.Entities.Enums;

	public class MassEmailCampaign:Campaign
    {
        #region Fields and Properties

        public int ProcessStatus { get; set; }
        public string ScheduledDateTime { get; set; }
        public string PublicAccessToken { get; set; } //for social share link 
        
        #endregion
        #region Constructor


        public MassEmailCampaign()
        {

        }

        public MassEmailCampaign(DataRow Record):base(Record, CampaignType.MassEmail)
        {
           ProcessStatus = Convert.ToInt32(Record["ProcessStatus"]);
		   var timezoneBL = Container.Resolve<ITimeZoneBL>();
		   ScheduledDateTime = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["ScheduledDateTime"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? String.Empty;
           PublicAccessToken = (Record.Table.Columns.Contains("PublicAccessToken")) ? Convert.ToString(Record["PublicAccessToken"]) : "";
           
        }


        #endregion

    }



}