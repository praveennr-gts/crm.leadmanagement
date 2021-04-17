using System.Linq;
using AutoMapper;
using Gabriels.CRM.ApplicationService.Models;
using Gabriels.CRM.ApplicationService.Models.Listings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;

namespace Gabriels.CRM.ApplicationService.Mappers
{
	public class ListingsMapperProfile : Profile
	{
		public ListingsMapperProfile()
		{
			CreateMap<ListingES, Listing>()
				.ForMember(dst => dst.AgentDirectoryPhonePrimaries,
					map => map.MapFrom((src, dest, result) => src.ContactPhonePrimaries))
				.ForMember(dst => dst.AgentDirectoryPhoneSecondaries,
					map => map.MapFrom((src, dest, result) => src.ContactPhoneSecondaries))
				.ForMember(dst => dst.Photos,
					map => map.MapFrom((src, dest, result) => { return string.Join("^", src.Photos.Select(p => p.Value)); }))
				.ForMember(dst => dst.PhotosUrlEncoded,
					map => map.MapFrom((src, dest, result) =>
					{
						return string.Join("^", src.PhotosUrlEncoded.Select(p => p.Value));
					}))
				.ForMember(dst => dst.Price, map =>
					map.MapFrom((src, dest, result) => src.PriceUnformatted))
				.ForMember(dst => dst.RealEstateTaxAnnual, map =>
					map.MapFrom((src, dest, result) => src.RealEstateTaxAnnualUnformatted))
				.ForMember(dst => dst.RealEstateTaxMonthly, map =>
					map.MapFrom((src, dest, result) => src.RealEstateTaxMonthlyUnformatted));
		}
	}
}