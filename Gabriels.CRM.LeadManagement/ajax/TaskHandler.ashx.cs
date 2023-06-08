using Gabriels.CRM.BusinessLayer.Tasks;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Listings.Showings;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.BusinessLayer.Configuration;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for TaskHandler
	/// </summary>
	public class TaskHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string SaveTask = "SaveTask";
		internal const string Detail = "Detail";
		internal const string ViewAll = "ViewAll";
		internal const string GetOptions = "GetOptions";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public ITaskBL TaskBL { get; set; }
		public IListingShowingsBL ListingShowingsBL{ get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var status = false;

			switch (action)
			{
				case SaveTask:
				{
					status = await TaskBL.SaveTaskAsync(
						ActionParameters.GetIntOrNull("idTask"),
						ActionParameters.GetString("subject"),
						ActionParameters.GetString("notes"),
						ActionParameters.GetIntOrNull("idContact"),
						ActionParameters.GetString("dueDate"),
						ActionParameters.GetIntOrNull("idTaskPriority"),
						ActionParameters.GetIntOrNull("idTaskStatus"),
						ActionParameters.GetString("action"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Task updated" : "Error creating Task Task"
					};
				}

				case ViewAll:
				{
					var myTasks = await TaskBL.GetAllTasksAsync(
						ActionParameters.GetInt("idTaskStatus"),
						ActionParameters.GetString("orderBy") ?? "DueDate",
						ActionParameters.GetBoolOrNull("orderAscending") ?? true,
						ActionParameters.GetIntOrNull("recordCount") ?? 5);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { Tasks = myTasks.ToArray() }
					};
				}

				case Detail:
				{
					var myTasks = await TaskBL.GetTaskByIdAsync(
						ActionParameters.GetInt("idTask"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new { Task = await TaskBL.GetTaskByIdAsync(ActionParameters.GetInt("idTask")) }
					};
				}

				case GetOptions:
					{
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								Statuses = (await ConfigurationBL.GetTaskStatusesAsync()).ToArray(),
								Priorities = (await ConfigurationBL.GetTaskPrioritiesAsync()).ToArray()
							}
						};
					}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}