using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.ComingSoonPropertyWebsite;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.ComingSoonPropertyWebsite
{
	[Intercept(InterceptorService.Security)]
	public interface IComingSoonPropertyWebsiteBL
	{
		Task<ComingSoonPropertyWebsiteData> GetComingSoonPropertyWebsiteAsync(int idPocketListing);

		Task<ComingSoonPropertyWebsiteData> CreateComingSoonPropertyWebsiteRequestAsync(int idPocketListing, string listingAddress, string backgroundImageUrl, string propertyNameHeadline, string propertySubHeadline, string propertyDescriptionMinimal, string agentEmail, string autoResponderMessage, bool includeInquiryEmailField, DateTime dateTimeToCountdown, int timezone, string domainName);

		Task<IEnumerable<Listing>> GetMatchedActiveListingsAsync(int idPocketListing);

		Task MatchActiveListingAsync(int idPocketListing, string idListing);

		Task DeactivateAsync(int idPocketListing);

	}
}