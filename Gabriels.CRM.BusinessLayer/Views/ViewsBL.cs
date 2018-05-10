using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Views;
using Gabriels.CRM.DataAccessLayerContracts.Views;

namespace Gabriels.CRM.BusinessLayer.Views
{
	public class ViewsBL : BaseBL, IViewsBL
	{
		private readonly IViewsDAL _viewsDAL;

		public ViewsBL(IViewsDAL viewsDAL)
		{
			_viewsDAL = viewsDAL;
		}

		public async Task<IEnumerable<ViewFeatureFlags>> GetViewsFeatureFlagsAsync()
		{
			var views = await _viewsDAL.GetViewsFeatureFlagsAsync();

			return Mapper.Map<IEnumerable<ViewFeatureFlags>>(views);
		}

		public async Task<IReadOnlyDictionary<string, ViewFeatureFlags>> GetViewsFeatureFlagsDictionaryAsync()
		{
			var views = await GetViewsFeatureFlagsAsync();

			return views != null ? views.ToDictionary(item => item.Name, item => item) : (IReadOnlyDictionary<string, ViewFeatureFlags>)new ReadOnlyDictionary<string, ViewFeatureFlags>(new Dictionary<string, ViewFeatureFlags>());
		}
	}
}
