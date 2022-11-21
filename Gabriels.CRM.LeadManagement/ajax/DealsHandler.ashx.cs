using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Testimonials;
using Gabriels.CRM.BusinessLayer.Entities.Testimonials;

namespace LeadManagement.ajax
{
	public class DealsHandler : AjaxHandler
	{
		internal const string GetDealTypesStatuses = "GetDealTypesStatuses";
		internal const string GetDealSides = "GetDealSides";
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
		public ITestimonialBL TestimonialBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			bool status;

			switch (action)
			{
				case GetDealTypesStatuses:
				{
					var dealTypes = await DealsBL.GetDealTypesStatusesAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new {dealTypes}
					};
				}

				case GetDealSides:
				{
					var dealSides = await DealsBL.GetDealSidesAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new { dealSides }
					};
				}

				case GetDeals:
				{
					var recordsFrom = ActionParameters.GetIntOrNull("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");
					var searchTerm = ActionParameters.GetString("SearchTerm");
					var orderBy = ActionParameters.GetString("OrderBy");
					var orderAscending = ActionParameters.GetBoolOrNull("OrderAscending");
					var idDealStatus = ActionParameters.GetIntOrNull("IdDealStatus");
					var idDealType = ActionParameters.GetIntOrNull("IdDealType");
					var startDate = ActionParameters.GetDateTimeOrNull("startDate");
					var endDate = ActionParameters.GetDateTimeOrNull("endDate");

					var contactTypes = (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)
						LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"),
							typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>));

					var dealsTuple = await DealsBL.GetDealsAsync(recordsFrom, recordsTo, searchTerm, orderBy,
						orderAscending, idDealStatus, idDealType, startDate, endDate, contactTypes);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {deals = dealsTuple.Item1, totalResults = dealsTuple.Item2}
					};
				}

				case GetLeadDeals:
				{
					var idLead = ActionParameters.GetInt("IdLead");
					var deals = await DealsBL.GetDealsByIdLeadAsync(idLead);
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
					status = await TestimonialBL.ResendTestimonialAsync(idTestimonial);
					var testimonial = new Testimonial();
					if (status)
					{
						var testimonials = (await TestimonialBL.GetTestimonialsAsync(idDeal)).ToList();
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
					var idTestimonial = await TestimonialBL.RequestTestimonialAsync(idDeal);
					var testimonial = new Testimonial();
					if (idTestimonial > 0)
					{
						var testimonials = (await TestimonialBL.GetTestimonialsAsync(idDeal)).ToList();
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
					var testimonials = (await TestimonialBL.GetTestimonialsAsync(ActionParameters.GetInt("IdDeal"))).ToList(); 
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
						Status = testimonials.Count > 0,
						Data = new {testimonial}
					};
				}

				case Detail:
				{
					var deal = await DealsBL.GetDealByIdDealAsync(ActionParameters.GetInt("idDeal"));
					status = (deal != null);
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error retrieving deal",
						Data = status ? new {deal} : null
					};
				}

				case AddDeal:
				{
					var startDate = ActionParameters.GetDateTimeOrNull("StartDate");
					var closingDate = ActionParameters.GetDateTimeOrNull("EndDate");
					var displayAddress = ActionParameters.GetString("DisplayAddress");
					status = await DealsBL.AddDealAsync(
						currentUser.IdAppUser,
						ActionParameters.GetInt("IdLead"),
						ActionParameters.GetIntOrNull("IdReferralAgent"),
						ActionParameters.GetString("IdListing"),
						ActionParameters.GetIntOrNull("IdDealStatus"),
						string.IsNullOrEmpty(displayAddress) ? "" : displayAddress,
						ActionParameters.GetDouble("ListingPrice"),
						ActionParameters.GetString("MLSID"),
						ActionParameters.GetDouble("ContractPrice"),
						startDate,
						closingDate,
						ActionParameters.GetInt("IdDealSide"),
						(List<StringValue>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("IdsAgentBuy", "[]"), typeof(List<StringValue>)),
						(List<StringValue>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("IdsAgentList", "[]"), typeof(List<StringValue>)),
						ActionParameters.GetIntOrNull("IdDealType"),
						ActionParameters.GetDoubleOrNull("ReferralAmount"),
						ActionParameters.GetDecimalOrNull("ReferralRate"),
						ActionParameters.GetDoubleOrNull("CommissionBuy"),
						ActionParameters.GetDoubleOrNull("CommissionList"),
						ActionParameters.GetString("PaidDate"));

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
					status = await DealsBL.UpdateDealAsync(
						ActionParameters.GetInt("IdDeal"),
						ActionParameters.GetIntOrNull("IdLead"),
						ActionParameters.GetIntOrNull("IdReferralAgent"),
						ActionParameters.GetIntOrNull("IdDealStatus"),
						ActionParameters.GetDoubleOrNull("ListingPrice"),
						ActionParameters.GetDoubleOrNull("ContractPrice"),
						startDate,
						closingDate,
						ActionParameters.GetIntOrNull("IdDealSide"),
						(List<StringValue>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("IdsAgentBuy", "[]"), typeof(List<StringValue>)),
						(List<StringValue>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("IdsAgentList", "[]"), typeof(List<StringValue>)),
						ActionParameters.GetDoubleOrNull("CommissionBuy"),
						ActionParameters.GetDoubleOrNull("CommissionList"),
						ActionParameters.GetIntOrNull("IdDealType"),
						ActionParameters.GetString("PaidDate"),
						ActionParameters.GetDoubleOrNull("ReferralAmount"),
						ActionParameters.GetDecimalOrNull("ReferralRate"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Deal has been updated" : "Error updating deal"
					};
				}

				case DeleteDeal:
				{
					status = await DealsBL.DeleteDeal(ActionParameters.GetInt("IdDeal"));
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