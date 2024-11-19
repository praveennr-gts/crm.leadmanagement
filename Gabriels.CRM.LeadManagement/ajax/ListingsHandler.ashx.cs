using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Calendar;
using Gabriels.CRM.BusinessLayer.ComingSoonPropertyWebsite;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.EnterListings;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.ListingNotes;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Listings.Expense;
using Gabriels.CRM.BusinessLayer.Listings.Instructions;
using Gabriels.CRM.BusinessLayer.Listings.MarketingRequests;
using Gabriels.CRM.BusinessLayer.Listings.Showings;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Configuration;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using Contact = Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact;
using ContactCompany = Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactCompany;
using ContactEmail = Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail;
using ContactPhone = Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone;
using ContactType = Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType;
using ListingFilterType = Gabriels.CRM.BusinessLayer.Entities.Enums.ListingFilterType;
using pw = Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;

namespace LeadManagement.ajax
{
	public class ListingsHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string ViewMyListings = "ViewMyListings";
		internal const string ViewCompanyListings = "ViewCompanyListings";
		internal const string ViewSoldListings = "ViewSoldListings";
		internal const string GetListingByMlsId = "GetListingByMLSId";
		internal const string AddShowing = "AddShowing";
		internal const string AddPocketListing = "AddPocketListing";
		internal const string UpdatePocketListing = "UpdatePocketListing";
		internal const string GetPropertyWebsite = "GetPropertyWebsite";
		internal const string EnhanceListing = "EnhanceListing";
		internal const string GetListingMultimedia = "GetListingMultimedia";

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
		private const string ViewAll = "ViewAll";
		private const string PocketListingDetail = "PocketListingDetail";
		private const string UpdateListingNote = "UpdateListingNote";
		private const string DeleteListingNote = "DeleteListingNote";
		private const string GetListingNotes = "GetListingNotes";
		private const string AddListingNote = "AddListingNote";
		private const string DeleteListingExpense = "DeleteListingExpense";
		private const string AddListingExpense = "AddListingExpense";
		private const string GetListingExpense = "GetListingExpense";
		private const string GetListingCalendarEvents = "GetListingCalendarEvents";
		private const string GetSearchFilters = "GetSearchFilters";
		private const string GetInstructions = "GetInstructions";
		private const string GetShowings = "GetShowings";
		private const string GetAllShowings = "GetAllShowings";
		private const string UpdateInstructions = "UpdateInstructions";
		private const string UpdateShowing = "UpdateShowing";
		private const string DeleteShowing = "DeleteShowing";
		private const string DeletePocketListing = "DeletePocketListing";
		private const string RequestMarketingPackage = "RequestMarketingPackage";
		private const string GetListingMarketingRequest = "GetListingMarketingRequest";
		private const string GetShowingAgents = "GetShowingAgents";
		private const string MatchActiveListing = "MatchActiveListing";
		private const string Deactivate = "Deactivate";
		private const string GetMatchedActiveListings = "GetMatchedActiveListings";
		private const string GetComingSoonPropertyWebsite = "GetComingSoonPropertyWebsite";
		private const string CreateComingSoonPropertyWebsiteRequest = "CreateComingSoonPropertyWebsiteRequest";
		private const string CreatePropertyWebsiteRequest = "CreatePropertyWebsiteRequest";
		private const string GetPropertyWebsiteThemes = "GetPropertyWebsiteThemes";
		private const string GetPropertyWebsiteForMainNav = "GetPropertyWebsiteForMainNav";
		private const string ExtendPropertyWebsiteExpirationDate = "ExtendPropertyWebsiteExpirationDate";
		private const string AppendRecordLookup = "AppendRecordLookup";
		private const string GetMarketPulseData = "GetMarketPulseData";
		private const string ViewContractSignedListings = "ViewContractSignedListings";
		private const string ViewTemporaryOffMarketListings = "ViewTemporaryOffMarketListings";
		private const string ViewMlsListings = "ViewMlsListings";
		private const string ViewSirNetworkListings = "ViewSIRNetworkListings";
		private const string ViewSharedListings = "ViewSharedListings";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public IListingsBL ListingsBL { get; set; }
		public IListingSearchFiltersBuilder ListingSearchFiltersBuilder { get; set; }
		public IContactsBL ContactsBL { get; set; }
		public IPropertyWebsiteBL PropertyWebsiteBL { get; set; }
		public IComingSoonPropertyWebsiteBL ComingSoonPropertyWebsiteBL { get; set; }
		public IAccountBL AccountBL { get; set; }
		public IListingNotesBL ListingNotesBL { get; set; }
		public ICalendarBL CalendarBL { get; set; }
		public IListingInstructionsBL ListingInstructionsBL { get; set; }
		public IListingShowingsBL ListingShowingsBL { get; set; }
		public IListingExpenseBL ListingExpenseBL { get; set; }
		public IListingMarketingRequestBL ListingMarketingRequestBL { get; set; }
		public IEnterListingsBL EnterListingsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			ProcessActionResult result;
			var status = false;

