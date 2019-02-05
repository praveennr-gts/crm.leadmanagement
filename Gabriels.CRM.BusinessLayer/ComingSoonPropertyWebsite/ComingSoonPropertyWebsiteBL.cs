

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.ComingSoonPropertyWebsite;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.ComingSoonPropertyWebsite;

namespace Gabriels.CRM.BusinessLayer.ComingSoonPropertyWebsite
{
	public class ComingSoonPropertyWebsiteBL : BaseBL, IComingSoonPropertyWebsiteBL
	{
		private readonly IComingSoonPropertyWebsiteDAL _comingSoonPropertyWebsiteDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ComingSoonPropertyWebsiteBL(IComingSoonPropertyWebsiteDAL comingSoonPropertyWebsiteDAL, IApplicationUserProvider applicationUserProvider)
		{
			_comingSoonPropertyWebsiteDAL = comingSoonPropertyWebsiteDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<ComingSoonPropertyWebsiteData> GetComingSoonPropertyWebsiteAsync(int idPocketListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _comingSoonPropertyWebsiteDAL.GetComingSoonPropertyWebsiteAsync(user.IdAppUser, idPocketListing);
			return Mapper.Map<ComingSoonPropertyWebsiteData>(result);
		}

		public async Task<ComingSoonPropertyWebsiteData> CreateComingSoonPropertyWebsiteRequestAsync(int idPocketListing, string listingAddress, string backgroundImageUrl, string propertyNameHeadline, string propertySubHeadline, string propertyDescriptionMinimal, string agentEmail, string autoResponderMessage, bool includeInquiryEmailField, DateTime dateTimeToCountdown, string domainName)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _comingSoonPropertyWebsiteDAL.CreateComingSoonPropertyWebsiteRequestAsync(user.IdAppUser, idPocketListing, listingAddress, backgroundImageUrl, propertyNameHeadline, propertySubHeadline, propertyDescriptionMinimal, agentEmail, autoResponderMessage, includeInquiryEmailField, dateTimeToCountdown, domainName);
			return Mapper.Map<ComingSoonPropertyWebsiteData>(result);
		}

	}
}
