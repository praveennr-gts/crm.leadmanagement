using AutoMapper;
using Gabriels.CRM.BusinessLayer.TimeZone;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.Mappers
{
	public class PocketListingToPocketListingInfoMapperProfile : Profile
	{
		public PocketListingToPocketListingInfoMapperProfile()
		{
			CreateMap<PocketListing, PocketListingInfo>()
				.ForMember(dst => dst.IdPocketListing, map => map.MapFrom(src => src.IdListing))
				.ForMember(dst => dst.AddrCity, map => map.MapFrom(src => src.AddrCity))
				.ForMember(dst => dst.AddrCountry, map => map.MapFrom(src => src.AddrCountry))
				.ForMember(dst => dst.AddrCounty, map => map.MapFrom(src => src.AddrCounty))
				.ForMember(dst => dst.AddrState, map => map.MapFrom(src => src.AddrState))
				.ForMember(dst => dst.AddrStateAbbr, map => map.MapFrom(src => src.AddrStateAbbr))
				.ForMember(dst => dst.AddrDisplay, map => map.MapFrom(src => src.AddrDisplay))
				.ForMember(dst => dst.Address, map => map.MapFrom(src => src.Address))
				.ForMember(dst => dst.AddrZip, map => map.MapFrom(src => src.AddrZip))
				.ForMember(dst => dst.Title, map => map.MapFrom(
					(src, dest, result) =>
					{
						var title = src.Title ?? string.Empty;
						if (title == string.Empty && !String.IsNullOrEmpty(src.AddrDisplay))
						{
							title = src.AddrDisplay;
						}
						return title;
					}))
				
				.ForMember(dst => dst.BathsFull, map => map.MapFrom(src => src.BathsFull))
				.ForMember(dst => dst.BathsPartial, map => map.MapFrom(src => src.BathsPartial))
				.ForMember(dst => dst.Bedroom, map => map.MapFrom(src => src.Bedroom))
				.ForMember(dst => dst.Category, map => map.MapFrom(src => src.Category))
				.ForMember(dst => dst.Channel, map => map.MapFrom(src => src.Channel))
				.ForMember(dst => dst.CommentsLong, map => map.MapFrom(src => src.CommentsLong))
				.ForMember(dst => dst.ContactEmail, map => map.MapFrom(src => src.ContactEmail))
				.ForMember(dst => dst.ContactName, map => map.MapFrom(src => src.ContactName))
				.ForMember(dst => dst.ContactPhone, map => map.MapFrom(src => src.ContactPhone))
				.ForMember(dst => dst.ExpirationDate, map => map.MapFrom(src => src.ExpirationDate)) // these are # of days
				.ForMember(dst => dst.LifeStyle, map => map.MapFrom(src => src.DecodeLifeStyle))
				.ForMember(dst => dst.PropertyType, map => map.MapFrom(src => src.DecodePropertyType))
				.ForMember(dst => dst.DataSourceType, map => map.MapFrom(src => src.DataSourceType))
				.ForMember(dst => dst.IdWeb, map => map.MapFrom(src => src.IdWeb))
				.ForMember(dst => dst.AddrNeighborhood, map => map.MapFrom(src => src.AddrNeighborhood))
				.ForMember(dst => dst.AddrNeighborhoodPrimary, map => map.MapFrom(src => src.AddrNeighborhoodPrimary))
				.ForMember(dst => dst.SqFeetInterior, map => map.MapFrom(src => src.SqFeetInteriorDisplay))
				.ForMember(dst => dst.Price, map => map.MapFrom(src => src.PriceUnformatted))
				.ForMember(dst => dst.PricePer, map => map.MapFrom(src => src.PricePer))
				.ForMember(dst => dst.PropertyThumbnail, map => map.MapFrom(src => src.PropertyThumbnail))
				.ForMember(dst => dst.CommentsLong, map => map.MapFrom(src => src.CommentsLong))
				.ForMember(dst => dst.CommentsAlternative, map => map.MapFrom(src => src.CommentsAlternative))
				.ForMember(dst => dst.AdvertiserName, map => map.MapFrom(src => src.AdvertiserName))
				.ForMember(dst => dst.LotSize, map => map.MapFrom(src => src.LotSizeDisplay))
				.ForMember(dst => dst.OpenHouseDate, map => map.MapFrom(src => src.OpenHouseDate))
				.ForMember(dst => dst.OpenHouseDate2, map => map.MapFrom(src => src.OpenHouseDate2))
				.ForMember(dst => dst.UnitAptId, map => map.MapFrom(src => src.UnitAptId));
		}
	}
}


