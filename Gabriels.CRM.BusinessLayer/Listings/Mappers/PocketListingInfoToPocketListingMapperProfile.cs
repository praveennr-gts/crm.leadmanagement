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
	public class PocketListingInfoToPocketListingMapperProfile : Profile
	{
		public PocketListingInfoToPocketListingMapperProfile()
		{
			CreateMap<PocketListingInfo, PocketListing>()
				.ForMember(dst => dst.CommentsShort, map => map.MapFrom(
					(src, dest, result) =>
					{
						// 	truncate at the end of the word
						string tempComments = src.CommentsLong;
						int maxlength = 200;
						if (tempComments == null || tempComments.Length < maxlength || tempComments.IndexOf(" ", maxlength) == -1)
						{
							return tempComments;
						}
						return tempComments.Substring(0, tempComments.IndexOf(" ", maxlength));
					})) 
				.ForMember(dst => dst.CommentsAlternative, map => map.MapFrom(src => src.CommentsAlternative ?? string.Empty))
				.ForMember(dst => dst.CommentsAlternativeShort, map => map.MapFrom(
					(src, dest, result) =>
					{
						// 	truncate at the end of the word
						string tempComments = src.CommentsAlternative;
						int maxlength = 200;
						if (tempComments == null || tempComments.Length < maxlength || tempComments.IndexOf(" ", maxlength) == -1)
						{
							return tempComments;
						}
						return tempComments.Substring(0, tempComments.IndexOf(" ", maxlength));
					}))
				.ForMember(dst => dst.AdvertiserName, map => map.MapFrom(src => src.AdvertiserName ?? string.Empty))
				.ForMember(dst => dst.IdMLS, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.LotSizeDisplay, map => map.MapFrom(src => src.LotSize ?? string.Empty))
				.ForMember(dst => dst.OpenHouseDate, map => map.MapFrom(src => src.OpenHouseDate ?? string.Empty))
				.ForMember(dst => dst.OpenHouseDate2, map => map.MapFrom(src => src.OpenHouseDate2 ?? string.Empty))
				.ForMember(dst => dst.BuiltYear, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.UnitAptId, map => map.MapFrom(src => src.UnitAptId ?? string.Empty))		
				
				.ForMember(dst => dst.VideoTour, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.VirtualTour, map => map.MapFrom(src => string.Empty))
				
				.ForMember(dst => dst.RecordType, map => map.MapFrom(src => "PocketListing"))
				.ForMember(dst => dst.IdAccount, map => map.MapFrom(src => src.IdAccount))
				.ForMember(dst => dst.IdAccountGroup, map => map.MapFrom(src => src.IdAccountGroup))
				.ForMember(dst => dst.Active, map => map.MapFrom(src => src.Active))
				.ForMember(dst => dst.IdActiveListing, map => map.MapFrom(src => src.IdActiveListing))
				.ForMember(dst => dst.SeoURL,
					map => map.MapFrom(
						(src, dest, result) =>
						{
							var idActiveListing = src.IdActiveListing ?? string.Empty;
							if (idActiveListing != string.Empty)
							{
								return $"/ListingDetail/{src.IdActiveListing}";
							}
							return string.Empty;

						}))
				.ForMember(dst => dst.IdListing, map => map.MapFrom(src => src.IdPocketListing))
				.ForMember(dst => dst.AllowUpdate, map => map.MapFrom(src => src.AllowUpdate))
				.ForMember(dst => dst.Account, map => map.MapFrom(src => src.AccountHierarchy))
				.ForMember(dst => dst.AddrCity,	map =>	map.MapFrom(src => src.AddrCity ?? string.Empty))
				.ForMember(dst => dst.AddrCountry, map => map.MapFrom(src => src.AddrCountry ?? string.Empty))				
				.ForMember(dst => dst.AddrState, map => map.MapFrom(src => src.AddrState ?? string.Empty))
				.ForMember(dst => dst.AddrStateAbbr, map => map.MapFrom(src => src.AddrStateAbbr ?? string.Empty))
				.ForMember(dst => dst.AddrDisplay, map => map.MapFrom(src => src.AddrDisplay ?? string.Empty))
				.ForMember(dst => dst.Address, map => map.MapFrom(src => src.Address ?? string.Empty))
				.ForMember(dst => dst.AddrZip, map => map.MapFrom(src => src.AddrZip ?? string.Empty))
				.ForMember(dst => dst.ZipCode, map => map.MapFrom(src => src.AddrZip ?? string.Empty)) //same as above..
				.ForMember(dst => dst.AddressDisplay,
					map => map.MapFrom(
						(src, dest, result) =>
						{
							var addr = src.Address ?? string.Empty;
							if (addr == string.Empty && !String.IsNullOrEmpty(src.AddrDisplay))
							{
								addr = src.AddrDisplay;
							}
							var addrCity = src.AddrCity ?? string.Empty;
							var addrState = src.AddrState ?? string.Empty;
							var addrZip = src.AddrZip ?? string.Empty;
							var addrCountry = src.AddrCountry ?? string.Empty;

							var parts = new List<string> { addr, addrCity, addrState, addrZip, addrCountry };

							return string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct().ToArray());

						}))
				.ForMember(dst => dst.Title,
					map => map.MapFrom(
						(src, dest, result) =>
						{
							var title = src.Title ?? string.Empty;
							if (title == string.Empty && !String.IsNullOrEmpty(src.AddrDisplay))
							{
								title = src.AddrDisplay;
							}
							return title;

						}))
				.ForMember(dst => dst.AddressFormatted,
					map => map.MapFrom(
						(src, dest, result) =>
						{
							var addr = src.Address ?? string.Empty;
							if (addr == string.Empty && !String.IsNullOrEmpty(src.AddrDisplay))
							{
								addr = src.AddrDisplay;
							}
							return addr.Replace("#", "");

						}))
				.ForMember(dst => dst.BathsFull, map => map.MapFrom(src => String.IsNullOrEmpty(src.BathsFull) || src.BathsFull == "-1" ? string.Empty : src.BathsFull))
				.ForMember(dst => dst.BathsPartial, map => map.MapFrom(src => src.BathsPartial?? string.Empty))
				.ForMember(dst => dst.BathsCombined, 
					map => map.MapFrom(
						(src, dest, result) =>
						{
							string bf = "0";
							string bp = ".0";

							if (!String.IsNullOrEmpty(src.BathsFull) && src.BathsFull != "-1")
							{
								bf = src.BathsFull;
							}
							Int16 value;
							if (!String.IsNullOrEmpty(src.BathsPartial) && Int16.TryParse(src.BathsPartial, out value))
							{
								if (value > 0) bp = ".5";
							}
							return bf + bp;
						}))
				.ForMember(dst => dst.Bedroom, map => map.MapFrom(src => src.Bedroom ?? string.Empty))
				.ForMember(dst => dst.Category, map => map.MapFrom(src => src.Category ?? string.Empty))
				.ForMember(dst => dst.Channel, map => map.MapFrom(src => src.Channel ?? string.Empty))
				.ForMember(dst => dst.CommentsLong, map => map.MapFrom(src => src.CommentsLong ?? string.Empty))
				.ForMember(dst => dst.ContactEmail, map => map.MapFrom(src => src.ContactEmail ?? string.Empty))
				.ForMember(dst => dst.ContactName, map => map.MapFrom(src => src.ContactName ?? string.Empty))
				.ForMember(dst => dst.ContactPhone, map => map.MapFrom(src => src.ContactPhone ?? string.Empty))
			    .ForMember(dst => dst.ExpirationDate, map => map.MapFrom(src => src.ExpirationDate ?? string.Empty)) // these are # of days
				.ForMember(dst => dst.Expired, map => map.MapFrom(src => src.Expired))
				.ForMember(dst => dst.DecodeLifeStyle, map => map.MapFrom(src => src.LifeStyle ?? string.Empty))
				.ForMember(dst => dst.DecodePropertyType, map => map.MapFrom(src => src.PropertyType ?? string.Empty))
				.ForMember(dst => dst.DataSourceType, map => map.MapFrom(src => src.DataSourceType ?? string.Empty))
				.ForMember(dst => dst.IdAgents, map => map.MapFrom(src => src.IdAgent ?? string.Empty))
				.ForMember(dst => dst.IdWeb, map => map.MapFrom(src => src.IdWeb ?? string.Empty))
				.ForMember(dst => dst.Neighborhood, map => map.MapFrom(src => src.AddrNeighborhood ?? string.Empty))
				.ForMember(dst => dst.AddrNeighborhood, map => map.MapFrom(src => src.AddrNeighborhood ?? string.Empty))
				.ForMember(dst => dst.SqFeetInteriorDisplay, map => map.MapFrom(src => src.SqFeetInterior ?? string.Empty))				
				.ForMember(dst => dst.Price, map => map.MapFrom(
					(src, dest, result) =>
					{
						double price = 0;
						
						if (!String.IsNullOrEmpty(src.Price) &&	double.TryParse(src.Price, out price))
						{
							return string.Format("{0:C}", price);
						}
						return string.Empty;

					}))
				.ForMember(dst => dst.PriceUnformatted, map => map.MapFrom(
					(src, dest, result) =>
					{
						double price = 0;

						if (!String.IsNullOrEmpty(src.Price) && double.TryParse(src.Price, out price))
						{
							return price;
						}
						return 0;

					}))
				.ForMember(dst => dst.PricePer, map => map.MapFrom(src => src.PricePer ?? string.Empty))
				.ForMember(dst => dst.PropertyThumbnail, map => map.MapFrom(src => src.PropertyThumbnail ?? string.Empty))
				.ForMember(dst => dst.PropertyThumbnailEncoded, map => map.MapFrom(src => !String.IsNullOrEmpty(src.PropertyThumbnail) ? HttpUtility.UrlEncode(src.PropertyThumbnail) : string.Empty ));

		}
	}
}

