using System;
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

			CreateMap<EmailTemplateInfo, EmailTemplate>()
				.ForMember(dst => dst.DateModified,
					map => map.ResolveUsing(src => src.DateModified.HasValue ? src.DateModified.ToString() : null))
				.ForMember(dst => dst.DefaultFromName,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.DefaultFrom) ? src.DefaultFrom : string.Empty));

			CreateMap<ThemeInfo, Theme>()
				.ForMember(dst => dst.id,
					map => map.ResolveUsing(src => src.IdTheme))
				.ForMember(dst => dst.title,
					map => map.ResolveUsing(src => src.Name))
				.ForMember(dst => dst.description,
					map => map.ResolveUsing(src => src.Description))
				.ForMember(dst => dst.themeGroup,
					map => map.ResolveUsing(src => src.ThemeGroup))
				.ForMember(dst => dst.img,
					map => map.ResolveUsing(src => src.PreviewImageUrl))
				.ForMember(dst => dst.font,
					map => map.ResolveUsing(src => src.Font))
				.ForMember(dst => dst.ThemeFlag,
					map => map.ResolveUsing(src => src.ThemeFlag));
		}
	}
}
