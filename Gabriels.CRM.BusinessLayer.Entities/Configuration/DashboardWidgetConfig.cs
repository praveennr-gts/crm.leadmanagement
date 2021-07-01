using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class DashboardWidgetConfig : IBusinessEntity
	{
		public string Type { get; set; }
		public IEnumerable<string> Permissions { get; set; }
		public string FeatureFlag { get; set; }
		public string Layout { get; set; }
	}
}