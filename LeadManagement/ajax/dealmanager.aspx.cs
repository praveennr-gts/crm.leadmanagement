using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;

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

				String returnValue = "";
				bool status = false;
				ProcessActionResult actionResult;
				switch (Action)
				{
					case PageAction.GetLeadDeals:
						{
							int idlead = ActionParameters.GetInt("IdLead");
							List<Deal> deals = DealController.GetLeadDeals(idlead, currentUser.Website.WebsiteUrl);
							actionResult = new ProcessActionResult { Status = (deals != null), Data = new { deals = deals } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.ResendTestimonial:
						{
							int iddeal = ActionParameters.GetInt("IdDeal");
							int idTestimonial = ActionParameters.GetInt("IdTestimonial");
							status = TestimonialController.ResendTestimonial(idTestimonial);
							Testimonial t = new Testimonial();
							if (status)
							{
								List<Testimonial> testimonials = TestimonialController.GetTestimonials(iddeal);

								if (testimonials.Count > 0)
								{
									t = testimonials.Where(T => T.IdTestimonial == idTestimonial).FirstOrDefault();
								}
							}
							else
							{
								t.ProcessStatus = -1;
							}

							actionResult = new ProcessActionResult { Status = status, Data = new { testimonial = t } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.RequestTestimonial:
						{
							int iddeal = ActionParameters.GetInt("IdDeal");
							int idTestimonial = TestimonialController.RequestTestimonial(iddeal);
							Testimonial t = new Testimonial();
							if (idTestimonial > 0)
							{
								List<Testimonial> testimonials = TestimonialController.GetTestimonials(iddeal);
								if (testimonials.Count > 0)
								{
									t = testimonials.Where(T => T.IdTestimonial == idTestimonial).FirstOrDefault();
								}
							}
							else
							{
								t.ProcessStatus = -1;
							}

							actionResult = new ProcessActionResult { Status = (idTestimonial > 0), Data = new { testimonial = t } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.GetTestimonial:
						{
							List<Testimonial> testimonials = TestimonialController.GetTestimonials(ActionParameters.GetInt("IdDeal"));
							Testimonial t = new Testimonial();
							if (testimonials.Count > 0)
							{
								t = testimonials.OrderByDescending(T => T.DateCreated).FirstOrDefault();
							}
							else
							{
								t.ProcessStatus = -10;
							}

							actionResult = new ProcessActionResult { Status = (testimonials != null), Data = new { testimonial = t } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.ViewAll:
						{
							ExceptionLogger.LogException(new CRMException("start getting deals "));
							var recordsFrom = ActionParameters.GetIntOrNull("from");
							var recordsTo = ActionParameters.GetIntOrNull("to");
							var searchTerm = ActionParameters.GetString("SearchTerm");
							var orderBy = ActionParameters.GetString("OrderBy");
							var orderAscending = ActionParameters.GetBoolorNull("OrderAscending");
							var dealStatus = ActionParameters.GetIntOrNull("DealStatus");
							var channel = ActionParameters.GetIntOrNull("Channel");
							var startDate = ActionParameters.GetDateTimeOrNull("startDate");
							if (startDate != null)
							{
								startDate = (DateTime)startDate;
							}
							var endDate = ActionParameters.GetDateTimeOrNull("endDate");
							if (endDate != null)
							{
								endDate = (DateTime)endDate;
							}
							var contactTypes =
								(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)
									LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"),
										typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>));

							var dealsTuple = DealController.GetDeals(recordsFrom, recordsTo, searchTerm, orderBy, orderAscending, dealStatus,
								channel, startDate, endDate, contactTypes);
							//populate the names
							ExceptionLogger.LogException(new CRMException("end getting deals "));
							ExceptionLogger.LogException(
								new CRMException("start getting NameAgentBuy, NameAgentList and lead name for each deal"));

							foreach (Deal d in dealsTuple.Item1)
							{
								d.NameAgentBuy = "";
								if (!String.IsNullOrEmpty(d.IdAgentBuy))
								{

									AgentInfo agentInfo =
										LeadManagementHelper.AgentLookupById(userAgents, d.IdAgentBuy);
									d.NameAgentBuy = agentInfo.AgentName;
								}
								d.NameAgentList = "";
								if (!String.IsNullOrEmpty(d.IdAgentList))
								{
									AgentInfo agentInfo = LeadManagementHelper.AgentLookupById(userAgents, d.IdAgentList);
									d.NameAgentList = agentInfo.AgentName;
								}
							}
							ExceptionLogger.LogException(
								new CRMException("start getting NameAgentBuy, NameAgentList and lead name for each deal"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new { deals = dealsTuple.Item1, totalResults = dealsTuple.Item2 }
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.Detail:
						{
							//TODO: refactor to return ProcessActionResult


							// Deal d = DealController.GetDeal(ActionParameters.GetInt("idDeal"));
							var d = await DealsBL.GetDealByIdDealAsync(ActionParameters.GetInt("idDeal"));

							if (d != null)
							{
								
								d.NameAgentBuy = "";
								if (!String.IsNullOrEmpty(d.IdAgentBuy))
								{
									AgentInfo agentInfo =
										LeadManagementHelper.AgentLookupById(userAgents, d.IdAgentBuy);
									d.NameAgentBuy = agentInfo.AgentName;
								}
								d.NameAgentList = "";
								if (!String.IsNullOrEmpty(d.IdAgentList))
								{
									AgentInfo agentInfo =
										LeadManagementHelper.AgentLookupById(userAgents, d.IdAgentList);
									d.NameAgentList = agentInfo.AgentName;
								}
								
								if (d.LeadContactData != null)
								{
									d.LeadName = StringFormatters.JoinStrings(new[] { d.LeadContactData.FirstName, d.LeadContactData.LastName });
								}

								actionResult = new ProcessActionResult { Status = true, Data = new { deal = d } };
								returnValue = LeadManagementHelper.Serialize(actionResult);
							}
							break;
							
						}


					#region AddDeal

					case PageAction.AddDeal:
						{
							var startDate = ActionParameters.GetDateTimeOrNull("StartDate");
							if (startDate != null)
							{
								startDate = (DateTime)startDate;
							}
							var closingDate = ActionParameters.GetDateTimeOrNull("EndDate");
							if (closingDate != null)
							{
								closingDate = (DateTime)closingDate;
							}

							status = DealController.AddDeal(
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

					#endregion

					case PageAction.UpdateDeal:
						{
							var startDate = ActionParameters.GetDateTimeOrNull("StartDate");
							if (startDate != null)
							{
								startDate = (DateTime)startDate;
							}
							var closingDate = ActionParameters.GetDateTimeOrNull("EndDate");
							if (closingDate != null)
							{
								closingDate = (DateTime)closingDate;
							}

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
								Message = status ? "" : "Error deleting deal",
								Data = null
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

				}

				if (!Response.IsClientConnected) return;
				// TODO: enable for loader testing and then remove it!
				// Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
				returnValue = returnValue.Trim();
				Response.Write(returnValue);
			}));
		}
	}
}