			switch (action)
			{
				case GetListingExpenseCategories:
				{
					var idWebsite = ApplicationUserProvider.GetApplicationUser().Website.IdWebsite;
					var listingExpenseCategories = await ListingExpenseBL.GetListingExpenseCategoriesByIdWebsiteAsync(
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
					var listingForDailyQuickLookAsync =
						await ListingsBL.AddRemoveListingForDailyQuickLookAsync(idListing);
					return new ProcessActionResult
					{
						Status = listingForDailyQuickLookAsync > 0,
						Message = listingForDailyQuickLookAsync > 0 ? "Success" : "Error"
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
					var listingForCrossMarketingAsync = await ListingsBL.AddRemoveListingForCrossMarketingAsync(
						idListing, ActionParameters.GetInt("isSharedGlobally").Equals(1), idAppUsers, notificationData);

					return new ProcessActionResult
					{
						Status = listingForCrossMarketingAsync > 0,
						Message = listingForCrossMarketingAsync > 0 ? "Success" : "Error"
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
					var isAvailableForListingAsync = await ListingsBL.CheckIfCrossMarketingIsAvailableForListingAsync(
						ActionParameters.GetString("idListing"));
					return new ProcessActionResult
					{
						Status = true, Data = new {result = isAvailableForListingAsync}
					};
				}

				case CheckIfCrossMarketingListingIsShared:
				{
					var isSharedAsync = await ListingsBL.CheckIfCrossMarketingListingIsSharedAsync(
						ActionParameters.GetString("idListing"));
					return new ProcessActionResult
					{
						Status = true, Data = new {result = isSharedAsync}
					};
				}

				case GetCrossMarketingListings:
				{
					var listings = await ListingsBL.GetCrossMarketingListingsAsync();

					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new
						{
							listings = listings.Item1,
							totalListingCount = listings.Item2
						}
					};
				}

				case UpdateCrossMarketingEBlastDate:
				{
					var blastDateAsync = await ListingsBL.UpdateCrossMarketingEBlastDateAsync(
						ActionParameters.GetString("idListing"), ActionParameters.GetDateTimeOrNull("date"));
					return new ProcessActionResult
					{
						Status = blastDateAsync > 0, Message = blastDateAsync > 0 ? "Success" : "Error"
					};
				}

				#endregion

				case GetListingImpressionsReportData:
				{
					var listingImpressions = await ListingsBL.GetListingImpressionsReportDataAsync(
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
						Status = true, 
						Data = new {regionalCorporateAddress}
					};
				}

				//ajax/listings.aspx?action=ToCSV&filters=location=&priceMin=0&priceMax=500000&keyword=&beds=2&baths=3&channel=119604&openHouse=&dataSourceType=119212
				//The list of agents for filtered listings - if listings are to be downloaded as CSV then we will need more spec. page action definitions

				#region FilteredAgents and FilteredAgentsToCSV

				//case "FilteredAgentsToCSV":
				//case "FilteredAgents":
				//	{
				//		List<CSVAgentInfo> agents = currentUser.GetFilteredAgents(ActionParameters.GetString("agentFilter"));
				//		if (Action == PageAction.FilteredAgents)
				//		{
				//			result = new ProcessActionResult { Status = true, Data = new { filteredAgents = agents } };
				//			returnValue = LeadManagementHelper.Serialize(result);
				//		}
				//		else
				//		{
				//			returnValue = LeadManagementHelper.ToCsv<CSVAgentInfo>(",", agents,
				//								   new List<string> { "AdvertiserName",
				//				"AgentName",
				//				"AgentEmail1",
				//				"AgentPhone1",
				//				"AgentPhone2"
				//			});
				//		}

				//		break;
				//	}

				#endregion

				case ViewAll:
				{
					var type = ActionParameters.GetInt("type");
					result = new ProcessActionResult {Status = true};
					try
					{
						switch (type)
						{
							// active listing
							case (int)ListingType.Active:
							{
								if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewListings}))
								{
									throw new AuthorizationException();
								}

								var filteredListings = await ListingsBL.GetFilteredListingsAsync(
									ActionParameters.GetParameters(),
									fields: new[] {"description.details.full"}, excludeFields: true);

								result.Data = new
								{
									listings = filteredListings.Item1,
									totalListingCount = filteredListings.Item2
								};
								break;
							}

							// expired listings
							case (int)ListingType.Expired:
							{
								if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewExpiredListing}))
								{
									throw new AuthorizationException();
								}

								var searchByAddressTerm = ActionParameters.GetString("searchByAddressTerm");
								if (string.IsNullOrEmpty(searchByAddressTerm) &&
								    !FeatureConfiguration.IsFeatureEnabled("enableExpiredListingsOnLoad"))
								{
									result.Data = new
									{
										listings = new string[] { },
										totalListingCount = 0
									};
								}
								else
								{
									var filters = ActionParameters.GetParameters();
									filters.Add("channel", MetaTypeValue.Expired);
									filters.Add("agent", currentUser.CurrentContext.IdAgent);

									if (ActionParameters.Exists("showExclusive") &&
										ActionParameters.GetBool("showExclusive"))
									{
										filters.Add("office",
											currentUser.RecordType == RecordType.Agent || currentUser.CurrentContext.IdAccount > 0
												? currentUser.CurrentContext.IdAccount.ToString()
												: string.Join(",", (await AccountBL.GetOfficesForReassignAsync())
													.Select(officeInfo => officeInfo.IdAccount)));
									}

									var expiredListings = await ListingsBL.GetFilteredListingsAsync(filters);

									result.Data = new
									{
										listings = expiredListings.Item1,
										totalListingCount = expiredListings.Item2
									};
								}

								break;
							}

