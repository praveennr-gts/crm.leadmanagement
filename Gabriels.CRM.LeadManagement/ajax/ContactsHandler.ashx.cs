using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Tags.Getters;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;
using Contact = Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact;

namespace LeadManagement.ajax
{
	public class ContactsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetContactsAssignmentInfoAction = "GetContactsAssignmentInfo";
		private const string GetActivityQuestionsByTypeAction = "GetActivityQuestionsByType";
		private const string AddLeadActivityAction = "AddLeadActivity"; 
		private const string AddNotificationReplyLeadActivityAction = "AddNotificationReplyLeadActivity";
		private const string GetFollowUpContactsInfoAction = "GetFollowUpContactsInfo";
		private const string GetContactTagsForDrip = "GetContactTagsForDrip";
		private const string GetCompanySendOnlyContactTags = "GetCompanySendOnlyContactTags";
		private const string GetShowingAgents = "GetShowingAgents";
		private const string GetWidgetsStatsInfo = "GetWidgetsStats";
		private const string BulkUpdateContactStatus = "BulkUpdateContactStatus";
		private const string BulkUpdateContactTypes = "BulkUpdateContactTypes";
		private const string BulkUpdateContactAgent = "BulkUpdateContactAgent";
		private const string BulkUpdateContactSharedAgent = "BulkUpdateContactSharedAgent";
		private const string BulkSyncWithResource = "BulkSyncWithResource";

		private const string ViewAll = "ViewAll";
		private const string UpdateContactTag = "UpdateContactTag";
		private const string UpdateContactSharedAgent = "UpdateContactSharedAgent";
		private const string GetAgentsDetailsBySharedIdAppUsersAsync = "GetAgentsDetailsBySharedIdAppUsersAsync";
		private const string AddContactTag = "AddContactTag";
		private const string GetTags = "GetTags";
		private const string TagContacts = "TagContacts";
		private const string FlagContacts = "FlagContacts";
		internal const string RemoveTags = "RemoveTags";
		private const string RemoveTagFromAllContacts = "RemoveTagFromAllContacts";
		internal const string Detail = "Detail";
		internal const string AddContact = "AddContact";
		internal const string UpdateContact = "UpdateContact";
		internal const string DeleteContact = "DeleteContact";
		internal const string DeleteContacts = "DeleteContacts";
		internal const string ConvertContactToLead = "ConvertContactToLead";
		private const string GetContactRelationshipTypes = "GetContactRelationshipTypes";
		private const string GetContactCompaniesBySearchTerm = "GetContactCompaniesBySearchTerm";
		private const string GetContactTypesByIdWebsite = "GetContactTypesByIdWebsite";
		private const string GetContactTypesByIdContact = "GetContactTypesByIdContact";
		private const string SetContactPhonePrimary = "SetContactPhonePrimary";
		private const string RemoveContactPhoneByIdContactPhone = "RemoveContactPhoneByIdContactPhone";
		private const string UpdateContactPhone = "UpdateContactPhone";
		private const string GetContactPhoneTypes = "GetContactPhoneTypes";
		private const string GetContactListingsSummary = "GetContactListingsSummary";
		private const string GetContactFamilyMembersByIdContact = "GetContactFamilyMembersByIdContact";
		private const string AddContactNote = "AddContactNote";
		private const string UpdateContactNote = "UpdateContactNote";
		private const string DeleteContactNote = "DeleteContactNote";
		private const string GetContactsNotes = "GetContactsNotes";
		private const string ConvertContactFamilyMemberToContact = "ConvertContactFamilyMemberToContact";
		private const string GetContactMatchedListings = "GetContactMatchedListings";
		private const string GetMatchingResidentialBuyersResultsFromOtherAgents = "GetMatchingResidentialBuyersResultsFromOtherAgents";
		private const string GetListingMatchingResidentialBuyersResultsFromOtherAgents = "GetListingMatchingResidentialBuyersResultsFromOtherAgents";
		private const string GetMatchingResidentialBuyersResultsByIdListing = "GetMatchingResidentialBuyersResultsByIdListing";
		private const string GetOwnMatchingResidentialBuyersResults = "GetOwnMatchingResidentialBuyersResults";
		private const string ContactLeadAgent = "ContactLeadAgent";
		private const string ContactRenterAgent = "ContactRenterAgent";
		private const string GetMatchingRentersResultsFromOtherAgents = "GetMatchingRentersResultsFromOtherAgents";
		private const string GetOwnMatchingRentersResults = "GetOwnMatchingRentersResults";
		private const string ContactListingAgent = "ContactListingAgent";
		private const string GetETeamMembers = "GetETeamMembers";
		private const string GetGtsConsultants = "GetGTSConsultants";
		private const string AddUpdateLandlordPreference = "AddUpdateLandlordPreference";
		private const string AddUpdateRenterPreference = "AddUpdateRenterPreference";
		private const string AddUpdateSellerPreference = "AddUpdateSellerPreference";
		private const string DeleteLandlordPreference = "DeleteLandlordPreference";
		private const string DeleteRenterPreference = "DeleteRenterPreference";
		private const string DeleteSellerPreference = "DeleteSellerPreference";
		private const string GetSpamEmails = "GetSpamEmails";
		private const string MarkEmailsAsSpam = "MarkEmailsAsSpam";
		private const string CheckContactIsSpam = "CheckContactIsSpam";


