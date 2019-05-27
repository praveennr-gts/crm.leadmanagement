using AutoMapper;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing;

namespace Gabriels.CRM.BusinessLayer.Listings.Mappers
{
	public class ListingESInfoToListingESMapperProfile : Profile
	{
		public ListingESInfoToListingESMapperProfile()
		{
			CreateMap<ListingESInfo, ListingES>()
				.ForMember(dst => dst.Account,
					map => map.ResolveUsing(src =>
					{
						var accountItems = !string.IsNullOrEmpty(src.Account) ? src.Account.Split('/') : new string[] { };
						var account = new BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common.Account();
						if (accountItems.Length > 2)
						{
							account.IdAccountGroup = accountItems[0];
							account.IdClient = accountItems[1];
							account.IdAccount = accountItems[2];
						}
						return account;
					})
				);
		}
	}
}
