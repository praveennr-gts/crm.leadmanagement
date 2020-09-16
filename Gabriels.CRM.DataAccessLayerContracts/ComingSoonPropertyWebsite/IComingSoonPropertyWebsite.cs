using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ComingSoonPropertyWebsite;


namespace Gabriels.CRM.DataAccessLayerContracts.ComingSoonPropertyWebsite
{
	[Intercept(InterceptorService.Security)]
	public interface IComingSoonPropertyWebsiteDAL
	{
		Task<ComingSoonPropertyWebsiteDataInfo> GetComingSoonPropertyWebsiteAsync(int idPocketListing);

		Task<ComingSoonPropertyWebsiteDataInfo> CreateComingSoonPropertyWebsiteRequestAsync(int idAppUserContext, int idPocketListing, string listingAddress, string backgroundImageUrl, string propertyNameHeadline, string propertySubHeadline, string propertyDescriptionMinimal, string agentEmail, string autoResponderMessage, bool includeInquiryEmailField, DateTime dateTimeToCountdown, int timezone, string domainName);

		Task<IEnumerable<ListingInfo>> GetMatchedActiveListingsAsync(int idPocketListing);

		Task MatchActiveListingAsync(int idAppUser, int idPocketListing, string idListing);

		Task DeactivateAsync(int idAppUser, int idPocketListing);

	}
}