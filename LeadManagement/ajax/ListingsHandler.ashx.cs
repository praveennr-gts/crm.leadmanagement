using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.ComingSoonPropertyWebsite;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Utilities;
using Newtonsoft.Json;
using System.Web.SessionState;
using System.Web.UI;
using ContactType = Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType;
using Listing = Gabriels.CRM.LeadManagement.Listing;



namespace LeadManagement.ajax
{
	public class ListingsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetListingExpenseCategories = "GetListingExpenseCategories";
		private const string AddRemoveListingForCrossMarketing = "AddRemoveListingForCrossMarketing";
		private const string CheckIfCrossMarketingIsAvailableForListing = "CheckIfCrossMarketingIsAvailableForListing";
		private const string CheckIfCrossMarketingListingIsShared = "CheckIfCrossMarketingListingIsShared";
		private const string GetCrossMarketingListings = "GetCrossMarketingListings";
		private const string UpdateCrossMarketingEBlastDate = "UpdateCrossMarketingEBlastDate";
		private const string GetListingForCrossMarketing = "GetListingForCrossMarketing";
		private const string AddRemoveListingForDailyQuickLook = "AddRemoveListingForDailyQuickLook";
		private const string GetListingsDailyQuickLookConfig = "GetListingsDailyQuickLookConfig";
		private const string GetDailyQuickLookListingsByRegion = "GetDailyQuickLookListingsByRegion";
		private const string GetListingImpressionsReportData = "GetlistingImpressionsReportData";
		private const string GetRegionalCorporateAddress = "GetRegionalCorporateAddress";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public IListingsBL ListingsBL { get; set; }

		public IAccountBL AccountBL { get; set; }
		public IContactsBL ContactsBL { get; set; }
		public IPropertyWebsiteBL PropertyWebsiteBL { get; set; }
		public IComingSoonPropertyWebsiteBL ComingSoonPropertyWebsiteBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetListingExpenseCategories:
				{
					var idWebsite = ApplicationUserProvider.GetApplicationUser().Website.IdWebsite;
					var listingExpenseCategories = await ListingsBL.GetListingExpenseCategoriesByIdWebsiteAsync(
						idWebsite);
					return new ProcessActionResult
					{
						Status = true, Data = new {result = listingExpenseCategories}
					};
				}

				#region Daily QuickLook

				case AddRemoveListingForDailyQuickLook:
				{
					var idListing = ActionParameters.GetString("idListing");
					var result = await ListingsBL.AddRemoveListingForDailyQuickLookAsync(idListing);
					return new ProcessActionResult
					{
						Status = result > 0, Message = result > 0 ? "Success" : "Error"
					};
				}

				case GetListingsDailyQuickLookConfig:
				{
					var idListings = (List<string>) LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idListings"), typeof(List<string>));
					var listings = await ListingsBL.GetListingsDailyQuickLookConfigAsync(idListings);
					return new ProcessActionResult
					{
						Status = true,
						Data = new {listings}
					};
				}

				case GetDailyQuickLookListingsByRegion:
				{
					var region = ActionParameters.GetString("region");
					region = string.IsNullOrEmpty(region) ? null : region;
					var listings = await ListingsBL.GetDailyQuickLookListingsByRegionAsync(region);
					return new ProcessActionResult
					{
						Status = true, Data = new {listings}
					};
				}

				#endregion

				#region Cross Marketing

				case AddRemoveListingForCrossMarketing:
				{
					var sharedIdAppUsers = (ArrayList) ActionParameters.GetObject("idAppUsers");
					List<IntValue> idAppUsers;
					try
					{
						idAppUsers = sharedIdAppUsers.Cast<int>().Select(
							value => new IntValue {Value = value}).ToList();
					}
					catch (Exception)
					{
						return new ProcessActionResult
						{
							Status = false, Message = "Invalid 'idAppUsers' parameter."
						};
					}

					var idListing = ActionParameters.GetString("idListing");
					var renderData = new Dictionary<string, object>
					{
						{
							"forCrossMarketingListing", true
						},
						{
							"listingUrl",
							$"http://{HttpContext.Current.Request.Headers[HttpRequestHeader.Host.ToString()]}/listingdetail/{idListing}"
						}
					};
					var notificationData = LeadManagementHelper.Serialize(renderData);
					var result = await ListingsBL.AddRemoveListingForCrossMarketingAsync(idListing,
						ActionParameters.GetBool("isSharedGlobally"), idAppUsers, notificationData);

					return new ProcessActionResult
					{
						Status = result > 0, Message = result > 0 ? "Success" : "Error"
					};
				}

				case GetListingForCrossMarketing:
				{
					var idListing = ActionParameters.GetString("idListing");
					var listingForCrossMarketing = await ListingsBL.GetListingForCrossMarketingAsync(idListing);
					return new ProcessActionResult
					{
						Status = true, Message = "Success", Data = new {listingForCrossMarketing}
					};
				}

				case CheckIfCrossMarketingIsAvailableForListing:
				{
					var result = await ListingsBL.CheckIfCrossMarketingIsAvailableForListingAsync(
						ActionParameters.GetString("idListing"));
					return new ProcessActionResult
					{
						Status = true, Data = new {result}
					};
				}

				case CheckIfCrossMarketingListingIsShared:
				{
					var result = await ListingsBL.CheckIfCrossMarketingListingIsSharedAsync(
						ActionParameters.GetString("idListing"));
					return new ProcessActionResult
					{
						Status = true, Data = new {result}
					};
				}

				case GetCrossMarketingListings:
				{
					var eneRecords = await ListingsBL.GetCrossMarketingListingsAsync();
					var listings = eneRecords.Select(rec => new Listing(rec)).ToList();
					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new {listings, totalListingCount = listings.Count}
					};
				}

				case UpdateCrossMarketingEBlastDate:
				{
					var result = await ListingsBL.UpdateCrossMarketingEBlastDateAsync(
						ActionParameters.GetString("idListing"), ActionParameters.GetDateTimeOrNull("date"));
					return new ProcessActionResult
					{
						Status = result > 0, Message = result > 0 ? "Success" : "Error"
					};
				}

				#endregion

				case GetListingImpressionsReportData:
				{
					var listingImpressions = await ListingsBL.GetlistingImpressionsReportDataAsync(
						ActionParameters.GetString("idListing"),
						ActionParameters.GetInt("mode"),
						ActionParameters.GetDateTimeOrNull("startDate"),
						ActionParameters.GetDateTimeOrNull("endDate"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new {listingImpressionsReportData = listingImpressions}
					};
				}

				case GetRegionalCorporateAddress:
				{
					var regionalCorporateAddress = await ListingsBL.GetRegionalCorporateAddressAsync();

					return new ProcessActionResult
					{
						Status = true, Data = new {regionalCorporateAddress}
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