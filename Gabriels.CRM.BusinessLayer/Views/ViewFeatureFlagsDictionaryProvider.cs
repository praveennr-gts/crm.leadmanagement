using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Views;

namespace Gabriels.CRM.BusinessLayer.Views
{
	public class ViewFeatureFlagsDictionaryProvider : IViewFeatureFlagsDictionaryProvider
	{
		private IReadOnlyDictionary<string, ViewFeatureFlags> _viewFeatureFlagsDictionary;

		private readonly IViewsBL _viewsBL;

		public ViewFeatureFlagsDictionaryProvider(IViewsBL viewsBL)
		{
			_viewsBL = viewsBL;
		}

		public async Task<IReadOnlyDictionary<string, ViewFeatureFlags>> GetViewFeatureFlagsDictionaryAsync()
		{
			return _viewFeatureFlagsDictionary ?? (_viewFeatureFlagsDictionary = await _viewsBL.GetViewsFeatureFlagsDictionaryAsync());
		}
	}
}
