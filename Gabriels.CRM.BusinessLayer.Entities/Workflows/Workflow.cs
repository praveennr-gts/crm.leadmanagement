namespace Gabriels.CRM.BusinessLayer.Entities.Workflows
{
	public class Workflow
	{
        public int IdDripMarketingWorkflow { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public int CountEmail { get; set; }
        public int CountCalendarEvent { get; set; }
        public int CountActiveRecipient { get; set; }
        public int Status { get; set; }        
        public bool AllowUpdate { get; set; }
        public bool FixedDate { get; set; }
    }
}
