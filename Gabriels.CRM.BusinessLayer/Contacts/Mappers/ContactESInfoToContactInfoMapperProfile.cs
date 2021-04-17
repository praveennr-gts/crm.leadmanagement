using AutoMapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers
{
	public class ContactESInfoToContactInfoMapperProfile : Profile
	{
		public ContactESInfoToContactInfoMapperProfile()
		{
			CreateMap<ContactESInfo, ContactInfo>()
				.ForMember(dst => dst.IdContact,
					map => map.MapFrom((src, dest, result) => src.Id))
				.ForMember(dst => dst.IdAgent,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.SubscribedToEmails,
					map => map.MapFrom((src, dest, result) => src.IsSubscribedToEmails))
				.ForMember(dst => dst.DateCreated,
					map => map.MapFrom((src, dest, result) => src.Date?.DateCreated))
				.ForMember(dst => dst.DateModified,
					map => map.MapFrom((src, dest, result) => src.Date?.DateModified))
				.ForMember(dst => dst.DateAssigned,
					map => map.MapFrom((src, dest, result) => src.Date?.DateAssigned))
				.ForMember(dst => dst.LastActive,
					map => map.MapFrom((src, dest, result) => src.Date?.LastActive))
				.ForMember(dst => dst.Birthday,
					map => map.MapFrom((src, dest, result) => src.Date?.Birthday))
				.ForMember(dst => dst.Anniversary,
					map => map.MapFrom((src, dest, result) => src.Date?.Anniversary))
				.ForMember(dst => dst.PurchaseDate,
					map => map.MapFrom((src, dest, result) => src.Date?.PurchaseDate))
				.ForMember(dst => dst.Company, map => map.MapFrom((src, dest, result) =>
					src.IdCompany.HasValue && src.IdCompany > 0
						? new ContactCompanyInfo {IdCompany = src.IdCompany}
						: null))
				.ForMember(dst => dst.Flag,
					map => map.MapFrom((src, dest, result) => src.Lead?.Flag))
				.ForMember(x => x.Preference, opt => opt.Ignore())
				.ForMember(dst => dst.SharedIdAppUsers, map => map.MapFrom((src, dest, result) =>
					HelperMethods.ConvertFromIntListToIntValueInfoList(src.SharedIdAppUsers)));

			CreateMap<EmailESInfo, ContactEmailInfo>()
				.ForMember(dst => dst.Email,
					map => map.MapFrom((src, dest, result) => src.Email))
				.ForMember(dst => dst.Primary,
					map => map.MapFrom((src, dest, result) => src.IsPrimary))
				.ForMember(dst => dst.Verified,
					map => map.MapFrom((src, dest, result) => src.IsVerified));

			CreateMap<FamilyMemberESInfo, ContactFamilyMemberInfo>()
				.ForMember(dst => dst.IdContactConverted,
					map => map.MapFrom((src, dest, result) => src.IdConvertedContact));

			CreateMap<PhoneESInfo, ContactPhoneInfo>()
				.ForMember(dst => dst.Primary,
					map => map.MapFrom((src, dest, result) => src.IsPrimary))
				.ForMember(dst => dst.Verified,
					map => map.MapFrom((src, dest, result) => src.IsVerified));

			CreateMap<AddressESInfo, ContactAddressInfo>().ReverseMap();					   
			CreateMap<AddressESInfo, ContactListingInfo>().ReverseMap();

			CreateMap<ResidentialBuyerESInfo, ContactPreferenceInfo>()
				.ForMember(dst => dst.MinPriceResidential,
					map => map.MapFrom((src, dest, result) => src.Price?.Min))
				.ForMember(dst => dst.MaxPriceResidential,
					map => map.MapFrom((src, dest, result) => src.Price?.Max))
				.ForMember(dst => dst.MinSqFtResidential,
					map => map.MapFrom((src, dest, result) => src.Sqft?.Min))
				.ForMember(dst => dst.MaxSqFtResidential,
					map => map.MapFrom((src, dest, result) => src.Sqft?.Max))
				.ForMember(dst => dst.ResidentialBudget,
					map => map.MapFrom((src, dest, result) => src.Budget));

			CreateMap<CommercialBuyerESInfo, ContactPreferenceInfo>()
				.ForMember(dst => dst.MinPriceCommercial,
					map => map.MapFrom((src, dest, result) => src.Price?.Min))
				.ForMember(dst => dst.MaxPriceCommercial,
					map => map.MapFrom((src, dest, result) => src.Price?.Max))
				.ForMember(dst => dst.MinSqFtCommercial,
					map => map.MapFrom((src, dest, result) => src.Sqft?.Min))
				.ForMember(dst => dst.MaxSqFtCommercial,
					map => map.MapFrom((src, dest, result) => src.Sqft?.Max))
				.ForMember(dst => dst.MinCeilingHeight,
					map => map.MapFrom((src, dest, result) => src.CeilingHeight?.Min))
				.ForMember(dst => dst.MaxCeilingHeight,
					map => map.MapFrom((src, dest, result) => src.CeilingHeight?.Max))
				.ForMember(dst => dst.MinCapRate,
					map => map.MapFrom((src, dest, result) => src.CapRate?.Min))
				.ForMember(dst => dst.MaxCapRate,
					map => map.MapFrom((src, dest, result) => src.CapRate?.Max))
				.ForMember(dst => dst.MinPercentageOfOffice,
					map => map.MapFrom((src, dest, result) => src.PercentageOfOffice?.Min))
				.ForMember(dst => dst.MaxPercentageOfOffice,
					map => map.MapFrom((src, dest, result) => src.PercentageOfOffice?.Max))
				.ForMember(dst => dst.CommercialBudget,
					map => map.MapFrom((src, dest, result) => src.Budget));

			CreateMap<ListingPreferenceESInfo, ListingPreferenceInfo>()
				.ForMember(dst => dst.MinPrice,
					map => map.MapFrom((src, dest, result) => src.Price?.Min))
				.ForMember(dst => dst.MaxPrice,
					map => map.MapFrom((src, dest, result) => src.Price?.Max));

			CreateMap<SellerESInfo, SellerPreferenceInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(
					src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceESInfo>()));

			CreateMap<RenterESInfo, RenterPreferenceInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(
					src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceESInfo>()));

			CreateMap<LandlordESInfo, LandlordPreferenceInfo>()
				.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(
					src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceESInfo>()));

			CreateMap<ContactESInfo, ContactAssignmentInfo>()
				.ForMember(dst => dst.IdContact,
					map => map.MapFrom((src, dest, result) => src.Id))
				.ForMember(dst => dst.DateCreated,
					map => map.MapFrom((src, dest, result) => src.Date.DateCreated))
				.ForMember(dts => dts.FirstName,
					map => map.MapFrom((src, dest, result) => src.FirstName))
				.ForMember(dts => dts.LastName,
					map => map.MapFrom((src, dest, result) => src.LastName))
				.ForMember(dts => dts.AgentName,
					map => map.MapFrom((src, dest, result) => src.AgentName))
				.ForMember(dts => dts.DateAssigned,
					map => map.MapFrom((src, dest, result) => src.Date.DateAssigned))
				.ForMember(dts => dts.Source,
					map => map.MapFrom((src, dest, result) => src.Lead?.Type ?? string.Empty))
				.ForMember(dts => dts.LastActive,
					map => map.MapFrom((src, dest, result) => src.Date.LastActive));
			
			CreateMap<SecondaryOwnerESInfo, SecondaryOwnerInfo>();

			CreateMap<ExternalSyncESInfo, ExternalSyncInfo>().ReverseMap();

			CreateMap<ContactESInfo, ContactFollowUpInfo>()
				.ForMember(dst => dst.IdContact,
					map => map.MapFrom((src, dest, result) => src.Id))
				.ForMember(dts => dts.FirstName,
					map => map.MapFrom((src, dest, result) => src.FirstName))
				.ForMember(dts => dts.LastName,
					map => map.MapFrom((src, dest, result) => src.LastName))
				.ForMember(dts => dts.LastActive,
					map => map.MapFrom((src, dest, result) => src.Date.LastActive))
				.ForMember(dts => dts.Email,
					map => map.MapFrom((src, dest, result) => src.Emails != null && src.Emails.Any() ? src.Emails.First().Email : null))
				.ForMember(dts => dts.Phone,
					map => map.MapFrom((src, dest, result) => src.Phones != null && src.Phones.Any() ? src.Phones.First().Phone : null));

			CreateMap<ContactNoteESInfo, ContactNoteInfo>();

		}
	}
}
