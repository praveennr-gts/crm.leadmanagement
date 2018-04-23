using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Views
{
	public class ViewFeatureFlags
	{
		public int IdView { get; set; }

		public string Name { get; set; }

		public IEnumerable<FeatureFlag> FeatureFlags { get; set; }
	}
}
