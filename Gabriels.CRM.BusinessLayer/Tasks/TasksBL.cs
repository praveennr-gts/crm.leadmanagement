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
		private const string TaskDateFormat = "MM/dd/yyyy";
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
			var scheduledTasks = Mapper.Map<IEnumerable<ScheduledTask>>(result);

			foreach (ScheduledTask i in scheduledTasks)
			{
				var dueDate = _timeZoneBL.ConvertToLocalDateTime(i.dueDate, user.UTCOffsetMinutes);
				i.dueDate = _timeZoneBL.ConvertDateTimeToString(dueDate, TaskDateFormat);

				var taskCompletedDate = _timeZoneBL.ConvertToLocalDateTime(i.TaskCompletedDate, user.UTCOffsetMinutes);
				i.TaskCompletedDate = _timeZoneBL.ConvertDateTimeToString(taskCompletedDate, TaskDateFormat);
			}

			return scheduledTasks;
		}

		public async Task<ScheduledTask> GetTaskByIdAsync(int idTask)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _taskDAL.GetTaskByIdAsync(user.CurrentContext.IdAppUserContext, idTask);
			var scheduledTask = Mapper.Map<ScheduledTask>(result);

			var dueDate = _timeZoneBL.ConvertToLocalDateTime(scheduledTask.dueDate, user.UTCOffsetMinutes);
			scheduledTask.dueDate = _timeZoneBL.ConvertDateTimeToString(dueDate, TaskDateFormat);

			var taskCompletedDate = _timeZoneBL.ConvertToLocalDateTime(scheduledTask.TaskCompletedDate, user.UTCOffsetMinutes);
			scheduledTask.TaskCompletedDate = _timeZoneBL.ConvertDateTimeToString(taskCompletedDate, TaskDateFormat);

			return scheduledTask;
		}
	}
}

