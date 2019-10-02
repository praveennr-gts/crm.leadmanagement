//using AutoMapper;
//using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
//using System.Linq;

//namespace Gabriels.CRM.ApplicationService.Models
//{
//	public class ListingsMapperProfile : Profile
//	{
//		public ListingsMapperProfile()
//		{
//			CreateMap<ListingES, Listing>()
//				.ForMember(dst => dst.Photos,
//					map => map.ResolveUsing(src =>
//					{
//						return string.Join("^", src.Photos.Select(p => p.Value));
//					}))
//				.ForMember(dst => dst.PhotosUrlEncoded,
//					map => map.ResolveUsing(src =>
//					{
//						return string.Join("^", src.PhotosUrlEncoded.Select(p => p.Value));
//					}));
//		}
//	}
//}