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
					map => map.MapFrom((src, dest, result) => src.LastSavedDate.HasValue ? src.LastSavedDate.ToString() : null))
				.ForMember(dst => dst.TemplateType,
					map => map.MapFrom((src, dest, result) => (TemplateType)src.TemplateType));

			CreateMap<TemplateInfo, Template>()
				.ForMember(t => t.TemplateFileName,
					map => map.MapFrom(ti => !string.IsNullOrEmpty(ti.TemplatePath) ? ti.TemplatePath.Split('\\').Last() : ti.TemplatePath));

			CreateMap<TemplatesTagsInfo, TemplatesTags>();

			CreateMap<EmailTemplateInfo, EmailTemplate>()
				.ForMember(dst => dst.DateModified,
					map => map.MapFrom((src, dest, result) => src.DateModified.HasValue ? src.DateModified.ToString() : null))
				.ForMember(dst => dst.DefaultFromName,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.DefaultFrom) ? src.DefaultFrom : string.Empty));

			CreateMap<ThemeInfo, Theme>()
				.ForMember(dst => dst.id,
					map => map.MapFrom((src, dest, result) => src.IdTheme))
				.ForMember(dst => dst.title,
					map => map.MapFrom((src, dest, result) => src.Name))
				.ForMember(dst => dst.description,
					map => map.MapFrom((src, dest, result) => src.Description))
				.ForMember(dst => dst.themeGroup,
					map => map.MapFrom((src, dest, result) => src.ThemeGroup))
				.ForMember(dst => dst.img,
					map => map.MapFrom((src, dest, result) => src.PreviewImageUrl))
				.ForMember(dst => dst.font,
					map => map.MapFrom((src, dest, result) => src.Font))
				.ForMember(dst => dst.ThemeFlag,
					map => map.MapFrom((src, dest, result) => src.ThemeFlag));
		}
	}
}
