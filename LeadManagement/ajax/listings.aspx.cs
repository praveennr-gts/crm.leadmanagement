using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.ComingSoonPropertyWebsite;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.SessionState;
using System.Web.UI;
using ContactType = Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType;
using Listing = Gabriels.CRM.LeadManagement.Listing;

namespace LeadManagement.Includes.ajax
{
	public class Listings : BaseAjaxPage, IReadOnlySessionState
	{
		public IAccountBL AccountBL { get; set; }
		public IContactsBL ContactsBL { get; set; }
		public IListingsBL ListingsBL { get; set; }
		public IPropertyWebsiteBL PropertyWebsiteBL { get; set; }
		public IComingSoonPropertyWebsiteBL ComingSoonPropertyWebsiteBL { get; set; }

		protected void Page_Load(object Sender, EventArgs E)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				var currentUser = AuthenticationManager.CurrentUser;

				var returnValue = string.Empty;
				ProcessActionResult result;
				var status = false;

				switch (Action)
				{
					//ajax/listings.aspx?action=ToCSV&filters=location=&pricemin=0&pricemax=500000&keyword=&beds=2&baths=3&channel=119604&openhouse=&datasourcetype=119212
					//The list of agents for filtered listings - if listings are to be downloaded as CSV then we will need more spec. page action definitions

					#region FilteredAgents and FilteredAgentsToCSV

					//case PageAction.FilteredAgentsToCSV:
					//case PageAction.FilteredAgents:
					//	{
					//		List<CSVAgentInfo> agents = currentUser.GetFitleredAgents(ActionParameters.GetString("agentfilter"));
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

					case PageAction.ViewAll:
					{
						var type = ActionParameters.GetInt("type");
						var listings = new List<Listing>();
						result = new ProcessActionResult();
						try
						{
							long totalListingCount;
							KeyValuePair<long, List<Listing>> listingWithCount;
							switch (type)
							{
								//active listing
								case 1:
								{
									if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewListings}))
									{
										throw new AuthorizationException();
									}

									listingWithCount = ListingController.GetFilteredListings(ActionParameters);
									listings = listingWithCount.Value;
									totalListingCount = listingWithCount.Key;
									//reset comments long - we don't need them on frontend 

									foreach (var listing in listings)
									{
										listing.CommentsLong = string.Empty;
									}

									if (ActionParameters.GetInt("count") > 0)
									{
										listings = listings.Take(ActionParameters.GetInt("count")).ToList();
									}

									result.Status = true;
									result.Data = new
									{
										totalListingCount,
										listings = listings.ToArray()

									};
									break;
								}

								//expired listings
								case 2:
								{
									if (!AuthorizationManager.UserHasPermissions(new[]
										{PermissionKey.ViewExpiredListing}))
									{
										throw new AuthorizationException();
									}

									var addressDisplay = ActionParameters.GetString("addressDisplay");
									var loadedDaysAgo = 0;
									var showExclusive = ActionParameters.Exists("showExclusive") &&
														ActionParameters.GetBool("showExclusive");
									if (ActionParameters.Exists("loadedDaysAgo") &&
										ActionParameters.GetInt("loadedDaysAgo") >= 0)
									{
										loadedDaysAgo = ActionParameters.GetInt("loadedDaysAgo");
									}

									if (string.IsNullOrEmpty(addressDisplay) &&
										!FeatureConfiguration.IsFeatureEnabled("enableExpiredListingsOnLoad"))
									{
										result.Status = true;
										result.Data = new
										{
											totalListingCount = 0,
											listings = (new List<Listing>()).ToArray()

										};
									}
									else
									{
										listingWithCount = ListingController.GetExpiredListings(
											addressDisplay, showExclusive, loadedDaysAgo);
										listings = listingWithCount.Value;
										totalListingCount = listingWithCount.Key;
										if (ActionParameters.GetInt("count") > 0)
										{
											listings = listings.Take(ActionParameters.GetInt("count")).ToList();
										}

										result.Status = true;
										result.Data = new
										{
											totalListingCount,
											listings = listings.ToArray()

										};
									}

									break;
								}

								//pocket listings
								case 3:
								{
									if (!AuthorizationManager.UserHasPermissions(
										new[] {PermissionKey.ViewPocketListing}))
									{
										throw new AuthorizationException();
									}

									var pocketListings =
										(List<PocketListing>) await ListingsBL.GetPocketListingsAsync();
									if (pocketListings != null)
									{
										totalListingCount = pocketListings.Count;
										if (ActionParameters.GetInt("count") > 0)
										{
											pocketListings = pocketListings.Take(ActionParameters.GetInt("count"))
												.ToList();
										}

										result.Status = true;
										result.Data = new
										{
											totalListingCount,
											listings = pocketListings.ToArray()
										};
									}
									else
									{
										result.Status = false;
										result.Data = new
										{
											totalListingCount = 0,
											listings = (new List<PocketListing>()).ToArray()
										};
									}

									break;
								}

								case 4:
								{
									if (!AuthorizationManager.UserHasPermissions(new[]
										{PermissionKey.ViewOfflineListing}))
									{
										throw new AuthorizationException();
									}

									var offlineListingsResult = ListingController.GetFilteredListings(
										ActionParameters, pipelineType: PipelineType.OfflineListings);
									totalListingCount = offlineListingsResult.Key;
									listings = offlineListingsResult.Value;
									if (ActionParameters.GetInt("count") > 0)
									{
										listings = listings.Take(ActionParameters.GetInt("count")).ToList();
									}

									result.Status = true;
									result.Data = new
									{
										totalListingCount,
										listings = listings.ToArray()
									};
									break;
								}

								default:
								{
									result.Status = true;
									result.Data = new
									{
										totalListingCount = 0,
										listings = listings.ToArray()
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
								totalListingCount = 0,
								listings = new List<Listing>()
							};
							ExceptionLogger.LogException(new CRMException(
								$"Listing:ViewAll {LeadManagementHelper.Serialize(ActionParameters)}", ex));
						}

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.ViewMyListings:
					{
						var type = ActionParameters.GetInt("type");
						var myListings = new List<Listing>();
						long totalListingCount = 0;
						result = new ProcessActionResult();
						try
						{
							if (type == 1) //active listing
							{
								if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewMylisting}))
								{
									throw new AuthorizationException();
								}

								var listingWithCount = ListingController.GetFilteredListings(
									ActionParameters, ListingFilterType.AgentListings);
								myListings = listingWithCount.Value;
								totalListingCount = listingWithCount.Key;
								//reset comments long - we don't need them on frontend 

								foreach (var listing in myListings)
								{
									listing.CommentsLong = string.Empty;
								}
							}
							else if (type == 4)
							{
								if (!AuthorizationManager.UserHasPermissions(new[]
									{PermissionKey.ViewDbOfflineListing}))
								{
									throw new AuthorizationException();
								}

								var offlineListingsResult = ListingController.GetFilteredListings(
									ActionParameters, ListingFilterType.AgentListings, PipelineType.OfflineListings);
								totalListingCount = offlineListingsResult.Key;
								myListings = offlineListingsResult.Value;
							}

