using AutoMapper;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers
{
	public class ContactESInfoToContactInfoMapperProfile : Profile
	{
		public ContactESInfoToContactInfoMapperProfile()
		{
			CreateMap<ContactESInfo, ContactInfo>()
				.ForMember(dst => dst.Active,
					map => map.ResolveUsing(src => src.IsActive))
				.ForMember(dst => dst.SubscribedToEmails,
					map => map.ResolveUsing(src => src.IsSubscribedToEmails))
				.ForMember(dst => dst.DateCreated,
					map => map.ResolveUsing(src => src.Date.DateCreated))
				.ForMember(dst => dst.Birthday,
					map => map.ResolveUsing(src => src.Date.Birthday))
				.ForMember(dst => dst.Anniversary,
					map => map.ResolveUsing(src => src.Date.Anniversary))
				.ForMember(dst => dst.PurchaseDate,
					map => map.ResolveUsing(src => src.Date.PurchaseDate))
				//.ForMember(dst => dst.ExternalSyncEsInfo,
				//	map => map.ResolveUsing(src => new ExternalSyncESInfo { Google = "tbc", Outlook = "tbc" }))
				.ForMember(dst => dst.Flag,
					map => map.ResolveUsing(src => src.Lead));
				//.ForMember(dst => dst.Tags,
				//	map => map.ResolveUsing(src => src.ContactTags != null ? src.ContactTags.ConvertAll(item => item.Key) : null))
				//.ForMember(dst => dst.ContactGroup,
				//	map => map.ResolveUsing(src => src.ContactGroupKey));

			CreateMap<EmailESInfo, ContactEmailInfo>()
				.ForMember(dst => dst.Email,
					map => map.ResolveUsing(src => src.EmailAddress))
				.ForMember(dst => dst.Primary,
					map => map.ResolveUsing(src => src.IsPrimary))
				.ForMember(dst => dst.Verified,
					map => map.ResolveUsing(src => src.IsVerified));

			CreateMap<FamilyMemberESInfo, ContactFamilyMemberInfo>()
				.ForMember(dst => dst.IdContactConverted,
					map => map.ResolveUsing(src => src.IdConvertedContact));

			CreateMap<PhoneESInfo, ContactPhoneInfo>()
				.ForMember(dst => dst.Primary,
					map => map.ResolveUsing(src => src.IsPrimary))
				.ForMember(dst => dst.Verified,
					map => map.ResolveUsing(src => src.IsVerified));

			CreateMap<AddressESInfo, ContactAddressInfo>();

			CreateMap<AddressESInfo, ContactListingInfo>();

			CreateMap<ResidentialBuyerESInfo, ContactPreferenceInfo>()
				.ForMember(dst => dst.MinPriceResidential,
					map => map.ResolveUsing(src => src.Price.Min))
				.ForMember(dst => dst.MaxPriceResidential,
					map => map.ResolveUsing(src => src.Price.Max))
				.ForMember(dst => dst.MinSqFtResidential,
					map => map.ResolveUsing(src => src.Sqft.Min))
				.ForMember(dst => dst.MaxSqFtResidential,
					map => map.ResolveUsing(src => src.Sqft.Max))
				.ForMember(dst => dst.ResidentialBudget,
					map => map.ResolveUsing(src => src.Budget));

			CreateMap<CommercialBuyerESInfo, ContactPreferenceInfo>()
				.ForMember(dst => dst.MinPriceCommercial,
					map => map.ResolveUsing(src => src.Price.Min))
				.ForMember(dst => dst.MaxPriceCommercial,
					map => map.ResolveUsing(src => src.Price.Max))
				.ForMember(dst => dst.MinSqFtCommercial,
					map => map.ResolveUsing(src => src.Sqft.Min))
				.ForMember(dst => dst.MaxSqFtCommercial,
					map => map.ResolveUsing(src => src.Sqft.Max))
				.ForMember(dst => dst.MinCeilingHeight,
					map => map.ResolveUsing(src => src.CeilingHeight.Min))
				.ForMember(dst => dst.MaxCeilingHeight,
					map => map.ResolveUsing(src => src.CeilingHeight.Max))
				.ForMember(dst => dst.MinCapRate,
					map => map.ResolveUsing(src => src.CapRate.Min))
				.ForMember(dst => dst.MaxCapRate,
					map => map.ResolveUsing(src => src.CapRate.Max))
				.ForMember(dst => dst.MinPercentageOfOffice,
					map => map.ResolveUsing(src => src.PercentageOfOffice.Min))
				.ForMember(dst => dst.MaxPercentageOfOffice,
					map => map.ResolveUsing(src => src.PercentageOfOffice.Max))
				.ForMember(dst => dst.CommercialBudget,
					map => map.ResolveUsing(src => src.Budget));

			CreateMap<SellerESInfo, SellerPreferenceInfo>()
				.ForMember(dst => dst.MinPrice,
					map => map.ResolveUsing(src => src.Price.Min))
				.ForMember(dst => dst.MaxPrice,
					map => map.ResolveUsing(src => src.Price.Max));

			CreateMap<RenterESInfo, RenterPreferenceInfo>()
				.ForMember(dst => dst.MinPrice,
					map => map.ResolveUsing(src => src.Price.Min))
				.ForMember(dst => dst.MaxPrice,
					map => map.ResolveUsing(src => src.Price.Max));

			CreateMap<LandlordESInfo, LandlordPreferenceInfo>()
				.ForMember(dst => dst.MinPrice,
					map => map.ResolveUsing(src => src.Price.Min))
				.ForMember(dst => dst.MaxPrice,
					map => map.ResolveUsing(src => src.Price.Max));
		}
	}
}
