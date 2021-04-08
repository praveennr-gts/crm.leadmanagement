using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Workflows
{
	public class WorkflowInfo
	{
        public int IdDripMarketingWorkflow { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public int CountEmail { get; set; }
        public int CountCalendarEvent { get; set; }
        public int CountActiveRecipient { get; set; }
        public int Status { get; set; } // should we rename active to status? Status Active, Inactive and Deleted
        public string AllowUpdate { get; set; }
        public string FixedDate { get; set; }
    }
}