		public IContactsBL ContactsBL { get; set; }
		public IContactStatusBulkHandlerBL ContactStatusBulkHandlerBL { get; set; }
		public IContactTypesBulkHandlerBL ContactTypesBulkHandlerBL { get; set; }
		public IContactAgentBulkHandlerBL ContactAgentBulkHandlerBL { get; set; }
		public IContactSharedAgentBulkHandlerBL ContactSharedAgentBulkHandlerBL { get; set; }
		public IContactSyncBulkHandlerBL ContactSyncBulkHandlerBL { get; set; }
		public IContactsSearcher ContactSearcher { get; set; }
		public IAssignedContactsSearcher AssignedContactSearcher { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IListingsBL ListingsBL { get; set; }
		public IAccountBL AccountBL { get; set; }
		public IMatchingRentersSearcher MatchingRentersSearcher { get; set; }
		public IAgentsWithMatchingRentersSearcher AgentsWithMatchingRentersSearcher { get; set; }
		public IMatchingResidentialBuyersSearcher MatchingResidentialBuyersSearcher { get; set; }
		public IAppUserTagsSearcher AppUserTagsGetter { get; set; }
		public IAgentsWithMatchingResidentialBuyersSearcher AgentsWithMatchingResidentialBuyersSearcher { get; set; }
		public IFamilyMemberToContactConverter FamilyMemberToContactConverter { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();
			ProcessActionResult actionResult;

			var idContact = ActionParameters.GetInt("idContact");
			switch (action)
			{
				case GetShowingAgents:
				{
					var recordsTo = ActionParameters.GetIntOrNull("to") ?? 10000;
					var showingAgentContactType = new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType
					{
						IdContactType = (int)ContactTypeIds.ShowingAgent
					};

					var contactTypes = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>
					{showingAgentContactType};

					var contacts = await ContactSearcher.SearchContactsAsync(
						recordsTo: recordsTo, contactTypes: contactTypes);

					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { contacts }
					};
				}

				case GetContactTagsForDrip:
				{
					var idAgents = (List<StringValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idAgent", "[]"),
						typeof(List<StringValue>));
					var contactTags = await ContactsBL.GetContactTagsForDripAsync(idAgents);
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { contactTags }
					};
				}

				case GetCompanySendOnlyContactTags:
				{
					var contactTags = await ContactsBL.GetCompanySendOnlyContactTagsAsync();
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { contactTags }
					};
				}

