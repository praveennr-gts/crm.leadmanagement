using System;
using System.Linq;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers
{
	public class LeadSuggestMapperProfile : Profile
	{
		public LeadSuggestMapperProfile()
		{			

			CreateMap<ContactESInfo, LeadSuggestResult>()
				.ForMember(dst => dst.IdContact, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.IdLead, map => map.ResolveUsing(src => src.IdLead))
				.ForMember(dst => dst.IdAgent, map => map.ResolveUsing(src => !String.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : ""))
				.ForMember(dst => dst.AgentName, map => map.ResolveUsing(src => !String.IsNullOrEmpty(src.AgentName) ? src.AgentName : ""))
				.ForMember(dst => dst.Email, map => map.ResolveUsing(src => src.Emails != null && src.Emails.FirstOrDefault(item => item.IsPrimary) != null ? src.Emails.FirstOrDefault(item => item.IsPrimary).Email : null));
		}
	}
}
