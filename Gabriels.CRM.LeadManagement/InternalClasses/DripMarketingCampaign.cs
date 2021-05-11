using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
	using Gabriels.CRM.Common.Entities.Enums;

	public class DripMarketingCampaign : Campaign
    {
        #region Fields and Properties

        public int IdDripMarketingWorkflow { get; set; }
        public string  DripMarketingWorkflowName { get; set; }
        public string Description { get; set; }
        public int IdLead { get; set; }
        public string IdListing { get; set; }
        public string LeadName { get; set; }
        public List<int> IdContacts { get; set; }
        public string StartDate { get; set; }
        public int MaxSequence { get; set; }
        public int Sequence { get; set; }


        #endregion
        #region Constructor

        public DripMarketingCampaign(DataRow Record):base(Record, CampaignType.DripMarketing)
        {
            IdDripMarketingWorkflow = (Record.Table.Columns.Contains("IdDripMarketingWorkflow")) ?Convert.ToInt32(Record["IdDripMarketingWorkflow"]):0;
            DripMarketingWorkflowName = Convert.ToString(Record["DripMarketingWorkflowName"]);
            Description = (Record.Table.Columns.Contains("DripMarketingWorkflowDescription")) ? Convert.ToString(Record["DripMarketingWorkflowDescription"]) : "";
            IdContacts = (Record.Table.Columns.Contains("IdContact"))
                             ? new List<int> {Convert.ToInt32(Record["IdContact"])}
                             : new List<int>();
            IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : 0;
            IdListing = (Record.Table.Columns.Contains("IdListing")) ? Convert.ToString(Record["IdListing"]) : null;
            MaxSequence = (Record.Table.Columns.Contains("MaxSequence")) ? Convert.ToInt32(Record["MaxSequence"]) : -1;
            Sequence = (Record.Table.Columns.Contains("Sequence")) ? Convert.ToInt32(Record["Sequence"]) : -1;
            LeadName = (Record.Table.Columns.Contains("LeadName")) ? Convert.ToString(Record["LeadName"]):"";

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			StartDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? String.Empty;
        }
        
        #endregion
    }
  

    
}
