using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Entities.Common
{
	/// <summary>
	/// Helper function for <see cref="Slide">Slide</see> objects comparision and processing;
	/// It's used mostly in <see cref="MediaCarousel"> Media Carousel</see>'s handler's actions.
	/// </summary>
	public static class SlideComparer
	{

		/// <summary>
		/// Logical Intersection - Returns a list of IdListings that appear in both slide lists.
		/// </summary>
		/// <param name="slides1"></param>
		/// <param name="slides2"></param>
		public static List<string> GetCommonIdListings(List<Slide> slides1, List<Slide> slides2)
			=> slides1.Select(s => s.IdListing).Intersect(slides2.Select(s => s.IdListing)).ToList();

		/// <summary>
		/// Logical Set Intersection - Returns Slide objects from the first list whose IdListing values appear in both lists.
		/// </summary>
		/// <param name="slides1"></param>
		/// <param name="slides2"></param>
		public static List<Slide> GetCommonSlides(List<Slide> slides1, List<Slide> slides2)
		{
			var commonIds = GetCommonIdListings(slides1, slides2);

			return slides1.Where(s => commonIds.Contains(s.IdListing)).ToList();
		}

		/// <summary>
		/// Logical Difference - Returns a list of IdListings that appear in the first list but not in the second one.
		/// </summary>
		/// <param name="slides1"></param>
		/// <param name="slides2"></param>
		public static List<string> GetUniqueIdListings(List<Slide> slides1, List<Slide> slides2)
			=> slides1.Select(s => s.IdListing).Except(slides2.Select(s => s.IdListing)).ToList();

		/// <summary>
		/// Logical Set Differences - Returns Slide objects from the first list whose IdListing values do not appear in the second list.
		/// </summary>
		/// <param name="slides1"></param>
		/// <param name="slides2"></param>
		public static List<Slide> GetUniqueSlides(List<Slide> slides1, List<Slide> slides2)
		{
			var uniqueIds = GetUniqueIdListings(slides1, slides2);

			return slides1.Where(s => uniqueIds.Contains(s.IdListing)).ToList();
		}

		/// <summary>
		/// Elements Removal from Set - Returns a new list excluding the slides from the slideList whose IdListing appears in the provided list of IdListings.
		/// </summary>
		/// <param name="slides"></param>
		/// <param name="idListings"></param>
		public static List<Slide> RemoveSlidesByIdListings(List<Slide> slides, List<string> idListings)
			=> slides.Where(s => !idListings.Contains(s.IdListing)).ToList();

		/// <summary>
		/// Logical Union - Returns a slide list containing all the unique slides, with priority given to the first list in case of duplicates.
		/// </summary>
		/// <remarks>If you want IdSlide to be also unique, see <see cref="CombineListingSlidesWithUniqueIdSlides"/>.</remarks>
		/// First, all slides from the primary list are added - these take priority.
		/// Then, slides from the secondary list are added only if that IdListing does not already exist.
		/// The result is a list containing all unique slides, with priority given to the first list in case of duplicates.
		/// <param name="slides1"></param>
		/// <param name="slides2"></param>
		/// <returns></returns>
		public static List<Slide> CombineListingSlides(List<Slide> slides1, List<Slide> slides2)
		{
			// create a dictionary keyed by IdListing to ensure uniqueness
			var slideUnion = new Dictionary<string, Slide>();

			// add slides from the first list (primary => priority)
			foreach (var slide in slides1.Where(slide => !slideUnion.ContainsKey(slide.IdListing)))
			{
				slideUnion[slide.IdListing] = slide;
			}

			// add slides from the second list (only if IdListing not already in dictionary)
			foreach (var slide in slides2.Where(slide => !slideUnion.ContainsKey(slide.IdListing)))
			{
				slideUnion[slide.IdListing] = slide;
			}

			// return the combined list
			return slideUnion.Values.ToList();
		}

		/// <summary>
		/// Logical Union - Returns a slide list containing all the unique slides, with priority given to the first list in case of duplicates.
		/// </summary>
		/// <remarks>This is more complex function than <see cref="CombineListingSlides"/>.</remarks>
		/// The first list (primary) defines the baseline - its slides are always kept as-is.
		/// For the second list(secondary):
		/// - If its IdListing already exists, the slide is skipped.
		/// - Otherwise, it’s added, but:
		/// -- if its IdSlide already exists, the function increments it(+1, +2, etc.) until it finds a unique one.
		/// This guarantees no duplicates in either IdListing or IdSlide.
		/// <param name="slides1"></param>
		/// <param name="slides2"></param>
		/// <returns></returns>
		public static List<Slide> CombineListingSlidesWithUniqueIdSlides(List<Slide> slides1, List<Slide> slides2)
		{
			var combined = new List<Slide>();
			var existingIdListings = new HashSet<string>();
			var existingIdSlides = new HashSet<long>();

			// add all slides from the primary list
			foreach (var slide in slides1)
			{
				combined.Add(slide);
				existingIdListings.Add(slide.IdListing);
				existingIdSlides.Add(slide.IdSlide);
			}

			// add slides from the secondary list
			foreach (var slide in slides2)
			{
				// if IdListing already exists, skip (first list has priority)
				if (existingIdListings.Contains(slide.IdListing))
				{
					continue;
				}

				// ensure IdSlide is unique
				var newIdSlide = slide.IdSlide;
				while (existingIdSlides.Contains(newIdSlide))
				{
					newIdSlide++;
				}

				// clone slide with possibly updated IdSlide
				var newSlide = new Slide
				{
					IdSlide = newIdSlide,
					IdListing = slide.IdListing,
					Title = slide.Title,
					Active = slide.Active,
					ClickThroughLink = slide.ClickThroughLink,
					ImageUrl = slide.ImageUrl,
					VideoUrl = slide.VideoUrl,
					Type = slide.Type,
					OrderNo = slide.OrderNo,
					Location = slide.Location
				};

				combined.Add(newSlide);
				existingIdListings.Add(newSlide.IdListing);
				existingIdSlides.Add(newSlide.IdSlide);
			}

			return combined;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="slides"></param>
		/// <param name="idListing"></param>
		/// <returns></returns>
		public static bool ContainsIdListing(this List<Slide> slides, long idListing)
		{
			return slides.Any(i => i.IdSlide == idListing);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="slides"></param>
		/// <param name="idSlide"></param>
		/// <returns></returns>
		public static bool ContainsIdSlide(this List<Slide> slides, long idSlide)
		{
			return slides.Any(i => i.IdSlide == idSlide);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="slides"></param>
		/// <param name="idSlide"></param>
		/// <returns></returns>
		public static Slide GetSlideByIdSlide(this List<Slide> slides, long idSlide) 
			=> slides.FirstOrDefault(i => i.IdSlide == idSlide);

		/// <summary>
		/// 
		/// </summary>
		/// <remarks>
		/// !(Any(i.Type == slideType)) = All(i.Type != slideType)
		/// </remarks>
		/// <param name="slides"></param>
		/// <param name="slideType"></param>
		/// <returns></returns>
		public static bool ContainsNotSlideType(this List<Slide> slides, SlideType slideType) 
			=> slides.All(i => i.Type != slideType.ToString());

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
			=> slides.Any(i => i.Type == slideType.ToString());
	}
}
