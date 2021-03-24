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
					map => map.ResolveUsing(src => src.ContactPhonePrimaries))
				.ForMember(dst => dst.AgentDirectoryPhoneSecondaries,
					map => map.ResolveUsing(src => src.ContactPhoneSecondaries))
				.ForMember(dst => dst.Photos,
					map => map.ResolveUsing(src => { return string.Join("^", src.Photos.Select(p => p.Value)); }))
				.ForMember(dst => dst.PhotosUrlEncoded,
					map => map.ResolveUsing(src =>
					{
						return string.Join("^", src.PhotosUrlEncoded.Select(p => p.Value));
					}))
				.ForMember(dst => dst.Price, map =>
					map.ResolveUsing(src => src.PriceUnformatted))
				.ForMember(dst => dst.RealEstateTaxAnnual, map =>
					map.ResolveUsing(src => src.RealEstateTaxAnnualUnformatted))
				.ForMember(dst => dst.RealEstateTaxMonthly, map =>
					map.ResolveUsing(src => src.RealEstateTaxMonthlyUnformatted));

			CreateMap<BusinessLayer.Entities.Listings.PocketListing, Listing>()
				.ForMember(dst => dst.Photos,
					map => map.ResolveUsing(src => { return string.Join("^", src.Photos.Select(p => p.Value)); }))
				.ForMember(dst => dst.PhotosUrlEncoded,
					map => map.ResolveUsing(src =>
					{
						return string.Join("^", src.PhotosUrlEncoded.Select(p => p.Value));
					}))
				.ForMember(dst => dst.Price, map =>
					map.ResolveUsing(src => src.PriceUnformatted))
				.ForMember(dst => dst.RealEstateTaxAnnual, map =>
					map.ResolveUsing(src => src.RealEstateTaxAnnualUnformatted))
				.ForMember(dst => dst.RealEstateTaxMonthly, map =>
					map.ResolveUsing(src => src.RealEstateTaxMonthlyUnformatted));
				}
	}
}