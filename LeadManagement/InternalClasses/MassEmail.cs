using System;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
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
           ScheduledDateTime = (Record.Table.Columns.Contains("ScheduledDateTime")) ? Convert.ToString(Record["ScheduledDateTime"]) : "";
           PublicAccessToken = (Record.Table.Columns.Contains("PublicAccessToken")) ? Convert.ToString(Record["PublicAccessToken"]) : "";
           
        }


        #endregion

    }



}