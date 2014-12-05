using System;
using System.Collections.Generic;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class DripMarketingWorkflow
    {
        #region Fields and Properties

        public int IdDripMarketingWorkflow { get; set; }
        public string  Name { get; set; }
        public string Description { get; set; }
        #endregion
        #region Constructor

        public DripMarketingWorkflow(DataRow Record)
        {
            IdDripMarketingWorkflow = Convert.ToInt32(Record["IdDripMarketingWorkflow"]);
            Name = Convert.ToString(Record["Name"]);
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
        }
        
        #endregion
    }

    public class DripMarketingCampaign : Campaign
    {
        #region Fields and Properties

        public int IdDripMarketingWorkflow { get; set; }
        public string  DripMarketingWorkflowName { get; set; }
        public string Description { get; set; }
        public int IdLead { get; set; }
        public string LeadName { get; set; }
        public List<int> IdContacts { get; set; }
        #endregion
        #region Constructor

        public DripMarketingCampaign(DataRow Record):base(Record, CampaignType.DripMarketing)
        {
            IdDripMarketingWorkflow = Convert.ToInt32(Record["IdDripMarketingWorkflow"]);
            DripMarketingWorkflowName = Convert.ToString(Record["DripMarketingWorkflowName"]);
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
            IdContacts = new List<int> { Convert.ToInt32(Record["IdContact"]) };
            IdLead = Convert.ToInt32(Record["IdLead"]);
            LeadName = Convert.ToString(Record["LeadName"]);
        }
        
        #endregion
    }
}
