using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeadManagement.ajax
{
    public class DealsHandler : AjaxHandler
	{
		internal const string GetDealTypesStatusesAction = "GetDealTypesStatuses";
		private const string GetDeals = "GetDeals";
		
		internal const string AddDeal = "AddDeal";
		internal const string UpdateDeal = "UpdateDeal";
		private const string Detail = "Detail";
		internal const string DeleteDeal = "DeleteDeal";
		internal const string GetLeadDeals = "GetLeadDeals";

		private const string GetTestimonial = "GetTestimonial";
		private const string RequestTestimonial = "RequestTestimonial";
		private const string ResendTestimonial = "ResendTestimonial";

        public IDealsBL DealsBL { get; set; }
		public IAccountBL AccountBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			bool status;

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

					var userAgents = await AccountBL.GetAgentsDetailsByIdsAsync(
															dealsTuple.Item1.Where(d => !string.IsNullOrEmpty(d.IdAgentBuy)).Select(deal => new StringValue { Value = deal.IdAgentBuy })
															.Union(dealsTuple.Item1.Where(dd => !string.IsNullOrEmpty(dd.IdAgentList)).Select(deal => new StringValue { Value = deal.IdAgentList })).Distinct());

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

				case GetLeadDeals:
				{
					var idLead = ActionParameters.GetInt("IdLead");
					var deals = DealController.GetLeadDeals(idLead, currentUser.Website.WebsiteUrl);
					return new ProcessActionResult
					{
						Status = deals != null,
						Data = new {deals}
					};
				}

				case ResendTestimonial:
				{
					var idDeal = ActionParameters.GetInt("IdDeal");
					var idTestimonial = ActionParameters.GetInt("IdTestimonial");
					status = TestimonialController.ResendTestimonial(idTestimonial);
					var testimonial = new Testimonial();
					if (status)
					{
						var testimonials = TestimonialController.GetTestimonials(idDeal);
						if (testimonials.Count > 0)
						{
							testimonial = testimonials.FirstOrDefault(test => test.IdTestimonial == idTestimonial);
						}
					}
					else
					{
						testimonial.ProcessStatus = -1;
					}

					return new ProcessActionResult
					{
						Status = status,
						Data = new {testimonial}
					};
				}

				case RequestTestimonial:
				{
					var idDeal = ActionParameters.GetInt("IdDeal");
					var idTestimonial = TestimonialController.RequestTestimonial(idDeal);
					var testimonial = new Testimonial();
					if (idTestimonial > 0)
					{
						var testimonials = TestimonialController.GetTestimonials(idDeal);
						if (testimonials.Count > 0)
						{
							testimonial = testimonials.FirstOrDefault(test => test.IdTestimonial == idTestimonial);
						}
					}
					else
					{
						testimonial.ProcessStatus = -1;
					}

					return new ProcessActionResult
					{
						Status = idTestimonial > 0,
						Data = new {testimonial}
					};
				}

				case GetTestimonial:
				{
					var testimonials = TestimonialController.GetTestimonials(ActionParameters.GetInt("IdDeal"));
					var testimonial = new Testimonial();
					if (testimonials.Count > 0)
					{
						testimonial = testimonials.OrderByDescending(test => test.DateCreated).FirstOrDefault();
					}
					else
					{
						testimonial.ProcessStatus = -10;
					}

					return new ProcessActionResult
					{
						//TODO check if the testimonials != null should be replaced with testimonials.Count>0
						Status = testimonials != null,
						Data = new {testimonial}
					};
				}

				case Detail:
				{
					var deal = await DealsBL.GetDealByIdDealAsync(ActionParameters.GetInt("idDeal"));

					if (deal != null)
					{
						var idAgents = new List<StringValue>();
						if (!string.IsNullOrEmpty(deal.IdAgentBuy))
							idAgents.Add(new StringValue { Value = deal.IdAgentBuy });

						if (!string.IsNullOrEmpty(deal.IdAgentList))
							idAgents.Add(new StringValue { Value = deal.IdAgentList });

						if (idAgents.Count > 0)
						{
							var userAgents = await AccountBL.GetAgentsDetailsByIdsAsync(idAgents);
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
							Data = new {deal}
						};
					}

					return new ProcessActionResult
					{
						Status = false,
						Data = null
					};
				}

				case AddDeal:
				{
					var startDate = ActionParameters.GetDateTimeOrNull("StartDate");
					var closingDate = ActionParameters.GetDateTimeOrNull("EndDate");
					status = DealController.AddDeal(
						currentUser.IdAppUser,
						ActionParameters.GetInt("IdLead"),
						ActionParameters.GetString("IdListing"),
						ActionParameters.GetIntOrNull("IdDealStatus"),
						ActionParameters.GetString("DisplayAddress"),
						ActionParameters.GetDouble("ListingPrice"),
						ActionParameters.GetString("MLSID"),
						ActionParameters.GetDouble("ContractPrice"),
						startDate,
						closingDate,
						ActionParameters.GetInt("IdDealSide"),
						ActionParameters.GetInt("IdAgentBuy"),
						ActionParameters.GetString("IdAgentList"),
						ActionParameters.GetIntOrNull("IdDealType"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Deal has been created" : "Error creating deal"
					};
				}

				case UpdateDeal:
				{
					var startDate = ActionParameters.GetDateTimeOrNull("StartDate");
					var closingDate = ActionParameters.GetDateTimeOrNull("EndDate");
					status = DealController.UpdateDeal(
						ActionParameters.GetInt("IdDeal"),
						ActionParameters.GetIntOrNull("IdLead"),
						ActionParameters.GetIntOrNull("IdDealStatus"),
						ActionParameters.GetDoubleOrNull("ListingPrice"),
						ActionParameters.GetDoubleOrNull("ContractPrice"),
						startDate,
						closingDate,
						ActionParameters.GetString("DealSide"),
						ActionParameters.GetString("IdAgentBuy"),
						ActionParameters.GetString("IdAgentList"),
						ActionParameters.GetDoubleOrNull("CommissionBuy"),
						ActionParameters.GetDoubleOrNull("CommissionList"),
						ActionParameters.GetIntOrNull("IdDealType"),
						ActionParameters.GetString("PaidDate"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Deal has been updated" : "Error updating deal"
					};
				}

				case DeleteDeal:
				{
					status = DealController.DeleteDeal(ActionParameters.GetInt("IdDeal"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error deleting deal",
						Data = null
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