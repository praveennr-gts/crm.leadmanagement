using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class WidgetConfiguration : IBusinessEntity
	{
		public string Name { get; set; }
		public string Title { get; set; }
		public IEnumerable<Tab> Tabs { get; set; }
		public IEnumerable<string> Permissions { get; set; }
		public string FeatureFlag { get; set; }
		public int PageSize { get; set; }
		public bool ShowTotal { get; set; }
		public IEnumerable<string> Timeline { get; set; }
		public bool ShowCalendarLink { get; set; }
	}
}
