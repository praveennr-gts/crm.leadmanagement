using AutoMapper;
using Castle.Core.Internal;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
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
				.ForMember(dts => dts.AgentName,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.AgentName) ? src.AgentName : null))
				.ForMember(dst => dst.Consultant,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Consultant) ? src.Consultant : null))
				.ForMember(dst => dst.Website,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Website) ? src.Website : null))
				.ForMember(dst => dst.OfficeLocation,
					map => map.ResolveUsing(
						src => !string.IsNullOrEmpty(src.OfficeLocation) ? src.OfficeLocation : null))
				.ForMember(dst => dst.Account,
					map => map.ResolveUsing(src => src.AccountHierarchy))
				.ForMember(dst => dst.IsSubscribedToEmails,
					map => map.ResolveUsing(src => src.SubscribedToEmails))
				.ForMember(dst => dst.UnsubscribedFrom,
					map => map.ResolveUsing(src =>
					{
						if (!string.IsNullOrEmpty(src.UnsubscribedFrom))
						{
							var emails = src.UnsubscribedFrom.Split(new[] {','},
								StringSplitOptions.RemoveEmptyEntries);
							return emails.Any() ? emails : null;
						}

						return null;
					})).AfterMap((src, dest) =>
					dest.UnsubscribedFrom = dest.UnsubscribedFrom.Any() ? dest.UnsubscribedFrom : null)
				.ForMember(dst => dst.Date,
					map => map.ResolveUsing(src => new DateContainerESInfo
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
					map => map.ResolveUsing(src => src.Company?.IdCompany))
				.ForMember(dst => dst.Lead,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Flag) 
						? new LeadContainerESInfo
						{
							Flag = src.Flag,
							Name = src.LeadTypeName
						} : null))
				.ForMember(dst => dst.Tags,
					map => map.ResolveUsing(src =>
						!src.ContactTags.IsNullOrEmpty() ? src.ContactTags.ConvertAll(item => item.Key) : null))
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

			CreateMap<ListingPreferenceInfo, ListingPreferenceESInfo>()
				.ForMember(dst => dst.Price, map => map.ResolveUsing(
					src => src.MinPrice.HasValue || src.MaxPrice.HasValue
						? new DecimalIntervalESInfo {Min = src.MinPrice, Max = src.MaxPrice}
						: null));

			CreateMap<SellerPreferenceInfo, SellerESInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.ResolveUsing(
					src => src.ListingPreferences ?? new List<ListingPreferenceInfo>()));

			CreateMap<RenterPreferenceInfo, RenterESInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.ResolveUsing(
					src => src.ListingPreferences ?? new List<ListingPreferenceInfo>()))
				.ForMember(dst => dst.Budget, map => map.ResolveUsing(
					src => src.Budget));

			CreateMap<LandlordPreferenceInfo, LandlordESInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.ResolveUsing(
					src => src.ListingPreferences ?? new List<ListingPreferenceInfo>()));

			CreateMap<SecondaryOwnerInfo, SecondaryOwnerESInfo>()
				.ForMember(dst => dst.IdAgent,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : null));

								
		}
	}
}
