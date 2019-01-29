using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System.Linq;

namespace LeadManagement.ajax
{
	public class ContactsHandler : AjaxHandler
	{
		private const string GetContactsForWidget = "GetContactsForWidget";

		public IContactsBL ContactsBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				case GetContactsForWidget:
					{
						var idAgent = ActionParameters.GetString("idAgent");
						var startAssignedDate = ActionParameters.GetDateTimeOrNull("startDate");
						if (startAssignedDate == null)
						{
							startAssignedDate = DateTime.Now.AddDays(-30);
						}
						var endAssignedDate = ActionParameters.GetDateTimeOrNull("endDate");
						if (endAssignedDate == null)
						{
							endAssignedDate = DateTime.Now;
						}
						var recordsFrom = ActionParameters.GetInt("from");
						var recordsTo = ActionParameters.GetIntOrNull("to");
						var orderBy = ActionParameters.GetString("orderBy");
						var orderAscending = ActionParameters.GetBoolorNull("orderAscending") ?? false;

						var contacts = await ContactsBL.SearchContactsByAgentAndDateAssignedAsync(
														idAgent,
														(DateTime)startAssignedDate,
														(DateTime)endAssignedDate,
														recordsFrom,
														recordsTo,
														orderBy,
														orderAscending);
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								contacts,
								totalResults = contacts.Any() ? contacts.First().TotalResults : 0
							}
						};
					}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}