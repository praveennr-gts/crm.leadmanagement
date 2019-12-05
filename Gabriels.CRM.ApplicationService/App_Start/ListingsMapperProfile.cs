using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using System.Collections.Generic;
using System.Linq;
using Listing = Gabriels.CRM.ApplicationService.Models.Listing;

namespace Gabriels.CRM.ApplicationService
{
	public class ListingsMapperProfile : Profile
	{
		public ListingsMapperProfile()
		{
			CreateMap<ListingES, Listing>()
				.ForMember(dst => dst.Photos,
					map => map.ResolveUsing(src =>
					{
						return string.Join("^", src.Photos.Select(p => p.Value));
					}))
				.ForMember(dst => dst.PhotosUrlEncoded,
					map => map.ResolveUsing(src =>
					{
						return string.Join("^", src.PhotosUrlEncoded.Select(p => p.Value));
					}));

			CreateMap<PocketListing, Listing>()
				.ForMember(dst => dst.ContactListingAgentInfo,
					map => map.ResolveUsing(src => new List<ListingAgent>()));
		}
	}
}