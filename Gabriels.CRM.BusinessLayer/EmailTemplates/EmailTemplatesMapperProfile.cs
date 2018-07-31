using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.EmailTemplates;
using Gabriels.CRM.DataAccessLayer.Entities.EmailTemplates;

namespace Gabriels.CRM.BusinessLayer.EmailTemplates
{
	public class EmailTemplatesMapperProfile : Profile
	{
		public EmailTemplatesMapperProfile()
		{
			CreateMap<EmailTemplateDraftInfo, EmailTemplateDraft>();
		}
	}
}
