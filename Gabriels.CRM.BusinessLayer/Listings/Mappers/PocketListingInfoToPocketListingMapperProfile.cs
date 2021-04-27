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
				.ForMember(dst => dst.CommentsShort, map => map.ResolveUsing(src => string.Empty)) // we can cut something out from long?
				.ForMember(dst => dst.CommentsAlternative, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.AdvertiserName, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.IdMLS, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.LotSizeDisplay, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseDate, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseDate2, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.BuiltYear, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.UnitAptId, map => map.ResolveUsing(src => string.Empty))		
				
				.ForMember(dst => dst.VideoTour, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.VirtualTour, map => map.ResolveUsing(src => string.Empty))
				
				.ForMember(dst => dst.RecordType, map => map.ResolveUsing(src => "PocketListing"))
				.ForMember(dst => dst.IdAccount, map => map.ResolveUsing(src => src.IdAccount))
				.ForMember(dst => dst.IdAccountGroup, map => map.ResolveUsing(src => src.IdAccountGroup))
				.ForMember(dst => dst.Active, map => map.ResolveUsing(src => src.Active))
				.ForMember(dst => dst.IdActiveListing, map => map.ResolveUsing(src => src.IdActiveListing))
				.ForMember(dst => dst.SeoURL,
					map => map.ResolveUsing(src =>
					{
						var idActiveListing = src.IdActiveListing ?? string.Empty;
						if (idActiveListing != string.Empty)
						{
							return $"/ListingDetail/{src.IdActiveListing}";
						}
						return string.Empty;

					}))
				.ForMember(dst => dst.IdListing, map => map.ResolveUsing(src => src.IdPocketListing))
				.ForMember(dst => dst.AllowUpdate, map => map.ResolveUsing(src => src.AllowUpdate))
				.ForMember(dst => dst.Account, map => map.ResolveUsing(src => src.AccountHierarchy))
				.ForMember(dst => dst.AddrCity,	map =>	map.ResolveUsing(src => src.AddrCity ?? string.Empty))
				.ForMember(dst => dst.AddrCountry, map => map.ResolveUsing(src => src.AddrCountry ?? string.Empty))				
				.ForMember(dst => dst.AddrState, map => map.ResolveUsing(src => src.AddrState ?? string.Empty))
				.ForMember(dst => dst.AddrStateAbbr, map => map.ResolveUsing(src => src.AddrStateAbbr ?? string.Empty))
				.ForMember(dst => dst.AddrDisplay, map => map.ResolveUsing(src => src.AddrDisplay ?? string.Empty))
				.ForMember(dst => dst.Address, map => map.ResolveUsing(src => src.Address ?? string.Empty))
				.ForMember(dst => dst.AddrZip, map => map.ResolveUsing(src => src.AddrZip ?? string.Empty))
				.ForMember(dst => dst.ZipCode, map => map.ResolveUsing(src => src.AddrZip ?? string.Empty)) //same as above..
				.ForMember(dst => dst.AddressDisplay,
					map => map.ResolveUsing(src =>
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
					map => map.ResolveUsing(src =>
					{
						var title = src.Title ?? string.Empty;
						if (title == string.Empty && !String.IsNullOrEmpty(src.AddrDisplay))
						{
							title = src.AddrDisplay;
						}
						return title;

					}))
				.ForMember(dst => dst.AddressFormatted,
					map => map.ResolveUsing(src =>
					{
						var addr = src.Address ?? string.Empty;
						if (addr == string.Empty && !String.IsNullOrEmpty(src.AddrDisplay))
						{
							addr = src.AddrDisplay;
						}
						return addr.Replace("#", "");

					}))
				.ForMember(dst => dst.BathsFull, map => map.ResolveUsing(src => String.IsNullOrEmpty(src.BathsFull) || src.BathsFull == "-1" ? string.Empty : src.BathsFull))
				.ForMember(dst => dst.BathsPartial, map => map.ResolveUsing(src => src.BathsPartial?? string.Empty))
				.ForMember(dst => dst.BathsCombined, 
					map => map.ResolveUsing(src =>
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
				.ForMember(dst => dst.Bedroom, map => map.ResolveUsing(src => src.Bedroom ?? string.Empty))
				.ForMember(dst => dst.Category, map => map.ResolveUsing(src => src.Category ?? string.Empty))
				.ForMember(dst => dst.Channel, map => map.ResolveUsing(src => src.Channel ?? string.Empty))
				.ForMember(dst => dst.CommentsLong, map => map.ResolveUsing(src => src.CommentsLong ?? string.Empty))
				.ForMember(dst => dst.ContactEmail, map => map.ResolveUsing(src => src.ContactEmail ?? string.Empty))
				.ForMember(dst => dst.ContactName, map => map.ResolveUsing(src => src.ContactName ?? string.Empty))
				.ForMember(dst => dst.ContactPhone, map => map.ResolveUsing(src => src.ContactPhone ?? string.Empty))
				.ForMember(dst => dst.ExpirationDate, map => map.ResolveUsing(src => src.ExpirationDate ?? string.Empty)) // these are # of days
				.ForMember(dst => dst.Expired, map => map.ResolveUsing(src => src.Expired))
				.ForMember(dst => dst.DecodeLifeStyle, map => map.ResolveUsing(src => src.LifeStyle ?? string.Empty))
				.ForMember(dst => dst.DecodePropertyType, map => map.ResolveUsing(src => src.PropertyType ?? string.Empty))
				.ForMember(dst => dst.DataSourceType, map => map.ResolveUsing(src => src.DataSourceType ?? string.Empty))
				.ForMember(dst => dst.IdAgents, map => map.ResolveUsing(src => src.IdAgent ?? string.Empty))
				.ForMember(dst => dst.IdWeb, map => map.ResolveUsing(src => src.IdWeb ?? string.Empty))
				.ForMember(dst => dst.Neighborhood, map => map.ResolveUsing(src => src.AddrNeighborhood ?? string.Empty))
				.ForMember(dst => dst.AddrNeighborhood, map => map.ResolveUsing(src => src.AddrNeighborhood ?? string.Empty))
				.ForMember(dst => dst.SqFeetInteriorDisplay, map => map.ResolveUsing(src => src.SqFeetInterior ?? string.Empty))				
				.ForMember(dst => dst.Price, map => map.ResolveUsing(src =>
				{
					double price = 0;
					
					if (!String.IsNullOrEmpty(src.Price) &&	double.TryParse(src.Price, out price))
					{
						return string.Format("{0:C}", price);
					}
					return string.Empty;

				}))
				.ForMember(dst => dst.PriceUnformatted, map => map.ResolveUsing(src =>
				{
					double price = 0;

					if (!String.IsNullOrEmpty(src.Price) && double.TryParse(src.Price, out price))
					{
						return price;
					}
					return 0;

				}))
				.ForMember(dst => dst.PricePer, map => map.ResolveUsing(src => src.PricePer ?? string.Empty))
				.ForMember(dst => dst.PropertyThumbnail, map => map.ResolveUsing(src => src.PropertyThumbnail ?? string.Empty))
				.ForMember(dst => dst.PropertyThumbnailEncoded, map => map.ResolveUsing(src => !String.IsNullOrEmpty(src.PropertyThumbnail) ? HttpUtility.UrlEncode(src.PropertyThumbnail) : string.Empty ));

		}
	}
}

