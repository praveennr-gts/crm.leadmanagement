using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;

namespace LeadManagement.Includes.ajax
{
	public class Campaigns : BaseAjaxPage
	{
		public IContactsBL ContactsBL { get; set; }
		public IContactSearcher ContactSearcher { get; set; }
		public IListingSearchFilters ListingSearchFiltersBL { get; set; }

		protected void Page_Load(object Sender, EventArgs E)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				var currentUser = AuthenticationManager.CurrentUser;

				String returnValue = string.Empty;
				bool status;
				CampaignType type = CampaignType.ListingSearch;
				ProcessActionResult actionResult;
				try
				{
					type = (CampaignType) ActionParameters.GetInt("campaigntype");
				}
				catch (Exception ex)
				{
					//let type be ListingSearch
				}

				switch (Action)
				{
					case PageAction.UpdateDripEmailStatus:
					{
						var processStatus = Convert.ToInt32(ActionParameters.GetInt("ProcessStatus"));
						var statusApproved = CampaignController.UpdateDripEmailStatus(
							ActionParameters.GetInt("IdDripEmail"),
							processStatus);
						actionResult = new ProcessActionResult {Status = statusApproved};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetQueueDripEmailPending:
					{
						var id = ActionParameters.GetInt("idcampaign");
						var queueDripEmail = CampaignController.GetQueueDripEmailPending(id);
						actionResult = new ProcessActionResult
						{
							Status = (queueDripEmail != null), Data = new {queueDripEmail = queueDripEmail}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ViewAll:
					{
						if (type == CampaignType.ListingSearch)
						{
							List<ListingSearchCampaign> searches = CampaignController.GetListingSearches();
							searches.ForEach(search =>
							{
								search.SerializedFilters =
									ListingSearchFiltersBL.ToJson(search.SerializedFilters);
							});
							actionResult = new ProcessActionResult {Status = true, Data = new {campaigns = searches}};
							returnValue = LeadManagementHelper.Serialize(actionResult);
						}
						else if (type == CampaignType.MassEmail)
						{
							List<MassEmailCampaign> massEmails = CampaignController.GetMassEmailCampaign();

							actionResult = new ProcessActionResult {Status = true, Data = new {campaigns = massEmails}};
							returnValue = LeadManagementHelper.Serialize(actionResult);
						}
						else if (type == CampaignType.DripMarketing)
						{
							List<DripMarketingCampaign> dripMarkCampaigns =
								CampaignController.GetDripMarketingCampaigns();
							actionResult = new ProcessActionResult
								{Status = true, Data = new {campaigns = dripMarkCampaigns}};
							returnValue = LeadManagementHelper.Serialize(actionResult);
						}

						break;
					}

					case PageAction.GetWorkflows:
					{

						var idCampaignType = ActionParameters.GetInt("type") > 0
							? ActionParameters.GetInt("type")
							: (int) CampaignType.DripMarketing;
						var workflowList = CampaignController.GetDripMarketingWorkflows(idCampaignType);

						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {workflows = workflowList}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetWorkflowById:
					{

						var idDripMarketingWorkflow = ActionParameters.GetInt("id");
						var workflow = CampaignController.GetDripMarketingWorkflowById(idDripMarketingWorkflow);
						status = workflow != null;
						actionResult = new ProcessActionResult
						{
							Status = status, Data = new {workflow}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetWorkflowTasks:
					{
						var idDripMarketingWorkflow = ActionParameters.GetInt("id");
						var workflowTaskList = CampaignController.GetDripMarketingWorkflowTasks(
							idDripMarketingWorkflow);
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {workflowTasks = workflowTaskList}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.Detail:
					{
						var listingSearch = CampaignController.GetListingSearchById(
							ActionParameters.GetInt("idcampaign"));
						if (listingSearch != null)
						{
							listingSearch.SerializedFilters = ListingSearchFiltersBL.ToJson(
								listingSearch.SerializedFilters);
							actionResult = new ProcessActionResult
							{
								Status = true, Data = new {campaign = listingSearch}
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
						}
						else
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false, Data = null
							});
						}

						break;
					}

					case PageAction.GetMassEmailReciepientGroups:
					{
						var campaign = CampaignController.GetMassEmailReciepientGroups(
							ActionParameters.GetInt("idcampaign"));
						if (campaign != null)
						{

							if (!string.IsNullOrEmpty(campaign.IdContacts))
							{
								var contactsResult = await ContactSearcher.SearchContactsAsync(
									idContacts: campaign.IdContacts);
								var contacts = contactsResult.ToList();
								var contactsInfo = contacts.Where(contact => campaign.IdContacts.Split(',')
										.Contains(Convert.ToString(contact.IdContact))).Select(
										selectedContact => !string.IsNullOrEmpty(selectedContact.FirstName) ||
															!string.IsNullOrEmpty(selectedContact.LastName)
											? new KeyValuePair<int, string>(selectedContact.IdContact,
												StringFormatters.JoinStrings(new[]
												{
													selectedContact.FirstName, selectedContact.LastName
												}))
											: new KeyValuePair<int, string>(selectedContact.IdContact, "Email"))
									.ToList();
								campaign.ContactsInfo = contactsInfo;
							}

							actionResult = new ProcessActionResult
							{
								Status = true, Data = new {groups = campaign}
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
						}
						else
						{
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = false, Data = null
							});
						}

						break;
					}

					case PageAction.GetCampaignEmails: //TODO:refactor to return ProcessActionResult
					{
						var id = ActionParameters.GetInt("idcampaign");
						var campaign = CampaignController.GetListingSearchById(ActionParameters.GetInt("idcampaign"));
						if (campaign != null)
						{
							campaign.SerializedFilters = ListingSearchFiltersBL.ToJson(campaign.SerializedFilters);
							var data = CampaignController.GetCampaignEmails(id);
							var impressions = CampaignController.GetCampaignEmailImpressions(id);

							var impressionsData = impressions.OfType<DataRow>().ToList();
							var campaignEmails = new List<object>();
							var lstRows = data.OfType<DataRow>().ToList();
							var ids = lstRows.Select(row => Convert.ToInt32(row["IdCampaignEmail"])).Distinct()
								.ToList();

							foreach (var i in ids)
							{
								try
								{
									var campaignListingImpressions = new List<ListingImpressions>();
									var rows = lstRows.Where(r => Convert.ToInt32(r["IdCampaignEmail"]) == i).ToList();
									var timezoneBL = Container.Resolve<ITimeZoneBL>();

									try
									{
										campaignListingImpressions = impressionsData
											.Where(r => Convert.ToInt32(r["IdCampaignEmail"]) == i &&
														Convert.ToInt32(r["ValidationStatus"]) == 10 &&
														Convert.ToString(r["ClickThroughURL"])
															.IndexOf("/id/", StringComparison.Ordinal) >
														-1) //take only records for corresponding IdCampaignEmail
											.Select(m => new ListingImpressions
											{
												IdRecord = Convert.ToString(
													m["ClickThroughURL"]).Split(new[] {"/id/"},
													StringSplitOptions.None)[1],
												DateLogged = timezoneBL.ConvertDateTimeToString(
													timezoneBL.ConvertToLocalDateTime(m["DateLogged"],
														AuthenticationManager.CurrentUser.UTCOffsetMinutes))
											}) //create listingImpressions object
											.GroupBy(listingImpressions => listingImpressions.IdRecord)
											//group same objects by IdRecord
											.Select(g => new ListingImpressions
											{
												IdRecord = g.Key,
												DateLogged = string.Join(",", g.Select(d => d.DateLogged)
													.ToArray()) //join the dates each listing was clicked by ,
											}).ToList();

									}
									catch (Exception ex)
									{
										//
									}

									var campaignEmail = new
									{
										IdCampaignEmail = i,
										DateCreated = timezoneBL.ConvertDateTimeToString(
														timezoneBL.ConvertToLocalDateTime(rows[0]["DateCreated"],
															AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ??
													string.Empty,
										IdRecords = rows[0].Table.Columns.Contains("IdRecords")
											? Convert.ToString(rows[0]["IdRecords"])
											: string.Empty,
										Status = rows[0].Table.Columns.Contains("ValidationStatus")
											? Enum.GetName(typeof(ValidationStatus),
												Convert.ToInt32(
													rows[0]["ValidationStatus"]))
											: string.Empty,
										DateValidated = timezoneBL.ConvertDateTimeToString(
															timezoneBL.ConvertToLocalDateTime(rows[0]["DateValidated"],
																AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ??
														string.Empty,
										ValidationGuid = rows[0].Table.Columns.Contains("ValidationGuid")
											? Convert.ToString(rows[0]["ValidationGuid"])
											: string.Empty,
										Listings = new List<object>()
									};

									var listing = rows.Select(row => new CampaignEmailListing
									{
										IdRecord = Convert.ToString(row["IdRecord"]),
										Title = Convert.ToString(row["Title"]),
										SeoUrl =
											$"http://{currentUser.Website.WebsiteUrl}/id/{Convert.ToString(row["IdRecord"])}",
										Thumbnail = Convert.ToString(row["PropertyThumbnail"]),
										DateLogged = campaignListingImpressions
											.Where(listingImpressions =>
												listingImpressions.IdRecord == Convert.ToString(row["IdRecord"]))
											.Select(selectedListingImpressions =>
												String.IsNullOrEmpty(selectedListingImpressions.DateLogged)
													? new[] {string.Empty}
													: selectedListingImpressions.DateLogged.Split(','))
											.FirstOrDefault()
									});

									campaignEmail.Listings.AddRange(listing);
									campaignEmails.Add(campaignEmail);
								}
								catch (Exception ex)
								{
									//
								}

							}

							actionResult = new ProcessActionResult
							{
								Status = true, Data = new {campaignEmails = campaignEmails.ToArray()}
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
						}
						else
						{
							returnValue = LeadManagementHelper.Serialize(
								new ProcessActionResult
								{
									Status = false, Data = null
								});
						}

						break;
					}

					case PageAction.AddLeadCampaign:
					{
						var idCampaign = -1;
						var serializedFilters = string.IsNullOrEmpty(ActionParameters.GetString("filters"))
							? "{}"
							: ActionParameters.GetString("filters");

						KeyValuePair<string, string> temp = ListingSearchFiltersBL.ToXml(serializedFilters);

						if (temp.Key == string.Empty) //no errors
						{
							idCampaign = CampaignController.AddLeadCampaign(
								currentUser.IdAppUser,
								currentUser.IdAccountGroup,
								currentUser.IdUser,
								ActionParameters.GetString("Name"),
								ActionParameters.GetInt("IdLead"),
								ActionParameters.GetInt("Frequency"),
								temp.Value,
								ActionParameters.GetBoolorNull("active"));
						}

						var stat = idCampaign > 0;
						actionResult = new ProcessActionResult
						{
							Status = stat,
							Message = stat
								? string.Empty
								: "Error Adding Campaign",
							Data = new {IdCampaign = idCampaign}
						};

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.AddDripMarketingCampaign:
					{
						var dripType = ActionParameters.Exists("type")
							? ActionParameters.GetInt("type")
							: (int) CampaignType.DripMarketing;

						status = CampaignController.AddDripMarketingCampaign(ActionParameters.GetInt("idcontact"),
							ActionParameters.GetInt("dripmarketingworkflow"),
							ActionParameters.GetString("StartDate"),
							ActionParameters.GetString("IdListing"),
							dripType);

						List<DripMarketingCampaign> dripMarketing = null;
						if (status)
						{
							if (dripType == (int) CampaignType.DripMarketing)
							{
								dripMarketing = CampaignController.GetDripMarketingCampaignsByIdLead(
									ActionParameters.GetInt("idlead"));
							}
							else if (dripType == (int) CampaignType.ListingDripWorkflow)
							{
								dripMarketing = CampaignController.GetDripMarketingCampaignsByIdListing(
									ActionParameters.GetString("IdListing"));
							}
						}

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status
								? string.Empty
								: "Error Adding Campaign",
							Data = new {DripCampaigns = status ? dripMarketing : null}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.AddDripMarketingCampaignRecipients:
					{
						var idCampaignType = ActionParameters.Exists("type")
							? ActionParameters.GetInt("type")
							: (int) CampaignType.DripMarketing;
						status = false;
						var idContacts = ActionParameters.GetString("idcontacts");

						if (!string.IsNullOrEmpty(idContacts))
						{
							var contacts = idContacts.Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries);
							foreach (var idContact in contacts)
							{
								status = CampaignController.AddDripMarketingCampaign(Convert.ToInt32(idContact),
									ActionParameters.GetInt("dripmarketingworkflow"),
									ActionParameters.GetString("StartDate"),
									ActionParameters.GetString("IdListing"),
									idCampaignType);
							}

							actionResult = new ProcessActionResult
							{
								Status = status,
								Message = status
									? string.Empty
									: "Error Adding Some of the selected recipients"
							};
						}
						else
						{
							actionResult = new ProcessActionResult
							{
								Status = false,
								Message = "Error Adding Recipients"
							};
						}

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.UpdateDripMarketingCampaign:
					{
						status = CampaignController.UpdateDripMarketingCampaign(
							ActionParameters.GetInt("IdDripEmail"),
							ActionParameters.GetString("Subject"),
							ActionParameters.GetString("Body"),
							ActionParameters.GetString("ProcessStatus"));

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error Updating Campaign"
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.CreateDripMarketingWorkflow:
					{
						var idDripMarketingWorkflow = CampaignController.CreateDripMarketingWorkflow(
							ActionParameters.GetString("Name"),
							ActionParameters.GetString("Description"),
							ActionParameters.GetIntOrNull("IdDripMarketingWorkflow"),
							FixedDate: ActionParameters.Exists("FixedDate")
								? ActionParameters.GetString("FixedDate")
								: "N");
						var success = idDripMarketingWorkflow > 0;

						actionResult = new ProcessActionResult
						{
							Status = success,
							Data = new {id = idDripMarketingWorkflow},
							Message = success ? "Success Creating Drip Workflow" : "Error Creating Drip Workflow"
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.UpdateDripMarketingWorkflow:
					{
						var updateDripWorkflowStatus =
							CampaignController.UpdateDripMarketingWorkflow(
								ActionParameters.GetInt("IdDripMarketingWorkflow"),
								ActionParameters.GetString("Name"),
								ActionParameters.GetString("Description"),
								ActionParameters.Exists("FixedDate")
									? (ActionParameters.GetString("FixedDate") == "Y" ? 'Y' : 'N')
									: 'N');

						actionResult = new ProcessActionResult
						{
							Status = updateDripWorkflowStatus,
							Message = updateDripWorkflowStatus
								? "Success Updating Drip Workflow"
								: "Error Updating Drip Workflow"
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.UpdateCampaignStatus:
					{
						var campaignTypeId = ActionParameters.GetInt("campaigntype");
						var campaignType = Enum.IsDefined(typeof(CampaignType), campaignTypeId)
							? (CampaignType) campaignTypeId
							: CampaignType.ListingSearch;

						status = CampaignController.UpdateCampaignStatus(
							ActionParameters.GetInt("idcampaign"),
							campaignType,
							ActionParameters.GetBool("status"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Campaign status has been updated successfully"
									: "Error Updating Campaign Status"
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.RemoveWorkflowTask:
					{
						status = CampaignController.RemoveWorkflowTask(ActionParameters.GetInt("idTask"),
							ActionParameters.GetInt("idWorkflow"));
						actionResult = new ProcessActionResult
							{Status = status, Message = status ? string.Empty : "Error removing task", Data = null};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.RemoveWorkflow:
					{
						status = CampaignController.RemoveWorkflow(ActionParameters.GetInt("idWorkflow"));
						actionResult = new ProcessActionResult
							{Status = status, Message = status ? string.Empty : "Error removing workflow", Data = null};

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.DeleteListingSearchCampaign:
					{
						status = CampaignController.DeleteListingSearchCampaign(
							currentUser.IdAppUser,
							ActionParameters.GetInt("idcampaign"),
							currentUser.IdUser //question what is the meaning of IdAgent and CreatedBy???
						);

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status
								? "Campaign  have been deleted successfully"
								: "Error Deleting Campaign"
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.UpdateListingSearchCampaign:
					{
						var filters = ActionParameters.GetString("filters");
						if (!String.IsNullOrEmpty(filters))
						{
							var temp = ListingSearchFiltersBL.ToXml(
								ActionParameters.GetString("filters"));
							if (temp.Key == string.Empty) //no error
								filters = temp.Value;
							else
								ExceptionLogger.LogException(new CRMException(
									$"UpdateListingSearchCampaign - convert filters to XML Error -  IdCampaign {ActionParameters.GetInt("idcampaign")}, [{ActionParameters.GetString("filters")}] "));
						}

						status = CampaignController.UpdateListingSearchCampaign(
							currentUser.IdAppUser,
							currentUser.IdAccountGroup,
							ActionParameters.GetInt("idcampaign"),
							filters,
							currentUser.IdUser, //question what is the meaning of IdAgent and CreatedBy???
							ActionParameters.GetString("Name"),
							ActionParameters.GetIntOrNull("Frequency"),
							ActionParameters.GetBoolorNull("active"),
							ActionParameters.GetBoolorNull("reset"));

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status
									? "Campaign  have been updated successfully"
									: "Error Updating Campaign"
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

	public class CampaignEmailListing
	{
		public string IdRecord { get; set; }
		public string Title { get; set; }
		public string SeoUrl { get; set; }
		public string Thumbnail { get; set; }
		public string[] DateLogged { get; set; }
	}

	public class ListingImpressions
	{
		public string IdRecord { get; set; }
		public string DateLogged { get; set; }
	}
}