using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Tasks;
using System;

namespace Gabriels.CRM.DataAccessLayerContracts.Tasks
{
	[Intercept(InterceptorService.Security)]
	public interface ITaskDAL
	{
		Task<int> SaveTaskAsync(int idAppUserContext,
			int? idTask,
			string subject,
			string notes,
			int? idContact,
			DateTime? dueDate,
			int? idTaskPriority = 30,
			int? idTaskStatus = 10,
			string action = "add");

		Task<IEnumerable<TaskInfo>> GetAllTasksAsync(int idAppUserContext, int idTaskStatus, string orderBy, bool orderAscending, int recordCount);

		Task<TaskInfo> GetTaskByIdAsync(int idAppUserContext, int idTask);
	}
}