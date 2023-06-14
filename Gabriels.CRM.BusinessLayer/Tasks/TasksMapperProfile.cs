using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tasks
{
	public class TasksMapperProfile : Profile
	{
		public TasksMapperProfile()
		{
			CreateMap<TaskInfo, Task>()
				.ForMember(dst => dst.dueDate, map => map.MapFrom(src => src.DueDate.HasValue ? src.DueDate.ToString() : null))
				.ForMember(dst => dst.TaskCompletedDate, map => map.MapFrom(src => src.TaskCompletedDate.HasValue ? src.TaskCompletedDate.ToString() : null));
		}
	}
}
