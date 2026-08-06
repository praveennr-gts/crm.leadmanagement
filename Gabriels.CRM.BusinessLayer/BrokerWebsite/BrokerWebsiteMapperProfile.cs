using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class BrokerWebsiteMapperProfile : Profile
	{
		public BrokerWebsiteMapperProfile()
		{
			CreateMap<AdminUserInfo, AdminUser>();
			CreateMap<BrokerDomainInfo, BrokerDomain>();
			CreateMap<WebsiteInfo, Website>();

			CreateMap<BrokerWebsiteSeoInfo, BrokerWebsiteSeo>()
				.ForMember(dst => dst.IdWebsite,
					map => map.MapFrom(src => src.IdWebsite))
				.ForMember(dst => dst.HomePagePageMetaTitle,
					map => map.MapFrom(src => src.HomePagePMT))
				.ForMember(dst => dst.HomePagePageMetaDescription,
					map => map.MapFrom(src => src.HomePagePMD))
				.ForMember(dst => dst.SearchResultsPagePageMetaTitle,
					map => map.MapFrom(src => src.SearchResultsPagePMT))
				.ForMember(dst => dst.SearchResultsPagePageMetaDescription,
					map => map.MapFrom(src => src.SearchResultsPagePMD))
				.ForMember(dst => dst.ListingDetailsPagePageMetaTitle,
					map => map.MapFrom(src => src.ListingDetailsPagePMT))
				.ForMember(dst => dst.ListingDetailsPagePageMetaDescription,
					map => map.MapFrom(src => src.ListingDetailsPagePMD))
				.ForMember(dst => dst.AgentResultsPagePageMetaTitle,
					map => map.MapFrom(src => src.AgentResultsPagePMT))
				.ForMember(dst => dst.AgentResultsPagePageMetaDescription,
					map => map.MapFrom(src => src.AgentResultsPagePMD))
				.ForMember(dst => dst.AgentProfilePagePageMetaTitle,
					map => map.MapFrom(src => src.AgentProfilePagePMT))
				.ForMember(dst => dst.AgentProfilePagePageMetaDescription,
					map => map.MapFrom(src => src.AgentProfilePagePMD))
				.ForMember(dst => dst.OfficeResultsPagePageMetaTitle,
					map => map.MapFrom(src => src.OfficeResultsPagePMT))
				.ForMember(dst => dst.OfficeResultsPagePageMetaDescription,
					map => map.MapFrom(src => src.OfficeResultsPagePMD))
				.ForMember(dst => dst.OfficeProfilePagePageMetaTitle,
					map => map.MapFrom(src => src.OfficeProfilePagePMT))
				.ForMember(dst => dst.OfficeProfilePagePageMetaDescription,
					map => map.MapFrom(src => src.OfficeProfilePagePMD));

			CreateMap<BrokerWebsiteSeo, BrokerWebsiteSeoInfo>()
				.ForMember(dst => dst.IdWebsite,
					map => map.MapFrom(src => src.IdWebsite))
				.ForMember(dst => dst.HomePagePMT,
					map => map.MapFrom(src => src.HomePagePageMetaTitle))
				.ForMember(dst => dst.HomePagePMD,
					map => map.MapFrom(src => src.HomePagePageMetaDescription))
				.ForMember(dst => dst.SearchResultsPagePMT,
					map => map.MapFrom(src => src.SearchResultsPagePageMetaTitle))
				.ForMember(dst => dst.SearchResultsPagePMD,
					map => map.MapFrom(src => src.SearchResultsPagePageMetaDescription))
				.ForMember(dst => dst.ListingDetailsPagePMT,
					map => map.MapFrom(src => src.ListingDetailsPagePageMetaTitle))
				.ForMember(dst => dst.ListingDetailsPagePMD,
					map => map.MapFrom(src => src.ListingDetailsPagePageMetaDescription))
				.ForMember(dst => dst.AgentResultsPagePMT,
					map => map.MapFrom(src => src.AgentResultsPagePageMetaTitle))
				.ForMember(dst => dst.AgentResultsPagePMD,
					map => map.MapFrom(src => src.AgentResultsPagePageMetaDescription))
				.ForMember(dst => dst.AgentProfilePagePMT,
					map => map.MapFrom(src => src.AgentProfilePagePageMetaTitle))
				.ForMember(dst => dst.AgentProfilePagePMD,
					map => map.MapFrom(src => src.AgentProfilePagePageMetaDescription))
				.ForMember(dst => dst.OfficeResultsPagePMT,
					map => map.MapFrom(src => src.OfficeResultsPagePageMetaTitle))
				.ForMember(dst => dst.OfficeResultsPagePMD,
					map => map.MapFrom(src => src.OfficeResultsPagePageMetaDescription))
				.ForMember(dst => dst.OfficeProfilePagePMT,
					map => map.MapFrom(src => src.OfficeProfilePagePageMetaTitle))
				.ForMember(dst => dst.OfficeProfilePagePMD,
					map => map.MapFrom(src => src.OfficeProfilePagePageMetaDescription));

			CreateMap<TrialPeriodInfo, TrialPeriod>();

			CreateMap<TemplateInfo, Template>()
				.ForMember(dest => dest.Colors, opt => opt.MapFrom(src =>
					new List<string> { src.PrimaryColor, src.SecondaryColor, src.TertiaryColor, src.AccentColor }))
				.ForMember(dest => dest.Fonts, opt => opt.MapFrom(src => new Fonts
				{
					PrimaryFont = src.PrimaryFont,
					SecondaryFont = src.SecondaryFont
				}))
				.ForMember(dst => dst.Updated,
					map => map.MapFrom(src => src.DateUpdated))
				.ForMember(dst => dst.Created,
					map => map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.Activated,
					map => map.MapFrom(src => src.DateActivated));

			CreateMap<Template, TemplateInfo>()
				.ForMember(dest => dest.PrimaryColor, opt => opt.MapFrom(src => src.Colors[0]))
				.ForMember(dest => dest.SecondaryColor, opt => opt.MapFrom(src => src.Colors[1]))
				.ForMember(dest => dest.TertiaryColor, opt => opt.MapFrom(src => src.Colors[2]))
				.ForMember(dest => dest.AccentColor, opt => opt.MapFrom(src => src.Colors[3]))
				.ForMember(dest => dest.PrimaryFont, opt => opt.MapFrom(src => src.Fonts.PrimaryFont))
				.ForMember(dest => dest.SecondaryFont, opt => opt.MapFrom(src => src.Fonts.SecondaryFont));

			CreateMap<StyleGuideInfo, StyleGuide>()
				.ForMember(dest => dest.Colors, opt => opt.MapFrom(src =>
					new List<string> { src.PrimaryColor, src.SecondaryColor, src.TertiaryColor, src.AccentColor }))
				.ForMember(dest => dest.Fonts, opt => opt.MapFrom(src => new Fonts
				{
					PrimaryFont = src.PrimaryFont,
					SecondaryFont = src.SecondaryFont
				}));

			CreateMap<StyleGuide, StyleGuideInfo>()
				.ForMember(dest => dest.PrimaryColor, opt => opt.MapFrom(src => src.Colors[0]))
				.ForMember(dest => dest.SecondaryColor, opt => opt.MapFrom(src => src.Colors[1]))
				.ForMember(dest => dest.TertiaryColor, opt => opt.MapFrom(src => src.Colors[2]))
				.ForMember(dest => dest.AccentColor, opt => opt.MapFrom(src => src.Colors[3]))
				.ForMember(dest => dest.PrimaryFont, opt => opt.MapFrom(src => src.Fonts.PrimaryFont))
				.ForMember(dest => dest.SecondaryFont, opt => opt.MapFrom(src => src.Fonts.SecondaryFont));

			CreateMap<MlsInfo, Mls>()
				.ForMember(dest => dest.IdMls, opt => opt.MapFrom(src => src.IdMls))
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.MLSName));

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
        }
	}
}
