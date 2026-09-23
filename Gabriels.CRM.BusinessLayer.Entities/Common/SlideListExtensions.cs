using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Entities.Common
{
	/// <summary>
	/// Questions and set operations on a list of <see cref="Slide"/>s, keyed by IdListing unless
	/// the name says IdSlide.
	/// Replaces SlideComparer: same operations, as extension methods on the first list,
	/// so <c>a.CombineListingSlides(b)</c> reads the way the operation runs.
	/// For questions about one slide see <see cref="SlideExtensions"/>.
	/// </summary>
	public static class SlideListExtensions
	{
		// ---- membership ------------------------------------------------------

		public static bool ContainsIdSlide(this List<Slide> slides, int idSlide)
			=> slides.Any(slide => slide.IdSlide == idSlide);

		/// <summary>
		/// By listing id. (SlideComparer's version compared IdSlide to an int listing id - a copy-paste
		/// slip that could never match; this is what the name says.)
		/// </summary>
		public static bool ContainsIdListing(this List<Slide> slides, string idListing)
			=> slides.Any(slide => string.Equals(slide.IdListing, idListing, StringComparison.OrdinalIgnoreCase));

		public static Slide GetSlideByIdSlide(this List<Slide> slides, int idSlide)
			=> slides.FirstOrDefault(slide => slide.IdSlide == idSlide);

		/// <summary>
		/// 
		/// </summary>
		/// <remarks>
		/// !(All(i.Type != slideType)) = Any(i.Type == slideType)
		/// </remarks>
		/// <param name="slides"></param>
		/// <param name="slideType"></param>
		/// <returns></returns>
		public static bool ContainsSlideType(this List<Slide> slides, SlideType slideType)
			=> slides.Any(slide => slide.Type == slideType.ToString());

		// ---- set operations by IdListing ------------------------------------

		/// <summary>
		/// Logical Intersection - Returns a list of IdListings that appear in both slide lists.
		/// </summary>
		/// <param name="slides"></param>
		/// <param name="other"></param>
		public static List<string> CommonIdListings(this List<Slide> slides, List<Slide> other)
			=> slides.Select(slide => slide.IdListing).Intersect(other.Select(slide => slide.IdListing)).ToList();

		/// <summary>
		/// Logical Set Intersection - Returns Slide objects from the first list whose IdListing values appear in both lists.
		/// </summary>
		/// <param name="slides"></param>
		/// <param name="other"></param>
		public static List<Slide> CommonSlides(this List<Slide> slides, List<Slide> other)
		{
			var commonIds = slides.CommonIdListings(other);
			return slides.Where(slide => commonIds.Contains(slide.IdListing)).ToList();
		}

		/// <summary>
		/// Logical Difference - Returns a list of IdListings that appear in the first list but not in the second one.
		/// </summary>
		/// <param name="slides1"></param>
		/// <param name="slides2"></param>
		/// <param name="slides2"></param>
		public static List<string> UniqueIdListings(this List<Slide> slides, List<Slide> other)
			=> slides.Select(slide => slide.IdListing).Except(other.Select(slide => slide.IdListing)).ToList();

		/// <summary>
		/// Logical Set Differences - Returns Slide objects from the first list whose IdListing values do not appear in the second list.
		/// </summary>
		/// <param name="slides1"></param>
		/// <param name="slides2"></param>
		public static List<Slide> UniqueSlides(this List<Slide> slides, List<Slide> other)
		{
			var uniqueIds = slides.UniqueIdListings(other);
			return slides.Where(slide => uniqueIds.Contains(slide.IdListing)).ToList();
		}

		/// <summary>
		/// This list without the slides whose listing id is in the given set.
		/// </summary>
		public static List<Slide> WithoutIdListings(this List<Slide> slides, List<string> idListings)
			=> slides.Where(slide => !idListings.Contains(slide.IdListing)).ToList();

		/// <summary>
		/// Logical Union - Returns a slide list containing all the unique slides, with priority given to the first list in case of duplicates.
		/// </summary>
		/// <remarks>If you want IdSlide to be also unique, see <see cref="CombineListingSlidesWithUniqueIdSlides"/>.</remarks>
		/// First, all slides from the primary list are added - these take priority.
		/// Then, slides from the secondary list are added only if that IdListing does not already exist.
		/// The result is a list containing all unique slides, with priority given to the first list in case of duplicates.
		/// <param name="slides"></param>
		/// <param name="other"></param>
		/// <returns></returns>
		public static List<Slide> CombineListingSlides(this List<Slide> slides, List<Slide> other)
		{
			// create a dictionary keyed by IdListing to ensure uniqueness
			var union = new Dictionary<string, Slide>();

			// add slides from the first list (primary => priority)
			foreach (var slide in slides.Where(slide => !union.ContainsKey(slide.IdListing)))
			{
				union[slide.IdListing] = slide;
			}

			// add slides from the second list (only if IdListing not already in dictionary)
			foreach (var slide in other.Where(slide => !union.ContainsKey(slide.IdListing)))
			{
				union[slide.IdListing] = slide;
			}

			// return the combined list
			return union.Values.ToList();
		}

		/// <summary>
		/// Union, unique by listing id AND by IdSlide, this list taking priority.
		/// A slide from the other list whose IdSlide collides is cloned with the next free id.
		/// </summary>
		public static List<Slide> CombineListingSlidesWithUniqueIdSlides(this List<Slide> slides, List<Slide> other)
		{
			var combined = new List<Slide>();
			var idListings = new HashSet<string>();
			var idSlides = new HashSet<int>();

			foreach (var slide in slides)
			{
				combined.Add(slide);
				idListings.Add(slide.IdListing);
				idSlides.Add(slide.IdSlide);
			}

			foreach (var slide in other)
			{
				if (idListings.Contains(slide.IdListing))
				{
					continue;
				}

				var idSlide = slide.IdSlide;
				while (idSlides.Contains(idSlide))
				{
					idSlide++;
				}

				// SlideComparer's clone dropped SlideOrigin; it is carried over here.
				var clone = new Slide
				{
					IdSlide = idSlide,
					IdListing = slide.IdListing,
					Title = slide.Title,
					Active = slide.Active,
					ClickThroughLink = slide.ClickThroughLink,
					ImageUrl = slide.ImageUrl,
					VideoUrl = slide.VideoUrl,
					Type = slide.Type,
					OrderNo = slide.OrderNo,
					Location = slide.Location,
					SlideOrigin = slide.SlideOrigin
				};

				combined.Add(clone);
				idListings.Add(clone.IdListing);
				idSlides.Add(clone.IdSlide);
			}

			return combined;
		}
	}
}
