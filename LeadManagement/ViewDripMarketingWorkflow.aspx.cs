using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement;


namespace Gabriels.CRM.LeadManagement
{
    public class ViewDripMarketingWorkflow : BasePage
    {
        public string workflowdata { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            List<WorkflowTask> tasks = CampaignController.GetDripMarketingCampaignById(Convert.ToInt32(Request["idcampaign"]));
            workflowdata = LeadManagementHelper.Serialize(tasks.ToArray());
        }
    }
}