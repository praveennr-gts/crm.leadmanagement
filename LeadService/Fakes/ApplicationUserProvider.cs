using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.LeadService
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