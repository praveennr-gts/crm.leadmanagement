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
				.ForMember(dst => dst.LifeStyle, map => map.MapFrom(src => src.DecodeLifeStyle))
				.ForMember(dst => dst.PropertyType, map => map.MapFrom(src => src.DecodePropertyType))
				.ForMember(dst => dst.SqFeetInterior, map => map.MapFrom(src => src.SqFeetInteriorDisplay))
				.ForMember(dst => dst.LotSize, map => map.MapFrom(src => src.LotSizeDisplay));
		}
	}
}


