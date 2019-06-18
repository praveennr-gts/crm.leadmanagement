using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class DashboardWidgetsConfiguration
	{
		public IEnumerable<WidgetConfiguration> Widgets { get; set; }
	}
}
