using System.Collections.Generic;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Views
{
	public class ViewFeatureFlagsInfo
	{
		[AutoMapper.Id]
		public int IdView { get; set; }

		public string Name { get; set; }

		public IEnumerable<FeatureFlagInfo> FeatureFlags { get; set; }
	}
}
