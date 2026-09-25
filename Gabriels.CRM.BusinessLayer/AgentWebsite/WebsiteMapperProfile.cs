using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System;
using CustomContent = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.CustomContent;
using Press = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.Press;
using Testimonial = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.Testimonial;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class WebsiteMapperProfile : Profile
	{
		/// <summary>
		/// Registers the website's AutoMapper maps - mostly between the database entities (the *Info
		/// types) and the business entities - and the map from feed listings (ListingES) to listing
		/// slides, whose image comes from ListingFeedHelper.GetImageUrl.
		/// </summary>
		public WebsiteMapperProfile()
		{
			CreateMap<SlideInfo, Slide>().ReverseMap();
			CreateMap<SlideInfo, Slide>();
			CreateMap<HPImageCarouselSlides, Slide>()
				.ForMember(dst => dst.Active, map => map.MapFrom(
					src => src.Active ? SlideActiveFlag.Active : SlideActiveFlag.Inactive));

			CreateMap<ListingES, Slide>()
				.ForMember(dst => dst.IdListing, map => map.MapFrom(src => src.IdListing))
				.ForMember(dst => dst.ImageUrl, map => map.MapFrom(src => ListingFeedHelper.GetImageUrl(src)))
				.ForMember(dst => dst.Title, map => map.MapFrom(src =>
					(!string.IsNullOrWhiteSpace(src.AddrDisplay) ? src.AddrDisplay : src.Address) +
					(!string.IsNullOrWhiteSpace(src.AddrCity) ? $", {src.AddrCity}" : string.Empty) +
					(!string.IsNullOrWhiteSpace(src.AddrStateAbbr) ? $", {src.AddrStateAbbr}" : string.Empty)));

			CreateMap<TileInfo, Tile>().ReverseMap();
			CreateMap<TileInfo, Tile>();
			CreateMap<WidgetInfo, Widget>().ReverseMap();
			CreateMap<WidgetInfo, Widget>();

			CreateMap<DisplayOptionInfo, DisplayOption>().ReverseMap();
			CreateMap<DisplayOptionInfo, DisplayOption>();
			CreateMap<SectionInfo, Section>().ReverseMap();
			CreateMap<SectionInfo, Section>();

			CreateMap<Testimonial, TestimonialInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Name, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Title) ? src.Title.Trim() : string.Empty))
				.ForMember(dst => dst.DateCreated, map => map.MapFrom(src => src.DatePosted))
				.ForMember(dst => dst.Comment, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Text) ? src.Text.Trim() : string.Empty));
			CreateMap<TestimonialInfo, Testimonial>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Name))
				.ForMember(dst => dst.DatePosted, map => map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.Text, map => map.MapFrom(src => src.Comment));

			CreateMap<Press, PressInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Title) ? src.Title.Trim() : string.Empty))
				.ForMember(dst => dst.DateCreated, map => map.MapFrom(src => src.DatePosted))
				.ForMember(dst => dst.Description, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Text) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Source, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Source) ? src.Source.Trim() : string.Empty))
				.ForMember(dst => dst.Url, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Url) ? src.Url.Trim() : string.Empty))
				.ForMember(dst => dst.Image, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Image) ? src.Image.Trim() : string.Empty));
			CreateMap<PressInfo, Press>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Title))
				.ForMember(dst => dst.DatePosted, map => map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.Text, map => map.MapFrom(src => src.Description))
				.ForMember(dst => dst.Source, map => map.MapFrom(src => src.Source))
				.ForMember(dst => dst.Url, map => map.MapFrom(src => src.Url))
				.ForMember(dst => dst.Image, map => map.MapFrom(src => src.Image));

			CreateMap<CustomPage, CustomPageInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Title) ? src.Title.Trim() : string.Empty))
				.ForMember(dst => dst.Text, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Text) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Enabled, map => map.MapFrom(src => src.Enabled))
				.ForMember(dst => dst.LastUpdated, map => map.MapFrom(src => src.LastUpdated))
				.ForMember(dst => dst.PreviewUrl, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.PreviewUrl) ? src.PreviewUrl.Trim() : string.Empty))
				.ForMember(dst => dst.Uuid, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Uuid) ? src.Uuid.Trim() : string.Empty));
			CreateMap<CustomPageInfo, CustomPage>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Title) ? src.Title.Trim() : string.Empty))
				.ForMember(dst => dst.Text, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Text) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Enabled, map => map.MapFrom(src => src.Enabled))
				.ForMember(dst => dst.LastUpdated, map => map.MapFrom(src => src.LastUpdated))
				.ForMember(dst => dst.PreviewUrl, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.PreviewUrl) ? src.PreviewUrl.Trim() : string.Empty))
				.ForMember(dst => dst.Uuid, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Uuid) ? src.Uuid.Trim() : string.Empty));

			CreateMap<CustomContent, CustomContentInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Title) ? src.Title.Trim() : string.Empty))
				.ForMember(dst => dst.Text, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Text) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Enabled, map => map.MapFrom(src => src.Enabled))
				.ForMember(dst => dst.PreviewText, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.PreviewText) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Index, map => map.MapFrom(src => src.Index))
				.ForMember(dst => dst._Index, map => map.MapFrom(src => src._Index));
			CreateMap<CustomContentInfo, CustomContent>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Title) ? src.Title.Trim() : string.Empty))
				.ForMember(dst => dst.Text, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Text) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Enabled, map => map.MapFrom(src => src.Enabled))
				.ForMember(dst => dst.PreviewText, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.PreviewText) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Index, map => map.MapFrom(src => src.Index))
				.ForMember(dst => dst._Index, map => map.MapFrom(src => src._Index));

			CreateMap<ServiceArea, SubMenuLinks>()
				.ForMember(dst => dst.name, map => map.MapFrom(src => src.Location))
				.ForMember(dst => dst.locationName, map => map.MapFrom(src => src.Location))
				.ForMember(dst => dst.IdRegion, map => map.MapFrom(src => src.IdRegion))
				.ForMember(dst => dst.ServiceAreaNumber, map => map.MapFrom(src => src.Priority))
				.ForMember(dst => dst.editable, map => map.MapFrom(src => src.Priority == 0))
				.ForMember(dst => dst.pageuuid, map => map.MapFrom(src =>
					src.Priority != 0 ? Guid.NewGuid().ToString() : "no-guid"))
				.ForMember(dst => dst.type, map => map.MapFrom(src => src.Priority != 0 ? "location" : string.Empty))
				.ForMember(dst => dst.uuid, map => map.MapFrom(src =>
					src.Priority != 0 ? Guid.NewGuid().ToString() : "no-guid"))
				.ForMember(dst => dst.isSortable, map => map.MapFrom(src => src.Priority != 0))
				.ForMember(dst => dst.IsServiceArea, map => map.MapFrom(src => src.Priority != 0));
			CreateMap<SyncedToAffinityInfo, SyncedToAffinity>();

			CreateMap<LocationInfo, Location>();

			CreateMap<ColorCollectionInfo, ColorCollection>();
			CreateMap<ColorHeaderStyleInfo, ColorHeaderStyle>();
			CreateMap<ColorPresetInfo, ColorPreset>();

			CreateMap<VendorPage, VendorPageInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Title) ? src.Title.Trim() : string.Empty))
				.ForMember(dst => dst.Text, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Text) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Enabled, map => map.MapFrom(src => src.Enabled))
				.ForMember(dst => dst.LastUpdated, map => map.MapFrom(src => src.LastUpdated))
				.ForMember(dst => dst.PreviewImage, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.PreviewImage) ? src.PreviewImage.Trim() : string.Empty))
				.ForMember(dst => dst.Source, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Source) ? src.Source.Trim() : string.Empty));
			CreateMap<VendorPageInfo, VendorPage>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Title, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Title) ? src.Title.Trim() : string.Empty))
				.ForMember(dst => dst.Text, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Text) ? src.Text.Trim() : string.Empty))
				.ForMember(dst => dst.Enabled, map => map.MapFrom(src => src.Enabled))
				.ForMember(dst => dst.LastUpdated, map => map.MapFrom(src => src.LastUpdated))
				.ForMember(dst => dst.PreviewImage, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.PreviewImage) ? src.PreviewImage.Trim() : string.Empty))
				.ForMember(dst => dst.Source, map => map.MapFrom(src =>
					!string.IsNullOrWhiteSpace(src.Source) ? src.Source.Trim() : string.Empty));
			CreateMap<VendorPageSourceInfo, VendorPageSource>();

            CreateMap<AgentDomainInfo, AgentDomain>();            
        }
	}
}
