using System;
using AutoMapper;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers
{
	public class ContactInfoToContactESInfoMapperProfile : Profile
	{
		public ContactInfoToContactESInfoMapperProfile()
		{
			CreateMap<ContactInfo, ContactESInfo>()
				.ForMember(dst => dst.Account,
					map => map.ResolveUsing(
							src => String.Format(@"{0}\{1}\{2}", src.IdAccountGroup, src.IdWebsite, src.IdAccount) + (string.IsNullOrEmpty(src.IdAgent) ? string.Empty : src.IdAgent)))
				.ForMember(dst => dst.IsActive,
					map => map.ResolveUsing(src => src.Active))
				.ForMember(dst => dst.IsSubscribedToEmails,
					map => map.ResolveUsing(src => src.SubscribedToEmails))
				.ForMember(dst => dst.Date,
					map => map.ResolveUsing(src => new DateContainerESInfo
					{
						DateCreated = src.DateCreated,
						LastActive = src.LastActive,
						Birthday = src.Birthday,
						Anniversary = src.Anniversary,
						PurchaseDate = src.PurchaseDate
					}))
				.ForMember(dst => dst.ExternalSyncEsInfo,
					map => map.ResolveUsing(src => new ExternalSyncESInfo { Google = "tbc", Outlook = "tbc" }))
				.ForMember(dst => dst.Lead,
					map => map.ResolveUsing(src => new LeadContainerESInfo { Flag = src.Flag }))
				.ForMember(dst => dst.Tags,
					map => map.ResolveUsing(src => src.ContactTags != null ? src.ContactTags.ConvertAll(item => item.Key) : null))
				.ForMember(dst => dst.ContactGroup,
					map => map.ResolveUsing(src => src.ContactGroupKey));

			CreateMap<ContactEmailInfo, EmailESInfo>()
				.ForMember(dst => dst.EmailAddress,
					map => map.ResolveUsing(src => src.Email))
				.ForMember(dst => dst.IsPrimary,
					map => map.ResolveUsing(src => src.Primary))
				.ForMember(dst => dst.IsVerified,
					map => map.ResolveUsing(src => src.Verified));

			CreateMap<ContactFamilyMemberInfo, FamilyMemberESInfo>()
				.ForMember(dst => dst.IdConvertedContact,
					map => map.ResolveUsing(src => src.IdContactConverted));

			CreateMap<ContactPhoneInfo, PhoneESInfo>()
				.ForMember(dst => dst.IsPrimary,
					map => map.ResolveUsing(src => src.Primary))
				.ForMember(dst => dst.IsVerified,
					map => map.ResolveUsing(src => src.Verified));

			CreateMap<ContactAddressInfo, AddressESInfo>();

			CreateMap<ContactListingInfo, AddressESInfo>();

			CreateMap<ContactPreferenceInfo, ResidentialBuyerESInfo>()
				.ForMember(dst => dst.Price,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinPriceResidential, Max = src.MaxPriceResidential
					}))
				.ForMember(dst => dst.Sqft,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinSqFtResidential, Max = src.MaxSqFtResidential
					}))
				.ForMember(dst => dst.Budget,
					map => map.ResolveUsing(src => src.ResidentialBudget));

			CreateMap<ContactPreferenceInfo, CommercialBuyerESInfo>()
				.ForMember(dst => dst.Price,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinPriceCommercial, Max = src.MaxPriceCommercial
					}))
				.ForMember(dst => dst.Sqft,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinSqFtCommercial, Max = src.MaxSqFtCommercial
					}))
				.ForMember(dst => dst.CeilingHeight,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinCeilingHeight, Max = src.MaxCeilingHeight
					}))
				.ForMember(dst => dst.CapRate,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinCapRate, Max = src.MaxCapRate
					}))
				.ForMember(dst => dst.PercentageOfOffice,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinPercentageOfOffice, Max = src.MaxPercentageOfOffice
					}))
				.ForMember(dst => dst.Budget,
					map => map.ResolveUsing(src => src.CommercialBudget)); ;

			CreateMap<SellerPreferenceInfo, SellerESInfo>()
				.ForMember(dst => dst.Price,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinPrice, Max = src.MaxPrice
					}));

			CreateMap<RenterPreferenceInfo, RenterESInfo>()
				.ForMember(dst => dst.Price,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinPrice, Max = src.MaxPrice
					}));

			CreateMap<LandlordPreferenceInfo, LandlordESInfo>()
				.ForMember(dst => dst.Price,
					map => map.ResolveUsing(src => new DecimalIntervalESInfo
					{
						Min = src.MinPrice, Max = src.MaxPrice
					}));
		}
	}
}