							if (ActionParameters.GetInt("count") > 0)
							{
								myListings = myListings.Take(ActionParameters.GetInt("count")).ToList();
							}

							result.Status = true;
							result.Data = new
							{
								totalListingCount = totalListingCount,
								listings = myListings.ToArray()
							};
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
								$"Listing:ViewMyListings {LeadManagementHelper.Serialize(ActionParameters)}", ex));
						}

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.ViewCompanyListings:
					{
						var type = ActionParameters.GetInt("type");
						result = new ProcessActionResult();
						try
						{
							if (type == 1) //active listing
							{
								if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewCompanyListing}))
								{
									throw new AuthorizationException();
								}

								var listingWithCount = ListingController.GetFilteredListings(
									ActionParameters, ListingFilterType.CompanyListings);
								var myListings = listingWithCount.Value;
								var totalListingCount = listingWithCount.Key;
								//reset comments long - we don't need them on frontend 

								foreach (var listing in myListings)
								{
									listing.CommentsLong = string.Empty;

								}

								if (ActionParameters.GetInt("count") > 0)
								{
									myListings = myListings.Take(ActionParameters.GetInt("count")).ToList();
								}

								result.Status = true;
								result.Data = new
								{
									totalListingCount = totalListingCount,
									listings = myListings.ToArray()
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
								$"Listing:ViewCompanyListings {LeadManagementHelper.Serialize(ActionParameters)}", ex));
						}

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.ViewSoldListings:
					{
						result = new ProcessActionResult();
						try
						{
							if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewSoldListings}))
							{
								throw new AuthorizationException();
							}

							long totalListingCount = 0;
							var listingWithCount = ListingController.GetFilteredListings(
								ActionParameters, ListingFilterType.AgentSoldListings);
							var soldListings = listingWithCount.Value;
							totalListingCount = listingWithCount.Key;
							foreach (var listing in soldListings)
							{
								listing.CommentsLong = string.Empty;
							}

							result.Status = true;
							result.Data = new
							{
								totalListingCount = totalListingCount,
								listings = soldListings.ToArray()
							};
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
								$"Listing:ViewSoldListings {LeadManagementHelper.Serialize(ActionParameters)}", ex));
						}

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.PocketListingDetail:
					{
						result = new ProcessActionResult();
						try
						{
							if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewPocketListing}))
							{
								throw new AuthorizationException();
							}

							var pocketListing = await ListingsBL.GetPocketListingByIdAsync(
								ActionParameters.GetInt("idlisting"));
							var filters = UserController.GetSearchFilters();
							var fileServiceUrl = LeadManagementHelper.FileServiceUrl;

							if (filters.Count > 0)
							{
								var context = UserController.GetRenderContext();
								result.Status = true;
								result.Data = new
								{
									Listing = pocketListing,
									Filters = filters,
									ServiceUrl = fileServiceUrl,
									ContactInfo = new
									{
										ContactName = context["AgentName"],
										ContactPhone = context["AgentPhonePrimary"],
										ContactEmail = context["AgentEmail"],
									}
								};
							}
							else
							{
								result.Status = false;
							}
						}
						catch (Exception ex)
						{
							result.Status = false;
							result.Data = new PocketListing();
							ExceptionLogger.LogException(new CRMException(
								$"Listing:PocketListingDetail {LeadManagementHelper.Serialize(ActionParameters)}", ex));
						}

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.UpdateListingNote:
					{
						if (ActionParameters.GetInt("IdNote") != 0)
						{
							status = ListingController.UpdateListingNote(ActionParameters.GetInt("IdNote"),
								ActionParameters.GetString("Note"), currentUser.IdUser);
							result = new ProcessActionResult
							{
								Status = status, Data = null
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.DeleteListingNote:
					{
						if (ActionParameters.GetInt("IdNote") != 0)
						{
							status = ListingController.DeleteListingNote(ActionParameters.GetInt("IdNote"));
							result = new ProcessActionResult
							{
								Status = status, Data = null
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.GetListingNotes:
					{
						if (!string.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
						{

							var notes = ListingController.GetListingNotes(ActionParameters.GetString("idlisting"));
							//for each note lookup agent name
							result = new ProcessActionResult
							{
								Status = notes != null, Data = new {listingNotes = notes?.ToArray()}
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.AddListingNote:
					{
						var noteCreated = ListingController.AddListingNote(
							ActionParameters.GetString("idlisting"),
							ActionParameters.GetString("Note"),
							currentUser.IdUser);
						result = new ProcessActionResult
						{
							Status = noteCreated
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.DeleteListingExpense:
					{
						if (ActionParameters.GetInt("idlistingexpense") != 0)
						{
							status = ListingController.DeleteListingExpense(
								ActionParameters.GetInt("idlistingexpense"));
							result = new ProcessActionResult
							{
								Status = status, Data = null
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.AddListingExpense:
					{
						var expense = ListingController.AddListingExpense(
							ActionParameters.GetString("idlisting"),
							ActionParameters.GetString("Date"),
							ActionParameters.GetString("Category"),
							ActionParameters.GetDouble("Amount"),
							ActionParameters.GetString("Comments"),
							ActionParameters.GetString("Attachments"));
						result = new ProcessActionResult
						{
							Status = expense != null, Data = new {listingExpense = expense}
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.GetListingExpense:
					{
						if (!string.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
						{
							var expenses = ListingController.GetListingExpenses(
								ActionParameters.GetString("idlisting"));

							result = new ProcessActionResult
							{
								Status = expenses != null,
								Data = new
								{
									listingExpense = expenses,
									categories = expenses?.Select(x => x.Category).Distinct()
								}
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.GetListingCalendarEvents:
					{
						if (!string.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
						{
							var dripCalendarEvents = CalendarController.GetCalendarEvents(
								ActionParameters.GetString("idlisting"));
							result = new ProcessActionResult
							{
								Status = true, Data = new {DripCalendarEvents = dripCalendarEvents}
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.GetListingByMLSId:
					{
						if (!string.IsNullOrEmpty(ActionParameters.GetString("idmls")))
						{
							var listingByIdMls = ListingController.GetListingByIdMLS(
								ActionParameters.GetString("idmls"),
								(PipelineType) ActionParameters.GetInt("pipeline"));
							result = new ProcessActionResult
							{
								Status = listingByIdMls != null, Data = new {listing = listingByIdMls}
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.GetSearchFilters:
					{
						var searchFilters = UserController.GetSearchFilters();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {filters = searchFilters},
							Status = searchFilters.Count != 0
						});
						break;
					}

					case PageAction.GetInstructions:
					{
						var instruct = ListingController.GetInstructions(ActionParameters.GetString("idlisting"));
						result = new ProcessActionResult
						{
							Status = true, Data = new {instructions = instruct}
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.GetShowings:
					{
						var listingShowings = ListingController.GetShowings(
							ActionParameters.GetString("idlisting"));
						result = new ProcessActionResult
						{
							Status = true, Data = new {showings = listingShowings}
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.GetAllShowings:
					{
						var listingShowings = ListingController.GetAllShowings();
						result = new ProcessActionResult
						{
							Status = true, Data = new {showings = listingShowings}
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.UpdateInstructions:
					{
						status = ListingController.UpdateInstructions(
							ActionParameters.GetString("idlisting"),
							ActionParameters.GetString("ifActive") == "No" ? 'N' : 'Y',
							ActionParameters.GetString("ifVacant") == "No" ? 'N' : 'Y',
							ActionParameters.GetInt("showingInstruct"),
							ActionParameters.GetInt("entryInstruct"),
							ActionParameters.GetString("instructDetails"),
							ActionParameters.GetString("Note"));
						result = new ProcessActionResult
						{
							Status = status,
							Message = status
								? "Success updating showing instructions"
								: "Error updating showing instructions"
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.UpdateShowing:
					{
						var idContact = ActionParameters.GetInt("agentName");
						//create a new contact first and pass the id of a new contact 
						if (idContact == -1)
						{
							// showingAgent.IdContactGroup = 1;
							var showingAgent = new Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact
							{
								FirstName = ActionParameters.GetString("FirstName"),
								LastName = ActionParameters.GetString("LastName"),
								Emails = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail>
								{
									new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail
									{
										Email = ActionParameters.GetString("Email"), Primary = true
									}
								},
								Phones = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone>
								{
									new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone
									{
										Phone = ActionParameters.GetString("Phone"), Primary = true
									}
								},
								Company = new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactCompany
								{
									Name = ActionParameters.GetString("Company")
								}
							};
							var contactResult = await ContactsBL.CreateContactAsync(showingAgent);
							idContact = contactResult.IdContact;
						}

						status = idContact > 0 && ListingController.UpdateShowing(
									ActionParameters.GetInt("IdShowing"),
									ActionParameters.GetString("startDate"),
									ActionParameters.GetString("endDate"),
									idContact,
									ActionParameters.GetInt("status"),
									ActionParameters.GetString("note"),
									ActionParameters.GetString("Buyer"));

						result = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success updating showing " : "Error updating showing"
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.DeleteShowing:
					{
						status = ListingController.DeleteShowing(ActionParameters.GetInt("idshowing"));
						result = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Showing has been deleted" : "Error deleting showing"
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.AddShowing:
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
								var showingAgent = new Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact
								{
									ContactTypes = new List<ContactType> {showingAgentContactType},
									FirstName = ActionParameters.GetString("FirstName"),
									LastName = ActionParameters.GetString("LastName"),
									Emails = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail>
									{
										new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail
										{
											Email = ActionParameters.GetString("Email"), Primary = true
										}
									},
									Phones = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone>
									{
										new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone
										{
											Phone = ActionParameters.GetString("Phone"), Primary = true
										}
									},
									Company = new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactCompany
									{
										Name = ActionParameters.GetString("Company")
									}
								};
								var contactResult = await ContactsBL.CreateContactAsync(showingAgent);
								idContact = contactResult.IdContact;
							}

							status = idContact >= 0 && ListingController.AddShowing(
										ActionParameters.GetString("idlisting"),
										ActionParameters.GetString("startDate"),
										ActionParameters.GetString("endDate"),
										idContact,
										ActionParameters.GetInt("status"),
										ActionParameters.GetString("note"),
										ActionParameters.GetString("IdListingAgent"),
										ActionParameters.GetString("Buyer"));
						}

						result = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success adding showing" : "Error adding showing"
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.AddPocketListing:
					{
						var listingInfo = ActionParameters.GetString("listinginfo");
						var listingInfoDictionary =
							JsonConvert.DeserializeObject<Dictionary<string, string>>(listingInfo);
						var idListing = await ListingsBL.CreatePocketListingAsync(
							listingInfo,
							listingInfoDictionary.ContainsKey("AddrZip")
								? listingInfoDictionary["AddrZip"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("Address")
								? listingInfoDictionary["Address"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("AddrDisplay")
								? listingInfoDictionary["AddrDisplay"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("AddrCity")
								? listingInfoDictionary["AddrCity"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("AddrState")
								? listingInfoDictionary["AddrState"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("AddrCountry")
								? listingInfoDictionary["AddrCountry"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("Channel")
								? listingInfoDictionary["Channel"].Split('|').Last().Trim()
								: string.Empty
						);
						result = new ProcessActionResult
						{
							Status = true,
							Data = idListing,
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.DeletePocketListing:
					{
						status = await ListingsBL.UpdatePocketListingAsync(
							ActionParameters.GetInt("idlisting"), null, "N", null, null, null, null, null, null, null);
						result = new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error Deleting Listing"
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.UpdatePocketListing:
					{
						var listingInfo = ActionParameters.GetString("listinginfo");
						var listingInfoDictionary =
							JsonConvert.DeserializeObject<Dictionary<string, string>>(listingInfo);

						status = await ListingsBL.UpdatePocketListingAsync(
							ActionParameters.GetInt("idlisting"),
							ActionParameters.GetString("listinginfo"),
							ActionParameters.GetString("active"),
							listingInfoDictionary.ContainsKey("AddrZip")
								? listingInfoDictionary["AddrZip"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("Address")
								? listingInfoDictionary["Address"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("AddrDisplay")
								? listingInfoDictionary["AddrDisplay"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("AddrCity")
								? listingInfoDictionary["AddrCity"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("AddrState")
								? listingInfoDictionary["AddrState"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("AddrCountry")
								? listingInfoDictionary["AddrCountry"]
								: string.Empty,
							listingInfoDictionary.ContainsKey("Channel")
								? listingInfoDictionary["Channel"].Split('|').Last().Trim()
								: string.Empty);

						result = new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error Updating Pocket Listing"
						};

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.AppendRecordLookup:
					{
						status = ListingController.AppendRecordLookup(
							ActionParameters.GetString("idlisting"),
							ActionParameters.GetString("thumbnail"),
							ActionParameters.GetString("channel"),
							ActionParameters.GetString("title"));

						result = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success" : "Error"
						};

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.RequestMarketingPackage:
					{
						status = ListingController.CreateListingMarketingRequest(
							ActionParameters.GetString("IdListing"),
							ActionParameters.GetString("MarketingRequestData"),
							ActionParameters.GetInt("Designer"),
							ActionParameters.GetString("Comments"));

						result = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success" : "Error"
						};

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.GetListingMarketingRequest:
					{
						if (!string.IsNullOrEmpty(ActionParameters.GetString("IdListing")))
						{
							var listingMarketingRequest = ListingController.GetListingMarketingRequest(
								ActionParameters.GetString("IdListing"));
							result = new ProcessActionResult
							{
								Status = listingMarketingRequest != null,
								Data = new {marketingRequest = listingMarketingRequest}
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.GetShowingAgents:
					{
						var showingAgents = (await ContactsBL.GetShowingAgentsAsync()).ToList()
							.OrderBy(contact => contact.FirstName).ToList();

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {contacts = showingAgents}, Message = string.Empty, Status = true
						});
						break;
					}

					case PageAction.MatchActiveListing:
					{
						var idPocketListing = ActionParameters.GetInt("idPocketListing");
						var idListing = ActionParameters.GetString("idListing");
						if (idPocketListing == 0 || String.IsNullOrEmpty(idListing))
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
							break;
						}

						try
						{
							await ComingSoonPropertyWebsiteBL.MatchActiveListingAsync(idPocketListing, idListing);
							result = new ProcessActionResult
							{
								Status = true
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}
						catch (Exception ex)
						{
							//error
							ExceptionLogger.LogException(new CRMException(
								$"MatchActiveListing {idPocketListing} with {idListing}", ex));
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
						}

						break;
					}

					case PageAction.Deactivate:
					{
						var idPocketListing = ActionParameters.GetInt("idPocketListing");
						if (idPocketListing == 0)
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
							break;
						}

						try
						{
							await ComingSoonPropertyWebsiteBL.DeactivateAsync(idPocketListing);
							result = new ProcessActionResult
							{
								Status = true
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}
						catch (Exception ex)
						{
							//error
							ExceptionLogger.LogException(new CRMException($"Deactivate {idPocketListing}", ex));
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
						}

						break;
					}

					case PageAction.GetMatchedActiveListings:
					{
						var idPocketListing = ActionParameters.GetInt("idPocketListing");
						if (idPocketListing == 0)
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
							break;
						}

						try
						{
							var listings =
								await ComingSoonPropertyWebsiteBL.GetMatchedActiveListingsAsync(idPocketListing);
							result = new ProcessActionResult
							{
								Status = true,
								Data = new {listings}
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}
						catch (Exception ex)
						{
							//error
							ExceptionLogger.LogException(new CRMException(
								$"GetMatchedActiveListings {idPocketListing}", ex));
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
						}

						break;
					}

					case PageAction.GetComingSoonPropertyWebsite:
					{
						var idPocketListing = ActionParameters.GetInt("idPocketListing");
						if (idPocketListing == 0)
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
							break;
						}

						try
						{
							var comingSoonPropertyWebsite =
								await ComingSoonPropertyWebsiteBL.GetComingSoonPropertyWebsiteAsync(idPocketListing);

							result = new ProcessActionResult
							{
								Status = true,
								Data = new {comingSoonPropertyWebsite}
							};

							returnValue = LeadManagementHelper.Serialize(result);
						}
						catch (Exception ex)
						{
							//error
							ExceptionLogger.LogException(new CRMException(
								$"GetComingSoonPropertyWebsite {idPocketListing}", ex));
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
						}

						break;
					}

					case PageAction.CreateComingSoonPropertyWebsiteRequest:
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
								returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
								{
									Status = false,
									Message = "Bad Parameters"
								});
								break;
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


							result = new ProcessActionResult
							{
								Status = true,
								Data = new {comingSoonPropertyWebsite}
							};

							returnValue = LeadManagementHelper.Serialize(result);
						}
						catch (Exception ex)
						{
							//error
							ExceptionLogger.LogException(new CRMException(
								$"CreateComingSoonPropertyWebsiteRequest {idPocketListing}", ex));
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Error processing request"
							});
						}

						break;
					}

					case PageAction.CreatePropertyWebsite:
					{
						var idListing = ActionParameters.GetString("idlisting");
						if (string.IsNullOrEmpty(idListing))
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
							break;
						}

						var listingType = ActionParameters.GetInt("listingtype");
						//var ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
						switch (listingType)
						{
							//offline listing
							case 4:
								idListing += "-offline";
								break;
							case 3:
								idListing += "-pocket";
								break;
							//do we support the expired listings property website?
							case 2:
								idListing += "-expired";
								break;
						}

						var idTemplate = ActionParameters.Exists("IdTemplate")
							? ActionParameters.GetInt("IdTemplate")
							: -1;
						var domainName = ActionParameters.GetString("domainName");

						var listingAddress = ActionParameters.GetString("listingAddress");

						var propertyWebsite = await PropertyWebsiteBL.CreatePropertyWebsiteRequestAsync(
							idListing, listingAddress, domainName, idTemplate);
						result = new ProcessActionResult
						{
							Status = true,
							Data = new {propertyWebsite}
						};
						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.GetPropertyWebsiteThemes:
					{
						var themes = await PropertyWebsiteBL.GetPropertyWebsiteThemesAsync();

						result = new ProcessActionResult
						{
							Status = true,
							Data = new {themes}
						};

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.GetPropertyWebsite:
					{
						//ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
						var idListing = ActionParameters.GetString("idlisting");
						if (string.IsNullOrEmpty(idListing))
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
							break;
						}

						var propertyWebsite = await PropertyWebsiteBL.GetPropertyWebsiteAsync(idListing);
						var themes = await PropertyWebsiteBL.GetPropertyWebsiteThemesAsync();
						result = new ProcessActionResult
						{
							Status = true,
							Data = new {propertyWebsite, themes}
						};

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.UpdatePropertyWebsiteSettings:
					{
						var siteSettings = ActionParameters.GetString("siteSettings");
						var idPropertyWebsite = ActionParameters.GetInt("IdPropertyWebsite");
						int? processStatus = ActionParameters.GetIntOrNull("ProcessStatus");

						if (!(idPropertyWebsite > 0 && processStatus.HasValue))
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
							break;
						}

						try
						{
							//TODO: check processStatus default value?
							await PropertyWebsiteBL.UpdatePropertyWebsiteSiteSettingsAsync(idPropertyWebsite,
								processStatus.Value, siteSettings);

							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = true
							});

						}
						catch (Exception ex)
						{
							//error parsing contact
							ExceptionLogger.LogException(new CRMException(
								$"UpdatePropertyWebsiteSettings parsing error {idPropertyWebsite} - {siteSettings}",
								ex));
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
						}

						break;
					}

					case PageAction.GetListingRawDataById:
					{
						returnValue = ListingController.GetListingRawDataById(ActionParameters.GetString("idlisting"));
						break;
					}

					case PageAction.EnhanceListing:
					{
						var idListing = ActionParameters.GetString("idlisting");

						if (!string.IsNullOrEmpty(idListing))
						{
							if (ActionParameters.Exists("listingtype") && ActionParameters.GetInt("listingtype") == 4)
							{
								idListing += "-offline";
							}

							status = ListingController.EnhanceListing(idListing, Request.UserHostAddress,
								ActionParameters);

							result = new ProcessActionResult
							{
								Status = status,
								Message = status
									? "Success updating listing multimedia"
									: "Error updating listing multimedia"
							};
							returnValue = LeadManagementHelper.Serialize(result);
						}

						break;
					}

					case PageAction.GetMarketPulseData:
					{
						if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewMarketPulseData}))
						{
							throw new AuthorizationException();
						}

						var zipcode = ActionParameters.GetString("zipcode");

						if (string.IsNullOrEmpty(zipcode))
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							});
							break;
						}

						var marketPulseDataResult = await ListingsBL.GetMarketPulseDataAsync(zipcode);
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = true,
							Data = new {marketPulseDataResult},
							Message = string.Empty
						});

						break;

					}
				}

				if (!Response.IsClientConnected)
				{
					return;
				}

				//Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
				returnValue = returnValue.Trim();
				if (Action == PageAction.FilteredAgentsToCSV)
				{
					var timezoneBL = Container.Resolve<ITimeZoneBL>();
					var attachment = string.Format("attachment; filename=SelectedListingsAgentInfo-{0}.csv",
						timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(DateTime.Now,
							AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy"));
					Response.Clear();
					Response.ClearHeaders();
					Response.ClearContent();
					Response.AddHeader("content-disposition", attachment);
					Response.ContentType = "text/csv";
					Response.AddHeader("Pragma", "public");
				}

				Response.Write(returnValue);
			}));
		}
	}
}