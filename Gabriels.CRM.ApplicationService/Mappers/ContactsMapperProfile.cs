using System;
using System.Linq;
using AutoMapper;
using Gabriels.CRM.ApplicationService.Models.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.ApplicationService.Mappers
{
	public class ContactsMapperProfile : Profile
	{
		public ContactsMapperProfile()
		{
			CreateMap<ContactESInfo, Contact>()
				.ForMember(dst => dst.ContactId, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.AgentId,
					map => map.MapFrom(src => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.DateModified,
					map => map.MapFrom(src => src.Date == null ? DateTime.MinValue : src.Date.DateModified))
				.ForMember(dst => dst.Email, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Emails == null || !src.Emails.Any())
					{
						return string.Empty;
					}

					var email = src.Emails.FirstOrDefault(e => e.IsPrimary);
					return string.IsNullOrEmpty(email?.Email) ? string.Empty : email.Email;
				}))
				.ForMember(dst => dst.Phones, map => map.MapFrom(src => src.Phones))
				.ForMember(dst => dst.Phone, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Phones == null || !src.Phones.Any())
					{
						return string.Empty;
					}

					var phone = src.Phones.FirstOrDefault(p => p.IsPrimary);
					return string.IsNullOrEmpty(phone?.Phone) ? string.Empty : phone.Phone;
				}))
				.ForMember(dst => dst.MobilePhone, map => map.MapFrom(
					src => src.Phones != null && src.Phones.FirstOrDefault() != null
						? src.Phones.FirstOrDefault().Phone
						: string.Empty))
				.ForMember(dst => dst.WorkPhone, map => map.MapFrom(
					src => src.Phones != null && src.Phones.FirstOrDefault() != null
						? src.Phones.FirstOrDefault().Phone
						: string.Empty))
				.ForMember(dst => dst.Address1, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Address1
						: string.Empty))
				.ForMember(dst => dst.Address2, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Address2
						: string.Empty))
				.ForMember(dst => dst.City, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().City
						: string.Empty))
				.ForMember(dst => dst.State, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().State
						: string.Empty))
				.ForMember(dst => dst.Zip, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Zip
						: string.Empty))
				.ForMember(dst => dst.ContactNotes, map => map.MapFrom(
					src => src.Notes != null && src.Notes.Any()
						? string.Join("<br />\r\n", src.Notes.Select(i => i.Note).ToList())
						: string.Empty))
				.ForMember(dst => dst.Anniversary, map => map.MapFrom(
					src => src.Date == null || src.Date.Anniversary == null
						? string.Empty
						: src.Date.Anniversary.ToString()))
				.ForMember(dst => dst.Birthday, map => map.MapFrom(
					src => src.Date == null || src.Date.Birthday == null
						? string.Empty
						: src.Date.Birthday.ToString()))
				.ForMember(dst => dst.FullName, map => map.MapFrom(src => src.FullName))
				.ForMember(dst => dst.ContactStatus, map => map.MapFrom(src => src.ContactStatus))
				.ForMember(dst => dst.IsSubscribedToEmails, map => map.MapFrom(src => src.IsSubscribedToEmails))
				.ForMember(dst => dst.DateCreated, map => map.MapFrom((src, dest, result) => src.Date?.DateCreated))
				.ForMember(dst => dst.DateModified, map => map.MapFrom((src, dest, result) => src.Date?.DateModified))
				.ForMember(dst => dst.DateAssigned, map => map.MapFrom((src, dest, result) => src.Date?.DateAssigned))
				.ForMember(dst => dst.LastActive, map => map.MapFrom((src, dest, result) => src.Date?.LastActive))
				.ForMember(dst => dst.PurchaseDate, map => map.MapFrom((src, dest, result) => src.Date?.PurchaseDate))
				.ForMember(dst => dst.LeadFlag, map => map.MapFrom((src, dest, result) => src.Lead?.Flag))
				.ForMember(dst => dst.LeadType, map => map.MapFrom((src, dest, result) => src.Lead?.Type));



			CreateMap<AddressESInfo, Address>().ReverseMap();

			CreateMap<EmailESInfo, ContactEmail>()
				.ForMember(dst => dst.Email, map => map.MapFrom(src => src.Email))
				.ForMember(dst => dst.IsPrimary, map => map.MapFrom(src => src.IsPrimary))
				.ForMember(dst => dst.IsVerified, map => map.MapFrom(src => src.IsVerified));

			CreateMap<FamilyMemberESInfo, FamilyMember>()
				.ForMember(dst => dst.IdConvertedContact, map => map.MapFrom(src => src.IdConvertedContact))
				.ForMember(dst => dst.Birthday, map => map.MapFrom(src => src.Birthday))
				.ForMember(dst => dst.Email, map => map.MapFrom(src => src.Email))
				.ForMember(dst => dst.FirstName, map => map.MapFrom(src => src.FirstName))
				.ForMember(dst => dst.LastName, map => map.MapFrom(src => src.LastName))
				.ForMember(dst => dst.Notes, map => map.MapFrom(src => src.Notes))
				.ForMember(dst => dst.RelationshipType, map => map.MapFrom(src => src.RelationshipType));

			CreateMap<PhoneESInfo, PhoneContainer>()
				.ForMember(dst => dst.IsPrimary, map => map.MapFrom(src => src.IsPrimary))
				.ForMember(dst => dst.IsVerified, map => map.MapFrom(src => src.IsVerified));

			CreateMap<ContactNoteESInfo, ContactNote>();



			//CreateMap<ListingPreferenceESInfo, ListingPreference>()
			//	.ForMember(dst => dst.Price.Min, map => map.MapFrom((src, dest, result) => src.Price?.Min))
			//	.ForMember(dst => dst.Price.Max, map => map.MapFrom((src, dest, result) => src.Price?.Max));

			//CreateMap<SellerESInfo, Seller>()
			//	.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceESInfo>()));

			//CreateMap<RenterESInfo, Renter>()
			//	.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceESInfo>()));

			//CreateMap<LandlordESInfo, Landlord>()
			//	.ForMember(dst => dst.ListingPreferences, map => map.MapFrom(src => src.ListingPreferences ?? new System.Collections.Generic.List<ListingPreferenceESInfo>()));

			//CreateMap<ResidentialBuyerESInfo, PreferenceContainer>()
			//	.ForMember(dst => dst.MinPriceResidential, map => map.MapFrom((src, dest, result) => src.Price?.Min))
			//	.ForMember(dst => dst.MaxPriceResidential, map => map.MapFrom((src, dest, result) => src.Price?.Max))
			//	.ForMember(dst => dst.MinSqFtResidential, map => map.MapFrom((src, dest, result) => src.Sqft?.Min))
			//	.ForMember(dst => dst.MaxSqFtResidential, map => map.MapFrom((src, dest, result) => src.Sqft?.Max))
			//	.ForMember(dst => dst.ResidentialBudget, map => map.MapFrom(src => src.Budget));


			//CreateMap<CommercialBuyerESInfo, Preference>()
			//	.ForMember(dst => dst.MinPriceCommercial, map => map.MapFrom((src, dest, result) => src.Price?.Min))
			//	.ForMember(dst => dst.MaxPriceCommercial, map => map.MapFrom((src, dest, result) => src.Price?.Max))
			//	.ForMember(dst => dst.MinSqFtCommercial, map => map.MapFrom((src, dest, result) => src.Sqft?.Min))
			//	.ForMember(dst => dst.MaxSqFtCommercial, map => map.MapFrom((src, dest, result) => src.Sqft?.Max))
			//	.ForMember(dst => dst.MinCeilingHeight, map => map.MapFrom((src, dest, result) => src.CeilingHeight?.Min))
			//	.ForMember(dst => dst.MaxCeilingHeight, map => map.MapFrom((src, dest, result) => src.CeilingHeight?.Max))
			//	.ForMember(dst => dst.MinCapRate, map => map.MapFrom((src, dest, result) => src.CapRate?.Min))
			//	.ForMember(dst => dst.MaxCapRate, map => map.MapFrom((src, dest, result) => src.CapRate?.Max))
			//	.ForMember(dst => dst.MinPercentageOfOffice, map => map.MapFrom((src, dest, result) => src.PercentageOfOffice?.Min))
			//	.ForMember(dst => dst.MaxPercentageOfOffice, map => map.MapFrom((src, dest, result) => src.PercentageOfOffice?.Max))
			//	.ForMember(dst => dst.CommercialBudget, map => map.MapFrom(src => src.Budget));
		}
	}
}
