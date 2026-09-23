using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Common
{
	/// <summary>
	/// Questions you can ask a single <see cref="Slide"/>. Pure functions of the slide - no data
	/// access, no business rules - so they live with the entity rather than in the business layer.
	/// For questions about a list of slides see <see cref="SlideListExtensions"/>.
	/// </summary>
	/// <remarks>
	/// Extension methods rather than properties on <see cref="Slide"/> on purpose: the slide is a DTO
	/// the handler serializes to the front end and AutoMapper builds from SlideInfo, and a computed
	/// property would show up in both places.
	/// </remarks>
	public static class SlideExtensions
	{
		/// <summary>
		/// True when the slide is not in the database. Picker and screen lists are built from the feed,
		/// and a listing that is not yet on the carousel carries a stand-in IdSlide derived from its
		/// listing id - a key for the UI to name it by, not a row.
		/// </summary>
		public static bool IsSynthetic(this Slide slide)
			=> slide.IdSlide <= 0
			   || slide.IdSlide == SlideHelper.GetIdSlideFromIdListing(slide.IdListing);

		/// <summary>
		/// True when the slide is on the carousel.
		/// Only active slides carry an OrderNo.
		/// </summary>
		public static bool IsActive(this Slide slide)
			=> string.Equals(slide.Active?.Trim(), SlideActiveFlag.Active, StringComparison.OrdinalIgnoreCase);

		public static bool IsListing(this Slide slide)
			=> slide.Type == SlideType.listing.ToString();

		public static bool IsNeighborhood(this Slide slide)
			=> slide.Type == SlideType.neighborhood.ToString();

		public static bool IsCustom(this Slide slide)
			=> slide.Type == SlideType.custom.ToString();
	}
}
