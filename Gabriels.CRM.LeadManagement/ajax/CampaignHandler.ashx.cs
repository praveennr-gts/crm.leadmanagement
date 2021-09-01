using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Campaigns;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.ListingSearch;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace LeadManagement.ajax
{
	using Gabriels.CRM.Common.Entities.Enums;

	public class CampaignHandler : AjaxHandler
	{
		private const string UpdateCampaignScheduledDateTime = "UpdateCampaignScheduledDateTime";
		private const string UpdateDripEmailStatus = "UpdateDripEmailStatus";
		private const string GetQueueDripEmailPending = "GetQueueDripEmailPending";
		internal const string ViewAll = "ViewAll";
		private const string Detail = "Detail";
		private const string GetMassEmailRecipientGroups = "GetMassEmailReciepientGroups";
		private const string GetCampaignEmails = "GetCampaignEmails";
		private const string AddLeadCampaign = "AddLeadCampaign";
		private const string AddDripMarketingCampaign = "AddDripMarketingCampaign";
		private const string AddDripMarketingCampaignRecipients = "AddDripMarketingCampaignRecipients";
		private const string UpdateDripMarketingCampaign = "UpdateDripMarketingCampaign";
		internal const string CreateDripMarketingWorkflow = "CreateDripMarketingWorkflow";
		internal const string UpdateDripMarketingWorkflow = "UpdateDripMarketingWorkflow";
		private const string UpdateCampaignStatus = "UpdateCampaignStatus";
		private const string RemoveWorkflowTask = "RemoveWorkflowTask";
		internal const string RemoveWorkflow = "RemoveWorkflow";
		private const string DeleteListingSearchCampaign = "DeleteListingSearchCampaign";
		private const string UpdateListingSearchCampaign = "UpdateListingSearchCampaign";
		private const string GetListingSearchTemplates = "GetListingSearchTemplates";
		private const string GetContactsByIdCampaign = "GetContactsByIdCampaign";
		private const string UpdateListingSearchStatus = "UpdateListingSearchStatus";
		private const string UpdateListingSearchFilters = "UpdateListingSearchFilters";
		private const string ResetListingSearch = "ResetListingSearch";
		private const string GetListingSearchCampaignsByIdContact = "GetListingSearchCampaignsByIdContact";
		private const string GetCampaignEmailCountSentTodayByUser = "GetCampaignEmailCountSentTodayByUser";


		public ICampaignBL CampaignBL { get; set; }
		public IContactsSearcher ContactSearcher { get; set; }
		public IListingSearchFilters ListingSearchFiltersBL { get; set; }
		public IListingSearchTemplatesBL ListingSearchTemplatesBL { get; set; }
		public IContactsByIdCampaignSearcher ListingSearchContactsBL { get; set; }
		public IListingSearchBL ListingSearchBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			var status = false;
			var type = CampaignType.ListingSearch;
			try
			{
				type = (CampaignType)ActionParameters.GetInt("campaigntype");
			}
			catch (Exception)
			{
				//let type be ListingSearch
			}

			switch (action)
			{
				case UpdateCampaignScheduledDateTime:
					{
						if (AuthorizationManager.IsUserAuthorized(PermissionKey.UpdateCampaignScheduledDateTime))
						{
							var scheduledDateTime = ActionParameters.GetDateTimeOrNull("scheduledDateTime");
							if (scheduledDateTime != null)
							{
								status = await CampaignBL.UpdateCampaignScheduledDateTimeAsync(
									ActionParameters.GetInt("idCampaign"), scheduledDateTime.Value);
							}
						}

						return new ProcessActionResult
						{
							Status = status
						};
					}

				case UpdateDripEmailStatus:
					{
						var processStatus = Convert.ToInt32(ActionParameters.GetInt("ProcessStatus"));
						var statusApproved = await CampaignBL.UpdateDripEmailStatusAsync(
							ActionParameters.GetInt("IdDripEmail"),
							processStatus);
						return new ProcessActionResult
						{
							Status = statusApproved
						};
					}

				case GetQueueDripEmailPending:
					{
						var id = ActionParameters.GetInt("idcampaign");
						var queueDripEmailPending = await CampaignBL.GetQueueDripEmailPendingAsync(id);
						return new ProcessActionResult
						{
							Status = queueDripEmailPending != null,
							Data = new { queueDripEmail = queueDripEmailPending }
						};
					}

				case ViewAll:
					{
						switch (type)
						{
							case CampaignType.ListingSearch:
								{
									var searches = (await CampaignBL.GetListingSearchesAsync()).ToList();
									searches.ForEach(search =>
									{
										search.SerializedFilters = ListingSearchFiltersBL.ToJson(
											search.SerializedFilters);
									});
									return new ProcessActionResult
									{
										Status = true,
										Data = new { campaigns = searches.ToArray() }
									};
								}
							case CampaignType.MassEmail:
								{
									var recordsFrom = ActionParameters.GetIntOrNull("from") ?? 0;
									var recordsTo = ActionParameters.GetIntOrNull("to") ?? 10;
									var showActive = ActionParameters.GetString("showActive"); //default value is null
									var searchTeam = ActionParameters.GetString("searchTerm"); //default value is null
									var orderBy = ActionParameters.GetString("orderBy") ?? "DateCreated";
									var orderAscending = ActionParameters.GetBoolOrNull("orderAscending") ?? false;

									var massEmails = await CampaignBL.GetMassEmailCampaignAsync(
										recordsFrom, recordsTo, showActive, searchTeam, orderBy, orderAscending);

									return new ProcessActionResult
									{
										Status = true,
										Data = new
										{
											campaigns = massEmails.Item1,
											TotalResults = massEmails.Item2
										}
									};
								}

							case CampaignType.DripMarketing:
								{
									var dripMarkCampaigns = await CampaignBL.GetDripMarketingCampaignsAsync();
									return new ProcessActionResult
									{
										Status = true,
										Data = new { campaigns = dripMarkCampaigns }
									};
								}

							default:
								{
									throw new Exception($"Action implementation is missing for {action} and type {type}.");
								}
						}
					}


				case Detail:
					{
						var listingSearch = await CampaignBL.GetListingSearchByIdAsync(
							ActionParameters.GetInt("idcampaign"));
						if (listingSearch != null)
						{
							listingSearch.SerializedFilters = ListingSearchFiltersBL.ToJson(
								listingSearch.SerializedFilters);
							return new ProcessActionResult
							{
								Status = true,
								Data = new { campaign = listingSearch }
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false,
								Data = null
							};
						}
					}

				case GetMassEmailRecipientGroups:
					{
						var campaign = await CampaignBL.GetMassEmailRecipientGroupsAsync(
							ActionParameters.GetInt("idcampaign"));
						if (campaign != null)
						{
							if (!string.IsNullOrEmpty(campaign.IdContacts))
							{
								var contactsResult = await ContactSearcher.SearchContactsAsync(
									idContacts: campaign.IdContacts);
								var contacts = contactsResult.ToList();
								var contactsInfo = contacts.Where(
										contact => campaign.IdContacts.Split(',').Contains(
											Convert.ToString(contact.IdContact))).Select(
										selectedContact => !string.IsNullOrEmpty(selectedContact.FirstName) ||
															!string.IsNullOrEmpty(selectedContact.LastName)
											? new KeyValuePair<int, string>(
												selectedContact.IdContact,
												StringFormatters.JoinStrings(new[]
													{selectedContact.FirstName, selectedContact.LastName}))
											: new KeyValuePair<int, string>(selectedContact.IdContact, "Email"))
									.ToList();
								campaign.ContactsInfo = contactsInfo;
							}

							return new ProcessActionResult
							{
								Status = true,
								Data = new { groups = campaign }
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false,
								Data = null
							};
						}
					}

				case GetCampaignEmails:
					{
						var id = ActionParameters.GetInt("idcampaign");
						var idContact = ActionParameters.GetInt("idContact");
						var campaign = await CampaignBL.GetListingSearchByIdAsync(ActionParameters.GetInt("idcampaign"));
						if (campaign != null)
						{
							campaign.SerializedFilters = ListingSearchFiltersBL.ToJson(campaign.SerializedFilters);
							var data = await CampaignBL.GetCampaignEmailsAsync(id, idContact);
							var impressions = await CampaignBL.GetCampaignEmailImpressionsAsync(id, idContact);

							var campaignEmails = new List<object>();
							var ids = data.Select(row => row.IdCampaignEmail).Distinct()
							.ToList();

							foreach (var i in ids)
							{
								try
								{
									var campaignListingImpressions = new List<ListingImpressions>();
									var rows = data.Where(r => r.IdCampaignEmail == i).ToList();
									var timezoneBL = Container.Resolve<ITimeZoneBL>();

									try
									{
										campaignListingImpressions = impressions.Where(
										r => r.IdCampaignEmail == i &&
											Convert.ToInt32(r.ValidationStatus) == 10 &&
											Convert.ToString(r.ClickThroughURL)
												//take only records for corresponding IdCampaignEmail
												.IndexOf("/id/", StringComparison.Ordinal) > -1).Select(
										m => new ListingImpressions
										{
											IdRecord = Convert.ToString(m.ClickThroughURL)
												.Split(new[] { "/id/" }, StringSplitOptions.None)[1],
											DateLogged = timezoneBL.ConvertDateTimeToString(
												timezoneBL.ConvertToLocalDateTime(m.DateLogged,
													AuthenticationManager.CurrentUser.UTCOffsetMinutes))
										}).GroupBy(
										//create listingImpressions object
										listingImpressions => listingImpressions.IdRecord).Select(
										//group same objects by IdRecord
										g => new ListingImpressions
										{
											IdRecord = g.Key,
											DateLogged = string.Join(",",
												g.Select(d => d.DateLogged).ToArray())
											//join the dates each listing was clicked by ,
										}).ToList();
									}
									catch (Exception)
									{
										//
									}

									var campaignEmail = new
									{
										IdCampaignEmail = i,
										DateCreated = rows.FirstOrDefault() == null ? "" : timezoneBL.ConvertDateTimeToString(
														timezoneBL.ConvertToLocalDateTime(rows.FirstOrDefault().DateCreated,
															AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ??
													string.Empty,
										IdRecords = rows.FirstOrDefault() == null ? "" : rows.FirstOrDefault().IdRecord,
										Status = rows.FirstOrDefault() == null ? "" : Enum.GetName(typeof(ValidationStatus), Convert.ToInt32(rows.FirstOrDefault().ValidationStatus)),
										DateValidated = rows.FirstOrDefault() == null ? "" : timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(rows.FirstOrDefault().DateValidated,
																AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
										ValidationGuid = rows.FirstOrDefault() == null ? "" : Convert.ToString(rows.FirstOrDefault().ValidationGuid),
										Listings = new List<object>()
									};

									var listing = rows.Select(row => new CampaignEmailListing
									{
										IdRecord = Convert.ToString(row.IdRecord),
										Title = string.IsNullOrEmpty(row.Title) ? "" : Convert.ToString(row.Title),
										SeoUrl =
											$"http://{currentUser.Website.WebsiteUrl}/id/{Convert.ToString(row.IdRecord)}",
										Thumbnail = string.IsNullOrEmpty(row.PropertyThumbnail) ? "" : Convert.ToString(row.PropertyThumbnail),
										DateLogged = campaignListingImpressions.Where(listingImpressions =>
												listingImpressions.IdRecord == Convert.ToString(row.IdRecord))
											.Select(selectedListingImpressions =>
												string.IsNullOrEmpty(selectedListingImpressions.DateLogged)
													? new[] { string.Empty }
													: selectedListingImpressions.DateLogged.Split(','))
											.FirstOrDefault()
									});

									campaignEmail.Listings.AddRange(listing);
									campaignEmails.Add(campaignEmail);
								}
								catch (Exception)
								{
									//
								}
							}

							return new ProcessActionResult
							{
								Status = true,
								Data = new { campaignEmails = campaignEmails.ToArray() }
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false,
								Data = null
							};
						}
					}

				case AddLeadCampaign:
					{
						var idCampaign = -1;
						var serializedFilters = string.IsNullOrEmpty(ActionParameters.GetString("filters"))
							? "{}"
							: ActionParameters.GetString("filters");

						var idContacts = (List<IntValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("IdContact", "[]"),
														typeof(List<IntValue>)) ?? new List<IntValue>();

						var xmlFilters = ListingSearchFiltersBL.ToXml(serializedFilters);

						if (!string.IsNullOrEmpty(xmlFilters)) //no errors
						{
							idCampaign = await ListingSearchBL.AddLeadCampaignAsync(
								currentUser.CurrentContext.IdAppUserContext,
								currentUser.CurrentContext.IdAccountGroup,
								currentUser.IdUser,
								ActionParameters.GetString("Name"),
								idContacts,
								ActionParameters.GetInt("Frequency"),
								ActionParameters.GetInt("IdTemplate"),
								ActionParameters.GetInt("IdAlertType"),
								xmlFilters,
								ActionParameters.GetBoolOrNull("active"));
						}

						var stat = idCampaign > 0;
						return new ProcessActionResult
						{
							Status = stat,
							Message = stat
								? string.Empty
								: "Error Adding Campaign",
							Data = new { IdCampaign = idCampaign }
						};
					}

				case GetContactsByIdCampaign:
					{
						var idCampaign = ActionParameters.GetInt("IdCampaign");

						var contacts = ShouldMockData
							? new List<LeadSuggestResult>(Builder<LeadSuggestResult>.CreateListOfSize(10).Build())
							: await ListingSearchContactsBL.GetAsync(idCampaign);

						return new ProcessActionResult
						{
							Status = true,
							Data = new { contacts }
						};

					}

				case UpdateListingSearchStatus:
					{
						var idCampaign = ActionParameters.GetInt("IdCampaign");
						var active = ActionParameters.GetBool("Active");

						var updateresult = await ListingSearchBL.UpdateListingSearchStatusAsync(idCampaign, active);

						return new ProcessActionResult
						{
							Status = updateresult
						};

					}

				case UpdateListingSearchFilters:
					{
						var idCampaign = ActionParameters.GetInt("IdCampaign");
						var filters = ActionParameters.GetString("filters");
						var updateStatus = false;

						if (!string.IsNullOrEmpty(filters))
						{
							var xmlFilters = ListingSearchFiltersBL.ToXml(
								ActionParameters.GetString("filters"));
							if (!string.IsNullOrEmpty(xmlFilters)) //no error
							{
								updateStatus = await ListingSearchBL.UpdateListingSearchFiltersAsync(idCampaign, xmlFilters);
							}

						}

						return new ProcessActionResult
						{
							Status = updateStatus
						};

					}

				case ResetListingSearch:
					{
						var idCampaign = ActionParameters.GetInt("IdCampaign");
						var reset = ActionParameters.GetBool("reset");

						var resetresult = await ListingSearchBL.ResetListingSearchAsync(idCampaign, reset);

						return new ProcessActionResult
						{
							Status = resetresult
						};

					}

				case GetListingSearchTemplates:
					{
						var idAlertType = ActionParameters.GetIntOrNull("idAlertType");

						var templates = ShouldMockData
							? new List<ListingSearchTemplate>(Builder<ListingSearchTemplate>.CreateListOfSize(10).Build())
							: await ListingSearchTemplatesBL.GetListingSearchTemplatesAsync(idAlertType);

						return new ProcessActionResult
						{
							Status = true,
							Data = new { templates }
						};

					}

				case AddDripMarketingCampaign:
					{
						var dripType = ActionParameters.Exists("type")
							? ActionParameters.GetInt("type")
							: (int)CampaignType.DripMarketing;

						int idContact = ActionParameters.GetInt("idcontact");

						status = await CampaignBL.AddDripMarketingCampaignAsync(
							idContact,
							ActionParameters.GetInt("dripmarketingworkflow"),
							ActionParameters.GetString("StartDate"),
							ActionParameters.GetString("IdListing"),
							dripType);

						List<Gabriels.CRM.BusinessLayer.Entities.Campaigns.DripMarketingCampaign> dripMarketing = null;
						if (status)
						{
							if (dripType == (int)CampaignType.DripMarketing)
							{
								dripMarketing = (await CampaignBL.GetDripMarketingCampaignsByIdContactAsync(
									idContact)).ToList();
							}
							else if (dripType == (int)CampaignType.ListingDripWorkflow)
							{
								dripMarketing = (await CampaignBL.GetDripMarketingCampaignsByIdListingAsync(
									ActionParameters.GetString("IdListing"))).ToList();
							}
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status
								? string.Empty
								: "Error Adding Campaign",
							Data = new { DripCampaigns = status ? dripMarketing : null }
						};
					}

				case GetListingSearchCampaignsByIdContact:
					{
						var idContact = ActionParameters.GetInt("IdContact");
						var result = await CampaignBL.GetListingSearchCampaignsByIdContactAsync(idContact);
						return new ProcessActionResult
						{
							Status = result != null,
							Data = new { ListingSearchCampaigns = result }
						};


					}
				case AddDripMarketingCampaignRecipients:
					{
						var idCampaignType = ActionParameters.Exists("type")
							? ActionParameters.GetInt("type")
							: (int)CampaignType.DripMarketing;
						var idContacts = ActionParameters.GetString("idcontacts");

						if (!string.IsNullOrEmpty(idContacts))
						{
							var contacts = idContacts.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
							foreach (var idContact in contacts)
							{
								status = await CampaignBL.AddDripMarketingCampaignAsync(
									Convert.ToInt32(idContact),
									ActionParameters.GetInt("dripmarketingworkflow"),
									ActionParameters.GetString("StartDate"),
									ActionParameters.GetString("IdListing"),
									idCampaignType);
							}

							return new ProcessActionResult
							{
								Status = status,
								Message = status
									? string.Empty
									: "Error Adding Some of the selected recipients"
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Error Adding Recipients"
							};
						}
					}

				case UpdateDripMarketingCampaign:
					{
						status = await CampaignBL.UpdateDripMarketingCampaignAsync(
							ActionParameters.GetInt("IdDripEmail"),
							ActionParameters.GetString("Subject"),
							ActionParameters.GetString("Body"),
							ActionParameters.GetString("ProcessStatus"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error Updating Campaign"
						};
					}



				case UpdateCampaignStatus:
					{
						var campaignTypeId = ActionParameters.GetInt("campaigntype");
						var campaignType = Enum.IsDefined(typeof(CampaignType), campaignTypeId)
							? (CampaignType)campaignTypeId
							: CampaignType.ListingSearch;

						status = await CampaignBL.UpdateCampaignStatusAsync(
							ActionParameters.GetInt("idcampaign"),
							ActionParameters.GetBool("status"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status
								? "Campaign status has been updated successfully"
								: "Error Updating Campaign Status"
						};
					}

				case DeleteListingSearchCampaign:
					{
						status = await ListingSearchBL.DeleteListingSearchCampaignAsync(
							currentUser.CurrentContext.IdAppUserContext,
							ActionParameters.GetInt("idcampaign"),
							currentUser.IdUser //question what is the meaning of IdAgent and CreatedBy???
						);
						return new ProcessActionResult
						{
							Status = status,
							Message = status
								? "Campaign  have been deleted successfully"
								: "Error Deleting Campaign"
						};
					}

				case UpdateListingSearchCampaign:
					{

						var idContacts = (List<IntValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("IdContact", "[]"),
															typeof(List<IntValue>)) ?? new List<IntValue>();


						status = await ListingSearchBL.UpdateListingSearchCampaignAsync(
							currentUser.IdAppUser,
							currentUser.CurrentContext.IdAccountGroup,
							ActionParameters.GetInt("idcampaign"),
							currentUser.IdUser, //question what is the meaning of IdAgent and CreatedBy???
							ActionParameters.GetString("Name"),
							idContacts,
							ActionParameters.GetIntOrNull("Frequency"),
							ActionParameters.GetIntOrNull("IdAlertType"),
							ActionParameters.GetIntOrNull("IdTemplate"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status
								? "Campaign  have been updated successfully"
								: "Error Updating Campaign"
						};
					}
				case GetCampaignEmailCountSentTodayByUser:
					{
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								totalEmailSentToday = await CampaignBL.GetCampaignEmailCountSentTodayByUserAsync()
							}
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