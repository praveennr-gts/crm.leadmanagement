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
				.ForMember(dst => dst.IdPocketListing, map => map.ResolveUsing(src => src.IdListing))
				.ForMember(dst => dst.AddrCity, map => map.ResolveUsing(src => src.AddrCity))
				.ForMember(dst => dst.AddrCountry, map => map.ResolveUsing(src => src.AddrCountry))
				.ForMember(dst => dst.AddrCounty, map => map.ResolveUsing(src => src.AddrCounty))
				.ForMember(dst => dst.AddrState, map => map.ResolveUsing(src => src.AddrState))
				.ForMember(dst => dst.AddrStateAbbr, map => map.ResolveUsing(src => src.AddrStateAbbr))
				.ForMember(dst => dst.AddrDisplay, map => map.ResolveUsing(src => src.AddrDisplay))
				.ForMember(dst => dst.Address, map => map.ResolveUsing(src => src.Address))
				.ForMember(dst => dst.AddrZip, map => map.ResolveUsing(src => src.AddrZip))
				.ForMember(dst => dst.Title,
					map => map.ResolveUsing(src =>
					{
						var title = src.Title ?? string.Empty;
						if (title == string.Empty && !String.IsNullOrEmpty(src.AddrDisplay))
						{
							title = src.AddrDisplay;
						}
						return title;
					}))
				
				.ForMember(dst => dst.BathsFull, map => map.ResolveUsing(src => src.BathsFull))
				.ForMember(dst => dst.BathsPartial, map => map.ResolveUsing(src => src.BathsPartial))
				.ForMember(dst => dst.Bedroom, map => map.ResolveUsing(src => src.Bedroom))
				.ForMember(dst => dst.Category, map => map.ResolveUsing(src => src.Category))
				.ForMember(dst => dst.Channel, map => map.ResolveUsing(src => src.Channel))
				.ForMember(dst => dst.CommentsLong, map => map.ResolveUsing(src => src.CommentsLong))
				.ForMember(dst => dst.ContactEmail, map => map.ResolveUsing(src => src.ContactEmail))
				.ForMember(dst => dst.ContactName, map => map.ResolveUsing(src => src.ContactName))
				.ForMember(dst => dst.ContactPhone, map => map.ResolveUsing(src => src.ContactPhone))
				.ForMember(dst => dst.ExpirationDate, map => map.ResolveUsing(src => src.ExpirationDate)) // these are # of days
				.ForMember(dst => dst.LifeStyle, map => map.ResolveUsing(src => src.DecodeLifeStyle))
				.ForMember(dst => dst.PropertyType, map => map.ResolveUsing(src => src.DecodePropertyType))
				.ForMember(dst => dst.DataSourceType, map => map.ResolveUsing(src => src.DataSourceType))
				.ForMember(dst => dst.IdWeb, map => map.ResolveUsing(src => src.IdWeb))
				.ForMember(dst => dst.AddrNeighborhood, map => map.ResolveUsing(src => src.AddrNeighborhood))
				.ForMember(dst => dst.AddrNeighborhoodPrimary, map => map.ResolveUsing(src => src.AddrNeighborhoodPrimary))
				.ForMember(dst => dst.SqFeetInterior, map => map.ResolveUsing(src => src.SqFeetInteriorDisplay))
				.ForMember(dst => dst.Price, map => map.ResolveUsing(src => src.PriceUnformatted))
				.ForMember(dst => dst.PricePer, map => map.ResolveUsing(src => src.PricePer))
				.ForMember(dst => dst.PropertyThumbnail, map => map.ResolveUsing(src => src.PropertyThumbnail));

		}
	}
}


