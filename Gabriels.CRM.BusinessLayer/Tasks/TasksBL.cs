using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Tasks;
using ScheduledTask = Gabriels.CRM.BusinessLayer.Entities.Tasks.Task;

namespace Gabriels.CRM.BusinessLayer.Tasks
{
	public class TaskBL : BaseBL, ITaskBL
	{
		private readonly ITaskDAL _taskDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public TaskBL(ITaskDAL taskDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_taskDAL = taskDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<bool> SaveTaskAsync(
			int? idTask,
			string subject,
			string notes,
			int? idContact,
			string dueDate,
			int? idTaskPriority = 30,
			int? idTaskStatus = 10,
			string action = "add")
		{
			var user = _applicationUserProvider.GetApplicationUser();
			DateTime? _dueDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(dueDate),
						user.UTCOffsetMinutes);

			var result = await _taskDAL.SaveTaskAsync(user.CurrentContext.IdAppUserContext, idTask, subject, notes, idContact, _dueDate, idTaskPriority, idTaskStatus, action);
			return result > 0;
		}
		public async Task<IEnumerable<ScheduledTask>> GetAllTasksAsync(int idTaskStatus, string orderBy, bool orderAscending, int recordCount)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _taskDAL.GetAllTasksAsync(user.CurrentContext.IdAppUserContext, idTaskStatus, orderBy, orderAscending, recordCount);
			return Mapper.Map<IEnumerable<ScheduledTask>>(result);
		}

		public async Task<ScheduledTask> GetTaskByIdAsync(int idTask)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _taskDAL.GetTaskByIdAsync(user.CurrentContext.IdAppUserContext, idTask);
			return Mapper.Map<ScheduledTask>(result);
		}
	}
}

