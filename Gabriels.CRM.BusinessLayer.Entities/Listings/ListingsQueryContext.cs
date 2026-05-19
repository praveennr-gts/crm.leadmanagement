using Gabriels.CRM.Common.Entities.Enums;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	/// <summary>
	/// Carries the user/context inputs required by listings filtering queries.
	/// Decouples the listings BL from the full <see cref="Account.ApplicationUser"/> graph
	/// so the same code path can serve UI calls (built from the logged-in user)
	/// and service/batch calls (built from a stored procedure row, e.g., the Media Carousel
	/// sync service).
	/// </summary>
	public class ListingsQueryContext
	{
		// From ApplicationUser itself
		public bool IsAgent { get; set; }

		public string WebsiteAccountHierarchy { get; set; }

		public ListingsQueryType ListingsQueryAccountFilterType { get; set; }

		public ListingsQueryType PrivateListingsQueryAccountFilterType { get; set; }

		// From ApplicationUser.Website
		public int ClientIdWebsite { get; set; }

		public string CorpWebsiteAccountHierarchy { get; set; }

		public string WebsiteUrl { get; set; }

		// From ApplicationUser.CurrentContext
		public int IdAppUserContext { get; set; }

		public int IdAccountGroup { get; set; }

		/// <summary>
		/// String per <see cref="Authorization.Context.IdAgent"/>. Null for brokers.
		/// </summary>
		public string IdAgent { get; set; }

		/// <summary>
		/// Flattened list of AccountHierarchy values from the user's ContextAccounts.
		/// We only carry the hierarchies because that's the only field
		/// <see cref="Listings.ListingsBL.GetFilteredListingsAsync"/> reads from them.
		/// </summary>
		public IEnumerable<string> ContextAccountHierarchies { get; set; }
	}
}
