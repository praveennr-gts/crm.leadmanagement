using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Views
{
	public class FeatureFlagInfo
	{
		public int IdFeatureFlag { get; set; }

		public string Name { get; set; }

		public string DisplayName { get; set; }

		public DateTime CreatedDate { get; set; }
	}
}
