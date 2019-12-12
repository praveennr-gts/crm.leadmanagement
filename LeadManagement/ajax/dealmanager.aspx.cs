using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.LeadManagement;
using System;
using System.Linq;
using System.Web.UI;

namespace LeadManagement.ajax
{
    public class DealManager : BaseAjaxPage
	{
		public IContactsBL ContactsBL { get; set; }
		public IDealsBL DealsBL { get; set; }

		protected void Page_Load(object sender, EventArgs e)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				var currentUser = AuthenticationManager.CurrentUser;
				var userAgents = UserController.GetAgents();

				var returnValue = string.Empty;
				bool status;
				ProcessActionResult actionResult;
				switch (Action)
				{
					case PageAction.GetLeadDeals:
					{
						var idLead = ActionParameters.GetInt("IdLead");
						var deals = DealController.GetLeadDeals(idLead, currentUser.Website.WebsiteUrl);
						actionResult = new ProcessActionResult
						{
							Status = (deals != null), Data = new {deals}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ResendTestimonial:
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

						actionResult = new ProcessActionResult
						{
							Status = status, Data = new {testimonial}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.RequestTestimonial:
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

						actionResult = new ProcessActionResult
						{
							Status = (idTestimonial > 0), Data = new {testimonial}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetTestimonial:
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

						actionResult = new ProcessActionResult
						{
							//TODO check if the testimonials != null should be replaced with testimonials.Count>0
							Status = (testimonials != null), Data = new {testimonial}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.Detail:
					{
						//TODO: refactor to return ProcessActionResult
						// Deal d = DealController.GetDeal(ActionParameters.GetInt("idDeal"));
						var dealAsync = await DealsBL.GetDealByIdDealAsync(ActionParameters.GetInt("idDeal"));

						if (dealAsync != null)
						{
							dealAsync.NameAgentBuy = string.Empty;
							if (!string.IsNullOrEmpty(dealAsync.IdAgentBuy))
							{
								var agentInfo = LeadManagementHelper.AgentLookupById(userAgents, dealAsync.IdAgentBuy);
								dealAsync.NameAgentBuy = agentInfo.AgentName;
							}

							dealAsync.NameAgentList = string.Empty;
							if (!string.IsNullOrEmpty(dealAsync.IdAgentList))
							{
								var agentInfo = LeadManagementHelper.AgentLookupById(userAgents, dealAsync.IdAgentList);
								dealAsync.NameAgentList = agentInfo.AgentName;
							}

							actionResult = new ProcessActionResult
							{
								Status = true, Data = new {deal = dealAsync}
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
						}

						break;
					}

					case PageAction.AddDeal:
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

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Deal has been created" : "Error creating deal"
						};

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.UpdateDeal:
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

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Deal has been updated" : "Error updating deal"
						};

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.DeleteDeal:
					{
						status = DealController.DeleteDeal(ActionParameters.GetInt("IdDeal"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error deleting deal",
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}
				}

				if (!Response.IsClientConnected)
				{
					return;
				}

				// TODO: enable for loader testing and then remove it!
				// Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
				returnValue = returnValue.Trim();
				Response.Write(returnValue);
			}));
		}
	}
}