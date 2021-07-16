using System.Linq;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Listing = Gabriels.CRM.ApplicationService.Models.Listings.Listing;

namespace Gabriels.CRM.ApplicationService.Mappers
{
	public class ListingsMapperProfile : Profile
	{
		public ListingsMapperProfile()
		{
			CreateMap<ListingES, Listing>()
				.ForMember(dst => dst.AgentDirectoryPhonePrimaries, map => map.MapFrom(src => src.ContactPhonePrimaries))
				.ForMember(dst => dst.AgentDirectoryPhoneSecondaries, map => map.MapFrom(src => src.ContactPhoneSecondaries))
				.ForMember(dst => dst.Photos, map => map.MapFrom((src, dest, result) => { return string.Join("^", src.Photos.Select(p => p.Value)); }))
				.ForMember(dst => dst.PhotosUrlEncoded, map => map.MapFrom(
					(src, dest, result) =>
					{
						return string.Join("^", src.PhotosUrlEncoded.Select(p => p.Value));
					}))
				.ForMember(dst => dst.Price, map => map.MapFrom(src => src.PriceUnformatted))
				.ForMember(dst => dst.RealEstateTaxAnnual, map => map.MapFrom(src => src.RealEstateTaxAnnualUnformatted))
				.ForMember(dst => dst.RealEstateTaxMonthly, map => map.MapFrom(src => src.RealEstateTaxMonthlyUnformatted));

			CreateMap<BusinessLayer.Entities.Listings.PocketListing, Listing>()
				.ForMember(dst => dst.Photos,
					map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.PhotosUrlEncoded,
					map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.Price, map =>
					map.MapFrom(src => src.PriceUnformatted))
				.ForMember(dst => dst.RealEstateTaxAnnual, map =>
					map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.DateAdded, map =>
					map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.RealEstateTaxMonthly, map =>
					map.MapFrom(src => string.Empty));
		}
	}
}