using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;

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
            CreateMap<EnterListingsAgentInfo, EnterListingsAgent>().ReverseMap();
            CreateMap<EnterListingsOpenHouseInfo, EnterListingsOpenHouse>().ReverseMap();
            CreateMap<EnterListingInfo, EnterListing>().ReverseMap();
        }
    }
}