							// pocket listings
							case (int)ListingType.Pocket:
							{
								if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewPocketListing}))
								{
									throw new AuthorizationException();
								}

								var recordsFrom = ActionParameters.GetIntOrNull("from") ?? 0;
								var recordsTo = ActionParameters.GetIntOrNull("to") ?? 10;
								var showActive = ActionParameters.GetString("showActive"); //default value is null
								var searchTerm = ActionParameters.GetString("searchTerm"); //default value is null
								var orderBy = ActionParameters.GetString("orderBy") ?? "AddrCity";
								var orderAscending = ActionParameters.GetBoolOrNull("orderAscending") ?? true;

								var pocketListings = await ListingsBL.GetPocketListingsAsync(recordsFrom, recordsTo,
									showActive, searchTerm, orderBy, orderAscending);

								return new ProcessActionResult
								{
									Status = true,
									Data = new
									{
										PocketListings = pocketListings.Item1,
										TotalResults = pocketListings.Item2
									}
								};
							}

							// offline listings
							case (int)ListingType.Offline:
							{
								if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewOfflineListing}))
								{
									throw new AuthorizationException();
								}

								var offlineFilteredListings = await ListingsBL.GetFilteredListingsAsync(
									ActionParameters.GetParameters(),
									elasticSearchType: ElasticSearchType.OfflineListings);

								result.Data = new
								{
									listings = offlineFilteredListings.Item1,
									totalListingCount = offlineFilteredListings.Item2
								};
								break;
							}

							// local listings - based on agent's Primary County area
							case (int)ListingType.Local:
							{
								if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewLocalListings}))
								{
									throw new AuthorizationException();
								}

								var filters = ActionParameters.GetParameters();

								if (currentUser.ServiceAreas != null && currentUser.ServiceAreas.Count > 0)
								{
									var primaryServiceArea = currentUser.ServiceAreas[0].IdRegion;
									if (filters.ContainsKey("areas"))
									{
										var areas = Convert.ToString(filters["areas"]);
										filters.Remove("areas");
										filters.Add("areas", string.IsNullOrWhiteSpace(areas)
											? primaryServiceArea
											: $"{primaryServiceArea};{areas}");
									}
									else
									{
										filters.Add("areas", primaryServiceArea);
									}
								}

								var (listings, totalListingCount) = await ListingsBL.GetFilteredListingsAsync(
									filters, fields: new[] {"description.details.full"}, excludeFields: true);

								result.Data = new
								{
									listings, totalListingCount
								};
								break;
							}

							// case 5: sold listings?! - there's a lot of code on crm.resources that would need some attention/cleaning!
							default:
							{
								result.Data = new
								{
									listings = new string[] { },
									totalListingCount = 0
								};
								break;
							}
						}
					}
					catch (Exception ex)
					{
						result.Status = false;
						result.Data = new
						{
							listings = new List<string>(),
							totalListingCount = 0
						};
						ExceptionLogger.LogException(new CRMException(
							$"Listing:ViewAll {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
					}

					return result;
				}

				case ViewMyListings:
				{
					var type = ActionParameters.GetInt("type");
					var myListings = new Tuple<IEnumerable<ListingES>, int>(new List<ListingES>(), 0);

					try
					{
						if (type == (int)ListingType.Active) //active listing
						{
							if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewMylisting}))
							{
								throw new AuthorizationException();
							}

							var filters = ActionParameters.GetParameters();

							if (FeatureConfiguration.IsFeatureEnabled("enableViewTeamMembersListings"))
							{
								var idAgentsFromTeam = (await AccountBL.GetTeamMembersByIdAppUserForListingsAsync()).Select(agent => agent.IdAgent);
								filters.Add("idagentsfromteam", string.Join(",", idAgentsFromTeam));
							}

							var includeELforPWM = false;
							if (filters.ContainsKey("includeenterlisting") && Convert.ToBoolean(filters["includeenterlisting"]))
							{
								includeELforPWM = true;
								filters.Remove("includeenterlisting");
							}

							myListings = await ListingsBL.GetFilteredListingsAsync(
							filters, 
							ListingFilterType.AgentListings,
							fields: new[] { "description.details.full" }, excludeFields: true);

							if(includeELforPWM)
							{
								var keyword = filters["keyword"]?.ToString();
								var el = await EnterListingsBL.GetEnterListingsForPWMAsync(keyword ?? "");

								if(el.Any())
								{
									if(myListings.Item2 <= 0)
									{
										return new ProcessActionResult
										{
											Status = true,
											Data = new
											{
												totalListingCount = el.Count(),
												listings = el.ToList()
											}
										};
									}

									var allListings = myListings.Item1.Select(a => new pw.Listing
									{
										IdListing = a.IdListing,
										Address = a.Address,
										AddrDisplay = a.AddrDisplay,
										AddressDisplay = a.AddressDisplay,
										ListingType = (int)ListingType.Active,
										IsPropertyWebsiteAvailable = a.IsPropertyWebsiteAvailable ?? false
									}).ToList();

									allListings.AddRange(el.Where(l => !allListings.Any(i => i.IdListing == l.IdListing)));

									return new ProcessActionResult
									{
										Status = true,
										Data = new
										{
											totalListingCount = allListings.Count(),
											listings = allListings
										}
									};

								}
							}
						}
						else if (type == (int)ListingType.Offline)
						{
							if (!AuthorizationManager.UserHasPermissions(new[]
								{PermissionKey.ViewDbOfflineListing}))
							{
								throw new AuthorizationException();
							}

							var filters = ActionParameters.GetParameters();

							if (FeatureConfiguration.IsFeatureEnabled("enableViewTeamMembersListings"))
							{
								var idAgentsFromTeam = (await AccountBL.GetTeamMembersByIdAppUserForListingsAsync()).Select(agent => agent.IdAgent);
								filters.Add("idagentsfromteam", string.Join(",", idAgentsFromTeam));
							}

							myListings = await ListingsBL.GetFilteredListingsAsync(
								filters, 
								ListingFilterType.AgentListings, 
								ElasticSearchType.OfflineListings);
						}

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								totalListingCount = myListings.Item2,
								listings = myListings.Item1
							}
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Listing:ViewMyListings {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Data = new {totalListingCount = 0, listings = new List<string>()}
						};
					}
				}

				case ViewSharedListings:
				{
					try
					{
						if (!FeatureConfiguration.IsFeatureEnabled("enableSharedListings") ||
						!AuthorizationManager.IsUserAuthorized(PermissionKey.ViewSharedListings))
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "ErrorAuthorizingAction"
							};

						}

						var filters = ActionParameters.GetParameters();
						filters.Add("sharedListings", true);

						if (FeatureConfiguration.IsFeatureEnabled("enableViewTeamMembersListings"))
						{
							var idAgentsFromTeam = (await AccountBL.GetTeamMembersByIdAppUserForListingsAsync()).Select(agent => agent.IdAgent);
							filters.Add("idagentsfromteam", string.Join(",", idAgentsFromTeam));
						}

						var sharedListings = await ListingsBL.GetFilteredListingsAsync(
							filters,
							ListingFilterType.AgentListings,
							ActionParameters.GetInt("type") == 4 ? ElasticSearchType.OfflineListings : ElasticSearchType.Listings,
							new [] { "description.details.full" }, true);

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								totalListingCount = sharedListings.Item2,
								listings = sharedListings.Item1
							}
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Listing:ViewSharedListings {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Data = new { totalListingCount = 0, listings = new List<string>() }
						};
					}
				}

				case ViewCompanyListings:
				{
					var type = ActionParameters.GetInt("type");
					result = new ProcessActionResult();
					try
					{
						if (type == (int)ListingType.Active) //active listing
						{
							if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewCompanyListing}))
							{
								throw new AuthorizationException();
							}

							var filteredListings = await ListingsBL.GetFilteredListingsAsync(
								ActionParameters.GetParameters(),
								ListingFilterType.CompanyListings,
								fields: new[] {"description.details.full"}, excludeFields: true);

							result.Status = true;
							result.Data = new
							{
								totalListingCount = filteredListings.Item2,
								listings = filteredListings.Item1
							};
						}
					}
					catch (Exception ex)
					{
						result.Status = false;
						result.Data = new
						{
							totalListingCount = 0,
							listings = new List<string>()

						};
						ExceptionLogger.LogException(new CRMException(
							$"Listing:ViewCompanyListings {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
					}

					return result;
				}

				case ViewMlsListings:
					{
						var type = ActionParameters.GetInt("type");
						result = new ProcessActionResult();
						try
						{
							if (type == (int)ListingType.Active) //active listing
							{
								if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewMlsListing }))
								{
									throw new AuthorizationException();
								}

								var filteredListings = await ListingsBL.GetFilteredListingsAsync(
									ActionParameters.GetParameters(),
									ListingFilterType.MlsListings,
									fields: new[] {"description.details.full"}, excludeFields: true);

								result.Status = true;
								result.Data = new
								{
									totalListingCount = filteredListings.Item2,
									listings = filteredListings.Item1
								};
							}
						}
						catch (Exception ex)
						{
							result.Status = false;
							result.Data = new
							{
								totalListingCount = 0,
								listings = new List<Listing>()

							};
							ExceptionLogger.LogException(new CRMException(
								$"Listing:ViewMlsListings {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
						}

						return result;
					}

				case ViewSoldListings:
				{
					try
					{
						if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewSoldListings}))
						{
							throw new AuthorizationException();
						}

						var filters = ActionParameters.GetParameters();

						if (FeatureConfiguration.IsFeatureEnabled("enableViewTeamMembersListings"))
						{
							var idAgentsFromTeam = (await AccountBL.GetTeamMembersByIdAppUserForListingsAsync()).Select(agent => agent.IdAgent);
							filters.Add("idagentsfromteam", string.Join(",", idAgentsFromTeam));
						}

						var filteredListings = await ListingsBL.GetFilteredListingsAsync(filters,
							ListingFilterType.AgentSoldListings,
							fields: new[] {"description.details.full"}, excludeFields: true);

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								totalListingCount = filteredListings.Item2,
								listings = filteredListings.Item1
							}
						};	
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Listing:ViewSoldListings {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Data = new {totalListingCount = 0, listings = new List<string>()}
						};
					}
				}

				case ViewContractSignedListings:
				{
					try
					{
						if (!FeatureConfiguration.IsFeatureEnabled("enableContractSignedListings") ||
							!AuthorizationManager.IsUserAuthorized(PermissionKey.ViewContractSignedListing))
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "ErrorAuthorizingAction"
							};
						}

						var searchByAddressTerm = ActionParameters.GetString("searchByAddressTerm");
						if (string.IsNullOrEmpty(searchByAddressTerm) &&
							!FeatureConfiguration.IsFeatureEnabled("enableContractSignedListingsOnLoad"))
						{
							return new ProcessActionResult
							{
								Status = true,
								Data = new
								{
									totalListingCount = 0,
									listings = new List<string>()
								}
							};
						}

						var filters = ActionParameters.GetParameters();
						filters.Add("marketstatus", "Under Contract;Contract Pending");
						filters.Add("agent", currentUser.CurrentContext.IdAgent);

						var listings = await ListingsBL.GetFilteredListingsAsync(filters, ListingFilterType.AgentListings);

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								totalListingCount = listings.Item2,
								listings = listings.Item1
							}
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Listing:ViewContractSignedListings {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}",
							ex));
						return new ProcessActionResult
						{
							Status = false,
							Data = new
							{
								totalListingCount = 0,
								listings = new List<string>()
							}
						};

					}
				}

				case ViewTemporaryOffMarketListings:
				{
					try
					{
						if (!FeatureConfiguration.IsFeatureEnabled("enableTemporaryOffMarketListings") ||
							!AuthorizationManager.IsUserAuthorized(PermissionKey.ViewTemporaryOffMarketListing))
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "ErrorAuthorizingAction"
							};

						}

						var searchByAddressTerm = ActionParameters.GetString("searchByAddressTerm");
						if (string.IsNullOrEmpty(searchByAddressTerm) &&
							!FeatureConfiguration.IsFeatureEnabled("enableTemporaryOffMarketListingsOnLoad"))
						{
							return new ProcessActionResult
							{
								Status = true,
								Data = new
								{
									totalListingCount = 0,
									listings = new List<string>()
								}
							};
						}

						var filters = ActionParameters.GetParameters();
						filters.Add("marketstatus", "Temporarily Off Market");
						filters.Add("agent", currentUser.CurrentContext.IdAgent);

						var listings = await ListingsBL.GetFilteredListingsAsync(filters, ListingFilterType.AgentListings, ElasticSearchType.OfflineListings);

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								totalListingCount = listings.Item2,
								listings = listings.Item1
							}
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Listing:ViewContractSignedListings {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}",
							ex));
						return new ProcessActionResult
						{
							Status = false,
							Data = new
							{
								totalListingCount = 0,
								listings = new List<string>()
							}
						};
					}
				}

				case ViewSirNetworkListings:
				{
					try
					{
						if (!FeatureConfiguration.IsFeatureEnabled(FeatureFlags.EnableSIRNetworkListings) ||
						    !AuthorizationManager.IsUserAuthorized(PermissionKey.ViewSIRNetworkListings))
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "ErrorAuthorizingAction"
							};

						}

						var filters = ActionParameters.GetParameters();
						filters.Add("sirnetworklistings", true);
						filters.Add(FeatureFlags.IdAccountGroupForGLSListings.ToLowerInvariant(),
							currentUser.Configuration.Current.TryGetValue(
								FeatureFlags.IdAccountGroupForGLSListings, out var value)
								? value
								: null);

						var listings = await ListingsBL.GetFilteredListingsAsync(filters);

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								totalListingCount = listings.Item2,
								listings = listings.Item1
							}
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Listing:ViewSIRNetworkListings {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}",
							ex));
						return new ProcessActionResult
						{
							Status = false,
							Data = new
							{
								totalListingCount = 0,
								listings = new List<string>()
							}
						};
					}
				}

				case PocketListingDetail:
				{
					var pocketListingFilterKeys = new List<string> { "PropertyType", "Channel", "LifeStyle", "DataSourceType" };
					var pocketListingFilters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

					try
					{
						if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewPocketListing}))
						{
							throw new AuthorizationException();
						}

						var pocketListing = await ListingsBL.GetPocketListingByIdAsync(
							ActionParameters.GetInt("idlisting"));

						var searchFilters = await ListingSearchFiltersBuilder.GetSearchFiltersAsync(
							currentUser.WebsiteAccountHierarchy, 
							currentUser.CurrentContext.IdAccountGroup, 
							currentUser.CurrentContext.IdAccount,
							currentUser.Website.IdWebsite, 
							currentUser.ListingsQueryAccountFilterType);

						foreach(var filterKeys in pocketListingFilterKeys)
						{
							if (searchFilters.Any() && searchFilters.TryGetValue(filterKeys, out var filerKey))
							{
								var temp = filerKey.Select(keyValue => new KeyValuePair<string, string>(keyValue.Key,
									keyValue.Value.Split('|').Length > 1
										? keyValue.Value.Split('|')[0]
										: keyValue.Value)).ToList();
								pocketListingFilters[filterKeys] = temp;
							}
						}
						

						if (pocketListingFilters.Count <= 0)
						{
							return new ProcessActionResult
							{
								Status = false
							};
						}

						var context = await AccountBL.GetRenderContextAsync();
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								Listing = pocketListing,
								Filters = pocketListingFilters,
								ServiceUrl = LeadManagementHelper.FileServiceUrl,
								ContactInfo = new
								{
									ContactName = context["AgentName"],
									ContactPhone = context["AgentPhonePrimary"],
									ContactEmail = context["AgentEmail"],
								}
							}
						};

					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Listing:PocketListingDetail {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
						return new ProcessActionResult
						{
							Status = false, Data = new PocketListing()
						};
					}
				}

				case UpdateListingNote:
				{
					if (ActionParameters.GetInt("IdNote") != 0)
					{
						
						status = await ListingNotesBL.UpdateListingNoteAsync(ActionParameters.GetInt("IdNote"),
							ActionParameters.GetString("Note"), 
							ActionParameters.GetString("idlisting"));
						return new ProcessActionResult
						{
							Status = status,
							Data = null
						};
					}

					break;
				}

				case DeleteListingNote:
				{
					if (ActionParameters.GetInt("IdNote") != 0)
					{
						status = await ListingNotesBL.DeleteListingNoteAsync(ActionParameters.GetInt("IdNote"), ActionParameters.GetString("idlisting"));
						return new ProcessActionResult
						{
							Status = status,
							Data = null
						};
					}

					break;
				}

				case GetListingNotes:
				{
					if (!string.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
					{
						var notes = await ListingNotesBL.GetListingNotesAsync(ActionParameters.GetString("idlisting"));
						
						return new ProcessActionResult
						{
							Status = notes != null,
							Data = new {listingNotes = notes?.ToArray()}
						};
					}

					break;
				}

				case AddListingNote:
				{
					var noteCreated = await ListingNotesBL.AddListingNoteAsync(
					ActionParameters.GetString("Note"),
						ActionParameters.GetString("idlisting")
						);
					return new ProcessActionResult
					{
						Status = noteCreated
					};
				}

				case DeleteListingExpense:
				{
					if (ActionParameters.GetInt("idlistingexpense") != 0)
					{
						status = await ListingExpenseBL.DeleteListingExpenseAsync(
							ActionParameters.GetInt("idlistingexpense"));
						return new ProcessActionResult
						{
							Status = status,
							Data = null
						};
					}

					break;
				}

				case AddListingExpense:
				{
					var expense = await ListingExpenseBL.AddListingExpenseAsync(
						ActionParameters.GetString("idlisting"),
						ActionParameters.GetString("Date"),
						ActionParameters.GetString("Category"),
						ActionParameters.GetDouble("Amount"),
						ActionParameters.GetString("Comments"),
						ActionParameters.GetString("Attachments"));
					return new ProcessActionResult
					{
						Status = expense != null,
						Data = new {listingExpense = expense}
					};
				}

				case GetListingExpense:
				{
					if (!string.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
					{
						var expenses = (await ListingExpenseBL.GetListingExpensesAsync(
							ActionParameters.GetString("idlisting"))).ToList();

						return new ProcessActionResult
						{
							Status = expenses.Any(),
							Data = new
							{
								listingExpense = expenses,
								categories = expenses.Select(x => x.Category).Distinct()
							}
						};
					}

					break;
				}

				case GetListingCalendarEvents:
				{
					if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewCalendar }))
					{
						throw new AuthorizationException();
					}
					if (!string.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
					{
						var dripCalendarEvents = await CalendarBL.GetCalendarEventsAsync(
							ActionParameters.GetString("idlisting"));
						return new ProcessActionResult
						{
							Status = true,
							Data = new {DripCalendarEvents = dripCalendarEvents}
						};
					}

					break;
				}

				case GetListingByMlsId:
				{
					var idMLS = ActionParameters.GetString("idmls").ToLowerInvariant();
					var pipeline = ActionParameters.GetIntOrNull("pipeline") ?? 1;
					if (!string.IsNullOrEmpty(idMLS))
					{
						var listingByIdMls = await ListingsBL.GetListingByIdMLSAsync(idMLS, (ElasticSearchType)pipeline);
						return new ProcessActionResult
						{
							Status = listingByIdMls != null,
							Data = new {listing = listingByIdMls}
						};
					}

					break;
				}

				case GetSearchFilters:
				{
					var listingType = ActionParameters.GetString("listingType");
					var searchFilters = await ListingSearchFiltersBuilder.GetSearchFiltersAsync(
						currentUser.CurrentContext.AccountHierarchy, 
						currentUser.CurrentContext.IdAccountGroup, 
						currentUser.CurrentContext.IdAccount,
						currentUser.Website.IdWebsite, 
						currentUser.ListingsQueryAccountFilterType,
						!string.IsNullOrEmpty(listingType) ? listingType : "active");

					return new ProcessActionResult
					{
						Data = new {filters = searchFilters},
						Status = searchFilters.Count != 0
					};
				}

				case GetInstructions:
				{
					var instruct = await ListingInstructionsBL.GetInstructionsAsync(ActionParameters.GetString("idlisting"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new {instructions = instruct}
					};
				}

				case GetShowings:
				{
					var listingShowings = await ListingShowingsBL.GetShowingsAsync(
						ActionParameters.GetString("idlisting"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new {showings = listingShowings}
					};
				}

				case GetAllShowings:
				{
					var listingShowings = await ListingShowingsBL.GetAllShowingsAsync();
						return new ProcessActionResult
					{
						Status = true,
						Data = new {showings = listingShowings}
					};
				}

				case UpdateInstructions:
				{
					status = await ListingInstructionsBL.UpdateInstructionsAsync(
						ActionParameters.GetString("idlisting"),
						ActionParameters.GetString("ifActive") == "No" ? 'N' : 'Y',
						ActionParameters.GetString("ifVacant") == "No" ? 'N' : 'Y',
						ActionParameters.GetInt("showingInstruct"),
						ActionParameters.GetInt("entryInstruct"),
						ActionParameters.GetString("instructDetails"),
						ActionParameters.GetString("Note"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status
							? "Success updating showing instructions"
							: "Error updating showing instructions"
					};
				}

				case UpdateShowing:
				{
					var idContact = ActionParameters.GetInt("agentName");

					//create a new contact first and pass the id of a new contact 
					if (idContact == -1)
					{
						// showingAgent.IdContactGroup = 1;
						var showingAgent = new Contact
						{
							FirstName = ActionParameters.GetString("FirstName"),
							LastName = ActionParameters.GetString("LastName"),
							Emails = new List<ContactEmail>
							{
								new ContactEmail
								{
									Email = ActionParameters.GetString("Email"), Primary = true
								}
							},
							Phones = new List<ContactPhone>
							{
								new ContactPhone
								{
									Phone = ActionParameters.GetString("Phone"), Primary = true
								}
							},
							Company = new ContactCompany
							{
								Name = ActionParameters.GetString("Company")
							}
						};
						var contactResult = await ContactsBL.CreateContactAsync(showingAgent);
						idContact = contactResult.IdContact;
					}

					var updateStatus = await ListingShowingsBL.UpdateShowingAsync(
						ActionParameters.GetInt("IdShowing"),
						ActionParameters.GetString("startDate"),
						ActionParameters.GetString("endDate"),
						idContact,
						ActionParameters.GetInt("status"),
						ActionParameters.GetString("note"),
						ActionParameters.GetString("Buyer"));

					status = idContact > 0 && updateStatus;

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success updating showing " : "Error updating showing"
					};
				}

				case DeleteShowing:
				{
					status = await ListingShowingsBL.DeleteShowingAsync(ActionParameters.GetInt("idshowing"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Showing has been deleted" : "Error deleting showing"
					};
				}

				case AddShowing:
				{
					if (AuthorizationManager.IsUserAuthorized(PermissionKey.ScheduleShowings))
					{
						var idContact = ActionParameters.GetInt("agentName");
						if (idContact == -1)
						{
							//create a new contact first and pass the id of a new contact 
							// showingAgent.IdContactGroup = 1;
							var showingAgentContactType = new ContactType
							{
								IdContactType = (int) ContactTypeIds.ShowingAgent
							};
							var showingAgent = new Contact
							{
								ContactTypes = new List<ContactType> {showingAgentContactType},
								FirstName = ActionParameters.GetString("FirstName"),
								LastName = ActionParameters.GetString("LastName"),
								Emails = new List<ContactEmail>
								{
									new ContactEmail
									{
										Email = ActionParameters.GetString("Email"), Primary = true
									}
								},
								Phones = new List<ContactPhone>
								{
									new ContactPhone
									{
										Phone = ActionParameters.GetString("Phone"), Primary = true
									}
								},
								Company = new ContactCompany
								{
									Name = ActionParameters.GetString("Company")
								}
							};
							var contactResult = await ContactsBL.CreateContactAsync(showingAgent);
							idContact = contactResult.IdContact;
						}

						status = idContact >= 0 && await ListingShowingsBL.AddShowingAsync(
									ActionParameters.GetString("idlisting"),
									ActionParameters.GetString("startDate"),
									ActionParameters.GetString("endDate"),
									idContact,
									ActionParameters.GetInt("status"),
									ActionParameters.GetString("note"),
									ActionParameters.GetString("IdListingAgent"),
									ActionParameters.GetString("Buyer"));
					}

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success adding showing" : "Error adding showing"
					};
				}

				case AddPocketListing:
				{
					
					var pocketListingData = ActionParameters.GetString("PocketListing");
					ExceptionLogger.LogInfo(new CRMException($"AddPocketListing JSON [{pocketListingData}]"));

					var pocketListing = (PocketListing)LeadManagementHelper.Deserialize(pocketListingData, typeof(PocketListing));
					
					var idListing = await ListingsBL.CreatePocketListingAsync(pocketListing);
					return new ProcessActionResult
					{
						Status = true,
						Data = idListing,
					};
				}

				case DeletePocketListing:
				{
					status = await ListingsBL.DeletePocketListingAsync(ActionParameters.GetInt("idlisting"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Deleting Listing"
					};
				}

				case UpdatePocketListing:
				{
					var pocketListingData = ActionParameters.GetString("PocketListing");
					ExceptionLogger.LogInfo(new CRMException($"UpdatePocketListing JSON [{pocketListingData}]"));

					var pocketListing = (PocketListing)LeadManagementHelper.Deserialize(pocketListingData, typeof(PocketListing));

					status = await ListingsBL.UpdatePocketListingAsync(pocketListing);

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Updating Pocket Listing"
					};
				}

				case AppendRecordLookup:
				{
					status = await ListingShowingsBL.AppendRecordLookupAsync(
						ActionParameters.GetString("idlisting"),
						ActionParameters.GetString("thumbnail"),
						ActionParameters.GetString("channel"),
						ActionParameters.GetString("title"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success" : "Error"
					};
				}

				case RequestMarketingPackage:
				{
					status = await ListingMarketingRequestBL.CreateListingMarketingRequestAsync(
						ActionParameters.GetString("IdListing"),
						ActionParameters.GetString("MarketingRequestData"),
						ActionParameters.GetInt("Designer"),
						ActionParameters.GetString("Comments"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success" : "Error"
					};
				}

				case GetListingMarketingRequest:
				{
					if (!string.IsNullOrEmpty(ActionParameters.GetString("IdListing")))
					{
						var listingMarketingRequest = await ListingMarketingRequestBL.GetListingMarketingRequestAsync(
							ActionParameters.GetString("IdListing"));
						return new ProcessActionResult
						{
							Status = listingMarketingRequest != null,
							Data = new {marketingRequest = listingMarketingRequest}
						};
					}

					break;
				}

				case GetShowingAgents:
				{
					var showingAgents = (await ContactsBL.GetShowingAgentsAsync()).ToList()
						.OrderBy(contact => contact.FirstName).ToList();

					return new ProcessActionResult
					{
						Data = new {contacts = showingAgents},
						Message = string.Empty,
						Status = true
					};
				}

				case MatchActiveListing:
				{
					var idPocketListing = ActionParameters.GetInt("idPocketListing");
					var idListing = ActionParameters.GetString("idListing");
					if (idPocketListing == 0 || string.IsNullOrEmpty(idListing))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}

					try
					{
						await ComingSoonPropertyWebsiteBL.MatchActiveListingAsync(idPocketListing, idListing);
						return new ProcessActionResult
						{
							Status = true
						};
					}
					catch (Exception ex)
					{
						//error
						ExceptionLogger.LogException(new CRMException(
							$"MatchActiveListing {idPocketListing} with {idListing}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}
				}

				case Deactivate:
				{
					var idPocketListing = ActionParameters.GetInt("idPocketListing");
					if (idPocketListing == 0)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}

					try
					{
						await ComingSoonPropertyWebsiteBL.DeactivateAsync(idPocketListing);
						return new ProcessActionResult
						{
							Status = true
						};
					}
					catch (Exception ex)
					{
						//error
						ExceptionLogger.LogException(new CRMException($"Deactivate {idPocketListing}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}
				}

				case GetMatchedActiveListings:
				{
					var idPocketListing = ActionParameters.GetInt("idPocketListing");
					if (idPocketListing == 0)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}

					try
					{
						var listings = await ComingSoonPropertyWebsiteBL.GetMatchedActiveListingsAsync(idPocketListing);
						return new ProcessActionResult
						{
							Status = true,
							Data = new {listings}
						};
					}
					catch (Exception ex)
					{
						//error
						ExceptionLogger.LogException(new CRMException(
							$"GetMatchedActiveListings {idPocketListing}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}
				}

				case GetComingSoonPropertyWebsite:
				{
					var idPocketListing = ActionParameters.GetInt("idPocketListing");
					if (idPocketListing == 0)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}

					try
					{
						var comingSoonPropertyWebsite =
							await ComingSoonPropertyWebsiteBL.GetComingSoonPropertyWebsiteAsync(idPocketListing);
						return new ProcessActionResult
						{
							Status = true,
							Data = new {comingSoonPropertyWebsite}
						};
					}
					catch (Exception ex)
					{
						//error
						ExceptionLogger.LogException(new CRMException(
							$"GetComingSoonPropertyWebsite {idPocketListing}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}
				}

				case CreateComingSoonPropertyWebsiteRequest:
				{
					var idPocketListing = ActionParameters.GetInt("idPocketListing");
					//var idComingSoonPropertyWebsite = ActionParameters.GetInt("idComingSoonPropertyWebsite");
					var listingAddress = ActionParameters.GetString("listingAddress");
					var backgroundImageUrl = ActionParameters.GetString("backgroundImageUrl");
					var propertyNameHeadline = ActionParameters.GetString("propertyNameHeadline");
					var propertySubHeadline = ActionParameters.GetString("propertySubHeadline");
					var propertyDescriptionMinimal = ActionParameters.GetString("propertyDescriptionMinimal");
					var agentEmail = ActionParameters.GetString("AgentEmail");
					var autoResponderMessage = ActionParameters.GetString("autoresponderMessage");
					var includeInquiryEmailField = ActionParameters.GetBool("includeInquiryEmailField");
					var dateTimeToCountdownUnixTimeSeconds = ActionParameters.GetInt("dateTimeToCountdown");
					var timezone = ActionParameters.GetInt("Timezone");
					var domainName = ActionParameters.GetString("domainName");

					try
					{
						// TODO: add logic to validate for idComingSoonPropertyWebsite - recreate
						// add logic for countdown 
						if (idPocketListing == 0 || string.IsNullOrEmpty(backgroundImageUrl) ||
						    string.IsNullOrEmpty(propertyNameHeadline) ||
						    string.IsNullOrEmpty(propertySubHeadline) ||
						    string.IsNullOrEmpty(propertyDescriptionMinimal) ||
						    dateTimeToCountdownUnixTimeSeconds == 0)
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							};
						}

						var dateTimeToCountDown = new DateTime(1970, 1, 1, 0, 0, 0, 0);
						dateTimeToCountDown = dateTimeToCountDown.AddSeconds(dateTimeToCountdownUnixTimeSeconds);

						var comingSoonPropertyWebsite =
							await ComingSoonPropertyWebsiteBL.CreateComingSoonPropertyWebsiteRequestAsync(
								idPocketListing,
								listingAddress,
								backgroundImageUrl,
								propertyNameHeadline,
								propertySubHeadline,
								propertyDescriptionMinimal,
								agentEmail,
								autoResponderMessage,
								includeInquiryEmailField,
								dateTimeToCountDown,
								timezone,
								domainName
							);
						return new ProcessActionResult
						{
							Status = true,
							Data = new { comingSoonPropertyWebsite }
						};
					}
					catch (Exception ex)
					{
						//error
						ExceptionLogger.LogException(new CRMException(
							$"CreateComingSoonPropertyWebsiteRequest {idPocketListing}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Message = "Error processing request"
						};
					}
				}

				case CreatePropertyWebsiteRequest:
				{
					var idListing = ActionParameters.GetString("idlisting");
					var requestTypeValue = ActionParameters.GetIntOrNull("requestType");
					var requestType = PropertyWebsiteRequestType.Create;

					if (requestTypeValue.HasValue && Enum.IsDefined(typeof(PropertyWebsiteRequestType), requestTypeValue))
                    {
						requestType =  (PropertyWebsiteRequestType)requestTypeValue;
					}

					// handle the default on DB

					var listingType = ActionParameters.GetInt("listingtype");
					//var ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
					switch (listingType)
					{
						//offline listing
						case (int)ListingType.Offline:
							idListing += "-offline";
							break;
						case (int)ListingType.Pocket:
							idListing += "-pocket";
							break;
						//do we support the expired listings property website?
						case (int)ListingType.Expired:
							idListing += "-expired";
							break;
					}

					var idTemplate = ActionParameters.Exists("IdTemplate")
						? ActionParameters.GetInt("IdTemplate")
						: -1;
					var domainName = ActionParameters.GetString("domainName");
					var listingAddress = ActionParameters.GetString("listingAddress");					
					var subscriptionId = ActionParameters.GetString("subscriptionId");
					var primaryColor = ActionParameters.GetString("primaryColor");

					var propertyWebsite = await PropertyWebsiteBL.CreatePropertyWebsiteRequestAsync(
						requestType, idListing, listingAddress, domainName, idTemplate, primaryColor, subscriptionId);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {propertyWebsite}
					};
				}

				case GetPropertyWebsiteThemes:
				{
					var themes = await PropertyWebsiteBL.GetPropertyWebsiteThemesAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new { themes }
					};
				}

				case ExtendPropertyWebsiteExpirationDate:
				{
					var idPropertyWebsite = ActionParameters.GetInt("IdPropertyWebsite");
					var idListing = ActionParameters.GetString("IdListing");
					var listingAddress = ActionParameters.GetString("ListingAddress");

					try
					{
						if (!(ActionParameters.Exists("IdPropertyWebsite") && idPropertyWebsite > 0)
						    || string.IsNullOrEmpty(idListing)
						    || string.IsNullOrEmpty(listingAddress))
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							};
						}

						var propertyWebsite = await PropertyWebsiteBL.ExtendPropertyWebsiteExpirationDateAsync(
							idPropertyWebsite, idListing, listingAddress);

						return new ProcessActionResult
						{
							Status = true,
							Data = new { propertyWebsite }
						};
					}
					catch (Exception ex)
					{
						//error
						ExceptionLogger.LogException(new CRMException(
							$"ExtendPropertyWebsiteExpirationDate {idPropertyWebsite}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Message = "Error processing request"
						};

					}

				}

				case GetPropertyWebsite:
				{
					//ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
					var idListing = ActionParameters.GetString("idlisting");
					if (string.IsNullOrEmpty(idListing))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}

					var propertyWebsite = await PropertyWebsiteBL.GetPropertyWebsiteAsync(idListing);

					if (propertyWebsite != null &&
					    ConfigurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnablePropertyWebsitePayment) &&
					    Convert.ToDateTime(propertyWebsite.DateExpired) <= DateTime.Now)
					{
						propertyWebsite = null;
					}

					var themes = await PropertyWebsiteBL.GetPropertyWebsiteThemesAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new { propertyWebsite, themes }
					};
				}

				case GetPropertyWebsiteForMainNav:
				{
					var idListing = ActionParameters.GetStringOrNull("idListing");
					var hasPropertyWebsite = ActionParameters.GetBoolOrNull("hasPropertyWebsite");

					var filters = new Dictionary<string, object>();
					var fields = new[]
					{
						"id",
						"addresses.countryISO3",
						"addresses.city",
						"addresses.stateAbbreviation",
						"addresses.zip",
						"addresses.street",
						"meta.website",
						"features.bedrooms",
						"features.baths"
					};

					if (!string.IsNullOrEmpty(idListing))
					{
						filters.Add("idlistings", idListing);
						hasPropertyWebsite = null;
					}

					var (myListings, totalListings) = await ListingsBL.GetFilteredListingsAsync(
						filters, ListingFilterType.AgentListings, ElasticSearchType.Listings, fields);

					var el = await EnterListingsBL.GetEnterListingsForPWMAsync("");
					var allListings = new List<ListingES>();
					if (el.Any())
					{
						allListings = el.Select(a => new ListingES
                        {
                           IdListing = a.IdListing,
                           Address = a.Address,
                           AddrDisplay = a.AddrDisplay,
                           AddressDisplay = a.AddressDisplay,                               
                        }).ToList();
					}

					allListings.AddRange(myListings.Where(l => !allListings.Any(i => i.IdListing == l.IdListing)));

					if (allListings == null || allListings.Count <= 0)
					{
						return new ProcessActionResult
						{
							Status = true,
							Data = null
						};
					}

					var (propertyWebsiteData, listingData) = await PropertyWebsiteBL.GetPropertyWebsiteForMainNavAsync(
                        allListings, hasPropertyWebsite);

					return new ProcessActionResult
					{
						Status = true,
						Data = listingData == null && propertyWebsiteData == null
							? null
							: new
							{
								toUpdate = propertyWebsiteData,
								listingData = listingData == null
									? null
									: new
									{
										listingData.IdListing,
										listingData.Address,
										listingData.AddrDisplay,
										listingData.AddressDisplay,
										listingData.SeoURL
									}
							}
					};
				}

				case EnhanceListing:
				{
					var idListing = ActionParameters.GetString("idlisting");
					if (!string.IsNullOrEmpty(idListing))
					{
						if (ActionParameters.Exists("listingtype") && ActionParameters.GetInt("listingtype") == 4)
						{
							idListing += "-offline";
						}

						var jsonMultimedia = ActionParameters.GetString("multimedia");
						var commentsLong = ActionParameters.GetString("CommentsLong");
						var listingMultimedia = (List<TypeMultimedia>) LeadManagementHelper.Deserialize(
							jsonMultimedia, typeof(List<TypeMultimedia>));

						status = await ListingsBL.EnhanceListingAsync(idListing,
							HttpContext.Current.Request.UserHostAddress, listingMultimedia, commentsLong);

						return new ProcessActionResult
						{
							Status = status,
							Message = status
								? "Success updating listing multimedia"
								: "Error updating listing multimedia"
						};
					}

					break;
				}

				case GetListingMultimedia:
				{
					var idListing = ActionParameters.GetString("idlisting");
					var accountHierarchy = string.IsNullOrEmpty(ActionParameters.GetString("account"))
						? currentUser.CurrentContext.AccountHierarchy
						: ActionParameters.GetString("account");
					var photos = new List<string>();
					var virtualTour = string.Empty;
					var videoTour = string.Empty;
					if (!string.IsNullOrEmpty(idListing))
					{

						var multimedia = (await ListingsBL.GetListingMultimediaAsync(accountHierarchy, idListing))?.ToList();
						if (multimedia != null && multimedia.Any())
						{
							photos = multimedia.Where(p => p.Type == 1).Select(p => p.Path).ToList();

							var virtualTours = multimedia.Where(p => p.Type == 16).Select(p => p.Path).ToArray();
							if (virtualTours.Length == 1)
							{
								virtualTour = virtualTours[0];
							}

							var videos = multimedia.Where(p => p.Type == 32).Select(p => p.Path).ToArray();
							if (videos.Length == 1)
							{
								videoTour = videos[0];
							}
						}
					}

					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new
						{
							Photos = photos, VirtualTour = virtualTour, VideoTour = videoTour
						}
					};
				}

				case GetMarketPulseData:
				{
					if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewMarketPulseData }))
					{
						throw new AuthorizationException();
					}

					var zipcode = ActionParameters.GetString("zipcode");

					if (string.IsNullOrEmpty(zipcode))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters"
						};
					}

					var marketPulseDataResult = await ListingsBL.GetMarketPulseDataAsync(zipcode);
					return new ProcessActionResult
					{
						Status = true,
						Data = new { marketPulseDataResult },
						Message = string.Empty
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}

			if (!HttpContext.Current.Response.IsClientConnected)
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = "Error Processing Contacts - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Contacts."
			};
		}
	}
}