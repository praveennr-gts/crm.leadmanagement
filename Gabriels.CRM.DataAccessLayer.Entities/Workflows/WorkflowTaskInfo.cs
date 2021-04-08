using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Workflows
{
	public class WorkflowTaskInfo
	{
        public int IdDripMarketingWorkflowTask { get; set; }
        public int IdDripMarketingWorkflow { get; set; }
        public int Sequence { get; set; }
        public int TaskType { get; set; }
        public int DelayUnit { get; set; }
        public int DelayValue { get; set; }
        public string DelayInDays { get; set; }
        public string Email_Subject { get; set; }
        public string Email_Body { get; set; }
        public string CalendarEvent_Title { get; set; }
        public string CalendarEvent_Description { get; set; }
        public string WorkflowTaskDescription { get; set; }
        public string ScheduledDate { get; set; }
        public string DisplayScheduledDate { get; set; }
        public bool? IsTemplateStudio { get; set; }
    }
}
