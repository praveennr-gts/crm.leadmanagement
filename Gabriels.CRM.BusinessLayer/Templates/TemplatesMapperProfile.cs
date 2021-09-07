using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Templates
{
	public class TemplatesMapperProfile : Profile
	{
		public TemplatesMapperProfile()
		{
			CreateMap<TemplateDraftInfo, TemplateDraft>()
				.ForMember(dst => dst.LastSavedDate, map => map.MapFrom(src => src.LastSavedDate.HasValue ? src.LastSavedDate.ToString() : null))
				.ForMember(dst => dst.TemplateType, map => map.MapFrom(src => (TemplateType)src.TemplateType));

			CreateMap<EmailTemplateDraftInfo, EmailTemplateDraft>()
				.ForMember(dst => dst.LastSavedDate, map => map.MapFrom(src => src.LastSavedDate.HasValue ? src.LastSavedDate.ToString() : null))
				.ForMember(dst => dst.TemplateType, map => map.MapFrom(src => (TemplateType)src.TemplateType));

			CreateMap<TemplateInfo, Template>()
				.ForMember(t => t.TemplateFileName, map => map.MapFrom(ti => !string.IsNullOrEmpty(ti.TemplatePath) ? ti.TemplatePath.Split('\\').Last() : ti.TemplatePath));

			CreateMap<TemplatesTagsInfo, TemplatesTags>();

			CreateMap<EmailTemplateInfo, EmailTemplate>()
				.ForMember(dst => dst.DateModified, map => map.MapFrom(src => src.DateModified.HasValue ? src.DateModified.ToString() : null))
				.ForMember(dst => dst.DefaultFromName, map => map.MapFrom(src => !string.IsNullOrEmpty(src.DefaultFrom) ? src.DefaultFrom : string.Empty));

			CreateMap<ThemeInfo, Theme>()
				.ForMember(dst => dst.id, map => map.MapFrom(src => src.IdTheme))
				.ForMember(dst => dst.title, map => map.MapFrom(src => src.Name))
				.ForMember(dst => dst.description, map => map.MapFrom(src => src.Description))
				.ForMember(dst => dst.themeGroup, map => map.MapFrom(src => src.ThemeGroup))
				.ForMember(dst => dst.img, map => map.MapFrom(src => src.PreviewImageUrl))
				.ForMember(dst => dst.font, map => map.MapFrom(src => src.Font))
				.ForMember(dst => dst.ThemeFlag, map => map.MapFrom(src => src.ThemeFlag));

			CreateMap<TemplateListingSectionInfo, TemplateListingSection>()
				.ForMember(dst => dst.Key, map => map.MapFrom(src => src.Name))
				.ForMember(dst => dst.Type, map => map.MapFrom(src => src.IdListingType))
				.ForMember(dst => dst.Value, map => map.MapFrom(src => src.Token))
				.ReverseMap();
		}
	}
}
