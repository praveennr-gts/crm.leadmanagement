using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.EnterListings
{
    public class EnterListingsMapperProfile : Profile
    {
        public EnterListingsMapperProfile()
        {
            CreateMap<ListingTypeInfo, ListingType>()
                .ForMember(dst => dst.IdListingType, map => map.MapFrom(src => src.Code))
                .ForMember(dst => dst.Name, map => map.MapFrom(src => src.Title));
            CreateMap<ListingStatusInfo, ListingStatus>()
                .ForMember(dst => dst.IdListingStatus, map => map.MapFrom(src => src.Code))
                .ForMember(dst => dst.Name, map => map.MapFrom(src => src.Title));
            CreateMap<ListingPropertyTypeInfo, ListingPropertyType>()
                .ForMember(dst => dst.IdPropertyType, map => map.MapFrom(src => src.Code))
                .ForMember(dst => dst.Name, map => map.MapFrom(src => src.Title));
            CreateMap<FinancialTimePeriodInfo, FinancialTimePeriod>();
            CreateMap<OpenhouseTimeInfo, OpenhouseTime>();
            CreateMap<OpenhouseTypeInfo, OpenhouseType>();
            CreateMap<PhoneTypeInfo, PhoneType>();
            CreateMap<LanguageInfo, Language>();
            CreateMap<EnterListingsAgentInfo, EnterListingsAgent>().ReverseMap()
                 .ForMember(dst => dst.IdNo, map => map.MapFrom(src => src.IdAgentsNo));
            CreateMap<EnterListingsAgentInfo, EnterListingsAgent>()
            .ForMember(dst => dst.IdAgentsNo, map => map.MapFrom(src => src.IdNo));
            CreateMap<EnterListingsOpenHouseInfo, EnterListingsOpenHouse>().ReverseMap()
                .ForMember(dst => dst.IdNo, map => map.MapFrom(src => src.IdOpenhousesNo));
            CreateMap<EnterListingsOpenHouseInfo, EnterListingsOpenHouse>()
                .ForMember(dst => dst.IdOpenhousesNo, map => map.MapFrom(src => src.IdNo));
            CreateMap<EnterListingInfo, EnterListing>().ReverseMap();
            CreateMap<EnterListingInfo, EnterListing>()
            .ForMember(dst => dst.AddressDisplay, map => map.MapFrom(src => src.AddrDisplay));
            CreateMap<AmenitiesCategoryInfo, AmenitiesCategory>()
                .ForMember(dst => dst.IdAmenitiesCategory, map => map.MapFrom(src => src.IdType))
                .ForMember(dst => dst.AmenitiesCategoryName, map => map.MapFrom(src => src.Title));
            CreateMap<AmenitiesInfo, Amenities>()
                .ForMember(dst => dst.IdAmenitiesCategory, map => map.MapFrom(src => src.IdType))
                .ForMember(dst => dst.AmenitiesName, map => map.MapFrom(src => src.Title)).ReverseMap();
            CreateMap<TypeMultimediaInfo, EnterListingsMultimedia>().ReverseMap();
            CreateMap<RepresentationInfo, Representation>()
                .ForMember(dst => dst.IdRepresentation, map => map.MapFrom(src => src.IdRep));
            CreateMap<RecentlyEnteredLocationInfo, RecentlyEnteredLocation>();
            CreateMap<EnterListingQuickSearchInfo, EnterListing>()
                .ForMember(dst => dst.PropertyThumbnailEncoded, map => map.MapFrom(src => src.Path))
                .ForMember(dst => dst.AddressDisplay, map => map.MapFrom(src => src.AddrDisplay));
        }
    }
}
