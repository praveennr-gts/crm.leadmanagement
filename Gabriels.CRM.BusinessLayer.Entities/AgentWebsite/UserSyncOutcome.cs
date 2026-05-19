using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// Outcome of a single-user listing-slides reconciliation pass.
	/// Returned by <see cref="IMediaCarouselBL.SyncListingSlidesAsync"/>.
	/// </summary>
	public class UserSyncOutcome
	{
		public int IdAppUser { get; set; }

		public bool IsAgent { get; set; }

		/// <summary>True when this user is opted-in to AutoActivate; controls whether new slides are added.</summary>
		public bool AutoActivateEnabled { get; set; }

		/// <summary>Listing slides actually deleted in this run. Populated for every user (deletes are not gated).</summary>
		public List<int> DeletedSlideIds { get; set; } = new List<int>();

		/// <summary>Listing slides actually added in this run. Populated only when AutoActivateEnabled is true.</summary>
		public List<int> AddedSlideIds { get; set; } = new List<int>();

		/// <summary>True if anything was deleted or added.</summary>
		public bool WasModified => DeletedSlideIds.Any() || AddedSlideIds.Any();
	}
}
