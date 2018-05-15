using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Views;

namespace Gabriels.CRM.BusinessLayer.Views
{
	public interface IViewsBL
	{
		Task<IEnumerable<ViewFeatureFlags>> GetViewsFeatureFlagsAsync();

		Task<IReadOnlyDictionary<string, ViewFeatureFlags>> GetViewsFeatureFlagsDictionaryAsync();
	}
}