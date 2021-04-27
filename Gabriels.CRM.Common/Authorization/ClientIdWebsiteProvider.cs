namespace Gabriels.CRM.Common.Authorization
{
	class ClientIdWebsiteProvider : IClientIdWebsiteProvider
	{
		private IApplicationUserProvider _applicationUserProvider;

		public ClientIdWebsiteProvider(IApplicationUserProvider applicationUserProvider)
		{
			_applicationUserProvider = applicationUserProvider;
		}
		public int GetClientIdWebsite()
		{
			return _applicationUserProvider.GetApplicationUser()?.Website?.ClientIdWebsite ?? 0;
		}
	}
}