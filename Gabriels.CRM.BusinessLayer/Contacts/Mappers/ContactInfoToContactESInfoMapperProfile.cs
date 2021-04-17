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
					map => map.MapFrom((src, dest, result) => src.IdContact))
				.ForMember(dst => dst.IdAgent,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : null))
				.ForMember(dts => dts.AgentName,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.AgentName) ? src.AgentName : null))
				.ForMember(dst => dst.Consultant,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.Consultant) ? src.Consultant : null))
				.ForMember(dst => dst.Website,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.Website) ? src.Website : null))
				.ForMember(dst => dst.OfficeLocation,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.OfficeLocation) ? src.OfficeLocation : null))
				.ForMember(dst => dst.Account,
					map => map.MapFrom((src, dest, result) => src.AccountHierarchy))
				.ForMember(dst => dst.IsSubscribedToEmails,
					map => map.MapFrom((src, dest, result) => src.SubscribedToEmails))
				.ForMember(dst => dst.UnsubscribedFrom,
					map => map.MapFrom((src, dest, result) =>
					{
						if (!string.IsNullOrEmpty(src.UnsubscribedFrom))
						{
							var emails = src.UnsubscribedFrom.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
							return emails.Any() ? emails : null;
						}
						return null;
					})).AfterMap((src, dest) => dest.UnsubscribedFrom = dest.UnsubscribedFrom.Any() ? dest.UnsubscribedFrom : null)
				.ForMember(dst => dst.Date,
					map => map.MapFrom((src, dest, result) => new DateContainerESInfo
					{
						DateCreated = src.DateCreated,
						DateModified = src.DateModified,
						DateAssigned = src.DateAssigned,
						LastActive = src.LastActive,
						Birthday = src.Birthday,
						Anniversary = src.Anniversary,
						PurchaseDate = src.PurchaseDate
					}))
				.ForMember(dst => dst.IdCompany,
					map => map.MapFrom((src, dest, result) => src.Company != null ? src.Company.IdCompany : null))
				.ForMember(dst => dst.Lead,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.Flag) ? new LeadContainerESInfo { Flag = src.Flag } : null))
				.ForMember(dst => dst.Tags,
					map => map.MapFrom((src, dest, result) => !src.ContactTags.IsNullOrEmpty() ? src.ContactTags.ConvertAll(item => item.Key) : null))
				.ForMember(x => x.Preference, opt => opt.Ignore());

			CreateMap<ContactEmailInfo, EmailESInfo>()
				.ForMember(dst => dst.Email,
					map => map.MapFrom((src, dest, result) => src.Email))
				.ForMember(dst => dst.IsPrimary,
					map => map.MapFrom((src, dest, result) => src.Primary))
				.ForMember(dst => dst.IsVerified,
					map => map.MapFrom((src, dest, result) => src.Verified));

			CreateMap<ContactFamilyMemberInfo, FamilyMemberESInfo>()
				.ForMember(dst => dst.IdConvertedContact,
					map => map.MapFrom((src, dest, result) => src.IdContactConverted));

			CreateMap<ContactPhoneInfo, PhoneESInfo>()
				.ForMember(dst => dst.IsPrimary,
					map => map.MapFrom((src, dest, result) => src.Primary))
				.ForMember(dst => dst.IsVerified,
					map => map.MapFrom((src, dest, result) => src.Verified));

			CreateMap<ContactPreferenceInfo, ResidentialBuyerESInfo>()
				.ForMember(dst => dst.Price,
					map => map.MapFrom((src, dest, result) => src.MinPriceResidential.HasValue || src.MaxPriceResidential.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinPriceResidential,
						Max = src.MaxPriceResidential
					} : null))
				.ForMember(dst => dst.Sqft,
					map => map.MapFrom((src, dest, result) => src.MinSqFtResidential.HasValue || src.MaxSqFtResidential.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinSqFtResidential,
						Max = src.MaxSqFtResidential
					} : null))
				.ForMember(dst => dst.Budget,
					map => map.MapFrom((src, dest, result) => src.ResidentialBudget));

			CreateMap<ContactPreferenceInfo, CommercialBuyerESInfo>()
				.ForMember(dst => dst.Price,
					map => map.MapFrom((src, dest, result) => src.MinPriceCommercial.HasValue || src.MaxPriceCommercial.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinPriceCommercial,
						Max = src.MaxPriceCommercial
					} : null))
				.ForMember(dst => dst.Sqft,
					map => map.MapFrom((src, dest, result) => src.MinSqFtCommercial.HasValue || src.MaxSqFtCommercial.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinSqFtCommercial,
						Max = src.MaxSqFtCommercial
					} : null))
				.ForMember(dst => dst.CeilingHeight,
					map => map.MapFrom((src, dest, result) => src.MinCeilingHeight.HasValue || src.MaxCeilingHeight.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinCeilingHeight,
						Max = src.MaxCeilingHeight
					} : null))
				.ForMember(dst => dst.CapRate,
					map => map.MapFrom((src, dest, result) => src.MinCapRate.HasValue || src.MaxCapRate.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinCapRate,
						Max = src.MaxCapRate
					} : null))
				.ForMember(dst => dst.PercentageOfOffice,
					map => map.MapFrom((src, dest, result) => src.MinPercentageOfOffice.HasValue || src.MaxPercentageOfOffice.HasValue ? new DecimalIntervalESInfo
					{
						Min = src.MinPercentageOfOffice,
						Max = src.MaxPercentageOfOffice
					} : null))
				.ForMember(dst => dst.Budget,
					map => map.MapFrom((src, dest, result) => src.CommercialBudget));

			CreateMap<ListingPreferenceInfo, ListingPreferenceESInfo>()
				.ForMember(dst => dst.Price, map => map.MapFrom(
					src => src.MinPrice.HasValue || src.MaxPrice.HasValue
						? new DecimalIntervalESInfo {Min = src.MinPrice, Max = src.MaxPrice}
						: null));

			CreateMap<SellerPreferenceInfo, SellerESInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(
					src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceInfo>()));

			CreateMap<RenterPreferenceInfo, RenterESInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(
					src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceInfo>()))
				.ForMember(dst => dst.Budget, map => map.MapFrom(
					src => src.Budget));

			CreateMap<LandlordPreferenceInfo, LandlordESInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(
					src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceInfo>()));

			CreateMap<SecondaryOwnerInfo, SecondaryOwnerESInfo>()
				.ForMember(dst => dst.IdAgent,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : null));

								
		}
	}
}
