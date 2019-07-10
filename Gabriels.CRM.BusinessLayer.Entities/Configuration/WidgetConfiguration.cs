using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class WidgetConfiguration : IBusinessEntity
	{
		public int IdWebsite { get; set; }

		public string Configuration { get; set; }

	}
}
