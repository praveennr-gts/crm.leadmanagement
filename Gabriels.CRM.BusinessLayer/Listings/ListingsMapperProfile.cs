using System;
using System.Globalization;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;


namespace Gabriels.CRM.BusinessLayer.Listings
{
    public class ListingsMapperProfile : Profile
    {
        public ListingsMapperProfile()
        {
            CreateMap<AccountSummaryInfo, BusinessLayer.Entities.Listings.AccountSummary>()
                .ForMember(dst => dst.NumberOfRentalInquiries, map => map.NullSubstitute(0))
                .ForMember(dst => dst.NumberOfSalesInquiries, map => map.NullSubstitute(0))
                .ForMember(dst => dst.NumberOfSavedRentalSearches, map => map.NullSubstitute(0))
                .ForMember(dst => dst.NumberOfSavedRentalListings, map => map.NullSubstitute(0))
                .ForMember(dst => dst.NumberOfSavedSalesListings, map => map.NullSubstitute(0))
                .ForMember(dst => dst.NumberOfSavedSalesSearches, map => map.NullSubstitute(0));

            
            CreateMap<MarketPulseDataInfo, BusinessLayer.Entities.Listings.MarketPulseData>()
                .ForMember(dst => dst.BuyerNeeds, map => map.MapFrom(src => Convert.ToString(src.BuyerNeeds ?? 0)))
                .ForMember(dst => dst.PocketListings, map => map.MapFrom(src => Convert.ToString(src.PocketListings ?? 0)))
                .ForMember(dst => dst.ComingSoon, map => map.MapFrom(src => Convert.ToString(src.ComingSoon ?? 0)))
                .ForMember(dst => dst.ActiveListings, map => map.MapFrom(src => Convert.ToString(src.ActiveListings ?? 0)))
                .ForMember(dst => dst.PendingSales, map => map.MapFrom(src => Convert.ToString(src.PendingSales ?? 0)))
                .ForMember(dst => dst.ClosedSales, map => map.MapFrom(src => Convert.ToString(src.ClosedSales ?? 0)))
                .ForMember(dst => dst.AverageTimeOnMarket, map => map.MapFrom(src => Convert.ToString(src.AverageTimeOnMarket ?? 0)))
                .ForMember(dst => dst.AverageSoldPrice, map => map.MapFrom(src => Convert.ToString(src.AverageSoldPrice ?? 0)));

        }

    }
}
