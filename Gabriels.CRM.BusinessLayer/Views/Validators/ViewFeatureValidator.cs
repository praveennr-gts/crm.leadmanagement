using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Exceptions;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.BusinessLayer.Views.Validators
{
	public class ViewFeatureValidator : IViewValidator
	{
		private readonly IViewFeatureFlagsDictionaryProvider _viewFeatureFlagsDictionaryProvider;

		private readonly IConfigurationBL _configurationBL;

		private readonly IApplicationUserProvider _applicationUserProvider;

		public ViewFeatureValidator(IViewFeatureFlagsDictionaryProvider viewFeatureFlagsDictionaryProvider, IConfigurationBL configurationBL, IApplicationUserProvider applicationUserProvider)
		{
			_viewFeatureFlagsDictionaryProvider = viewFeatureFlagsDictionaryProvider;
			_configurationBL = configurationBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<bool> IsValidAsync(string view)
		{
			var viewFeatureFlagsDictionary = await _viewFeatureFlagsDictionaryProvider.GetViewFeatureFlagsDictionaryAsync();

			if (viewFeatureFlagsDictionary.ContainsKey(view) && viewFeatureFlagsDictionary[view].FeatureFlags.Any())
			{
				var enabledView = viewFeatureFlagsDictionary[view].FeatureFlags.All(flag =>
				{
					var result = _configurationBL.IsConfigurationFeatureEnabled(_applicationUserProvider.GetApplicationUser().Configuration, flag.Name);

					if (!result)
					{
						ExceptionLogger.LogException(new ConfigurationException(view, flag.Name));
					}

					return result;
				});

				return enabledView;
			}

			return true;
		}
	}
}
