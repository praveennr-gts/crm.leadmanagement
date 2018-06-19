using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;

namespace LeadManagement.Utilities
{
	public static class FeatureConfiguration
	{
		public static bool IsFeatureEnabled(string key)
		{
			return Container.Resolve<IConfigurationBL>().IsConfigurationFeatureEnabled(AuthenticationManager.CurrentUser.Configuration, key);
		}
	}
}