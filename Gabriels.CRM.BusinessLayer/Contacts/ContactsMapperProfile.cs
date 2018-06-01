using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class ContactsMapperProfile : Profile
	{
		public ContactsMapperProfile()
		{
			CreateMap<ContactInfo, Contact>();
			CreateMap<ContactCompanyInfo, ContactCompany>();
			CreateMap<ContactPhoneInfo, ContactPhone>();
			CreateMap<ContactEmailInfo, ContactEmail>();
			CreateMap<ContactAddressInfo, ContactAddress>();
			CreateMap<ContactListingInfo, ContactListing>();
			CreateMap<ContactFamilyMemberInfo, ContactFamilyMember>();
			CreateMap<ContactTypeInfo, ContactType>();
			CreateMap<ContactResultInfo, ContactResult>();

			CreateMap<Contact, ContactInfo>()
				.ForMember(dst => dst.IdContactGroup, map => map.ResolveUsing(src => src.IdContactGroup.HasValue ? (object) src.IdContactGroup.Value : 0));

			CreateMap<ContactCompany, ContactCompanyInfo>();
			CreateMap<ContactPhone, ContactPhoneInfo>();
			CreateMap<ContactEmail, ContactEmailInfo>();
			CreateMap<ContactAddress, ContactAddressInfo>();
			CreateMap<ContactListing, ContactListingInfo>();
			CreateMap<ContactFamilyMember, ContactFamilyMemberInfo>();
			CreateMap<ContactType, ContactTypeInfo>();
		}
	}
}
