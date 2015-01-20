using System;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class MassEmailCampaign:Campaign
    {
        #region Fields and Properties

        public string ScheduleStatus { get; set; }
        public string PublicAccessToken { get; set; } //for social share link 

        #endregion
        #region Constructor


        public MassEmailCampaign()
        {

        }

        public MassEmailCampaign(DataRow Record):base(Record, CampaignType.MassEmail)
        {
           ScheduleStatus = (Record.Table.Columns.Contains("ScheduleStatus") ) ? Convert.ToString(Record["ScheduleStatus"]):"";
           PublicAccessToken = (Record.Table.Columns.Contains("PublicAccessToken")) ? Convert.ToString(Record["PublicAccessToken"]) : "";
        }


        #endregion
    }

    
}