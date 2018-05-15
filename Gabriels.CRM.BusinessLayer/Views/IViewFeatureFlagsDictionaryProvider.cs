using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Views;

namespace Gabriels.CRM.BusinessLayer.Views
{
	public interface IViewFeatureFlagsDictionaryProvider
	{
		Task<IReadOnlyDictionary<string, ViewFeatureFlags>> GetViewFeatureFlagsDictionaryAsync();
	}
}