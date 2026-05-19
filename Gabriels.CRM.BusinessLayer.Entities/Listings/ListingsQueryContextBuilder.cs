using Gabriels.CRM.BusinessLayer.Entities.Account;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	/// <summary>
	/// Builds a <see cref="ListingsQueryContext"/> from various sources.
	/// </summary>
	public static class ListingsQueryContextBuilder
	{
		/// <summary>
		/// Builds a query context from the currently logged-in user (UI path).
		/// </summary>
		/// <param name="user">The logged-in <see cref="ApplicationUser"/>.</param>
		/// <returns>A populated <see cref="ListingsQueryContext"/>.</returns>
		public static ListingsQueryContext FromApplicationUser(ApplicationUser user)
		{
			if (user == null)
			{
				return new ListingsQueryContext
				{
					ContextAccountHierarchies = new List<string>()
				};
			}

			return new ListingsQueryContext
			{
				IsAgent                               = user.IsAgent,
				WebsiteAccountHierarchy               = user.WebsiteAccountHierarchy,
				ListingsQueryAccountFilterType        = user.ListingsQueryAccountFilterType,
				PrivateListingsQueryAccountFilterType = user.PrivateListingsQueryAccountFilterType,

				ClientIdWebsite                       = user.Website?.ClientIdWebsite ?? 0,
				CorpWebsiteAccountHierarchy           = user.Website?.CorpWebsiteAccountHierarchy,
				WebsiteUrl                            = user.Website?.WebsiteUrl,

				IdAppUserContext                      = user.CurrentContext?.IdAppUserContext ?? 0,
				IdAccountGroup                        = user.CurrentContext?.IdAccountGroup ?? 0,
				IdAgent                               = user.CurrentContext?.IdAgent,

				ContextAccountHierarchies             = user.CurrentContext?.ContextAccounts
					?.Where(ca => !string.IsNullOrWhiteSpace(ca?.AccountHierarchy))
					.Select(ca => ca.AccountHierarchy)
					.ToList()
					?? new List<string>()
			};
		}
	}
}
