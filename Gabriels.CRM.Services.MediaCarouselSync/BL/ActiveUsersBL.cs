using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.DAL;
using Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.BL
{
	public class ActiveUsersBL : IActiveUsersBL
	{
		private readonly IActiveUsersDAL _activeUsersDAL;

		public ActiveUsersBL(IActiveUsersDAL activeUsersDAL)
		{
			_activeUsersDAL = activeUsersDAL;
		}

		public async Task<IEnumerable<ActiveAppUser>> GetActiveAgentsAndBrokersAsync()
		{
			var activeAppUserInfos = await _activeUsersDAL.GetActiveAgentsAndBrokersAsync();
			return activeAppUserInfos.Select(MapToBusinessEntity).ToList();
		}

		private static ActiveAppUser MapToBusinessEntity(ActiveAppUserInfo activeAppUserInfo)
			=> new ActiveAppUser
			{
				IdAppUser = activeAppUserInfo.IdAppUser,
				IdWebsite = activeAppUserInfo.IdWebsite,
				IsAgent = activeAppUserInfo.IsAgent,
				AutoActivateEnabled = activeAppUserInfo.AutoActivateEnabled,
				UseMediaInRandomOrder = activeAppUserInfo.UseMediaInRandomOrder,
				ListingSource = NormalizeListingSource(activeAppUserInfo.ListingSource),
				ActiveSlidesCount = activeAppUserInfo.ActiveSlidesCount,
				ListingSlidesCount = activeAppUserInfo.ListingSlidesCount,
				ContextAccountHierarchies = ParseContextAccounts(activeAppUserInfo.ContextAccounts),
				IdAccountGroup = activeAppUserInfo.IdAccountGroup,
				IdAgent = activeAppUserInfo.IdAgent,
				IdAppUserContext = activeAppUserInfo.IdAppUserContext,
				ListingsQueryAccountFilterType = activeAppUserInfo.ListingsQueryAccountFilterType,
				PrivateListingsQueryAccountFilterType = activeAppUserInfo.PrivateListingsQueryAccountFilterType,
				ClientIdWebsite = activeAppUserInfo.ClientIdWebsite,
				CorpWebsiteAccountHierarchy = activeAppUserInfo.CorpWebsiteAccountHierarchy,
				WebsiteUrl = activeAppUserInfo.WebsiteUrl,
				WebsiteAccountHierarchy = activeAppUserInfo.WebsiteAccountHierarchy
			};

		/// <summary>
		/// Anything the service does not recognize falls back to AgentListings.
		/// </summary>
		/// <remarks>
		/// Deliberately conservative: an unrecognized value must not cause a carousel to be
		/// reconciled against the wrong feed. AgentListings is the safe reading because an agent
		/// with no listings of their own simply gets nothing activated.
		/// </remarks>
		private static string NormalizeListingSource(string listingSource)
			=> string.Equals(listingSource, ListingSource.BrokerListings, StringComparison.OrdinalIgnoreCase)
				? ListingSource.BrokerListings
				: ListingSource.AgentListings;

		private static IReadOnlyList<string> ParseContextAccounts(string contextAccounts)
			=> string.IsNullOrWhiteSpace(contextAccounts)
				? new List<string>()
				: contextAccounts
					.Split(',')
					.Select(accountHierarchy => accountHierarchy.Trim())
					.Where(accountHierarchy => !string.IsNullOrWhiteSpace(accountHierarchy))
					.ToList();
	}
}
