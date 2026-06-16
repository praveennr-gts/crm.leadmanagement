using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public class AgentWebsiteMapperProfile : Profile
    {
        public AgentWebsiteMapperProfile()
        {
            CreateMap<AgentWebsiteSeoInfo, AgentWebsiteSeo>()
                .ForMember(dst => dst.IdAppUser,
                    map => map.MapFrom(src => src.IdAppUser))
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
                .ForMember(dst => dst.AgentProfilePagePageMetaTitle,
                    map => map.MapFrom(src => src.AgentProfilePagePMT))
                .ForMember(dst => dst.AgentProfilePagePageMetaDescription,
                    map => map.MapFrom(src => src.AgentProfilePagePMD));

            CreateMap<AgentWebsiteSeo, AgentWebsiteSeoInfo>()
                .ForMember(dst => dst.IdAppUser,
                    map => map.MapFrom(src => src.IdAppUser))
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
                .ForMember(dst => dst.AgentProfilePagePMT,
                    map => map.MapFrom(src => src.AgentProfilePagePageMetaTitle))
                .ForMember(dst => dst.AgentProfilePagePMD,
                    map => map.MapFrom(src => src.AgentProfilePagePageMetaDescription));            
        }
    }
}
