using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Workflows;
using Gabriels.CRM.DataAccessLayer.Entities.Workflows;

namespace Gabriels.CRM.BusinessLayer.Workflows
{
	public class WorkflowMapperProfile : Profile
	{
		public WorkflowMapperProfile()
		{
			CreateMap<WorkflowInfo, Workflow>()
				.ForMember(dst => dst.Duration, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.Duration) ? src.Duration : ""))
				.ForMember(dst => dst.Description, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.Description) ? src.Description : ""))
				.ForMember(dst => dst.AllowUpdate, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.AllowUpdate) && src.AllowUpdate == "Y"))
				.ForMember(dst => dst.FixedDate, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrWhiteSpace(src.FixedDate) && src.FixedDate == "Y"));

			CreateMap<WorkflowTaskInfo, WorkflowTask>()
				.ForMember(dst => dst.IsTemplateStudio, map => map.MapFrom((src, dest, result) => src.IsTemplateStudio.HasValue ? src.IsTemplateStudio.Value : false))
				.ForMember(dst => dst.CalendarEvent_Description, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.CalendarEvent_Description) ? src.CalendarEvent_Description : ""))
				.ForMember(dst => dst.CalendarEvent_Title, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.CalendarEvent_Title) ? src.CalendarEvent_Title : ""))
				.ForMember(dst => dst.Email_Body, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.Email_Body) ? src.Email_Body : ""))
				.ForMember(dst => dst.Email_Subject, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.Email_Subject) ? src.Email_Subject : ""))
				.ForMember(dst => dst.WorkflowTaskDescription, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.WorkflowTaskDescription) ? src.WorkflowTaskDescription : ""))
				.ForMember(dst => dst.DelayInDays, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.DelayInDays) ? src.DelayInDays : ""));
		}
	}
}