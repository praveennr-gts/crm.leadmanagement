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
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Lead;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using Gabriels.CRM.BusinessLayer.Tags.Getters;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for LeadsHandler
	/// </summary>
	public class LeadsHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string Detail = "Detail";
		internal const string GetLeadRoutingList = "GetLeadRoutingList";
		internal const string StartLeadRouting = "StartLeadRouting";
		internal const string GetLeadRouting = "GetLeadRouting";
		internal const string UpdateLeadRouting = "UpdateLeadRouting";
		internal const string RequestFloorDuty = "RequestFloorDuty";
		internal const string GetCustomerInfo = "GetCustomerInfo";
		internal const string RequestLeadUpdate = "RequestLeadUpdate";
		internal const string ReplyToLeadUpdateRequest = "ReplyToLeadUpdateRequest";

		private const string GetLeadEmailContext = "GetLeadEmailContext";

		private const string GetChildContacts = "GetChildContacts";
		private const string GetContacts = "GetContacts";
		private const string GetWizardContext = "GetWizardContext";
		private const string ReassignLead = "ReassignLead";
		private const string UpdateContactStatus = "UpdateContactStatus";
		private const string DeleteLeads = "DeleteLeads";
		private const string AddLeadReferralInfo = "AddLeadReferralInfo";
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
		public IContactsSearcher ContactSearcher { get; set; }
		public ITemplatesBL TemplatesBL { get; set; }
		public ITeamsBL TeamsBL { get; set; }

		public IDXServiceProxyBL DxServiceProxyBL { get; set; }
		public IAccountBL AccountBL { get; set; }
		public ILeadRoutingBL LeadRoutingBL { get; set; }
		public ILeadRoutingUpdateConfigBL LeadRoutingUpdateConfigBL { get; set; }
		public ILeadReferralBL LeadReferralBL { get; set; }
		public ILeadUpdateRequestBL LeadUpdateRequestBL { get; set; }
		public ILeadStatsBL LeadStatsBL { get; set; }
		public ILeadBL LeadBL { get; set; }
		public IAppUserTagsSearcher AppUserTagsGetter { get; set; }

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
							var leadContext = ContactController.GetContactContextByIdLead(lead.IdLead);
							return new ProcessActionResult
							{
								Status = true,
								Data = new {leadcontext = leadContext, user = await AccountBL.GetRenderContextAsync()}
							};
						}
					}
					else
					{
						HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters for action");
						break;
					}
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
							$"GetContacts {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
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
						var onBehalfOfMultipleAgents = ActionParameters.GetBoolOrNull("senderTypeMultiple") ?? false;
						if (idAgents == null)
						{
							onBehalfOfMultipleAgents = false;
						}

						var contactTags = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactTag>();
						if (AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewSendEmailContactTag }))
						{
							contactTags = (await AppUserTagsGetter.GetTagsWithCountForDripAsync(idAgents, onBehalfOfMultipleAgents)).OrderBy(c => c.Name).ToList();
						}						

						// get lead status
						var contactStatuses = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactStatus>();
						if (AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewSendEmailContactStatus }))
						{
							contactStatuses = (await ConfigurationBL.GetContactStatusesAsync(currentUser.CurrentContext.IdAppUserContext)).ToList();
						}

						var idEmailTemplate = ActionParameters.GetInt("idEmailTemplate");
						var emailTemplatesAsync = idEmailTemplate > 0
							? new[] {await TemplatesBL.GetEmailTemplateByIdAsync(idEmailTemplate)}
							: (await TemplatesBL.GetEmailTemplatesAsync(ActionParameters.GetInt("type"),
								ActionParameters.GetString("searchTerm"))).Item1.ToArray();

						var templates = emailTemplatesAsync.Select(template => new
						{
							id = template.IdEmailTemplate,
							name = template.Name,
							groupId = template.IdEmailTemplateGroup
						});

						// get the template groups, and build them to reference the templates
						var templateGroups = TemplateController.GetEmailTemplateGroups().Select(
								templateGroup => new
								{
									groupname = templateGroup.Key,
									templates = templates.Where(template => template.groupId == templateGroup.Value)
								})
							.Where(templateGroup => templateGroup.templates.Any());

						var leadTypesFromConfig = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.LeadType>();
						if (AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewSendEmailLeadSource }))
						{
							leadTypesFromConfig = (await ConfigurationBL.GetLeadTypesAsync(
							currentUser.CurrentContext.IdAccountGroup, currentUser.CurrentContext.IdAccount)).ToList();
						}
						var leadTypesKvp = leadTypesFromConfig.Select(t => new KeyValuePair<string, int>(t.Name, t.IdLeadType)).ToList();
							
						// gets the values for lead type
						var leadTypes = leadTypesKvp.Select(leadType => new
						{
							IdLeadType = leadType.Value,
							Name = leadType.Key
						});

						// get the values for contact types
						var contactTypeGroups = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>();
						if (AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewSendEmailContactType }))
						{
							contactTypeGroups = (await ContactsBL.GetContactTypesAsync(currentUser.Website.IdWebsite)).ToList();
						}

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

						return new ProcessActionResult
						{
							Status = true, Message = string.Empty,
							Data = new
							{
								statusgroups = contactStatuses.Select(item => new
								{
									Name = item.Name,
									IdStatusGroup = item.IdContactStatus,
									NumberOfContacts = item.NumberOfContacts
								}),
								templates,
								templateGroups,
								tagGroups = contactTags.Where(c => !c.IsPredefined).ToArray(),
								predefinedTagGroups = contactTags.Where(c => c.IsPredefined).ToArray(),
								leadtypegroups = leadTypes,
								contactTypeGroups = contactTypeGroups.Select(contactType => new
								{
									Name = contactType.Name,
									IdContactType = contactType.IdContactType
								}),
								agents = currentUser.RecordType != RecordType.Agent
									? (await AccountBL.GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(currentUser.CurrentContext.IdAccount, currentUser.CurrentContext.IdAgent, null, 50)).Item1
									.Select(agentData => new { agentData.IdAgent, agentData.AgentName })
									: null
							}
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"GetWizardContext {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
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
							var reassignStatus = await ContactsBL.ReassignLeadAsync(
								ActionParameters.GetInt("idlead"),
								ActionParameters.GetString("idagent"),
								ActionParameters.GetString("comments"),
								ActionParameters.GetBoolOrNull("ShouldNotifyAgentByEmail") ?? true,
								ActionParameters.GetIntOrNull("IdAppUserCityRealtyMember"));
							var contact = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
							await ContactsBL.ReassignLeadESAsync(contact);
							await ContactsBL.UpdateLastActiveDateAsync(contact.IdContact);

							return new ProcessActionResult
							{
								Status = reassignStatus, Message = string.Empty, Data = new {lead = contact}
							};
						}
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

					var updateStatus = await LeadStatsBL.UpdateContactStatusAsync(contact.IdContact,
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

				case AddLeadReferralInfo:
				{
					status = await LeadReferralBL.AddLeadReferralInfoAsync(ActionParameters.GetString("Date"),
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

				case GetLeadRoutingList:
				{
					NotificationController.GetLeadRoutingList();
					//no return ?
					break;
				}

				case StartLeadRouting:
				{
					var stat = await LeadRoutingBL.StartLeadRoutingAsync(ActionParameters.GetInt("Idlead"));
					return new ProcessActionResult
					{
						Status = stat, Message = stat ? string.Empty : "Error starting lead routing"
					};
				}

				case GetLeadRouting:
				{
					var leadRouting = await LeadRoutingBL.GetLeadRoutingAsync();
					var routingTypes = await LeadRoutingBL.GetLeadRoutingTypeAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							routing = leadRouting,
							routingType = routingTypes
								.Select(item => new KeyValuePair<int, string>(item.RoutingMode, item.Name)).ToArray()
						}
					};
				}

				case GetAgentsOnDuty:
				{
					var leadRouting = await LeadRoutingBL.GetLeadRoutingAsync();
					return new ProcessActionResult {Status = true, Data = new {routingConfig = leadRouting}};
				}

				case UpdateLeadRouting:
				{
					var leadRouting = new Gabriels.CRM.BusinessLayer.Entities.Lead.LeadRouting
					{
						Active = ActionParameters.Exists("Active") && ActionParameters.GetBool("Active"),
						RoutingAgentList = new List<string>(ActionParameters.GetString("RoutingAgentList").Split(',')),
						RoutingMode = ActionParameters.GetInt("RoutingMode")
					};

					status = await LeadRoutingUpdateConfigBL.UpdateLeadRoutingConfigurationAsync(leadRouting, DateTime.Now);

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success updating lead routing" : "Error updating lead routing"
					};
				}

				case RequestFloorDuty:
				{
					var leadRouting = new Gabriels.CRM.BusinessLayer.Entities.Lead.LeadRouting
					{
						Active = true,
						RoutingAgentList = new List<string> {currentUser.IdUser},
						RoutingMode = 2
					};

					status = await LeadRoutingUpdateConfigBL.UpdateLeadRoutingConfigurationAsync(leadRouting, DateTime.Now);

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success requesting floor duty" : "Error requesting floor duty"
					};
				}

				case GetFloorDutySchedule:
				{
					var floorDutySchedule = await LeadRoutingUpdateConfigBL.GetFloorDutyScheduleAsync();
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

					status = await LeadUpdateRequestBL.RequestLeadUpdateAsync(
						ActionParameters.GetInt("idlead"),
						ActionParameters.GetString("comments"));

					var contactRecord = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
					await ContactsBL.UpdateLastActiveDateAsync(contactRecord.IdContact);

					return new ProcessActionResult
					{
						Status = status
					};
				}

				case ReplyToLeadUpdateRequest:
				{
						status = await LeadUpdateRequestBL.ReplyToLeadUpdateRequestAsync(
								ActionParameters.GetInt("Idlead"),
								ActionParameters.GetInt("IdLeadActivity"),
								ActionParameters.GetString("Comments"));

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

					var idAppUserContext = currentUser.CurrentContext.IdAppUserContext;

						var forwardLead = await LeadRoutingBL.ForwardLeadAsync(ActionParameters.GetInt("idlead"),
						ActionParameters.GetString("email"), idAppUserContext);
					//TODO: should I email the lead info - any particular format, or we will do it on scheduled mailer process?
					return new ProcessActionResult
					{
						Status = forwardLead
					};
				}

				case GetCustomerInfo:
				{
					var info = await LeadBL.GetCustomerInfoAsync(ActionParameters.GetInt("idlead"));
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
					var leadReferralAgents = (await LeadReferralBL.GetLeadReferralAgentsAsync()).Select(item => 
						new KeyValuePair<string, string>(item.Idagent, item.Name));

					var contactReferralStatuses = (await LeadReferralBL.GetContactReferralStatusAsync()).Select(item =>
						new KeyValuePair<int, string>(item.IdContactStatus, item.Name));

					var leadReferralCategories = (await LeadReferralBL.GetLeadReferralCategoryAsync()).Select(item => 
						new KeyValuePair<int, string>(item.IdCategory, item.Name));

					var leadReferralSources = (await LeadReferralBL.GetLeadReferralSourcesAsync()).Select(item =>
						new KeyValuePair<int, string>(item.IdSource, item.Name));
					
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
					var deleteSuccess = await LeadReferralBL.DeleteLeadReferralAsync(ActionParameters.GetInt("idreferral"));
					return new ProcessActionResult
					{
						Status = deleteSuccess
					};
				}

				case GetLeadReferralInfo:
				{
					var leadReferralInfo = await LeadReferralBL.GetLeadReferralInfoAsync(ActionParameters.GetInt("idreferral"));
					return new ProcessActionResult
					{
						Status = true, Data = new {learReferralInfo = leadReferralInfo}
					};
				}

				case GetLeadReferrals:
				{
					var leadReferralResult = await LeadReferralBL.GetLeadReferralsAsync(
						ActionParameters.GetInt("referraltype"),
						ActionParameters.GetDateTimeOrNull("start"),
						ActionParameters.GetDateTimeOrNull("end"),
						ActionParameters.GetString("service"),
						recordsFrom: ActionParameters.GetInt("from"),
						recordsTo: ActionParameters.GetIntOrNull("to"),
						orderBy: ActionParameters.GetString("orderBy"),
						orderAscending: ActionParameters.GetBoolOrNull("orderAscending") ?? false,
						searchTerm: ActionParameters.GetString("searchTerm"));
					return new ProcessActionResult
					{
						Message = string.Empty,
						Status = true,
						Data = new
						{
							leadReferrals = leadReferralResult.Data,
							totalResults = leadReferralResult.TotalResults,
							draw = ActionParameters.GetInt("draw")
						}
					};
				}

				case UpdateCustomerInfo:
				{
					status = await LeadBL.UpdateCustomerInfoAsync(ActionParameters.GetInt("IdLead"),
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
					var success = await ContactsBL.DeleteLeadListingAssociationAsync(idLeadRecordAssociation);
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

					status = await ContactsBL.AddLeadListingAssociationAsync(ActionParameters.GetInt("idlead"),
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
						var agentsRanked = await LeadRoutingBL.GetAgentsRankedAsync(zip: region.SRLevel.Equals(
								(double) RegionLevels.Zip)
								? region.Name
								: null,
							neighborhood: region.SRLevel.Equals((double) RegionLevels.Neighborhood)
								? region.Name
								: null,
							city: region.City,
							stateAbbr: region.StateAbbreviation,
							countryAbbr: region.CountryAbbreviation);

							agentsRankedList.AddRange(agentsRanked.Select(item => new KeyValuePair<string, string>(item.IdAgent, item.AgentName)));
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
					Message = "Error Processing Leads - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Leads."
			};
		}
	}
}