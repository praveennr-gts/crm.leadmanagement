using AutoMapper;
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
					map => map.ResolveUsing(src => src.Id))
				.ForMember(dst => dst.IdAgent,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.SubscribedToEmails,
					map => map.ResolveUsing(src => src.IsSubscribedToEmails))
				.ForMember(dst => dst.DateCreated,
					map => map.ResolveUsing(src => src.Date.DateCreated))
				.ForMember(dst => dst.DateAssigned,
					map => map.ResolveUsing(src => src.Date.DateAssigned))
				.ForMember(dst => dst.LastActive,
					map => map.ResolveUsing(src => src.Date.LastActive))
				.ForMember(dst => dst.Birthday,
					map => map.ResolveUsing(src => src.Date.Birthday))
				.ForMember(dst => dst.Anniversary,
					map => map.ResolveUsing(src => src.Date.Anniversary))
				.ForMember(dst => dst.PurchaseDate,
					map => map.ResolveUsing(src => src.Date.PurchaseDate))
				.ForMember(dst => dst.Company,
					map => map.ResolveUsing(src => src.IdCompany.HasValue && src.IdCompany > 0 ? new ContactCompanyInfo { IdCompany = src.IdCompany } : null))
				.ForMember(dst => dst.Flag,
					map => map.ResolveUsing(src => src.Lead != null ? src.Lead.Flag : null))
				.ForMember(x => x.Preference, opt => opt.Ignore());

			CreateMap<EmailESInfo, ContactEmailInfo>()
				.ForMember(dst => dst.Email,
					map => map.ResolveUsing(src => src.Email))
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
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Min : null))
				.ForMember(dst => dst.MaxPriceResidential,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Max : null))
				.ForMember(dst => dst.MinSqFtResidential,
					map => map.ResolveUsing(src => src.Sqft != null ? src.Sqft.Min : null))
				.ForMember(dst => dst.MaxSqFtResidential,
					map => map.ResolveUsing(src => src.Sqft != null ? src.Sqft.Max : null))
				.ForMember(dst => dst.ResidentialBudget,
					map => map.ResolveUsing(src => src.Budget));

			CreateMap<CommercialBuyerESInfo, ContactPreferenceInfo>()
				.ForMember(dst => dst.MinPriceCommercial,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Min : null))
				.ForMember(dst => dst.MaxPriceCommercial,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Max : null))
				.ForMember(dst => dst.MinSqFtCommercial,
					map => map.ResolveUsing(src => src.Sqft != null ? src.Sqft.Min : null))
				.ForMember(dst => dst.MaxSqFtCommercial,
					map => map.ResolveUsing(src => src.Sqft != null ? src.Sqft.Max : null))
				.ForMember(dst => dst.MinCeilingHeight,
					map => map.ResolveUsing(src => src.CeilingHeight != null ? src.CeilingHeight.Min : null))
				.ForMember(dst => dst.MaxCeilingHeight,
					map => map.ResolveUsing(src => src.CeilingHeight != null ? src.CeilingHeight.Max : null))
				.ForMember(dst => dst.MinCapRate,
					map => map.ResolveUsing(src => src.CapRate != null ? src.CapRate.Min : null))
				.ForMember(dst => dst.MaxCapRate,
					map => map.ResolveUsing(src => src.CapRate != null ? src.CapRate.Max : null))
				.ForMember(dst => dst.MinPercentageOfOffice,
					map => map.ResolveUsing(src => src.PercentageOfOffice != null ? src.PercentageOfOffice.Min : null))
				.ForMember(dst => dst.MaxPercentageOfOffice,
					map => map.ResolveUsing(src => src.PercentageOfOffice != null ? src.PercentageOfOffice.Max : null))
				.ForMember(dst => dst.CommercialBudget,
					map => map.ResolveUsing(src => src.Budget));

			CreateMap<SellerESInfo, SellerPreferenceInfo>()
				.ForMember(dst => dst.MinPrice,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Min : null))
				.ForMember(dst => dst.MaxPrice,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Max : null));

			CreateMap<RenterESInfo, RenterPreferenceInfo>()
				.ForMember(dst => dst.MinPrice,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Min : null))
				.ForMember(dst => dst.MaxPrice,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Max : null));

			CreateMap<LandlordESInfo, LandlordPreferenceInfo>()
				.ForMember(dst => dst.MinPrice,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Min : null))
				.ForMember(dst => dst.MaxPrice,
					map => map.ResolveUsing(src => src.Price != null ? src.Price.Max : null));

			CreateMap<ContactESInfo, ContactAssignmentInfo>()
				.ForMember(dst => dst.IdContact,
					map => map.ResolveUsing(src => src.Id))
				.ForMember(dst => dst.DateCreated,
					map => map.ResolveUsing(src => src.Date.DateCreated))
				.ForMember(dts => dts.FirstName,
					map => map.ResolveUsing(src => src.FirstName))
				.ForMember(dts => dts.LastName,
					map => map.ResolveUsing(src => src.LastName))
				.ForMember(dts => dts.AgentName,
					map => map.ResolveUsing(src => src.AgentName))
				.ForMember(dts => dts.DateAssigned,
					map => map.ResolveUsing(src => src.Date.DateAssigned))
				.ForMember(dts => dts.Source,
					map => map.ResolveUsing(src => src.Lead != null  && src.Lead.Type != null ? src.Lead.Type : string.Empty))
				.ForMember(dts => dts.LastActive,
					map => map.ResolveUsing(src => src.Date.LastActive));
			
			CreateMap<SecondaryOwnerESInfo, SecondaryOwnerInfo>();

			CreateMap<ExternalSyncESInfo, ExternalSyncInfo>();

			CreateMap<ContactESInfo, ContactFollowUpInfo>()
				.ForMember(dst => dst.IdContact,
					map => map.ResolveUsing(src => src.Id))
				.ForMember(dts => dts.FirstName,
					map => map.ResolveUsing(src => src.FirstName))
				.ForMember(dts => dts.LastName,
					map => map.ResolveUsing(src => src.LastName))
				.ForMember(dts => dts.LastActive,
					map => map.ResolveUsing(src => src.Date.LastActive))
				.ForMember(dts => dts.Email,
					map => map.ResolveUsing(src => src.Emails != null && src.Emails.Any() ? src.Emails.First().Email : null))
				.ForMember(dts => dts.Phone,
					map => map.ResolveUsing(src => src.Phones != null && src.Phones.Any() ? src.Phones.First().Phone : null));

			CreateMap<ContactNoteESInfo, ContactNoteInfo>();

		}
	}
}
