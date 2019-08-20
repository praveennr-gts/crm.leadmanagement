using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.ListingService
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
		public ApplicationUser GetApplicationUser()
		{
			return new ApplicationUser()
			{
				Website = new Website()
				{
					IdWebsite = 0
				}
			};
		}
	}
}