using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Leads;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Leads;

namespace Gabriels.CRM.BusinessLayer.Leads
{
	public class LeadsMapperProfile : Profile
	{
		public LeadsMapperProfile()
		{
			CreateMap<LeadInfo, Lead>()
				.IncludeBase<ContactInfo, Contact>();

			CreateMap<LeadResultInfo, LeadResult>()
				.IncludeBase<ContactResultInfo, ContactResult>();

			CreateMap<Lead, LeadInfo>()
				.IncludeBase<Contact, ContactInfo>();
		}
	}
}
