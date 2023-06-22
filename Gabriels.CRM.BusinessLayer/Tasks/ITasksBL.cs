using System.Collections.Generic;
using System.Threading.Tasks;
using ScheduledTask = Gabriels.CRM.BusinessLayer.Entities.Tasks.Task;

namespace Gabriels.CRM.BusinessLayer.Tasks
{
	public interface ITaskBL
	{
		Task<bool> SaveTaskAsync(
			int? idTask,
			string subject,
			string notes,
			int? idContact,
			string dueDate,
			int? idTaskPriority = 30,
			int? idTaskStatus = 10,
			string action = "add");

		Task<IEnumerable<ScheduledTask>> GetAllTasksAsync(int idTaskStatus, string orderBy, bool orderAscending, int recordCount);

		Task<ScheduledTask> GetTaskByIdAsync(int idTask);
	}
}