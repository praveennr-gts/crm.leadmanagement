using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Common
{
	public static class SlideHelper
	{

		public static IEnumerable<Slide> MapListingFeedToListingSlidesAsync(IEnumerable<ListingES> listings)
		{
			// is this ok?
			if (!listings.Any())
			{
				return new List<Slide>();
			}

			var listingSlides = Mapper.Map<List<Slide>>(listings);

			foreach (var slide in listingSlides)
			{
				if (slide.IdSlide == 0)
				{
					slide.IdSlide = GetLastDigitsAsInt(slide.IdListing);
				}

				if (string.IsNullOrWhiteSpace(slide.Active))
				{
					slide.Active = "N";
				}

				if (string.IsNullOrWhiteSpace(slide.Type))
				{
					slide.Type = SlideType.listing.ToString();
				}
			}

			return listingSlides;
		}

		private static int GetLastDigitsAsInt(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
			{
				return -1;
			}

			var match = Regex.Match(input, @"(\d+)$");

			return match.Success && int.TryParse(match.Value, out var result)
				? result
				: -1;
		}
	}
}
