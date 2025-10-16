using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	public class MediaCarousel
	{
		public DisplayOption DisplayOption { get; set; }

		public List<Slide> Slides { get; set; }

		public MediaCarousel()
		{
			DisplayOption = new DisplayOption();
			Slides = new List<Slide>();
		}

		public MediaCarousel(IEnumerable<Slide> slides) : this()
		{
			var slideList = slides.ToList();
			if (slideList.Any())
			{
				Slides.AddRange(slideList);
			}
		}

		public MediaCarousel(IEnumerable<Slide> slides, DisplayOption displayOption) : this(slides)
		{
			DisplayOption = displayOption;
		}
	}
}
