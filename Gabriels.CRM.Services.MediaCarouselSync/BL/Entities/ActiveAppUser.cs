using Gabriels.CRM.Common.Entities.Enums;
using System.Collections.Generic;

namespace Gabriels.CRM.Services.MediaCarouselSync.BL.Entities
{
	/// <summary>
	/// Business-layer view of one active agent or broker, built from a stored procedure row.
	/// </summary>
	public class ActiveAppUser
	{
		public int IdAppUser { get; set; }

		public int IdWebsite { get; set; }

		public bool IsAgent { get; set; }

		public bool AutoActivateEnabled { get; set; }

		public bool UseMediaInRandomOrder { get; set; }

		public string ListingSource { get; set; }

		public int ActiveSlidesCount { get; set; }

		public int ListingSlidesCount { get; set; }

		/// <summary>Parsed from the stored procedure's CSV cell.</summary>
		public IReadOnlyList<string> ContextAccountHierarchies { get; set; }

		public int IdAccountGroup { get; set; }

		/// <summary>NULL for brokers.</summary>
		public string IdAgent { get; set; }

		public int IdAppUserContext { get; set; }

		public ListingsQueryType ListingsQueryAccountFilterType { get; set; }

		public ListingsQueryType PrivateListingsQueryAccountFilterType { get; set; }

		public int ClientIdWebsite { get; set; }

		public string CorpWebsiteAccountHierarchy { get; set; }

		public string WebsiteUrl { get; set; }

		public string WebsiteAccountHierarchy { get; set; }
	}
}
