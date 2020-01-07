using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Teams;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using LeadManagement.InternalClasses;
using LeadManagement.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for LeadsHandler
	/// </summary>
	public class LeadsHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string Detail = "Detail";
		internal const string DeleteLead = "DeleteLead";
		internal const string ViewAllPortfolioUsers = "ViewAllPortfolioUsers";
		internal const string GetLeadRoutingList = "GetLeadRoutingList";
		internal const string StartLeadRouting = "StartLeadRouting";
		internal const string GetLeadRouting = "GetLeadRouting";
		internal const string UpdateLeadRouting = "UpdateLeadRouting";
		internal const string RequestFloorDuty = "RequestFloorDuty";
		internal const string GetCustomerInfo = "GetCustomerInfo";
		internal const string RequestLeadUpdate = "RequestLeadUpdate";

		private const string GetLeadEmailContext = "GetLeadEmailContext";
		private const string LeadLookup = "LeadLookup";
		private const string GetCustomerLeads = "GetCustomerLeads";
		private const string GetChildContacts = "GetChildContacts";
		private const string GetContacts = "GetContacts";
		private const string GetWizardContext = "GetWizardContext";
		private const string GetMpsEmailById = "GetMPSEmailById";
		private const string ReassignLead = "ReassignLead";
		private const string UpdateContactStatus = "UpdateContactStatus";
		private const string DeleteLeads = "DeleteLeads";
		private const string AddLeadReferralSources = "AddLeadReferralSources";
		private const string AddLeadReferralInfo = "AddLeadReferralInfo";
		private const string GetSmsTemplates = "GetSmsTemplates";
		private const string ConvertPortfolioUserToLead = "ConvertPortfolioUserToLead";
		private const string GetAgentsOnDuty = "GetAgentsOnDuty";
		private const string GetFloorDutySchedule = "GetFloorDutySchedule";
		private const string GetContactStatusTypeAndFlag = "GetContactStatusTypeAndFlag";
		private const string ForwardLead = "ForwardLead";
		private const string GetLeadReferralSourcesAgentsStatusesCategories = "GetLeadReferral_Sources_Agents_Statuses_Categories";
		private const string DeleteLeadReferral = "DeleteLeadReferral";
		private const string GetLeadReferralInfo = "GetLeadReferralInfo";
		private const string GetLeadReferrals = "GetLeadReferrals";
		private const string UpdateCustomerInfo = "UpdateCustomerInfo";
		private const string DeleteLeadRecordAssociation = "DeleteLeadRecordAssociation";
		private const string AddLeadListingAssociation = "AddLeadListingAssociation";
		private const string GetAgentsRanked = "GetAgentsRanked";

		public IContactsBL ContactsBL { get; set; }
		public IContactSearcher ContactSearcher { get; set; }
		public ILeadSuggestBL LeadSuggestBL { get; set; }
		public ITemplatesBL TemplatesBL { get; set; }
		public ITeamsBL TeamsBL { get; set; }

		public IDXServiceProxyBL DxServiceProxyBL { get; set; }

		/// <inheritdoc />
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var status = false;

			switch (action)
			{
				case GetLeadEmailContext:
				{
					if (ActionParameters.GetInt("idlead") > 0)
					{
						var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
						if (lead == null)
						{
							//set error 500
							HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
							break;
						}
						else
						{
							var leadContext = ContactController.GetContactContext(Convert.ToString(lead.IdContact));
							return new ProcessActionResult
							{
								Status = true,
								Data = new {leadcontext = leadContext, user = UserController.GetRenderContext()}
							};
						}
					}
					else
					{
						HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters for action");
						break;
					}
				}

				case LeadLookup:
				{
					var searchTerm = ActionParameters.GetString("match");
					var resultCount = ActionParameters.GetIntOrNull("maxResults") ?? 50;
					var leads = await LeadSuggestBL.GetLeadSuggestAsync(searchTerm, resultCount);
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new {leads}
					};
				}

				case GetCustomerLeads:
				{
					var leadResults = ContactController.GetCustomerLeads(
						IdAgent: ActionParameters.GetString("agentId")
					);

					// remove extra info from results page
					var leads = (List<Lead>) leadResults.Data;

					var leadWrappers = leads.Select(l => l.ToWrapper()).ToList();
					var brokerAgents = UserController.GetBrokerAgents();
					foreach (var lead in leadWrappers)
					{
						var agentInfo = LeadManagementHelper.AgentLookupById(brokerAgents, lead.IdAgent);
						lead.AgentName = string.IsNullOrEmpty(agentInfo.AgentName)
							? "[unassigned]"
							: agentInfo.AgentName;
						if (lead.AgentName == "[unassigned]")
						{
							//set idAgent to empty string
							lead.IdAgent = string.Empty;
						}
					}

					return new ProcessActionResult
					{
						Message = string.Empty,
						Status = true,
						Data = new
						{
							leads = leadWrappers,
							totalResults = leadResults.TotalResults,
							draw = ActionParameters.GetInt("draw")
						}
					};
				}

				case GetChildContacts:
				{
					if (ActionParameters.GetInt("idlead") > 0)
					{
						var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
						if (lead == null)
						{
							//set error 500
							HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
						}
						else
						{
							lead.ChildContacts = (await ContactsBL.GetContactsByParentContactIdAsync(lead.IdContact))
								.ToArray();
							return new ProcessActionResult
							{
								Message = string.Empty, Status = true, Data = new {childContacts = lead.ChildContacts}
							};
						}
					}

					break;
				}

				case GetContacts:
				{
					try
					{
						// get contacts
						var onlyLeads = false;
						var orderBy = ActionParameters.GetString("searchTerm");
						if (!string.IsNullOrEmpty(ActionParameters.GetString("contactType")) &&
							ActionParameters.GetString("contactType") == "leads")
						{
							onlyLeads = true;
							orderBy = "IdLead";
						}

						var searchTerm = string.IsNullOrEmpty(ActionParameters.GetString("searchTerm"))
							? null
							: ActionParameters.GetString("searchTerm");
						var idAgent = string.IsNullOrEmpty(ActionParameters.GetString("IdAgent"))
							? null
							: ActionParameters.GetString("IdAgent");
						var searchContactsAsync = await ContactSearcher.SearchContactsAsync(searchTerm: searchTerm,
							orderBy: orderBy, idAgent: idAgent);
						var allContacts = searchContactsAsync;

						// if only contacts that are leads, filter non-lead contacts
						if (onlyLeads)
						{
							allContacts = allContacts.Where(contact => contact.IdLead > 0);
						}

						// build the response object for contacts
						var simpleContacts = allContacts.Select(contact => new
						{
							Name = $"{StringFormatters.JoinStrings(new[] {contact.FirstName, contact.LastName})} [{contact.Email}]",
							contact.IdContact,
							contact.IdLead
						}).ToArray();


						// build response
						return new ProcessActionResult
						{
							Status = true,
							Message = string.Empty,
							Data = new
							{
								contacts = simpleContacts,
								totalContactsCount = searchContactsAsync.Any()
									? searchContactsAsync.First().TotalResults
									: 0,
							}
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"GetContacts {LeadManagementHelper.Serialize(ActionParameters)}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Message = "Error retrieving contacts. Please retry."
						};
					}
				}

				case GetWizardContext:
				{
					try
					{
						// get contact tags
						var idAgents = (List<StringValue>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("idAgent", "[]"), typeof(List<StringValue>));

						// if we will want more control over what tags are returned for senderType single or multiple
						// we can pass OnBehalfOfMultipleAgents = true (false is default)
						var onBehalfOfMultipleAgents = ActionParameters.GetBoolorNull("senderTypeMultiple") ?? false;
						if (idAgents == null)
						{
							onBehalfOfMultipleAgents = false;
						}

						var contactTags =
							await ContactsBL.GetContactTagsForDripAsync(idAgents, onBehalfOfMultipleAgents);

						contactTags = contactTags.OrderBy(c => c.Name);

						// get lead status
						var contactStatuses = (await ConfigurationBL.GetContactStatusesAsync(currentUser.IdAppUser))
							.Select(item => new
							{
								Name = item.Name,
								IdStatusGroup = item.IdContactStatus
							});

						// get templates
						var emailTemplatesAsync = await TemplatesBL.GetEmailTemplatesAsync(
							ActionParameters.GetInt("type"));
						var templates = (emailTemplatesAsync.Item1).Select(template => new
						{
							id = template.IdEmailTemplate,
							name = template.Name,
							groupId = template.IdEmailTemplateGroup
						}).ToArray();
						// templates.Insert(0, new { id = 0, name = "[Blank]"});

						// get the template groups, and build them to reference the templates
						var templateGroups = TemplateController.GetEmailTemplateGroups().Select(
								templateGroup => new
								{
									groupname = templateGroup.Key,
									templates = templates.Where(template => template.groupId == templateGroup.Value)
								})
							.Where(templateGroup => templateGroup.templates.Any());

						// gets the values for lead type
						var leadTypes = UserController.GetLeadType().Select(leadType => new
						{
							IdLeadType = leadType.Value,
							Name = leadType.Key
						});

						// if type greater than 20
						if (ActionParameters.GetInt("type") > 20)
						{
							// build a custom group name based on type
							string groupName;
							if (ActionParameters.GetInt("type") == 25)
								groupName = "Listing Marketing";
							else if (ActionParameters.GetInt("type") == 1000)
								groupName = "Xcelerate Library";
							else if (ActionParameters.GetInt("type") == 1010)
								groupName = "SIR Branding";
							else
								groupName = string.Empty;

							// build a new collection of template groups
							templateGroups = new[]
							{
								new {groupname = groupName, templates = templates.AsEnumerable()}
							};
						}

						var tags = contactTags.ToList();
						return new ProcessActionResult
						{
							Status = true, Message = string.Empty,
							Data = new
							{
								statusgroups = contactStatuses,
								templates,
								templateGroups,
								tagGroups = tags.Where(c => !c.IsPredefined).ToArray(),
								predefinedTagGroups = tags.Where(c => c.IsPredefined).ToArray(),
								leadtypegroups = leadTypes,
								agents = currentUser.RecordType != RecordType.Agent
									? UserController.GetRegisteredAgents()
										.Select(agentInfo => new {agentInfo.AgentId, agentInfo.AgentName})
									: null
							}
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"GetWizardContext {LeadManagementHelper.Serialize(ActionParameters)}", ex));
						return new ProcessActionResult
						{
							Status = false,
							Message = "Error retrieving leads, groups and contacts. Please retry."
						};
					}
				}

				case Detail:
				{
					if (ActionParameters.GetInt("idlead") <= 0)
					{
						// set error 500
						HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters for action");
						break;
					}

					var leadAsync = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));


					if (leadAsync == null)
					{
						// set error 500
						HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
						break;
					}

					return new ProcessActionResult
					{
						Status = true, Data = new {lead = leadAsync}
					};
				}

				case GetMpsEmailById:
				{
					var email = LeadController.GetMPSEmailById(ActionParameters.GetInt("idEmail"));

					return new ProcessActionResult
					{
						Status = (email != null), Data = new {logMPSEmail = email}
					};
				}

				case ReassignLead:
				{
					var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
					if (lead == null)
					{
						return new ProcessActionResult
						{
							Status = false, Message = "Lead was not found."
						};
					}
					else
					{
						var teams = await TeamsBL.GetTeamsAsync(recordsTo: 0);
						if (!AuthorizationManager.IsUserAuthorized(PermissionKey.ReassignLead) && teams.Item2 == 0 && !FeatureConfiguration.IsFeatureEnabled("enableGTS"))
						{
							return new ProcessActionResult
							{
								Status = false, Message = "ErrorAuthorizingAction"
							};
						}
						else
						{
							var reassignStatus = LeadController.ReassignAgentLead(
								ActionParameters.GetInt("idlead"),
								ActionParameters.GetString("idagent"),
								ActionParameters.GetString("comments"),
								string.IsNullOrEmpty(ActionParameters.GetString("ShouldNotifyAgentByEmail"))
									? "Y"
									: ActionParameters.GetString("ShouldNotifyAgentByEmail"));
							var contact = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
							await ContactsBL.UpdateLastActiveDateAsync(contact.IdContact);

							return new ProcessActionResult
							{
								Status = reassignStatus, Message = string.Empty, Data = new {lead = contact}
							};
						}
					}
				}

				case DeleteLead:
				{
					var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
					if (lead == null)
					{
						//set error 500
						HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
						break;
					}
					else
					{
						var markAsSpam = !string.IsNullOrEmpty(ActionParameters.GetString("markAsSpam")) &&
										ActionParameters.GetString("markAsSpam") == "Yes";
						var statusDeleted = LeadController.DeleteLead(ActionParameters.GetInt("idlead"),
							ActionParameters.GetInt("idcontact"), markAsSpam);
						return new ProcessActionResult
						{
							Status = statusDeleted,
							Message = statusDeleted
								? $"Lead has been deleted {(markAsSpam ? " and marked as spam" : string.Empty)}"
								: "Error deleting lead"
						};
					}
				}

				case UpdateContactStatus:
				{
					var contact = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
					if (contact == null)
					{
						//set error 500
						HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
						break;
					}
					else
					{
						var updateStatus = LeadController.UpdateContactStatus(contact.IdContact,
							ActionParameters.GetInt("contactStatus"),
							ActionParameters.GetString("Reason"),
							ActionParameters.GetString("Competitor"),
							ActionParameters.GetString("Comments"));
						await ContactsBL.UpdateLastActiveDateAsync(contact.IdContact);

						return new ProcessActionResult
						{
							Status = updateStatus,
							Message = updateStatus ? string.Empty : "Success converting the lead",
							Data = null
						};
					}
				}

				case DeleteLeads:
				{
					var leadsToBeDeleted = ActionParameters.GetString("idleads").Contains(",")
						? ActionParameters.GetString("idleads")
							.Split(new[] {","}, StringSplitOptions.RemoveEmptyEntries)
						: new[] {ActionParameters.GetString("idleads")};
					var statusDeleteLeads = true;
					foreach (var l in leadsToBeDeleted)
					{
						statusDeleteLeads = LeadController.DeleteLead(Convert.ToInt32(l), 0);
					}

					return new ProcessActionResult
					{
						Status = statusDeleteLeads,
						Message = statusDeleteLeads ? "Leads have been deleted" : "Error deleting some leads"
					};
				}

				case AddLeadReferralSources:
				{
					var statusAction = LeadController.AddLeadReferralSources(ActionParameters.GetString("Sources"));
					return new ProcessActionResult()
					{
						Status = statusAction,
						Message = statusAction ? string.Empty : "Error Adding Lead Referral Sources"
					};
				}

				case AddLeadReferralInfo:
				{
					status = LeadController.AddLeadReferralInfo(
						ActionParameters.GetInt("IdLead"),
						ActionParameters.GetString("Date"),
						ActionParameters.GetString("ReferralSource"),
						ActionParameters.GetString("ReferralAgent"),
						ActionParameters.GetString("ReceivingBroker"),
						ActionParameters.GetString("BrokerContact"),
						ActionParameters.GetString("PhoneNo"),
						ActionParameters.GetString("ClientName"),
						ActionParameters.GetString("ClientPhoneNo"),
						ActionParameters.GetString("Service"),
						ActionParameters.GetString("Address"),
						ActionParameters.GetString("Category"),
						ActionParameters.GetDecimalOrNull("AgentFee"),
						ActionParameters.GetString("FollowUp"),
						ActionParameters.GetDecimalOrNull("ReferralDueOut"),
						ActionParameters.GetString("Notes"),
						ActionParameters.GetString("Status"),
						ActionParameters.GetDecimalOrNull("ContractPrice"),
						ActionParameters.GetString("ClosingDate"),
						ActionParameters.GetDecimalOrNull("SalePrice"),
						ActionParameters.GetDecimalOrNull("ActionCommission"),
						ActionParameters.GetDecimalOrNull("ReferralReceived"),
						ActionParameters.GetDecimalOrNull("ReferralPaidOut"),
						ActionParameters.GetString("Property"),
						ActionParameters.GetDecimalOrNull("PaidToCartus"),
						ActionParameters.GetDecimalOrNull("PaidToAgent"),
						ActionParameters.GetString("CheckMailed"),
						ActionParameters.GetIntOrNull("ReferralType"),
						ActionParameters.GetString("IdAgent"),
						ActionParameters.GetIntOrNull("Registered"));
					return new ProcessActionResult()
					{
						Status = status, Message = status ? string.Empty : "Error Adding Lead Referral Info"
					};
				}

				case GetSmsTemplates:
				{
					// TODO: remove API calls to this
					break;
				}

				case ViewAllPortfolioUsers:
				{
					if (!AuthorizationManager.IsUserAuthorized(PermissionKey.ViewMyPortfolioUsers))
					{
						//not permitted
						HandleError((int) HttpStatusCode.InternalServerError,
							"Unauthorized action - view all portfolio users not allowed to agent account");
						break;
					}

					//Stopwatch sw = Stopwatch.StartNew();

					//TODO: Come back and check if using the session could be eliminated from here.
					List<MyPortfolioUser> users;
					if (HttpContext.Current.Session["PortfolioUsers"] != null)
					{
						users = (List<MyPortfolioUser>) (HttpContext.Current.Session["PortfolioUsers"]);
					}
					else
					{
						users = LeadController.GetPortfolioUsers();
						var brokerAgents = UserController.GetBrokerAgents();
						foreach (var portfolioUser in users)
						{
							var agentInfo = LeadManagementHelper.AgentLookupById(
								brokerAgents, portfolioUser.IdAgent);
							portfolioUser.AgentName = !string.IsNullOrEmpty(agentInfo.AgentName)
								? agentInfo.AgentName
								: string.Empty;
						}

						HttpContext.Current.Session["PortfolioUsers"] = users;
					}

					//sw.Stop();
					//ExceptionLogger.LogException(new CRMException(String.Format("Total time (ms): {0}", sw.ElapsedMilliseconds)));

					var recordOffset = ActionParameters.GetInt("recordoffset");
					var lastPage = (users.Count - recordOffset <= 10);
					var count = users.Count;
					var next = (!lastPage) ? 10 : users.Count - recordOffset;
					//Stopwatch sl = Stopwatch.StartNew();
					users = users.Skip(recordOffset).Take(next).ToList();
					//sl.Stop();
					//ExceptionLogger.LogException(new CRMException(String.Format("Total time linq (ms): {0}", sl.ElapsedMilliseconds)));

					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new
						{
							Users = users.ToArray(),
							FirstPage = recordOffset == 0,
							LastPage = lastPage,
							TotalCount = count
						}
					};
				}

				case ConvertPortfolioUserToLead:
				{
					var result = new Tuple<int, int>(-1, -1);
					if (ActionParameters.Exists("IdUser"))
					{
						result = LeadController.ConvertPortfolioUserToLead(ActionParameters.GetInt("IdUser"));
					}

					if (result.Item1 > 0)
					{
						//TODO: Come back and check if using the session could be eliminated from here.
						HttpContext.Current.Session["PortfolioUsers"] = null; //force refresh cache to reflect new converted users.
					}

					if (result.Item2 > 0)
					{
						await ContactsBL.UpdateLastActiveDateAsync(result.Item2);
					}

					return result.Item1 > 0
						? new ProcessActionResult
						{
							Status = true, Message = string.Empty, Data = new {IdLead = result.Item1}
						}
						: new ProcessActionResult
						{
							Status = false, Message = "Error", Data = null
						};
				}

				case GetLeadRoutingList:
				{
					NotificationController.GetLeadRoutingList();
					//no return ?
					break;
				}

				case StartLeadRouting:
				{
					var stat = LeadController.StartLeadRouting(ActionParameters.GetInt("idlead"));
					return new ProcessActionResult
					{
						Status = stat, Message = stat ? string.Empty : "Error starting lead routing"
					};
				}

				case GetLeadRouting:
				{
					var leadRouting = LeadController.GetLeadRouting();
					var routingTypes = LeadController.GetLeadRoutingType();
					return new ProcessActionResult
						{Status = true, Data = new {routing = leadRouting, routingType = routingTypes.ToArray()}};
				}

				case GetAgentsOnDuty:
				{
					var leadRouting = LeadController.GetLeadRouting();
					//var agentList = routingConfig.RoutingAgentList;
					return new ProcessActionResult {Status = true, Data = new {routingConfig = leadRouting}};
				}

				case UpdateLeadRouting:
				{
					var listIds = new List<string>(ActionParameters.GetString("RoutingAgentList").Split(','));
					if (listIds.Count > 0)
					{
						status = LeadController.UpdateLeadRouting(
							ActionParameters.Exists("Active") &&
							ActionParameters.GetBool("Active"),
							ActionParameters.GetInt("RoutingMode"),
							string.Join(",", listIds), DateTime.Now);
					}


					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success updating lead routing" : "Error updating lead routing"
					};
				}

				case RequestFloorDuty:
				{
					status = LeadController.RequestFloorDuty();
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success requesting floor duty" : "Error requesting floor duty"
					};
				}

				case GetFloorDutySchedule:
				{
					var floorDutySchedule = LeadController.GetFloorDutySchedule();
					return new ProcessActionResult
					{
						Message = string.Empty,
						Status = true,
						Data = new {floorDutySchedule = floorDutySchedule.ToArray()}
					};
				}

				case GetContactStatusTypeAndFlag:
				{
					var configuration = ConfigurationBL.GetJsonConfiguration(
						AuthenticationManager.CurrentUser.Configuration);
					return new ProcessActionResult
					{
						Status = !string.IsNullOrEmpty(configuration),
						Data = new
						{
							leadConfig = configuration
						}
					};
				}

				case RequestLeadUpdate:
				{
					if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
					{
						HandleError((int) HttpStatusCode.InternalServerError,
							"Unauthorized action - cannot set lead routing");
						break;
					}

					status = LeadController.RequestLeadUpdate(
						ActionParameters.GetInt("idlead"),
						ActionParameters.GetString("comments"));

					var contactRecord = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
					await ContactsBL.UpdateLastActiveDateAsync(contactRecord.IdContact);

					return new ProcessActionResult
					{
						Status = status
					};
				}

				case ForwardLead:
				{
					if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
					{
						HandleError((int) HttpStatusCode.InternalServerError,
							"Unauthorized action - cannot forward lead");
						break;
					}

					var forwardLead = LeadController.ForwardLead(
						ActionParameters.GetInt("idlead"),
						ActionParameters.GetString("email"));
					//TODO: should I email the lead info - any particular format, or we will do it on scheduled mailer process?
					return new ProcessActionResult
					{
						Status = forwardLead
					};
				}

				case GetCustomerInfo:
				{
					var info = LeadController.GetCustomerInfo(ActionParameters.GetInt("idlead"));
					return new ProcessActionResult
					{
						Status = true, Data = new {customerInfo = info}
					};
				}

				case GetLeadReferralSourcesAgentsStatusesCategories:
				{
					//TODO: must figure out what data is returned by 
					//CLM-4253
					//The Spreadsheet -Backend - API calls
					var leadReferralAgents = LeadController.GetLeadReferralAgents();
					var contactReferralStatuses = LeadController.GetContactReferralStatus();
					var leadReferralCategories = LeadController.GetLeadReferralCategory();
					var leadReferralSources = LeadController.GetLeadReferralSources();
					return new ProcessActionResult
					{
						Status = true, Data = new
						{
							leadReferralAgents, contactReferralStatuses, leadReferralCategories, leadReferralSources
						}
					};
				}

				case DeleteLeadReferral:
				{
					var deleteSuccess = LeadController.DeleteLeadReferral(ActionParameters.GetInt("idreferral"));
					return new ProcessActionResult
					{
						Status = deleteSuccess
					};
				}

				case GetLeadReferralInfo:
				{
					var leadReferralInfo = LeadController.GetLeadReferralInfo(ActionParameters.GetInt("idreferral"));
					return new ProcessActionResult
					{
						Status = true, Data = new {learReferralInfo = leadReferralInfo}
					};
				}

				case GetLeadReferrals:
				{
					var leadReferralResult = LeadController.GetLeadReferrals(
						ActionParameters.GetInt("referraltype"),
						ActionParameters.GetDateTimeOrNull("start"),
						ActionParameters.GetDateTimeOrNull("end"),
						ActionParameters.GetString("service"),
						RecordsFrom: ActionParameters.GetInt("from"),
						RecordsTo: ActionParameters.GetIntOrNull("to"),
						OrderBy: ActionParameters.GetString("orderBy"),
						OrderAscending: ActionParameters.GetBoolorNull("orderAscending") ?? false,
						SearchTerm: ActionParameters.GetString("searchTerm"));
					return new ProcessActionResult
					{
						Message = string.Empty,
						Status = true,
						Data = new
						{
							leadReferrals = (List<LeadReferralInfo>) leadReferralResult.Data,
							totalResults = leadReferralResult.TotalResults,
							draw = ActionParameters.GetInt("draw")
						}
					};
				}

				case UpdateCustomerInfo:
				{
					status = LeadController.UpdateCustomerInfo(ActionParameters.GetInt("IdLead"),
						ActionParameters.GetString("IdAgentSales"),
						ActionParameters.GetString("IdAgentCsm"),
						ActionParameters.GetInt("IdContractTerm"),
						ActionParameters.GetInt("IdWebsite"),
						ActionParameters.GetInt("ImplementationCycle"),
						ActionParameters.GetInt("ImplementationType"),
						ActionParameters.GetIntOrNull("Monthly_AdvanceAgentWebsite"),
						ActionParameters.GetIntOrNull("Powering_Affinity"),
						ActionParameters.GetIntOrNull("Powering_Xcelerate"),
						ActionParameters.GetIntOrNull("Implementation_Affinity"),
						ActionParameters.GetIntOrNull("Implementation_Xcelerate"),
						ActionParameters.GetIntOrNull("CustomerTier"),
						ActionParameters.GetString("BetaSiteUrl"),
						ActionParameters.GetString("ProductionLaunchUrl"),
						ActionParameters.GetString("EstimatedLaunchDate"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error saving customer info",
						Data = null
					};
				}

				case DeleteLeadRecordAssociation:
				{
					var idLeadRecordAssociation = ActionParameters.GetInt("IdLeadRecordAssociation");
					var success = LeadController.DeleteLeadRecordAssociation(idLeadRecordAssociation);
					return new ProcessActionResult
					{
						Status = success
					};
				}

				case AddLeadListingAssociation:
				{
					if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.AddLeadRecordAssociation}))
					{
						throw new AuthorizationException();
					}

					status = LeadController.AddLeadListingAssociation(ActionParameters.GetInt("idlead"),
						ActionParameters.GetString("Message"),
						ActionParameters.GetString("IdListing"),
						ActionParameters.GetString("Title"),
						ActionParameters.GetString("PropertyThumbnail"),
						ActionParameters.GetString("Channel"));

					return new ProcessActionResult
					{
						Status = status
					};
				}

				case GetAgentsRanked:
				{
					var idRegion = ActionParameters.GetDecimal("idRegion");
					var region = (await DxServiceProxyBL.GetRegionsByRegionIdsAsync(
						new List<decimal> {idRegion})).FirstOrDefault();
					var agentsRankedList = new List<KeyValuePair<string, string>>();
					if (region != null)
					{
						agentsRankedList = LeadController.GetAgentsRanked(zip: region.SRLevel.Equals(
								(double) EndecaRegionLevels.Zip)
								? region.Name
								: null,
							neighborhood: region.SRLevel.Equals((double) EndecaRegionLevels.Neighborhood)
								? region.Name
								: null,
							city: region.City,
							stateAbbr: region.StateAbbreviation,
							countryAbbr: region.CountryAbbreviation);
					}

					return new ProcessActionResult
					{
						Status = region != null,
						Message = region != null ? "Success" : "Couldn't get region",
						Data = agentsRankedList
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