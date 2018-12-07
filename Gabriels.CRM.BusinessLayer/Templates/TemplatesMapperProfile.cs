using System.Linq;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;

namespace Gabriels.CRM.BusinessLayer.Templates
{
	public class TemplatesMapperProfile : Profile
	{
		public TemplatesMapperProfile()
		{
			CreateMap<TemplateDraftInfo, TemplateDraft>()
				.ForMember(dst => dst.LastSavedDate,
					map => map.ResolveUsing(src => src.LastSavedDate.HasValue ? src.LastSavedDate.ToString() : null))
				.ForMember(dst => dst.TemplateType,
					map => map.ResolveUsing(src => (TemplateType)src.TemplateType));

			CreateMap<TemplateInfo, Template>()
				.ForMember(t => t.TemplateFileName,
					map => map.ResolveUsing(ti => !string.IsNullOrEmpty(ti.TemplatePath) ? ti.TemplatePath.Split('\\').Last() : ti.TemplatePath));

			CreateMap<TemplatesTagsInfo, TemplatesTags>();
		}
	}
}
