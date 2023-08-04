using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool
{
	public class PremiumAgentWebsite
    {
        public bool IsLive { get; set; }

        public bool IsSimplified { get; set; } = true;
        
        public string DomainName { get; set; }
        
        public bool UseSecure { get; set; }
        
        public bool UseMediaInRandomOrder { get; set; }
        
        public bool AutoUpdateListings { get; set; }
        
        public HPImageCarouselSlides[] slides { get; set; }
        
        public CustomPages[] pages { get; set; }
        
        public Testimonials[] testimonials { get; set; }
        
        public PressReleases[] pressReleases { get; set; }
        
        public ContentFormat[] ContentFormat { get; set; }
        
        public NavigationLinks[] links { get; set; }
        
        public PropertyWidgets[] propertyWidgets { get; set; }
        
        public CustomContent[] htmlContainers { get; set; }
        
        public CustomTiles[] tiles { get; set; }
        
        public Fonts fonts { get; set; }
        
        public Agent agentProfile { get; set; }
    }

    public class HPImageCarousels
    {
        public bool UseMediaInRandomOrder { get; set; }

        public bool AutoUpdateListings { get; set; }
        
        public HPImageCarouselSlides[] slides { get; set; }
    }

    public class HPImageCarouselSlides
    {
        public Guid UniqueId { get; set; }

        public string Title { get; set; }
        
        public string ImageUrl { get; set; }
        
        public string ClickThroughLink { get; set; }
        
        public string VideoUrl { get; set; }
        
        public bool Active { get; set; }
        
        public string IdListing { get; set; }
        
        public bool IsNeighborhood { get; set; }
    }

    public class CustomPages
    {
        public string PageTitle { get; set; }
       
        public string Url { get; set; }
        public string HtmlContent { get; set; }
        
        public Guid UniqueId { get; set; }
        
        public bool Active { get; set; } = true;

    }

    public class Testimonials
    {
        public string Name { get; set; }
        
        public DateTime DatePublished { get; set; }
        
        public string Content { get; set; }
    }

    public class PressReleases
    {
        public string Name { get; set; }
        
        public string Title { get; set; }
        
        public string ImageThumbnail { get; set; }
        
        public string Source { get; set; }
        
        public DateTime DatePublished { get; set; }
        
        public string ArticleUrl { get; set; }
      
        public string Content { get; set; }
    }

    public class ContentFormat
    {
        public string ContentType { get; set; }
        
        public bool Active { get; set; }
        
        public string ContentLocation { get; set; }
    }

    public class NavigationLinks
    {
        //public int Id { get; set; }

        //public int IdParent { get; set; }
        
        //public Guid IdUniqueParent { get; set; }
        
        //public Guid UniqueId { get; set; }

        public string name { get; set; }

        public string url { get; set; }

        public string seopath { get; set; }

        public string type { get; set; }

        public Guid uuid { get; set; }

        //public int Order { get; set; }
        
        //public bool OpenInNewWindow { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool editable { get; set; }

        //public bool IsCustomPage { get; set; }
        
        //public bool IsParent { get; set; }

        public SubMenuLinks[] childs { get; set; } = Array.Empty<SubMenuLinks>();

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool isSortable { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string locationName { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string location { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public decimal IdRegion { get; set; }

        public bool IsServiceArea { get; set; }
        
        public int ServiceAreaNumber { get; set; }

        public bool openInNewWindow { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int pageId { get; set; }
	}

    public class SubMenuLinks
    {
	    public string name { get; set; }

	    public string url { get; set; }

	    public string seopath { get; set; }

        public string type { get; set; }

	    public Guid uuid { get; set; }

	    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool editable { get; set; }

        public SubMenuLinks[] childs { get; set; } = Array.Empty<SubMenuLinks>();

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool isSortable { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string locationName { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string location { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public decimal IdRegion { get; set; }

        public bool IsServiceArea { get; set; }

        public int ServiceAreaNumber { get; set; }

        public bool openInNewWindow { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public int pageId { get; set; }

		public SubMenuLinks()
        {
        }

		public SubMenuLinks(SubMenuLinks subMenuLinks)
		{
			name = subMenuLinks.name;
			url = subMenuLinks.url;
			seopath = subMenuLinks.seopath;
			type = subMenuLinks.type;
			uuid = subMenuLinks.uuid;
			
			editable = subMenuLinks.editable;
			childs = subMenuLinks.childs;
			isSortable = subMenuLinks.isSortable;
			locationName = subMenuLinks.locationName;
			location = subMenuLinks.location;

			IdRegion = subMenuLinks.IdRegion;
			IsServiceArea = subMenuLinks.IsServiceArea;
			ServiceAreaNumber = subMenuLinks.ServiceAreaNumber;

			openInNewWindow = subMenuLinks.openInNewWindow;
			pageId = subMenuLinks.pageId;
		}
    }

    public class PropertyWidgets
    {
	    public string Type { get; set; }
        
        public string Title { get; set; }
        
        public int Rows { get; set; }
    }

    public class CustomContent
    {
        public string Key { get; set; }
        
        public string HtmlContent { get; set; }
    }

    public class CustomTiles
    {
        public string Name { get; set; }
        
        public string ClickThroughLink { get; set; }
        
        public string ImageUrl { get; set; }
    }

    public class Fonts
    {
        public string PrimaryFont { get; set; }
        
        public string SecondaryFont { get; set; }
        
        public string[] FontOptions { get; set; } = new string[0];
    }
}
