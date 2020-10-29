using AutoMapper;
using Castle.Core.Internal;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers
{
	public class ContactInfoToContactESInfoMapperProfile : Profile
	{
		public ContactInfoToContactESInfoMapperProfile()
		{
			CreateMap<ContactInfo, ContactESInfo>()
				.ForMember(dst => dst.Id,
					map => map.ResolveUsing(src => src.IdContact))
				.ForMember(dst => dst.IdAgent,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : null))
				.ForMember(dst => dst.Consultant,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Consultant) ? src.Consultant : null))
				.ForMember(dst => dst.Website,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Website) ? src.Website : null))
				.ForMember(dst => dst.OfficeLocation,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.OfficeLocation) ? src.OfficeLocation : null))
				.ForMember(dst => dst.Account,
					map => map.ResolveUsing(src => src.AccountHierarchy))
				.ForMember(dst => dst.IsSubscribedToEmails,
					map => map.ResolveUsing(src => src.SubscribedToEmails))
				.ForMember(dst => dst.UnsubscribedFrom,
					map => map.ResolveUsing(src =>
					{
						if (!string.IsNullOrEmpty(src.UnsubscribedFrom))
						{
							var emails = src.UnsubscribedFrom.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
							return emails.Any() ? emails : null;
						}
						return null;
					})).AfterMap((src, dest) => dest.UnsubscribedFrom = dest.UnsubscribedFrom.Any() ? dest.UnsubscribedFrom : null)
				.ForMember(dst => dst.Date,
					map => map.ResolveUsing(src => new DateContainerESInfo
					{
						DateCreated = src.DateCreated,
						DateAssigned = src.DateAssigned,
						LastActive = src.LastActive,
						Birthday = src.Birthday,
						Anniversary = src.Anniversary,
						PurchaseDate = src.PurchaseDate
					}))
				.ForMember(dst => dst.IdCompany,
					map => map.ResolveUsing(src => src.Company != null ? src.Company.IdCompany : null))
				.ForMember(dst => dst.Lead,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Flag) ? new LeadContainerESInfo { Flag = src.Flag } : null))
				.ForMember(dst => dst.Tags,
					map => map.ResolveUsing(src => !src.ContactTags.IsNullOrEmpty() ? src.ContactTags.ConvertAll(item => item.Key) : null))
				.ForMember(x => x.Preference, opt => opt.Ignore());

			CreateMap<ContactEmailInfo, EmailESInfo>()
				.ForMember(dst => dst.Email,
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
					map => map.ResolveUsing(src => src.MinPriceResidential.HasValue || src.MaxPriceResidential.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinPriceResidential,
						Max = src.MaxPriceResidential
					} : null))
				.ForMember(dst => dst.Sqft,
					map => map.ResolveUsing(src => src.MinSqFtResidential.HasValue || src.MaxSqFtResidential.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinSqFtResidential,
						Max = src.MaxSqFtResidential
					} : null))
				.ForMember(dst => dst.Budget,
					map => map.ResolveUsing(src => src.ResidentialBudget));

			CreateMap<ContactPreferenceInfo, CommercialBuyerESInfo>()
				.ForMember(dst => dst.Price,
					map => map.ResolveUsing(src => src.MinPriceCommercial.HasValue || src.MaxPriceCommercial.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinPriceCommercial,
						Max = src.MaxPriceCommercial
					} : null))
				.ForMember(dst => dst.Sqft,
					map => map.ResolveUsing(src => src.MinSqFtCommercial.HasValue || src.MaxSqFtCommercial.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinSqFtCommercial,
						Max = src.MaxSqFtCommercial
					} : null))
				.ForMember(dst => dst.CeilingHeight,
					map => map.ResolveUsing(src => src.MinCeilingHeight.HasValue || src.MaxCeilingHeight.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinCeilingHeight,
						Max = src.MaxCeilingHeight
					} : null))
				.ForMember(dst => dst.CapRate,
					map => map.ResolveUsing(src => src.MinCapRate.HasValue || src.MaxCapRate.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinCapRate,
						Max = src.MaxCapRate
					} : null))
				.ForMember(dst => dst.PercentageOfOffice,
					map => map.ResolveUsing(src => src.MinPercentageOfOffice.HasValue || src.MaxPercentageOfOffice.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinPercentageOfOffice,
						Max = src.MaxPercentageOfOffice
					} : null))
				.ForMember(dst => dst.Budget,
					map => map.ResolveUsing(src => src.CommercialBudget));

			CreateMap<BasePreferenceInfo, BasePreferenceESInfo>()
				.ForMember(dst => dst.Price, map => map.ResolveUsing(
					src => src.MinPrice.HasValue || src.MaxPrice.HasValue
						? new DecimalIntervalESInfo {Min = src.MinPrice, Max = src.MaxPrice}
						: null));

			CreateMap<SellerPreferenceInfo, SellerESInfo>()
				.ForMember(dst => dst.ListingPreference, map => map.ResolveUsing(
					src => src.ListingPreference ?? new System.Collections.Generic.List<BasePreferenceInfo>()));

			//TODO: Mihai - remove this obsolete mapping, after testing
			CreateMap<RenterPreferenceInfo, RenterESInfo>()
				.ForMember(dst => dst.Price, map => map.ResolveUsing(
					src => src.MinPrice.HasValue || src.MaxPrice.HasValue
						? new DecimalIntervalESInfo {Min = src.MinPrice, Max = src.MaxPrice}
						: null));

			//TODO: Mihai - remove this obsolete mapping, after testing
			CreateMap<LandlordPreferenceInfo, LandlordESInfo>()
				.ForMember(dst => dst.Price, map => map.ResolveUsing(
					src => src.MinPrice.HasValue || src.MaxPrice.HasValue
						? new DecimalIntervalESInfo {Min = src.MinPrice, Max = src.MaxPrice}
						: null));

			CreateMap<SecondaryOwnerInfo, SecondaryOwnerESInfo>()
				.ForMember(dst => dst.IdAgent,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : null));

			CreateMap<ExternalSyncInfo, ExternalSyncESInfo>();

						
		}
	}
}
