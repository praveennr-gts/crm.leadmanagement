using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Views
{
	public class FeatureFlag
	{
		public int IdFeatureFlag { get; set; }

		public string Name { get; set; }

		public string DisplayName { get; set; }

		public DateTime CreatedDate { get; set; }
	}
}