				case AddLeadActivityAction:
				{
					var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
					if (lead == null || ActionParameters.GetInt("activitytype") == 0)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "InvalidParameters"
						};
					}

					var activityTypeQuestionAnswers = (List<ActivityTypeQuestionAnswer>)
						LeadManagementHelper.Deserialize(
							ActionParameters.GetString("ActivityTypeQuestionAnswers", "[]"),
							typeof(List<ActivityTypeQuestionAnswer>));
					const string lineBreak = "(\\r\\n)+";
					var reg = new Regex(lineBreak);
					var comments = string.IsNullOrEmpty(ActionParameters.GetString("comments"))
						? string.Empty
						: ActionParameters.GetString("comments");
					comments = reg.Replace(comments, "--");

					var addLeadActStatus = await ContactsBL.AddLeadActivityAsync(
						ActionParameters.Exists("idcontact")
							? ActionParameters.GetInt("IdContact")
							: -1,
						ActionParameters.GetInt("idlead"),
						ActionParameters.GetInt("activitytype"),
						comments,
						ActionParameters.GetString("idrecord"),
						ActionParameters.GetString("idagent"),
						activityTypeQuestionAnswers);

					return new ProcessActionResult
					{
						Status = addLeadActStatus,
						Message = !addLeadActStatus ? "Error Adding Lead Activity" : string.Empty,
						Data = new { lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead")) }
					};
				}

				case AddNotificationReplyLeadActivityAction:
				{
					var idAgent = ActionParameters.GetString("idagent");
					var idLead = ActionParameters.GetInt("idlead");
					var activityType = ActionParameters.GetInt("activitytype");
					var comments = ActionParameters.GetString("comments") ?? string.Empty;
					var addLeadActStatus =
						await ContactsBL.AddLeadActivityAsync(-1, idLead, activityType, comments, null, idAgent, null);

					return new ProcessActionResult
					{
						Status = addLeadActStatus,
						Message = !addLeadActStatus ? "Error Adding Lead Activity" : string.Empty,
						Data = new {lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"))}
					};
				}

				case GetActivityQuestionsByTypeAction:
				{
					var activityQuestions = ShouldMockData
						? new List<ActivityQuestion>(Builder<ActivityQuestion>.CreateListOfSize(10).Build())
						: await ContactsBL.GetActivityQuestionsByTypeAsync(ActionParameters.GetInt("ActivityType"));

					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { activityQuestions }
					};
				}

				case GetContactsAssignmentInfoAction:
				{
					var idAgent = ActionParameters.GetString("idAgent");
					int? idAppUserConsultant = ActionParameters.GetIntOrNull("idAppUserConsultant");
					var startAssignedDate = ActionParameters.GetDateTimeOrNull("startDate")
											?? DateTime.Now.AddDays(-30);
					var endAssignedDate = ActionParameters.GetDateTimeOrNull("endDate") ?? DateTime.Now;
					var recordsFrom = ActionParameters.GetInt("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");
					var orderBy = ActionParameters.GetString("orderBy");
					var orderAscending = ActionParameters.GetBoolOrNull("orderAscending") ?? false;
					var searchTerm = ActionParameters.GetString("searchTerm");
					var result = await AssignedContactSearcher.GetAsync(
						idAgent,
						idAppUserConsultant,
						startAssignedDate,
						endAssignedDate,
						recordsFrom,
						recordsTo,
						orderBy,
						orderAscending,
						searchTerm);
					return new ProcessActionResult
					{
						Status = true,
						Data = new { contacts = result.Item1, totalResults = result.Item2 }
					};
				}

				case GetFollowUpContactsInfoAction:
				{
					var status = ActionParameters.GetString("status");
					var followUpToday = ActionParameters.GetBoolOrNull("followUpToday") ?? true;
					var recordsFrom = ActionParameters.GetInt("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");
					var orderBy = ActionParameters.GetString("orderBy");
					var orderAscending = ActionParameters.GetBoolOrNull("orderAscending") ?? false;
					var result = ShouldMockData
						? new Tuple<IEnumerable<ContactFollowUp>, int>(
							Builder<ContactFollowUp>.CreateListOfSize(10).Build(), 10)
						: await ContactsBL.SearchFollowUpContactsAsync(
							status,
							followUpToday,
							recordsFrom,
							recordsTo,
							orderBy,
							orderAscending);
					return new ProcessActionResult
					{
						Status = true,
						Data = new { contacts = result.Item1, totalResults = result.Item2 }
					};
				}

				case GetWidgetsStatsInfo:
				{
					var result = ShouldMockData
						? Builder<WidgetsStats>.CreateNew().Build()
						: await ContactsBL.GetWidgetsStatsAsync(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = true,
						Data = new { widgetsStats = result }
					};
				}

				case BulkUpdateContactStatus:
				{
					var idContacts = (List<IntValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idContacts", "[]"), typeof(List<IntValue>));
					var idContactStatus = ActionParameters.GetInt("idContactStatus");
					await ContactStatusBulkHandlerBL.BulkUpdateContactStatusAsync(idContacts, idContactStatus);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case BulkUpdateContactTypes:
				{
					var idContacts = (List<IntValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idContacts", "[]"), typeof(List<IntValue>));
					var contactTypes = (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)
						LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"),
							typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>));
					await ContactTypesBulkHandlerBL.BulkUpdateContactTypesAsync(idContacts, contactTypes);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case BulkUpdateContactAgent:
				{
					var idContacts = (List<IntValue>) LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idContacts", "[]"), typeof(List<IntValue>));
					var idAgent = ActionParameters.GetString("idAgent");
					await ContactAgentBulkHandlerBL.BulkUpdateContactAgentAsync(idContacts, idAgent);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case BulkUpdateContactSharedAgent:
				{
					var idContacts = (List<IntValue>) LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idContacts", "[]"), typeof(List<IntValue>));
					var idAgents = (List<IntValue>) LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idAppUsers", "[]"), typeof(List<IntValue>));
					await ContactSharedAgentBulkHandlerBL.BulkUpdateContactSharedAgentAsync(idContacts, idAgents);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case UpdateContactSharedAgent:
				{
					var idContacts = (List<IntValue>) LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idContacts", "[]"), typeof(List<IntValue>));
					var idAgents = (List<IntValue>) LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idAppUsers", "[]"), typeof(List<IntValue>));
					idContact = idContacts?.FirstOrDefault()?.Value ?? -1;
					await ContactsBL.UpdateContactSharedAgentAsync(idContact, idAgents);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case GetAgentsDetailsBySharedIdAppUsersAsync:
				{
					var idAppUsers = (List<IntValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idAppUsers", "[]"), typeof(List<IntValue>));
					if (idAppUsers == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idAppUsers' parameter."
						};

					}

					var agents = await ContactsBL.GetAgentsDetailsBySharedIdAppUsersAsync(idAppUsers);
					return new ProcessActionResult
					{
						Message = string.Empty,
						Status = true,
						Data = new {agents = agents.ToArray()}
					};
				}

				case BulkSyncWithResource:
				{
					var idContacts = (List<IntValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idContacts", "[]"), typeof(List<IntValue>));
					bool status;
					var message = string.Empty;
					try
					{
						if (!idContacts.Any())
						{
							throw new CRMException("No contacts selected for Bulk Sync with reSource!");
						}

						status = await ContactSyncBulkHandlerBL.BulkSyncWithResource(idContacts);
					}
					catch (Exception ex)
					{
						status = false;
						message = ex.Message;
					}

					return new ProcessActionResult
					{
						Status = status,
						Message = message
					};
				}

				case ViewAll:
				{
					var idAgent = ActionParameters.GetString("idAgent");
					var tag = ActionParameters.GetString("tag");
					var recordsFrom = ActionParameters.GetInt("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");
					var orderBy = ActionParameters.GetString("orderBy");
					var orderAscending = ActionParameters.GetBoolOrNull("orderAscending") ?? false;
					var searchTerm = ActionParameters.GetString("searchTerm");
					var contactTypes = (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)
						LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"),
							typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>));
					var excludedContactTypes = (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)
						LeadManagementHelper.Deserialize(ActionParameters.GetString("excludedcontactTypes", "[]"),
							typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>));
					var contactStatuses = (List<IntValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("contactStatuses", "[]"), typeof(List<IntValue>));
					var leadTypes = (List<IntValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("leadTypes", "[]"), typeof(List<IntValue>));
					var leadFlag = ActionParameters.GetString("leadFlag");
					var idAppUserConsultant = ActionParameters.GetIntOrNull("idAppUserConsultant");
					var syncWithResource = ActionParameters.GetBoolOrNull("SyncWithResource");
					var excludeUnengagedContacts = FeatureConfiguration.IsFeatureEnabled(FeatureFlags.EnableUnengagedContacts) 
													&& AuthorizationManager.IsUserAuthorized(PermissionKey.ExcludeUnengagedContacts) 
							? ActionParameters.GetBoolOrNull("excludeUnengagedContacts") 
							: null;

					var excludedSpamEmails = FeatureConfiguration.IsFeatureEnabled(FeatureFlags.EnableMarkEmailAsSpam) && !(ActionParameters.GetBoolOrNull("showSpamContacts") ?? false)
						? (await ContactsBL.GetSpamEmailsAsync()).ToList().ConvertAll(e => e.ToLower())
						: null;
					var leadOnly = ActionParameters.GetBoolOrNull("leadOnly") ?? false;
					var parentContactOnly = ActionParameters.GetBoolOrNull("parentContactOnly") ?? false;						

					var contacts = await ContactSearcher.SearchContactsAsync(
						idAgent: idAgent,
						tag: tag,
						recordsFrom: recordsFrom,
						recordsTo: recordsTo,
						orderBy: orderBy,
						orderAscending: orderAscending,
						searchTerm: searchTerm,
						contactTypes: contactTypes,
						excludedContactTypes: excludedContactTypes,
						contactStatuses: contactStatuses,
						leadTypes: leadTypes,
						leadFlag: leadFlag,
						idAppUserConsultant: idAppUserConsultant,
						syncWithResource: syncWithResource,
						excludeUnengagedContacts: excludeUnengagedContacts,
						excludedSpamEmails: excludedSpamEmails,
						leadOnly: leadOnly,
						parentContactOnly: parentContactOnly);

					// remove extra info from results page
					var contactsArray = contacts as Contact[]
										?? contacts.ToArray();
					return new ProcessActionResult
					{
						Message = string.Empty,
						Status = true,
						Data = new
						{
							contacts = contactsArray,
							totalResults = contactsArray.Any() ? contactsArray.First().TotalResults : 0,
							draw = ActionParameters.GetInt("draw")
						}
					};
				}

				case UpdateContactTag:
				{
					var contactTagData = ActionParameters.GetString("contactTag");
					var contactTag = (ContactTag)LeadManagementHelper.Deserialize(contactTagData, typeof(ContactTag));
					contactTag.IsPredefined = AuthorizationManager.IsUserAuthorized(
												PermissionKey.ManagePredefinedTag) && contactTag.IsPredefined;
					contactTag.IsCompany = AuthorizationManager.IsUserAuthorized(
												PermissionKey.ManageCompanyTag) && contactTag.IsCompany;
					contactTag.IsRestricted = AuthorizationManager.IsUserAuthorized(
												PermissionKey.ManageRestrictedTag) && contactTag.IsRestricted;
					contactTag.IsCompanySendOnly = AuthorizationManager.IsUserAuthorized(
														PermissionKey.AssociateCompanySendOnlyTag) &&
													contactTag.IsCompanySendOnly;
					var contactTagResult = await ContactsBL.UpdateContactTagAsync(contactTag);
					return new ProcessActionResult
					{
						Status = !contactTagResult.IsDuplicate,
						Message = contactTagResult.Message
					};
				}

				case AddContactTag:
				{
					var contactTagData = ActionParameters.GetString("contactTag");
					var tag = (ContactTag) LeadManagementHelper.Deserialize(contactTagData, typeof(ContactTag));
					tag.IsPredefined = AuthorizationManager.IsUserAuthorized(
						                   PermissionKey.ManagePredefinedTag) && tag.IsPredefined;
					tag.IsCompany = AuthorizationManager.IsUserAuthorized(
						                PermissionKey.ManageCompanyTag) && tag.IsCompany;
					tag.IsCompanySendOnly = AuthorizationManager.IsUserAuthorized(
						                        PermissionKey.AssociateCompanySendOnlyTag) && tag.IsCompanySendOnly;
					tag.IsRestricted = AuthorizationManager.IsUserAuthorized(
						                   PermissionKey.ManageRestrictedTag) && tag.IsRestricted;
					if (string.IsNullOrWhiteSpace(tag.Name))
					{
						return new ProcessActionResult {Status = false, Message = "Invalid Tag Data"};
					}

					try
					{
						var contactTag = await ContactsBL.CreateContactTagAsync(tag);
						return contactTag != null && contactTag.IdTag > 0
							? new ProcessActionResult {Status = true, Data = new {contactTag}}
							: new ProcessActionResult {Status = false};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"AddContactTag parsing error. JSON [{ActionParameters.GetString("contactTag")}]", ex));
						return new ProcessActionResult {Status = false, Message = "Invalid Tag Data"};
					}
				}

				case GetTags:
				{
					var tags = await AppUserTagsGetter.GetAsync(
						ActionParameters.GetBoolOrNull("includePredefinedTags") ?? true,
						ActionParameters.GetBoolOrNull("includeCompanyTags") ?? true,
						ActionParameters.GetBoolOrNull("includeCompanySendOnlyTags") ?? false,
						ActionParameters.GetBoolOrNull("includeCreatedByInfo") ?? false);

					return new ProcessActionResult
					{
						Message = string.Empty,
						Status = true,
						Data = new { tags = tags.ToArray() }
					};
				}

				case TagContacts:
				{
					try
					{
						var idTags = (List<IntValue>)
							LeadManagementHelper.Deserialize(ActionParameters.GetString("idtags", "[]"),
								typeof(List<IntValue>));
						var idContacts = (List<IntValue>)
							LeadManagementHelper.Deserialize(ActionParameters.GetString("idcontacts", "[]"),
								typeof(List<IntValue>));
						if (idTags.Count == 0)
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							};
						}

						await ContactsBL.TagContactsAsync(idTags, idContacts);
						return new ProcessActionResult
						{
							Status = true
						};
					}
					catch (Exception)
					{
						return new ProcessActionResult
						{
							Status = false
						};
					}
				}

				case FlagContacts:
				{
					try
					{
						var flags = (List<StringValue>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("flags", "[]"), typeof(List<StringValue>));
						var idContacts = (List<IntValue>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("idcontacts", "[]"), typeof(List<IntValue>));
						if (flags.Count == 0)
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Bad Parameters"
							};
						}

						await ContactsBL.FlagContactsAsync(flags, idContacts);
						return new ProcessActionResult
						{
							Status = true
						};
					}
					catch (Exception)
					{
						return new ProcessActionResult
						{
							Status = false
						};
					}
				}

				case RemoveTags:
				{
					var idTags = (List<IntValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("idTag", "[]"), typeof(List<IntValue>));
					if (idTags.Count == 0)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid Tag Data"
						};
					}

					await ContactsBL.RemoveTagsAsync(idTags);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case RemoveTagFromAllContacts:
				{
					var idTag = ActionParameters.GetIntOrNull("idTag") ?? 0;
					try
					{
						if (idTag == 0)
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid Tag Data"
							};
						}

						await ContactsBL.RemoveTagFromAllContactsAsync(idTag);
						return new ProcessActionResult
						{
							Status = true
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"RemoveTagFromAllContacts idtag:{idTag}", ex));
						return new ProcessActionResult
						{
							Status = false
						};
					}
				}

				case Detail:
				{
					var includeCustomerInfo = ActionParameters.GetBoolOrNull("includeCustomerInfo");
					var contactAsync = await ContactsBL.GetContactByIdContactAsync(
						idContact, includeCustomerInfo ?? false);
					if (contactAsync == null)
					{
						HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
						break;
					}

					return new ProcessActionResult
					{
						Status = true,
						Data = new { contact = contactAsync }
					};
				}

				case AddContact:
				{
					var contactData = ActionParameters.GetString("contact");
					actionResult = new ProcessActionResult
					{
						Status = false,
						Message = "Error Creating Contact",
						Data = null
					};

					try
					{
						ExceptionLogger.LogInfo(new CRMException($"AddContact JSON [{contactData}]"));

						var contact = (Contact)LeadManagementHelper.Deserialize(contactData, typeof(Contact));

						// can we switch here to call processAddLead if one of the contact types selected is lead?
						// if so, can we pass lead in the parameters? 

						if (contact == null)
						{
							actionResult.Message = "Invalid Contact";
							return actionResult;
						}

						var syncWithReSource = contact.SyncWithResource;
						var contactResult = await ContactsBL.CreateContactAsync(contact, syncWithReSource);

						actionResult = new ProcessActionResult
						{
							Status = contactResult.IdContact > 0,
							Message = contactResult.IdContact > 0 || !string.IsNullOrEmpty(contactResult.Message)
								? contactResult.Message
								: "Error Creating Contact",
							Data = contactResult.IdContact > 0
								? new { contact = await ContactsBL.GetContactByIdContactAsync(contactResult.IdContact) }
								: null
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"AddContact parsing error. JSON [{ActionParameters.GetString("contact")}]", ex));
					}

					return actionResult;
				}

				case UpdateContact:
				{
					var contactData = ActionParameters.GetString("contact");
					actionResult = new ProcessActionResult
					{
						Status = false,
						Message = "Error Updating Contact",
						Data = null
					};

					try
					{
						ExceptionLogger.LogInfo(new CRMException($"UpdateContact JSON [{contactData}]"));

						var contact = (Contact)LeadManagementHelper.Deserialize(contactData, typeof(Contact));

						// we can switch here to call processAddLead if one of the contact types selected is lead?
						// if so, can we pass lead in the parameters? 

						if (contact == null || contact.IdContact <= 0)
						{
							actionResult.Message = "Invalid Contact Data";
							return actionResult;
						}

						var syncWithReSource = contact.SyncWithResource;
						var contactResult = await ContactsBL.UpdateContactAsync(contact, syncWithReSource);

						actionResult = new ProcessActionResult
						{
							Status = contactResult.IdContact > 0,
							Message = contactResult.IdContact > 0 || !string.IsNullOrEmpty(contactResult.Message)
								? contactResult.Message
								: "Error Updating Contact",
							Data = contactResult.IdContact > 0
								? new { contact = await ContactsBL.GetContactByIdContactAsync(contactResult.IdContact) }
								: null
						};
					}
					catch (Exception ex)
					{
						//error parsing contact
						ExceptionLogger.LogException(new CRMException(
							$"UpdateContact parsing error. JSON [{ActionParameters.GetString("contact")}]", ex));
					}

					return actionResult;
				}

				case DeleteContact:
				{
					if (idContact > 0)
					{
						var contact = await ContactsBL.GetContactByIdContactAsync(idContact);
						if (contact == null)
						{
							HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
							break;
						}
					}

					var markAsSpam = !string.IsNullOrEmpty(ActionParameters.GetString("markAsSpam")) &&
					                 ActionParameters.GetString("markAsSpam").Equals("Yes",
						                 StringComparison.InvariantCultureIgnoreCase);

						var result = await ContactsBL.DeleteContactAsync(idContact, markAsSpam:markAsSpam);

					return new ProcessActionResult
					{
						Status = result,
						Message = result ? "Contact has been deleted" : "Error deleting contact"
					};
				}

				case DeleteContacts:
				{
					var idContacts = (ActionParameters.GetString("idcontacts").Contains(",")
							? ActionParameters.GetString("idcontacts")
								.Split(new[] {","}, StringSplitOptions.RemoveEmptyEntries)
							: new[] {ActionParameters.GetString("idcontacts")}
						).ToList();
					var markAsSpam = ActionParameters.GetBoolOrNull("markAsSpam") ?? false;
					
					if (markAsSpam)
					{
						if (!FeatureConfiguration.IsFeatureEnabled(FeatureFlags.DeleteSpamContact))
						{
							return await MarkEmailAsSpam();
						}
					}

					var statusBulkDelete = false;

					if (idContacts.Any())
					{
						statusBulkDelete = await ContactsBL.BulkDeleteContactsAsync(idContacts, markAsSpam);
					}

					return new ProcessActionResult
					{
						Status = statusBulkDelete,
						Message = statusBulkDelete
							? "Contacts have been deleted"
							: "Error deleting some contacts"
					};
				}

				case ConvertContactToLead:
				{
					await ContactsBL.ConvertContactToLeadAsync(ActionParameters.GetInt("IdContact"),
						(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)
						LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"),
							typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)));

					await ContactsBL.UpdateLastActiveDateAsync(ActionParameters.GetInt("IdContact"));
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case GetContactRelationshipTypes:
				{
					var contactRelationshipTypes = await ContactsBL.GetContactRelationshipTypesAsync();
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { contactRelationshipTypes }
					};
				}

				case GetContactCompaniesBySearchTerm:
				{
					var contactCompanies = await ContactsBL.GetContactCompaniesBySearchTermAsync(
						ActionParameters.GetString("Name"),
						ActionParameters.GetIntOrNull("Count") ?? 20
					);
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { contactCompanies }
					};
				}

				case GetContactTypesByIdWebsite:
				{
					var contactTypes = await ContactsBL.GetContactTypesAsync(
						ApplicationUserProvider.GetApplicationUser().Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { contactTypes }
					};
				}

				case GetContactTypesByIdContact:
				{
					if (idContact == 0)
					{
						HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
						break;
					}

					var contactTypes = await ContactsBL.GetContactTypesByIdContactAsync(
						ActionParameters.GetInt("IdContact"));
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { contactTypes }
					};
				}

				case SetContactPhonePrimary:
				{
					//not implemented yet
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = null
					};
				}

				case RemoveContactPhoneByIdContactPhone:
				{
					//not implemented yet
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = null
					};
				}

			case UpdateContactPhone:
				{
					//not implemented yet
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = null
					};
				}

				case GetContactPhoneTypes:
				{
					var contactPhoneTypes = await ContactsBL.GetContactPhoneTypesAsync();

					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new { contactPhoneTypes }
					};
				}

				case GetContactListingsSummary:
				{
					var listingSummaryResult = await ListingsBL.GetAccountSummaryAsync(
						ActionParameters.GetString("email"), idContact);
					//question to Robert how do we know listingSummaryResult is not failed                  
					return new ProcessActionResult
					{
						Status = true,
						Data = new { listingSummaryResult },
						Message = string.Empty
					};
				}

				case GetContactFamilyMembersByIdContact:
				{
					if (idContact == 0)
					{
						HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
						break;
					}

					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new
						{
							familyMembers = await ContactsBL.GetContactFamilyMembersByIdContactAsync(
								idContact)
						}
					};
				}

				case AddContactNote:
				{
					var contactNoteData = ActionParameters.GetString("contactNote");
					var contactNote = (ContactNote)LeadManagementHelper.Deserialize(
						contactNoteData, typeof(ContactNote));
					await ContactsBL.AddContactNoteAsync(contactNote);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case UpdateContactNote:
				{
					var contactNoteData = ActionParameters.GetString("contactNote");
					var contactNote = (ContactNote)LeadManagementHelper.Deserialize(
						contactNoteData, typeof(ContactNote));
					await ContactsBL.UpdateContactNoteAsync(contactNote);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case DeleteContactNote:
				{
					await ContactsBL.DeleteContactNoteAsync(ActionParameters.GetInt("idContactNote"));
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case GetContactsNotes:
				{
					var notes = await ContactsBL.GetContactNotesAsync(ActionParameters.GetInt("idContact"),
						ActionParameters.GetInt("from"), ActionParameters.GetIntOrNull("to"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new { contactNotes = notes.Item1, totalResults = notes.Item2, }
					};
				}

				case ConvertContactFamilyMemberToContact:
				{
					var familyMember = await FamilyMemberToContactConverter.ConvertContactFamilyMemberToContactAsync(
						ActionParameters.GetInt("idContactFamilyMember"),
						ActionParameters.GetInt("idContact"),
						ActionParameters.GetString("firstName"),
						ActionParameters.GetString("lastName"),
						ActionParameters.GetString("email"),
						(Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType[])
						LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes"),
							typeof(Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType[]))
					);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { familyMember }
					};
				}

				case GetContactMatchedListings:
				{
					var recordsFrom = ActionParameters.GetIntOrNull("recordsFrom") ?? 0;
					var recordsTo = ActionParameters.GetIntOrNull("recordsTo") ?? 15;
					var matchedListings = await ContactsBL.GetMatchedListingsAsync(
						ActionParameters.GetDecimalOrNull("minPrice"),
						ActionParameters.GetDecimalOrNull("maxPrice"),
						ActionParameters.GetIntOrNull("bedrooms"),
						ActionParameters.GetIntOrNull("bathrooms"),
						(ContactLocation[])LeadManagementHelper.Deserialize(
							ActionParameters.GetString("locations", "[]"), typeof(ContactLocation[])),
						(PropertyType[])LeadManagementHelper.Deserialize(
							ActionParameters.GetString("propertyTypes", "[]"), typeof(PropertyType[])),
						(Channel[])LeadManagementHelper.Deserialize(ActionParameters.GetString("channels", "[]"),
							typeof(Channel[])),
						recordsFrom,
						recordsTo
					);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { listings = matchedListings.Item1, totalResults = matchedListings.Item2 }
					};
				}

				case GetMatchingResidentialBuyersResultsFromOtherAgents:
				{
					var results = await AgentsWithMatchingResidentialBuyersSearcher.GetAsync(
						ActionParameters.GetInt("idContact"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new { results }
					};
				}

				case GetListingMatchingResidentialBuyersResultsFromOtherAgents:
				{
					var results = await AgentsWithMatchingResidentialBuyersSearcher.GetAsync(
						ActionParameters.GetString("idListing"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new { results }
					};
				}

				case GetMatchingResidentialBuyersResultsByIdListing:
				{
					var results = await MatchingResidentialBuyersSearcher.GetAsync(
						ActionParameters.GetString("idListing"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new { results }
					};
				}

				case GetOwnMatchingResidentialBuyersResults:
				{
					var results = await MatchingResidentialBuyersSearcher.GetAsync(
						ActionParameters.GetInt("idContact"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new { results }
					};
				}

				case ContactLeadAgent:
				case ContactRenterAgent:
				{
					var idAppUser = ActionParameters.GetInt("idAppUser");
					var idListing = ActionParameters.GetString("idListing");
					var currentUser = ApplicationUserProvider.GetApplicationUser();
					var appUser = await AccountBL.GetApplicationUserInfoByIdAppUserAsync(idAppUser);
																																														var currentAgentInfo =
						await AccountBL.GetAgentByIdAppUserContextAsync(currentUser.CurrentContext.IdAppUserContext);
					var agentInfo = await AccountBL.GetAgentByIdAppUserContextAsync(appUser.CurrentContext.IdAppUserContext);
					var contacts = action == ContactLeadAgent
						? await MatchingResidentialBuyersSearcher.GetAsync(appUser.CurrentContext.IdAppUserContext, idContact)
						: await MatchingRentersSearcher.GetAsync(idAppUser, idContact);
					var contactsDetails = string.Join("</br>", contacts.ToList().ConvertAll(
						item => StringFormatters.JoinStrings(new[] { item.FirstName, item.LastName })));

					var renderData = new Dictionary<string, object>
					{
						{"matchingContactsFromOtherAgents", true},
						{"fromEmail", currentAgentInfo.AgentEmail},
						{"toEmail", agentInfo.AgentEmail},
						{"subject", ActionParameters.GetString("subject")},
						{"messageHeader", ActionParameters.GetString("messageHeader")},
						{"contactsDetails", contactsDetails},
						{"messageFooter", ActionParameters.GetString("messageFooter")},
						{"hasListingInfo", !string.IsNullOrEmpty(idListing)},
					};

					if (!string.IsNullOrEmpty(idListing))
					{
						renderData.Add("listingUrl",
							$"http://{HttpContext.Current.Request.Headers[HttpRequestHeader.Host.ToString()]}/listingdetail/{idListing}");
					}

					var notificationData = LeadManagementHelper.Serialize(renderData);
					var notificationSent = NotificationController.AddEmailNotification(
						(int)NotificationType.ContactTypeMatchNotification, null,
						ApplicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, notificationData);

					return new ProcessActionResult
					{
						Status = notificationSent,
						Message = notificationSent
							? "Message has been sent!"
							: "Message cannot be sent at this time. Please contact tech support!"
					};
				}

				case GetMatchingRentersResultsFromOtherAgents:
				{
					// var results = await ContactsBL.GetMatchingRentersResultsFromOtherAgentsAsync(ActionParameters.GetInt("idContact"));
					var results = await AgentsWithMatchingRentersSearcher.GetAsync(
						ActionParameters.GetInt("idContact"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new { results }
					};
				}

				case GetOwnMatchingRentersResults:
				{
					var results = await MatchingRentersSearcher.GetAsync(ActionParameters.GetInt("idContact"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new { results }
					};
				}

				case ContactListingAgent:
				{
					var currentUser = ApplicationUserProvider.GetApplicationUser();
					var currentAgentInfo = await AccountBL.GetAgentByIdAppUserContextAsync(
						currentUser.CurrentContext.IdAppUserContext);
					var idListing = ActionParameters.GetString("idListing");
					var agentInfo = await AccountBL.GetAgentInfoByIdListingAndIdAppUserAsync(idListing);
					var renderData = new Dictionary<string, object>
					{
						{"contactListingAgent", true},
						{"fromEmail", currentAgentInfo.AgentEmail},
						{"toEmail", agentInfo.AgentEmail},
						{"subject", ActionParameters.GetString("subject")},
						{"message", WebUtility.HtmlDecode(ActionParameters.GetString("message"))},
					};
					var notificationData = LeadManagementHelper.Serialize(renderData);
					var notificationSent = NotificationController.AddEmailNotification(
						(int)NotificationType.ContactTypeMatchNotification, null,
						ApplicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, notificationData);
					return new ProcessActionResult
					{
						Status = notificationSent,
						Message = notificationSent
							? "Message has been sent!"
							: "Message cannot be sent at this time. Please contact tech support!"
					};
				}

				case GetETeamMembers:
				{
					var results = await ContactsBL.GetETeamMembersAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new { results }
					};
				}

				case GetGtsConsultants:
				{
					var results = await ContactsBL.GetGTSConsultantsAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {results}
					};
				}

				case AddUpdateLandlordPreference:
				case AddUpdateRenterPreference:
				case AddUpdateSellerPreference:
				{
					var preferenceData = ActionParameters.GetString("preference");
					var listingPreference = (ListingPreference)LeadManagementHelper.Deserialize(preferenceData, typeof(ListingPreference));
						listingPreference.Action = listingPreference.IdListingPreference == 0 ? "insert" : "update";

					var preferenceType = action == AddUpdateLandlordPreference
						? "landlord"
						: action == AddUpdateRenterPreference
							? "renter"
							: "seller";

					await ContactsBL.AddUpdateContactListingPreference(idContact, listingPreference, preferenceType);

					return new ProcessActionResult
					{
						Status = true
					};
				}

				case DeleteLandlordPreference:
				case DeleteRenterPreference:
				case DeleteSellerPreference:
				{
					var idListingPreference = ActionParameters.GetInt("idListingPreference");
					var preferenceType = action == DeleteLandlordPreference
						? "landlord"
						: action == DeleteRenterPreference
							? "renter"
							: "seller";

					await ContactsBL.DeleteContactListingPreference(idListingPreference, preferenceType);
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case GetSpamEmails:
				{
					if (!FeatureConfiguration.IsFeatureEnabled(FeatureFlags.EnableMarkEmailAsSpam))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "ErrorAuthorizingAction"
						};
					}

					var result = await ContactsBL.GetSpamEmailsWithContactCountAsync(
						ActionParameters.GetIntOrNull("from") ?? 0,
						ActionParameters.GetIntOrNull("to") ?? 10,							
						ActionParameters.GetString("orderBy") ?? "email",
						ActionParameters.GetBoolOrNull("orderAscending") ?? true,
						ActionParameters.GetString("searchTerm")
					);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							spamEmails = result.Item1.ToArray(),
							totalResults = result.Item2,
							draw = ActionParameters.GetInt("draw")
						}
					};
				}

				case MarkEmailsAsSpam:
				{
					return await MarkEmailAsSpam();
				}

				case CheckContactIsSpam:
				{
					var paramIdContact = ActionParameters.GetIntOrNull("idContact");
					if (paramIdContact == null || paramIdContact <= 0)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Bad Parameters: idContact or primaryEmail is/are incorrect."
						};
					}

					var isSpam = await ContactsBL.CheckContactIsSpamAsync((int)paramIdContact);

					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new { isSpam }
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

		private async Task<ProcessActionResult> MarkEmailAsSpam()
		{
			if (!FeatureConfiguration.IsFeatureEnabled(FeatureFlags.EnableMarkEmailAsSpam))
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = "ErrorAuthorizingAction"
				};
			}

			var emails = (List<StringValue>)LeadManagementHelper.Deserialize(
					ActionParameters.GetString("emails", "[]"), typeof(List<StringValue>));
			if (emails.Count == 0)
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = "Bad Parameters: no emails"
				};
			}

			var spamEmailsLimit = FeatureConfiguration.GetIntValueByKey(FeatureFlags.SpamEmailsLimit) ?? 500;
			var spamEmailsCount = (await ContactsBL.GetSpamEmailsAsync()).ToList().Count;
			var isSpam = ActionParameters.GetBoolOrNull("isSpam") ?? true;
			if (spamEmailsCount + emails.Count > spamEmailsLimit && isSpam)
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = $"You have reached your limit for the number of {spamEmailsLimit} emails you can mark as spam",
					Data = new { spamLimitReached = true }
				};
			}

			var onlyCheckLimit = ActionParameters.GetBoolOrNull("onlyCheckLimit") ?? false;
			if (onlyCheckLimit)
			{
				return new ProcessActionResult
				{
					Status = true,
					Message = "The limit for spam emails was not reached.",
					Data = new { spamLimitReached = false }
				};
			}

			var emailsMarkedAsSpam = await ContactsBL.MarkEmailsAsSpamAsync(emails, isSpam);

			return new ProcessActionResult
			{
				Status = emailsMarkedAsSpam,
				Message = emailsMarkedAsSpam
					? "Success"
					: "An error occured when marking emails as spam"
			};
		}
	}
}