using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;

namespace Gabriels.CRM.BusinessLayer.MyMarketingMatters
{
	public interface IMarketingMattersBL
	{
		Task<Entities.MyMarketingMatters.MarketingMatters> GetMyMarketingMattersAsync(int iDAccountGroup, int iDAccount);
		Task<Tuple<string, string>> PunchoutToPortalAndGetRedirectUrl(string userAgent, string artworkUrl,
			string returnUrl, string idDocument, string supplierPartId, string buyerSessionId, ApplicationUser currentUser, 
			Entities.MyMarketingMatters.MarketingMatters marketingMatters);
	}
}
