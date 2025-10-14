using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Gabriels.CRM.BusinessLayer.Entities.Common
{
	public static class SlideHelper
	{
		public static IEnumerable<Slide> ProcessListingSlidesFromFeed(IEnumerable<Slide> listingSlides)
		{
			var slides = listingSlides.ToList();
			foreach (var slide in slides)
			{
				if (slide.IdSlide == 0)
				{
					slide.IdSlide = GetLastDigitsAsInt(slide.IdListing);
				}

				slide.Active = "N";
				slide.Type = SlideType.listing.ToString();
			}

			return slides;
		}

		public static int GetLastDigitsAsInt(string input)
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
