using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Tasks;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayer.Entities.Tasks;
using System;

namespace Gabriels.CRM.DataAccessLayer.Tasks
{
	class TaskDAL : BaseDataAccessLayer, ITaskDAL
	{
		public TaskDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> SaveTaskAsync(int idAppUserContext,
			int? idTask,
			string subject,
			string notes,
			int? idContact,
			DateTime? dueDate,
			int? idTaskPriority = 30,
			int? idTaskStatus = 10,
			string action = "add")
		{
			return await ExecuteAsync("usp_CRM_SaveTask", new
			{
				IdAppUserContext = idAppUserContext,
				IdTask = idTask,
				Subject = subject,
				Notes = notes,
				IdContact = idContact,
				DueDate = dueDate,
				IdTaskPriority = idTaskPriority,
				IdTaskStatus = idTaskStatus,
				Action = action
			});
		}
		public async Task<IEnumerable<TaskInfo>> GetAllTasksAsync(int idAppUserContext, int idTaskStatus, string orderBy, bool orderAscending, int recordCount)
		{
			return await QueryAsync<TaskInfo>("usp_CRM_GetTask", new
			{
				IdAppUserContext = idAppUserContext,
				IdTaskStatus = idTaskStatus,
				OrderBy = orderBy,
				OrderAscending = orderAscending,
				RecordCount = recordCount
			});
		}

		public async Task<TaskInfo> GetTaskByIdAsync(int idAppUserContext, int idTask)
		{
			return await QueryFirstOrDefaultAsync<TaskInfo>("usp_CRM_GetTaskById", new
			{
				IdAppUserContext = idAppUserContext,
				IdTask = idTask
			});
		}
	}
}
