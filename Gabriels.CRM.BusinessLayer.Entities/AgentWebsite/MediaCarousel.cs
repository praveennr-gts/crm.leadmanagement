using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	public class MediaCarousel
	{
		public bool UseMediaInRandomOrder { get; set; }

		public bool AutoUpdateListings { get; set; }

		public bool AutoActivate { get; set; }

		public DisplayOption DisplayOption { get; set; }

		public List<Slide> Slides { get; set; }

		public MediaCarousel()
		{
			UseMediaInRandomOrder = false;
			AutoUpdateListings = true;
			AutoActivate = true;
			DisplayOption = new DisplayOption();
			Slides = new List<Slide>();
		}

		public MediaCarousel(IList<Slide> slides) : this()
		{
			if (slides.Any())
			{
				Slides.AddRange(slides);
			}
		}

		public MediaCarousel(IList<Slide> slides, DisplayOption displayOption) : this(slides)
		{
			DisplayOption = displayOption;
		}
	}
}
