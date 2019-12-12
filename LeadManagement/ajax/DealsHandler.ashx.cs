using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LeadManagement.ajax
{
	public class DealsHandler : AjaxHandler
	{
		private const string GetDealTypesStatusesAction = "GetDealTypesStatuses";
		private const string GetDeals = "GetDeals";

		public IDealsBL DealsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetDealTypesStatusesAction:
				{
					var dealTypes = await DealsBL.GetDealTypesStatusesAsync();

					return new ProcessActionResult
					{
						Status = true, Data = new {dealTypes}
					};

				}

				case GetDeals:
				{
					var userAgents = UserController.GetAgents();
					var recordsFrom = ActionParameters.GetIntOrNull("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");
					var searchTerm = ActionParameters.GetString("SearchTerm");
					var orderBy = ActionParameters.GetString("OrderBy");
					var orderAscending = ActionParameters.GetBoolorNull("OrderAscending");
					var idDealStatus = ActionParameters.GetIntOrNull("IdDealStatus");
					var idDealType = ActionParameters.GetIntOrNull("IdDealType");
					var startDate = ActionParameters.GetDateTimeOrNull("startDate");
					var endDate = ActionParameters.GetDateTimeOrNull("endDate");

					var contactTypes = (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)
						LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"),
							typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>));

					var dealsTuple = await DealsBL.GetDealsAsync(recordsFrom, recordsTo, searchTerm, orderBy,
						orderAscending, idDealStatus, idDealType, startDate, endDate, contactTypes);

					foreach (var deal in dealsTuple.Item1)
					{
						deal.NameAgentBuy = string.Empty;
						if (!string.IsNullOrEmpty(deal.IdAgentBuy))
						{
							var agentInfo = LeadManagementHelper.AgentLookupById(userAgents, deal.IdAgentBuy);
							deal.NameAgentBuy = agentInfo.AgentName;
						}

						deal.NameAgentList = string.Empty;
						if (!string.IsNullOrEmpty(deal.IdAgentList))
						{
							var agentInfo = LeadManagementHelper.AgentLookupById(userAgents, deal.IdAgentList);
							deal.NameAgentList = agentInfo.AgentName;
						}
					}

					return new ProcessActionResult
					{
						Status = true,
						Data = new {deals = dealsTuple.Item1, totalResults = dealsTuple.Item2}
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