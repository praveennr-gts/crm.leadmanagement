using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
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
using ContactType = Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType;
using Listing = Gabriels.CRM.LeadManagement.Listing;

namespace LeadManagement.Includes.ajax
{
	public class Listings : BaseAjaxPage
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
                
        String returnValue = "";
				ProcessActionResult result;
				bool status = false;

				switch (Action)
				{
					//ajax/listings.aspx?action=ToCSV&filters=location=&pricemin=0&pricemax=500000&keyword=&beds=2&baths=3&channel=119604&openhouse=&datasourcetype=119212
					//The list of agents for filtered listings - if listings are to be downloaded as CSV then we will need more spec. page action definitions

					#region FilteredAgents and FilteredAgentsToCSV

					//case PageAction.FilteredAgentsToCSV :
					//case PageAction.FilteredAgents:
					//    {
					//        List<CSVAgentInfo> agents = currentUser.GetFitleredAgents(ActionParameters.GetString("agentfilter"));
					//        if (Action == PageAction.FilteredAgents)
					//        {
					//            result = new ProcessActionResult {Status = true, Data = new {filteredAgents = agents}};
					//            returnValue = LeadManagementHelper.Serialize(result);
					//        }
					//        else
					//        {
					//            returnValue = LeadManagementHelper.ToCsv<CSVAgentInfo>(",", agents,
					//                                   new List<string> { "AdvertiserName", 
					//                "AgentName", 
					//                "AgentEmail1",
					//                "AgentPhone1",
					//                "AgentPhone2"
					//            });
					//        }

					//        break;
					//    }

					#endregion

					#region ViewAll
					case PageAction.ViewAll:
						{

							int type = ActionParameters.GetInt("type");
							List<Listing> mylistings = new List<Listing>();
							result = new ProcessActionResult();
                            
							try
							{
								Int64 totalListingCount = 0;
								KeyValuePair<Int64, List<Listing>> listingWithCount;
								if (type == 1) //active listing
								{
									if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewListings }))
									{
										throw new AuthorizationException();
									}
									listingWithCount = ListingController.GetFilteredListings(ActionParameters);

									mylistings = listingWithCount.Value;
									totalListingCount = listingWithCount.Key;
									//reset comments long - we dont need them on frontend 

									foreach (Listing listing in mylistings)
									{
										listing.CommentsLong = "";
									}
                                    if (ActionParameters.GetInt("count") > 0)
                                        mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

                                    result.Status = true;
                                    result.Data = new
                                    {
                                        totalListingCount,
                                        listings = mylistings.ToArray()

                                    };

                                }
								else if (type == 2) //expired listings
								{
									if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewExpiredListing }))
									{
										throw new AuthorizationException();
									}
									string addressDisplay = ActionParameters.GetString("addressDisplay");
									int loadedDaysAgo = 0;
									bool showExclusive = ActionParameters.Exists("showExclusive") &&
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
                                        listingWithCount =
                                        ListingController.GetExpiredListings(addressDisplay, showExclusive, loadedDaysAgo);
                                        mylistings = listingWithCount.Value;
                                        totalListingCount = listingWithCount.Key;

                                        if (ActionParameters.GetInt("count") > 0)
                                            mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

                                        result.Status = true;
                                        result.Data = new
                                        {
                                            totalListingCount,
                                            listings = mylistings.ToArray()

                                        };

                                    }

                                }
								else if (type == 3) //pocket listings
								{
									if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewPocketListing }))
									{
										throw new AuthorizationException();
									}

								    List<PocketListing> pocketListings = (List<PocketListing>)(await ListingsBL.GetPocketListingsAsync());
								    if (pocketListings != null)
								    {
								        totalListingCount = pocketListings.Count;
								        if (ActionParameters.GetInt("count") > 0)
								            pocketListings = pocketListings.Take(ActionParameters.GetInt("count")).ToList();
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

                                }
								else if (type == 4)
								{

								    if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewOfflineListing}))
								    {
								        throw new AuthorizationException();
								    }
								    KeyValuePair<Int64, List<Listing>> offlinelistingsResult =
								        ListingController.GetFilteredListings(ActionParameters,
								            pipelineType: PipelineType.OfflineListings);
								    totalListingCount = offlinelistingsResult.Key;
								    mylistings = offlinelistingsResult.Value;

                                    if (ActionParameters.GetInt("count") > 0)
                                        mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

                                    result.Status = true;
                                    result.Data = new
                                    {
                                        totalListingCount,
                                        listings = mylistings.ToArray()

                                    };
                                }
								else
								{
                                    
                                    result.Status = true;
                                    result.Data = new
                                    {
                                        totalListingCount = 0,
                                        listings = mylistings.ToArray()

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
								ExceptionLogger.LogException(new CRMException(string.Format("Listing:ViewAll {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
							}

							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}
					#endregion

					#region ViewMyListings
					case PageAction.ViewMyListings:
						{
							int type = ActionParameters.GetInt("type");
							List<Listing> mylistings = new List<Listing>();
							Int64 totalListingCount = 0;
							result = new ProcessActionResult();
							try
							{
								if (type == 1) //active listing
								{
									if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewMylisting }))
									{
										throw new AuthorizationException();
									}
									KeyValuePair<Int64, List<Listing>> listingWithCount = ListingController.GetFilteredListings(ActionParameters, ListingFilterType.AgentListings);

									mylistings = listingWithCount.Value;
									totalListingCount = listingWithCount.Key;
									//reset comments long - we dont need them on frontend 

									foreach (Listing listing in mylistings)
									{
										listing.CommentsLong = "";
									}
								}
								else if (type == 4)
								{
									if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewDbOfflineListing }))
									{
										throw new AuthorizationException();
									}
									KeyValuePair<Int64, List<Listing>> offlinelistingsResult = ListingController.GetFilteredListings(ActionParameters, ListingFilterType.AgentListings, PipelineType.OfflineListings);
									totalListingCount = offlinelistingsResult.Key;
									mylistings = offlinelistingsResult.Value;

								}
								if (ActionParameters.GetInt("count") > 0)
									mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();
								result.Status = true;
								result.Data = new { totalListingCount = totalListingCount, listings = mylistings.ToArray() };
							}
							catch (Exception ex)
							{
								result.Status = false;
								result.Data = new
								{
									totalListingCount = 0,
									listings = new List<Listing>()

								};
								ExceptionLogger.LogException(new CRMException(string.Format("Listing:ViewMyListings {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
							}

							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}
					#endregion

					#region ViewCompanyListings
					case PageAction.ViewCompanyListings:
						{
							int type = ActionParameters.GetInt("type");

							List<Listing> mylistings = new List<Listing>();
							Int64 totalListingCount = 0;
							result = new ProcessActionResult();
							try
							{
								if (type == 1) //active listing
								{
									if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewCompanyListing }))
									{
										throw new AuthorizationException();
									}
									KeyValuePair<Int64, List<Listing>> listingWithCount = ListingController.GetFilteredListings(ActionParameters, ListingFilterType.CompanyListings);

									mylistings = listingWithCount.Value;
									totalListingCount = listingWithCount.Key;
									//reset comments long - we dont need them on frontend 

									foreach (Listing listing in mylistings)
									{
										listing.CommentsLong = "";

									}

									if (ActionParameters.GetInt("count") > 0)
										mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

									result.Status = true;
									result.Data = new
									{
										totalListingCount = totalListingCount,
										listings = mylistings.ToArray()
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
								ExceptionLogger.LogException(new CRMException(string.Format("Listing:ViewCompanyListings {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
							}






							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}
					#endregion

					#region ViewSoldListings
					case PageAction.ViewSoldListings:
						{

							result = new ProcessActionResult();
							try
							{
								if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewSoldListings }))
								{
									throw new AuthorizationException();
								}
								Int64 totalListingCount = 0;
								KeyValuePair<Int64, List<Listing>> listingWithCount = ListingController.GetFilteredListings(ActionParameters, ListingFilterType.AgentSoldListings);
								List<Listing> soldListings = listingWithCount.Value;
								totalListingCount = listingWithCount.Key;

								foreach (Listing listing in soldListings)
								{
									listing.CommentsLong = "";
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
								ExceptionLogger.LogException(new CRMException(string.Format("Listing:ViewSoldListings {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
							}

							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}
					#endregion

					#region PocketListingDetail
					case PageAction.PocketListingDetail:
						{
							result = new ProcessActionResult();
							try
							{
								if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewPocketListing }))
								{
									throw new AuthorizationException();
								}
								var pocketListing = await ListingsBL.GetPocketListingByIdAsync(ActionParameters.GetInt("idlisting"));
								Dictionary<string, List<KeyValuePair<string, string>>> filters =
									UserController.GetSearchFilters();
								string fileServiceUrl = LeadManagementHelper.FileServiceUrl;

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
								ExceptionLogger.LogException(new CRMException(string.Format("Listing:PocketListingDetail {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
							}

							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}
					#endregion

					#region ListingNotes

					case PageAction.UpdateListingNote:
						{
							if (ActionParameters.GetInt("IdNote") != 0)
							{

								status = ListingController.UpdateListingNote(ActionParameters.GetInt("IdNote"),
									ActionParameters.GetString("Note"), currentUser.IdUser);
								result = new ProcessActionResult { Status = status, Data = null };
								returnValue = LeadManagementHelper.Serialize(result);
							}
							break;
						}
					case PageAction.DeleteListingNote:
						{
							if (ActionParameters.GetInt("IdNote") != 0)
							{

								status = ListingController.DeleteListingNote(ActionParameters.GetInt("IdNote"));
								result = new ProcessActionResult { Status = status, Data = null };
								returnValue = LeadManagementHelper.Serialize(result);
							}
							break;
						}
					case PageAction.GetListingNotes:
						{
							if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
							{

								List<ListingNote> notes =
									ListingController.GetListingNotes(ActionParameters.GetString("idlisting"));
								//for each note lookup agent name


								result = new ProcessActionResult { Status = (notes != null), Data = new { listingNotes = notes.ToArray() } };
								returnValue = LeadManagementHelper.Serialize(result);
							}
							break;
						}

					case PageAction.AddListingNote:
						{
							bool noteCreated =
								ListingController.AddListingNote(ActionParameters.GetString("idlisting"), ActionParameters.GetString("Note"),
									currentUser.IdUser);

							result = new ProcessActionResult { Status = noteCreated };
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}


					#endregion

					#region ListingExpense

					case PageAction.DeleteListingExpense:
						{
							if (ActionParameters.GetInt("idlistingexpense") != 0)
							{

								status = ListingController.DeleteListingExpense(ActionParameters.GetInt("idlistingexpense"));

								result = new ProcessActionResult { Status = status, Data = null };
								returnValue = LeadManagementHelper.Serialize(result);
							}
							break;
						}
					case PageAction.AddListingExpense:
						{
							ListingExpense listingExpense =
								ListingController.AddListingExpense(ActionParameters.GetString("idlisting"),
									ActionParameters.GetString("Date"),
									ActionParameters.GetString("Category"),
									ActionParameters.GetDouble("Amount"),
									ActionParameters.GetString("Comments"),
									ActionParameters.GetString("Attachments"));
							result = new ProcessActionResult { Status = (listingExpense != null), Data = new { listingExpense = listingExpense } };
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}
					case PageAction.GetListingExpense:
						{
							if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
							{

								List<ListingExpense> expenses =
									ListingController.GetListingExpenses(ActionParameters.GetString("idlisting"));

								result = new ProcessActionResult
								{
									Status = (expenses != null),
									Data =
										new
										{
											listingExpense = expenses,
											categories = expenses != null ? expenses.Select(X => X.Category).Distinct() : null
										}
								};
								returnValue = LeadManagementHelper.Serialize(result);
							}
							break;
						}

					#endregion

					#region GetListingCalendarEvents

					case PageAction.GetListingCalendarEvents:
						{
							if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
							{
								List<CalendarEvent> dripCalendarEvents =
									CalendarController.GetCalendarEvents(ActionParameters.GetString("idlisting"));
								result = new ProcessActionResult { Status = true, Data = new { DripCalendarEvents = dripCalendarEvents } };
								returnValue = LeadManagementHelper.Serialize(result);
							}
							break;
						}

					#endregion

					#region GetListingByMLSId

					case PageAction.GetListingByMLSId:
						{
							if (!String.IsNullOrEmpty(ActionParameters.GetString("idmls")))
							{
								Listing listing = ListingController.GetListingByIdMLS(ActionParameters.GetString("idmls"),
									(PipelineType)ActionParameters.GetInt("pipeline"));
								result = new ProcessActionResult { Status = (listing != null), Data = new { listing = listing } };
								returnValue = LeadManagementHelper.Serialize(result);
							}

							break;
						}

					#endregion

					#region GetSearchFilters

					case PageAction.GetSearchFilters:
						{
							Dictionary<string, List<KeyValuePair<string, string>>> filters = UserController.GetSearchFilters();
							returnValue =
								LeadManagementHelper.Serialize(new ProcessActionResult
								{
									Data = new { filters = filters },
									Status = (filters.Count != 0)
								});
							break;
						}

					#endregion

					#region GetInstructions

					case PageAction.GetInstructions:
						{
							Instructions instruct = ListingController.GetInstructions(ActionParameters.GetString("idlisting"));
							result = new ProcessActionResult { Status = true, Data = new { instructions = instruct } };
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					#endregion

					#region GetShowings

					case PageAction.GetShowings:
						{
							List<Showing> listingShowings = ListingController.GetShowings(ActionParameters.GetString("idlisting"));
							result = new ProcessActionResult { Status = true, Data = new { showings = listingShowings } };
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					#endregion

					#region GetAllShowings

					case PageAction.GetAllShowings:
						{
							List<Showing> listingShowings = ListingController.GetAllShowings();
							result = new ProcessActionResult { Status = true, Data = new { showings = listingShowings } };
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					#endregion

					#region Case UpdateInstructions

					case PageAction.UpdateInstructions:
						{
							status = ListingController.UpdateInstructions(ActionParameters.GetString("idlisting"),
								ActionParameters.GetString("ifActive") == "No"
									? 'N'
									: 'Y',
								ActionParameters.GetString("ifVacant") == "No"
									? 'N'
									: 'Y',
								ActionParameters.GetInt("showingInstruct"),
								ActionParameters.GetInt("entryInstruct"),
								ActionParameters.GetString("instructDetails"),
								ActionParameters.GetString("Note"));

							result = new ProcessActionResult
							{
								Status = status,
								Message =
									status
										? "Success updating showing instructions"
										: "Error updating showing instructions"
							};
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					#endregion


					#region Case UpdateShowings

					case PageAction.UpdateShowing:
						{
							var idContact = ActionParameters.GetInt("agentName");
							//create a new contact first and pass the id of a new contact 


							if (idContact == -1)
							{
								var showingAgent = new Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact();
								// showingAgent.IdContactGroup = 1;
								showingAgent.Name = ActionParameters.GetString("Name");
								showingAgent.Emails = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail> { new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail { Email = ActionParameters.GetString("Email"), Primary = true} };
								showingAgent.Phones = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone> { new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone { Phone = ActionParameters.GetString("Phone"), Primary = true } };
								showingAgent.Company = new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactCompany { Name = ActionParameters.GetString("Company") };

								var contactResult = await ContactsBL.CreateContactAsync(showingAgent);
								idContact = contactResult.IdContact;
							}

							if (idContact > 0)
							{
								status = ListingController.UpdateShowing(ActionParameters.GetInt("IdShowing"),
									ActionParameters.GetString("startDate"),
									ActionParameters.GetString("endDate"),
									idContact,
									ActionParameters.GetInt("status"),
									ActionParameters.GetString("note"),
									ActionParameters.GetString("Buyer"));
							}
							else
								status = false;

							result = new ProcessActionResult
							{
								Status = status,
								Message = status ? "Success updating showing " : "Error updating showing"
							};
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					#endregion

					#region DeleteShowing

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

					#endregion

					#region AddShowing

					case PageAction.AddShowing:
						{
							if (AuthorizationManager.IsUserAuthorized(PermissionKey.ScheduleShowings))
							{
								var idContact = ActionParameters.GetInt("agentName");
								if (idContact == -1)
								{
									//create a new contact first and pass the id of a new contact 
									var showingAgent = new Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact();
                                    // showingAgent.IdContactGroup = 1;
								    var showingAgentContactType =
								        new ContactType
								        {
								            IdContactType =
								                (int) ContactTypes.ShowingAgent
								        };

								    showingAgent.ContactTypes = new List<ContactType> { showingAgentContactType };

                                    showingAgent.Name = ActionParameters.GetString("Name");
									showingAgent.Emails = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail> { new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactEmail { Email = ActionParameters.GetString("Email"), Primary = true } };
									showingAgent.Phones = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone> { new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactPhone { Phone = ActionParameters.GetString("Phone"), Primary = true } };
									showingAgent.Company = new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactCompany { Name = ActionParameters.GetString("Company") };

									var contactResult = await ContactsBL.CreateContactAsync(showingAgent);
									idContact = contactResult.IdContact;
								}

								if (idContact >= 0)
								{
									status = ListingController.AddShowing(ActionParameters.GetString("idlisting"),
										ActionParameters.GetString("startDate"),
										ActionParameters.GetString("endDate"),
										idContact,
										ActionParameters.GetInt("status"),
										ActionParameters.GetString("note"),
										ActionParameters.GetString("IdListingAgent"),
										ActionParameters.GetString("Buyer"));
								}
								else
									status = false;
							}

							result = new ProcessActionResult
							{
								Status = status,
								Message = status ? "Success adding showing" : "Error adding showing"
							};
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					#endregion

					case PageAction.AddPocketListing:
						{
							var listingInfo = ActionParameters.GetString("listinginfo");
							var listingInfoDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(listingInfo);

							var idListing = await ListingsBL.CreatePocketListingAsync(
								listingInfo,
								listingInfoDictionary.ContainsKey("AddrZip") ? listingInfoDictionary["AddrZip"] : string.Empty,
								listingInfoDictionary.ContainsKey("Address") ? listingInfoDictionary["Address"] : string.Empty,
								listingInfoDictionary.ContainsKey("AddrDisplay") ? listingInfoDictionary["AddrDisplay"] : string.Empty,
								listingInfoDictionary.ContainsKey("AddrCity") ? listingInfoDictionary["AddrCity"] : string.Empty,
								listingInfoDictionary.ContainsKey("AddrState") ? listingInfoDictionary["AddrState"] : string.Empty,
								listingInfoDictionary.ContainsKey("AddrCountry") ? listingInfoDictionary["AddrCountry"] : string.Empty,
								listingInfoDictionary.ContainsKey("Channel") ? listingInfoDictionary["Channel"].Split('|').Last().Trim() : string.Empty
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
							status = await ListingsBL.UpdatePocketListingAsync(ActionParameters.GetInt("idlisting"), null, "N", null, null, null, null, null, null, null);
							
							result = new ProcessActionResult
							{
								Status = status,
								Message = status ? "" : "Error Deleting Listing"
							};
							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}
					case PageAction.UpdatePocketListing:
						{
							var listingInfo = ActionParameters.GetString("listinginfo");
							var listingInfoDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(listingInfo);

							status = await ListingsBL.UpdatePocketListingAsync(
								ActionParameters.GetInt("idlisting"), 
								ActionParameters.GetString("listinginfo"), 
								ActionParameters.GetString("active"),
								listingInfoDictionary.ContainsKey("AddrZip") ? listingInfoDictionary["AddrZip"] : string.Empty,
								listingInfoDictionary.ContainsKey("Address") ? listingInfoDictionary["Address"] : string.Empty,
								listingInfoDictionary.ContainsKey("AddrDisplay") ? listingInfoDictionary["AddrDisplay"] : string.Empty,
								listingInfoDictionary.ContainsKey("AddrCity") ? listingInfoDictionary["AddrCity"] : string.Empty,
								listingInfoDictionary.ContainsKey("AddrState") ? listingInfoDictionary["AddrState"] : string.Empty,
								listingInfoDictionary.ContainsKey("AddrCountry") ? listingInfoDictionary["AddrCountry"] : string.Empty,
								listingInfoDictionary.ContainsKey("Channel") ? listingInfoDictionary["Channel"].Split('|').Last().Trim() : string.Empty);

                            result = new ProcessActionResult
                            {
                                Status = status,
                                Message = status ? "" : "Error Updating Pocket Listing"
                            };

							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					#region AppendRecordLookup

					case PageAction.AppendRecordLookup:
						{
							status = ListingController.AppendRecordLookup(ActionParameters.GetString("idlisting"),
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

					#endregion

					#region RequestMarketPackage

					case PageAction.RequestMarketingPackage:
						{
							status = ListingController.CreateListingMarketingRequest(ActionParameters.GetString("IdListing"),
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

					#endregion


					#region GetListingMarketingRequest

					case PageAction.GetListingMarketingRequest:
						{
							if (!String.IsNullOrEmpty(ActionParameters.GetString("IdListing")))
							{
								MarketingRequest marketingrequest =
									ListingController.GetListingMarketingRequest(ActionParameters.GetString("IdListing"));
								result = new ProcessActionResult
								{
									Status = (marketingrequest != null),
									Data = new { marketingRequest = marketingrequest }
								};
								returnValue = LeadManagementHelper.Serialize(result);
							}

							break;
						}

					#endregion

					#region GetShowingAgents

					case PageAction.GetShowingAgents:
						{
							var showingAgents = (await ContactsBL.GetShowingAgentsAsync()).ToList().OrderBy(contact => contact.Name).ToList();

							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { contacts = showingAgents }, Message = "", Status = true });
							break;
						}


					#endregion

					#region ComingSoon Logic
					case PageAction.MatchActiveListing:
						{
							int idPocketListing = ActionParameters.GetInt("idPocketListing");
							string idListing = ActionParameters.GetString("idListing");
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
								//errror
								ExceptionLogger.LogException(new CRMException(String.Format("MatchActiveListing {0} with {1}", idPocketListing, idListing), ex));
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

							int idPocketListing = ActionParameters.GetInt("idPocketListing");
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
								//errror
								ExceptionLogger.LogException(new CRMException(String.Format("Deactivate {0}", idPocketListing), ex));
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
							int idPocketListing = ActionParameters.GetInt("idPocketListing");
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
								var listings = await ComingSoonPropertyWebsiteBL.GetMatchedActiveListingsAsync(idPocketListing);

								result = new ProcessActionResult
								{
									Status = true,
									Data = new { listings }
								};

								returnValue = LeadManagementHelper.Serialize(result);
							}
							catch (Exception ex)
							{
								//errror
								ExceptionLogger.LogException(new CRMException(String.Format("GetMatchedActiveListings {0}", idPocketListing), ex));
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
							int idPocketListing = ActionParameters.GetInt("idPocketListing");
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
								//errror
								ExceptionLogger.LogException(new CRMException(String.Format("GetComingSoonPropertyWebsite {0}", idPocketListing), ex));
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
							int idPocketListing = ActionParameters.GetInt("idPocketListing");
							int idComingSoonPropertyWebsite = ActionParameters.GetInt("idComingSoonPropertyWebsite");
							string listingAddress = ActionParameters.GetString("listingAddress");
							string backgroundImageUrl = ActionParameters.GetString("backgroundImageUrl");
							string propertyNameHeadline = ActionParameters.GetString("propertyNameHeadline");
							string propertySubHeadline = ActionParameters.GetString("propertySubHeadline");
							string propertyDescriptionMinimal = ActionParameters.GetString("propertyDescriptionMinimal");
							string agentEmail = ActionParameters.GetString("AgentEmail");
							string autoresponderMessage = ActionParameters.GetString("autoresponderMessage");
							bool includeInquiryEmailField = ActionParameters.GetBool("includeInquiryEmailField");
							int dateTimeToCountdownUnixTimeSeconds = ActionParameters.GetInt("dateTimeToCountdown");
							int timezone = ActionParameters.GetInt("Timezone");
							string domainName = ActionParameters.GetString("domainName");

							try
							{
								// TODO: add logic to validate for idComingSoonPropertyWebsite - recreate
								// add logic for countdown 
								if (idPocketListing == 0 
								|| String.IsNullOrEmpty(backgroundImageUrl)
								|| String.IsNullOrEmpty(propertyNameHeadline)
								|| String.IsNullOrEmpty(propertySubHeadline)
								|| String.IsNullOrEmpty(propertyDescriptionMinimal)
								|| dateTimeToCountdownUnixTimeSeconds == 0)
								{
									returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
									{
										Status = false,
										Message = "Bad Parameters"
									});
									break;
								}

								
								DateTime dateTimeToCountDown = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
								dateTimeToCountDown = dateTimeToCountDown.AddSeconds(dateTimeToCountdownUnixTimeSeconds);

								var comingSoonPropertyWebsite = await ComingSoonPropertyWebsiteBL.CreateComingSoonPropertyWebsiteRequestAsync(
									idPocketListing,
									listingAddress,
									backgroundImageUrl,
									propertyNameHeadline,
									propertySubHeadline,
									propertyDescriptionMinimal,
									agentEmail,
									autoresponderMessage,
									includeInquiryEmailField,
									dateTimeToCountDown,
									timezone,
									domainName
									);


								result = new ProcessActionResult
								{
									Status = true,
									Data = new { comingSoonPropertyWebsite }
								};

								returnValue = LeadManagementHelper.Serialize(result);
							}
							catch (Exception ex)
							{
								//errror
								ExceptionLogger.LogException(new CRMException(String.Format("CreateComingSoonPropertyWebsiteRequest {0}", idPocketListing), ex));
								returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
								{
									Status = false,
									Message = "Error processing request"
								});
							}
							break;
						}
					#endregion

					#region Property Website Logic

					case PageAction.CreatePropertyWebsite:
						{
							string idListing = ActionParameters.GetString("idlisting");
							if (String.IsNullOrEmpty(idListing))
							{
								returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
								{
									Status = false,
									Message = "Bad Parameters"
								});
								break;
							}
							int listingType = ActionParameters.GetInt("listingtype");
							//var ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
							if (listingType == 4) //offline listing
							{
								idListing = idListing + "-offline";
							}
							else if (listingType == 3)
							{
								idListing = idListing + "-pocket";
							}
							else if (listingType == 2) //do we support the expired listings property website?
							{
								idListing = idListing + "-expired";
							}

							int idTemplate = ActionParameters.Exists("IdTemplate")
								? ActionParameters.GetInt("IdTemplate")
								: -1;
							string domainName = ActionParameters.GetString("domainName");

							string listingAddress = ActionParameters.GetString("listingAddress");

							var propertyWebsite = await PropertyWebsiteBL.CreatePropertyWebsiteRequestAsync(idListing, listingAddress, domainName, idTemplate);
							result = new ProcessActionResult
							{
								Status = true,
								Data = new { propertyWebsite }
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
								Data = new { themes }
							};

							returnValue = LeadManagementHelper.Serialize(result);
							break;
					}
					case PageAction.GetPropertyWebsite:
						{
							//ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
							string idListing = ActionParameters.GetString("idlisting");
							if (String.IsNullOrEmpty(idListing))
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
								Data = new { propertyWebsite, themes }
							};

							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					case PageAction.UpdatePropertyWebsiteSettings:
						{
							
					
							string siteSettings = ActionParameters.GetString("siteSettings");
							int idPropertyWebsite = ActionParameters.GetInt("IdPropertyWebsite");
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
								await PropertyWebsiteBL.UpdatePropertyWebsiteSiteSettingsAsync(idPropertyWebsite, processStatus.Value , siteSettings);
								
								returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
								{
									Status = true
								});

							}
							catch (Exception ex)
							{
								//errror parsing contact
								ExceptionLogger.LogException(new CRMException(String.Format("UpdatePropertyWebsiteSettings parsing error {0} - {1}", idPropertyWebsite, siteSettings), ex));
								returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
								{
									Status = false,
									Message = "Bad Parameters"
								});
							}
							
							break;
						}

					#endregion

					#region GetListingRawDataById

					case PageAction.GetListingRawDataById:
						{

							returnValue = ListingController.GetListingRawDataById(ActionParameters.GetString("idlisting"));
							break;
						}

					#endregion

					#region GetRecommendedListings

					case PageAction.GetRecommendedListings:
						{
							if (!String.IsNullOrEmpty(ActionParameters.GetString("RecommendedLeadToken")))
							{
								List<RecommendedListing> recommendedListings =
									ListingController.GetRecommendedListings(ActionParameters.GetString("RecommendedLeadToken"));

								result = new ProcessActionResult
								{
									Status = (recommendedListings != null),
									Data = new { recommendedListings = recommendedListings }
								};
								returnValue = LeadManagementHelper.Serialize(result);
							}

							break;
						}

					#endregion

					#region EnhanceListing

					case PageAction.EnhanceListing:
						{
							string idListing = ActionParameters.GetString("idlisting");

							if (!String.IsNullOrEmpty(idListing))
							{
								if (ActionParameters.Exists("listingtype") && ActionParameters.GetInt("listingtype") == 4)
								{
									idListing += "-offline";
								}
								status = ListingController.EnhanceListing(idListing, Request.UserHostAddress, ActionParameters);

								result = new ProcessActionResult
								{
									Status = status,
									Message = (status ? "Success updating listing multimedia" : "Error updating listing multimedia")
								};
								returnValue = LeadManagementHelper.Serialize(result);
							}

							break;
						}

					#endregion

					#region SubmitListingDocumentForReview

					case PageAction.SubmitListingDocumentForReview:
						{
							int id = ActionParameters.GetInt("IdDocument");

							if (id > 0)
							{
								status = ListingDocumentController.SubmitListingDocumentForReview(id);

								result = new ProcessActionResult
								{
									Status = status,
									Message =
										status ? "Success submitting listing document for review" : "Error submitting listing document for review"
								};
								returnValue = LeadManagementHelper.Serialize(result);
							}

							break;
						}

					#endregion

					#region UpdateListingDocumentPrintApprovalStatus

					case PageAction.UpdateListingDocumentPrintApprovalStatus:
						{
							int id = ActionParameters.GetInt("IdDocument");
							int idAppUser = ActionParameters.GetInt("IdAppUser");
							int printApprovalStatus = ActionParameters.GetInt("PrintApprovalStatus");


							if (id > 0)
							{
								status = ListingDocumentController.UpdateListingDocumentPrintApprovalStatus(idAppUser, id, printApprovalStatus);

								result = new ProcessActionResult
								{
									Status = status,
									Message =
										status
											? "Success updating approval status of listing document"
											: "Error updating approval status of listing document"
								};
								returnValue = LeadManagementHelper.Serialize(result);
							}

							break;
						}

					#endregion


					#region GetMarketPulseData
					case PageAction.GetMarketPulseData:
						{
							if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewMarketPulseData }))
							{
								throw new AuthorizationException();
							}

							string zipcode = ActionParameters.GetString("zipcode");

							if (String.IsNullOrEmpty(zipcode))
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
								Data = new { marketPulseDataResult },
								Message = ""
							});

							break;

						}
						#endregion

				}
				if (!Response.IsClientConnected) return;
				//Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
				returnValue = returnValue.Trim();
				if (Action == PageAction.FilteredAgentsToCSV)
				{
					var timezoneBL = Container.Resolve<ITimeZoneBL>();
					string attachment = String.Format("attachment; filename=SelectedListingsAgentInfo-{0}.csv",
						timezoneBL.ConvertDateTimeToString(
							timezoneBL.ConvertToLocalDateTime(DateTime.Now, AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy"));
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