using AutoMapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.EWS.Mappers
{
	public class ContactESInfoToCrmContactInfoMapperProfile : Profile
	{
		public ContactESInfoToCrmContactInfoMapperProfile()
		{
			CreateMap<ContactESInfo, CrmContactInfo>()
				.ForMember(dst => dst.IdContact,
					map => map.ResolveUsing(src => src.Id))
				.ForMember(dst => dst.IdAgent,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.DateModified,
					map => map.ResolveUsing(src => src.Date?.DateModified))
				.ForMember(dst => dst.IdParentContact,
					map => map.ResolveUsing(src => src.IdParentContact.HasValue ? src.IdParentContact.Value : 0 ))
				.ForMember(dst => dst.IdAccount,
					map => map.ResolveUsing(src => src.IdAccount))
				.ForMember(dst => dst.IdAccountGroup,
					map => map.ResolveUsing(src => src.IdAccountGroup))
				.ForMember(dst => dst.Active,
					map => map.ResolveUsing(src => true))
				.ForMember(dst => dst.Name,
					map => map.ResolveUsing(src => src.FullName)); // where can we get deleted from CRM - only the DB...
						
		}
	}
}
