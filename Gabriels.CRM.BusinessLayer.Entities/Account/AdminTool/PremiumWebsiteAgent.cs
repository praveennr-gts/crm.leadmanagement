using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool
{
	public class PremiumAgentWebsite
    {
        public bool IsLive { get; set; }

        public bool IsSimplified { get; set; } = true;
        
        public string DomainName { get; set; }
        
        public bool UseSecure { get; set; }

		[DefaultValue("false")]
		public bool UseMediaInRandomOrder { get; set; }

		[DefaultValue("false")]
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

        public Dictionary<string, string> dynamicStyles { get; set; }
	}

    public class HPImageCarousels
    {
        public bool UseMediaInRandomOrder { get; set; }

        public bool AutoUpdateListings { get; set; }
        
        public HPImageCarouselSlides[] slides { get; set; }
    }

    public class HPImageCarouselSlides
	{
		[JsonIgnore]
		public Guid UniqueId { get; set; }

        public string Title { get; set; }
        
        public string ImageUrl { get; set; }
        
        public string ClickThroughLink { get; set; }
        
        public string VideoUrl { get; set; }

        [DefaultValue("true")]
		public bool Active { get; set; }
        
        public string IdListing { get; set; }

        [DefaultValue("false")]
        public bool IsNeighborhood { get; set; }
    }

    public class CustomPages
    {
        public string PageTitle { get; set; }
       
        public string Url { get; set; }
        
        public string HtmlContent { get; set; }

		[JsonIgnore]
		public Guid UniqueId { get; set; }

        public Guid uuid { get; set; }

        [JsonIgnore]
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
    }

    public class NavigationLinks
    {
	    //[SwaggerSchema(ReadOnly = true)]
	    //[JsonIgnore]
	    //public int Id { get; set; }

	    //[SwaggerSchema(ReadOnly = true)]
	    //[JsonIgnore]
	    //public int IdParent { get; set; }

	    //[SwaggerSchema(ReadOnly = true)]
	    //[JsonIgnore]
	    //public Guid IdUniqueParent { get; set; }

	    //[SwaggerSchema(ReadOnly = true)]
	    //[JsonIgnore]
	    //public Guid UniqueId { get; set; }

	    public string name { get; set; }

	    public string url { get; set; }

	    public string seopath { get; set; }

	    public string type { get; set; }

	    public Guid uuid { get; set; }

	    //[SwaggerSchema(ReadOnly = true)]
	    //[JsonIgnore]
	    //public int Order { get; set; }

	    //[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public bool openInNewWindow { get; set; }

	    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public bool editable { get; set; }

	    //[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public Guid pageuuid { get; set; }

	    //[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public bool IsCustomPage { get; set; }

	    //[SwaggerSchema(ReadOnly = true)]
	    //[JsonIgnore]
	    //public bool IsParent { get; set; }

	    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public bool isSortable { get; set; }

	    public SubMenuLinks[] childs { get; set; } = Array.Empty<SubMenuLinks>();



	    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public string locationName { get; set; }

	    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public string location { get; set; }

	    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public decimal IdRegion { get; set; }

	    //[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public bool IsServiceArea { get; set; }

	    //[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public int ServiceAreaNumber { get; set; }

	    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	    public int pageId { get; set; }

	    [JsonIgnore] 
	    public List<NavigationLinks> linkChilds { get; set; } = new List<NavigationLinks>();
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

        public Guid pageuuid { get; set; }

        //[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool IsCustomPage { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool isSortable { get; set; }

		//[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public SubMenuLinks[] childs { get; set; } = Array.Empty<SubMenuLinks>();



		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string locationName { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string location { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public decimal IdRegion { get; set; }

		//[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public bool IsServiceArea { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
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
			pageuuid = subMenuLinks.pageuuid;
			IsCustomPage=subMenuLinks.IsCustomPage;
			isSortable = subMenuLinks.isSortable;
			childs = subMenuLinks.childs;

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

		[JsonProperty(Required = Required.Always)]
		public string Title { get; set; }

		public int Rows { get; set; }

		public string SortOrder { get; set; }

		public string DisplayListings { get; set; }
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

		[JsonProperty(Required = Required.DisallowNull)]
		public string[] FontOptions { get; set; } = new string[0];
    }

    public class PawResponse
    {
	    public int IdWebsite { get; set; }
	    public string IdAgentWebsite { get; set; }
	    public bool Status { get; set; }
    }
}
