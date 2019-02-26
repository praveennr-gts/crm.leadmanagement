using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using LeadManagement.InternalClasses;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;

namespace LeadManagement.Includes.ajax
{

	public class Contacts : BaseAjaxPage
	{
		public IContactsBL ContactsBL { get; set; }
		public IListingsBL ListingsBL { get; set; }
		public IAccountBL AccountBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		protected void Page_Load(object Sender, EventArgs E)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				String returnValue = "";
				bool result = false;
				ProcessActionResult actionResult;

				switch (Action)
				{
					#region ViewAll, ToCSV

					case PageAction.ViewAll:
						{
							var idAgent = ActionParameters.GetString("agentId");
							var idContactGroup = ActionParameters.GetIntOrNull("contactGroupId");
							var tag = ActionParameters.GetString("tag");
							var recordsFrom = ActionParameters.GetInt("from");
							var recordsTo = ActionParameters.GetIntOrNull("to");
							var orderBy = ActionParameters.GetString("orderBy");
							var orderAscending = ActionParameters.GetBoolorNull("orderAscending") ?? false;
							var searchTerm = ActionParameters.GetString("searchTerm");
							var includeCompanyDetails = ActionParameters.GetBoolorNull("includeCompanyDetails");
							var contactTypes = (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"), typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>));
							var excludedContactTypes = (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)LeadManagementHelper.Deserialize(ActionParameters.GetString("excludedcontactTypes", "[]"), typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>));
							var leadStatuses = (List<IntValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("leadStatuses", "[]"), typeof(List<IntValue>));
							var leadTypes = (List<IntValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("leadTypes", "[]"), typeof(List<IntValue>));
							var leadFlag = ActionParameters.GetString("leadFlag");
							var idAppUserConsultant = ActionParameters.GetIntOrNull("idAppUserConsultant");

							var contacts = ContactsBL.IsElasticSearchConfigurationEnabled()
									? await ContactsBL.SearchContactsAsync(
																				idAgent: idAgent, 
																				idContactGroup: idContactGroup, 
																				tag: tag, 
																				recordsFrom: recordsFrom, 
																				recordsTo: recordsTo, 
																				orderBy: orderBy, 
																				orderAscending: orderAscending, 
																				searchTerm: searchTerm, 
																				contactTypes: contactTypes, 
																				excludedContactTypes: excludedContactTypes, 
																				leadStatuses: leadStatuses, 
																				leadTypes: leadTypes, 
																				leadFlag: leadFlag,
																				idAppUserConsultant: idAppUserConsultant)
									: await ContactsBL.GetContactsWithFilterAsync(
																					idAgent: idAgent, 
																					idContactGroup: idContactGroup, 
																					tag: tag, 
																					recordsFrom: recordsFrom, 
																					recordsTo: recordsTo, 
																					orderBy: orderBy, 
																					orderAscending: orderAscending, 
																					searchTerm: searchTerm, 
																					includeCompanyDetails: includeCompanyDetails, 
																					contactTypes: contactTypes, 
																					excludedContactTypes: excludedContactTypes, 
																					leadStatuses: leadStatuses, 
																					leadTypes: leadTypes, 
																					leadFlag: leadFlag,
																					idAppUserConsultant: idAppUserConsultant);
							;
							// remove extra info from results page
							actionResult = new ProcessActionResult
							{
								Message = "",
								Status = true,
								Data = new
								{
									contacts = contacts,
									totalResults = contacts.Any() ? contacts.First().TotalResults : 0,
									draw = ActionParameters.GetInt("draw")
								}
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion
					#region
					case PageAction.GetActivityQuestionsByType:
					{
							bool ShouldMockData = ActionParameters?.GetBoolorNull("shouldMockData") ?? false;
							var activityQuestions = ShouldMockData 
							? new List<ActivityQuestion>(Builder<ActivityQuestion>.CreateListOfSize(10).Build())
							: await ContactsBL.GetActivityQuestionsByTypeAsync(ActionParameters.GetInt("ActivityType"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = new { activityQuestions }
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					#endregion
					#region GetQuickSearchResults

					case PageAction.GetQuickSearchResults:
						{
							string term = ActionParameters.GetString("keyword");

							List<QuickSearchResult> qsSearchResults = ContactController.GetQuickSearchResult(term);
							actionResult = new ProcessActionResult
							{
								Message = "",
								Status = true,
								Data = new
								{
									quicksearch = qsSearchResults.ToArray()
								}
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion

					#region UpdateContactTag
					case PageAction.UpdateContactTag:
						{
							var contactTagData = ActionParameters.GetString("contactTag");

							var contactTag = (ContactTag)LeadManagementHelper.Deserialize(contactTagData, typeof(ContactTag));

							contactTag.IsPredefined = AuthorizationManager.IsUserAuthorized(PermissionKey.ManagePredefinedTag) && contactTag.IsPredefined;

							contactTag.IsCompany = AuthorizationManager.IsUserAuthorized(PermissionKey.ManageCompanyTag) && contactTag.IsCompany;

							contactTag.IsRestricted = AuthorizationManager.IsUserAuthorized(PermissionKey.ManageRestrictedTag) && contactTag.IsRestricted;

							await ContactsBL.UpdateContactTagAsync(contactTag);

							actionResult = new ProcessActionResult { Status = true };

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					#endregion

					#region AddContactTag
					case PageAction.AddContactTag:
						{

							actionResult = new ProcessActionResult();

							var contactTagData = ActionParameters.GetString("contactTag");
							var tag = (ContactTag)LeadManagementHelper.Deserialize(contactTagData, typeof(ContactTag));
							tag.IsPredefined = AuthorizationManager.IsUserAuthorized(PermissionKey.ManagePredefinedTag) && tag.IsPredefined;
							tag.IsCompany = AuthorizationManager.IsUserAuthorized(PermissionKey.ManageCompanyTag) && tag.IsCompany;
							tag.IsRestricted = AuthorizationManager.IsUserAuthorized(PermissionKey.ManageRestrictedTag) && tag.IsRestricted;
							if (String.IsNullOrEmpty(tag.Name))
							{
								actionResult.Message = "Invalid Tag Data";
								actionResult.Status = false;
								returnValue = LeadManagementHelper.Serialize(actionResult);
								break;
							}
							try
							{
								var contactTag = await ContactsBL.CreateContactTagAsync(tag);

								if (contactTag != null && contactTag.IdTag > 0)
									actionResult = new ProcessActionResult { Status = true, Data = new { contactTag } };
								else
									actionResult = new ProcessActionResult { Status = false };

								returnValue = LeadManagementHelper.Serialize(actionResult);

							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(string.Format("AddContactTag parsing error. JSON [{0}]", ActionParameters.GetString("contactTag")), ex));
								actionResult.Message = "Invalid Tag Data";
								actionResult.Status = false;
								returnValue = LeadManagementHelper.Serialize(actionResult);
							}

							break;
						}
					#endregion

					#region GetTags

					case PageAction.GetTags:
						{

							var tags = await ContactsBL.GetContactTagsAsync(ActionParameters.GetBoolorNull("includePredefinedTags") ?? true, ActionParameters.GetBoolorNull("includeCompanyTags") ?? true, ActionParameters.GetBoolorNull("includeCreatedByInfo") ?? false);

							actionResult = new ProcessActionResult
							{
								Message = "",
								Status = true,
								Data =
										new
										{
											tags = tags.ToArray()
										}
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion

					#region TagContacts

					case PageAction.TagContacts:
						{
							try
							{
								var idTags =
									(List<IntValue>)
										LeadManagementHelper.Deserialize(ActionParameters.GetString("idtags", "[]"),
											typeof(List<IntValue>));

								var idContacts = (List<IntValue>)
									LeadManagementHelper.Deserialize(ActionParameters.GetString("idcontacts", "[]"),
										typeof(List<IntValue>));

								if (idTags.Count == 0)
								{

									returnValue =
										LeadManagementHelper.Serialize(new ProcessActionResult
										{
											Status = false,
											Message = "Bad Parameters"
										});
									break;
								}
								await ContactsBL.TagContactsAsync(idTags, idContacts);

								actionResult = new ProcessActionResult { Status = true };
							}
							catch (Exception ex)
							{
								actionResult = new ProcessActionResult { Status = false };
							}

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion

					#region FlagContacts

					case PageAction.FlagContacts:
						{
							try
							{
								var flags = (List<StringValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("flags", "[]"), typeof(List<StringValue>));

								var idContacts = (List<IntValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("idcontacts", "[]"), typeof(List<IntValue>));

								if (flags.Count == 0)
								{

									returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
										{
											Status = false,
											Message = "Bad Parameters"
										});
									break;
								}
								await ContactsBL.FlagContactsAsync(flags, idContacts);

								actionResult = new ProcessActionResult { Status = true };
							}
							catch (Exception ex)
							{
								actionResult = new ProcessActionResult { Status = false };
							}

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion

					#region RemoveContactsTag

					case PageAction.RemoveContactsTag:
						{
							var idTags =
								(List<IntValue>)
									LeadManagementHelper.Deserialize(ActionParameters.GetString("idTag", "[]"),
										typeof(List<IntValue>));
							if (idTags.Count == 0)
							{

								returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult
									{
										Status = false,
										Message = "Invalid Tag Data"
									});
								break;
							}
							await ContactsBL.RemoveContactTagAsync(idTags);
							actionResult = new ProcessActionResult { Status = true };
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion

					#region RemoveTagFromAllContacts

					case PageAction.RemoveTagFromAllContacts:
						{
							int idTag = ActionParameters.GetIntOrNull("idTag") ?? 0;
							try
							{
								if (idTag == 0)
								{

									returnValue =
										LeadManagementHelper.Serialize(new ProcessActionResult
										{
											Status = false,
											Message = "Invalid Tag Data"
										});
									break;
								}
								await ContactsBL.RemoveTagFromAllContactsAsync(idTag);
								actionResult = new ProcessActionResult { Status = true };
							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(string.Format("RemoveTagFromAllContacts idtag:{0}", idTag), ex));
								actionResult = new ProcessActionResult { Status = false };
							}
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion

					#region Detail

					case PageAction.Detail:
						{
							int IdContact = ActionParameters.GetInt("idcontact");
							var includeCustomerInfo = ActionParameters.GetBoolorNull("includeCustomerInfo");

							var contact = await ContactsBL.GetContactByIdContactAsync(IdContact, includeCustomerInfo ?? false);
							if (contact == null)
							{
								HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
								break;
							}

							actionResult = new ProcessActionResult { Status = true, Data = new { contact = contact } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion

					#region ViewAllGroups

					case PageAction.ViewAllGroups:
						var groups = await ContactsBL.GetContactGroupsAsync();

						actionResult = new ProcessActionResult
						{
							Message = "",
							Status = true,
							Data =
									new
									{
										groups = groups.ToArray()
									}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;

					#endregion

					#region Case AddContactGroup

					case PageAction.AddContactGroup:
						{
							if (!AuthorizationManager.IsUserAuthorized(PermissionKey.AddEditContactGroup))
							{
								//agents are not allowed to modify groups
								HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot add or edit group");
							}
							
							actionResult = new ProcessActionResult();

							var contactGroupData = ActionParameters.GetString("contactGroup");
							var group = (ContactGroup)LeadManagementHelper.Deserialize(contactGroupData, typeof(ContactGroup));
							group.IsRestricted = AuthorizationManager.IsUserAuthorized(PermissionKey.ManageRestrictedContactGroup) && group.IsRestricted;
							
							try
							{
								var contactGroup = await ContactsBL.CreateContactGroupAsync(group);

								if (contactGroup != null && contactGroup.IdContactGroup > 0)
									actionResult = new ProcessActionResult { Status = true, Data = new { contactGroup } };
								else
									actionResult = new ProcessActionResult { Status = false };

								returnValue = LeadManagementHelper.Serialize(actionResult);

							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(string.Format("AddContactGroup parsing error. JSON [{0}]", ActionParameters.GetString("contactGroup")), ex));
								actionResult.Message = "Invalid ContactGroup Data";
								actionResult.Status = false;
								returnValue = LeadManagementHelper.Serialize(actionResult);
							}

							break;
						}

					#endregion

					#region DeleteContactGroup

					case PageAction.DeleteContactGroup:
						{
							if (ActionParameters.GetInt("IdContactGroup") == 0)
							{
								actionResult = new ProcessActionResult { Status = false, Message = "The Default Group cannot be removed" };
								returnValue = LeadManagementHelper.Serialize(actionResult);
								break;
							}

							await ContactsBL.DeleteContactGroupAsync(ActionParameters.GetInt("IdContactGroup"));

							actionResult = new ProcessActionResult { Status = true };

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion

					#region Case MoveContactGroup

					case PageAction.MoveContactGroup:
						{

							var idContacts = (List<IntValue>)
									LeadManagementHelper.Deserialize(ActionParameters.GetString("idcontacts", "[]"),
										typeof(List<IntValue>));
							int idContactGroup = ActionParameters.GetIntOrNull("IdContactGroup") ?? -1;
							try
							{
								if (idContactGroup == -1 || idContacts.Count == 0)
								{

									returnValue =
										LeadManagementHelper.Serialize(new ProcessActionResult
										{
											Status = false,
											Message = "Invalid Data"
										});
									break;
								}
								await ContactsBL.MoveContactsToContactGroupAsync(idContacts, idContactGroup);
								actionResult = new ProcessActionResult { Status = true };
							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(string.Format("MoveContactsToContactGroupAsync idContactGroup:{0}", idContactGroup), ex));
								actionResult = new ProcessActionResult { Status = false };
							}
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;

						}

					#endregion

					#region AddContact, AddLead

					case PageAction.AddContact:
						{
							string contactData = ActionParameters.GetString("contact");

							actionResult = new ProcessActionResult { Status = false, Message = "Error Creating Contact", Data = null };

							try
							{
								ExceptionLogger.LogException(new CRMException(String.Format("AddContact JSON [{0}]", contactData)));

								var contact = (Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact)LeadManagementHelper.Deserialize(contactData, typeof(Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact));

								//we can switch here to call processAddLead if one of the contact types selected is lead? if so, can we pass lead in the parameters? 
								if (contact == null || contact.IdAgent == null || contact.Emails == null || contact.Emails.Count == 0 || String.IsNullOrEmpty(contact.Name) || !contact.Emails.Exists(m => !String.IsNullOrEmpty(m.Email) && m.Primary))
								{
									actionResult.Message = "Invalid Contact";
									returnValue = LeadManagementHelper.Serialize(actionResult);
									break;
								}

								var contactResult = await ContactsBL.CreateContactAsync(contact);

								actionResult.Status = contactResult.IdContact > 0;
								actionResult.Message = contactResult.IdContact > 0 ? contactResult.Message : "Error Creating Contact";

								actionResult.Data = new { contact = await ContactsBL.GetContactByIdContactAsync(contactResult.IdContact) };
							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(String.Format("AddContact parsing error. JSON [{0}]", ActionParameters.GetString("contact")), ex));
							}
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion

					#region Case UpdateContact, UpdateLead

					case PageAction.UpdateContact:
						{
							string contactData = ActionParameters.GetString("contact");

							actionResult = new ProcessActionResult { Status = false, Message = "Error Updating Contact", Data = null };

							try
							{
								ExceptionLogger.LogException(new CRMException(String.Format("UpdateContact JSON [{0}]", contactData)));

								var contact = (Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact)LeadManagementHelper.Deserialize(contactData, typeof(Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact));
								//we can switch here to call processAddLead if one of the contact types selected is lead? if so, can we pass lead in the parameters? 

								if (contact == null || contact.IdContact <= 0)
								{
									actionResult.Message = "Invalid Contact Data";
									returnValue = LeadManagementHelper.Serialize(actionResult);
									break;
								}
								await ContactsBL.UpdateContactAsync(contact);

								actionResult.Status = true;
								actionResult.Message = String.Empty;
								actionResult.Data = new { contact = await ContactsBL.GetContactByIdContactAsync(contact.IdContact) };
							}
							catch (Exception ex)
							{
								//errror parsing contact
								ExceptionLogger.LogException(new CRMException(String.Format("UpdateContact parsing error. JSON [{0}]", ActionParameters.GetString("contact")), ex));
							}
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion

					#region Case Delete Contact

					case PageAction.DeleteContact:
						{
							if (ActionParameters.GetInt("idcontact") > 0)
							{
								var contact = await ContactsBL.GetContactByIdContactAsync(ActionParameters.GetInt("idcontact"));
								if (contact == null)
								{
									HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
								}
							}
							result = await ContactsBL.DeleteContactAsync(ActionParameters.GetInt("idcontact"));
							actionResult = new ProcessActionResult
							{
								Status = result,
								Message = result ? "Contact has been deleted" : "Error deleting contact"
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;

						}

					#endregion

					#region Case Delete Contacts

					case PageAction.DeleteContacts:
						{
							var contacts = ActionParameters.GetString("idcontacts").Contains(",")
								? ActionParameters.GetString("idcontacts").Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
								: new[] { ActionParameters.GetString("idcontacts") };
							var statusDeleteContacts = true;

							foreach (var c in contacts)
							{
								var isSuccessfull = await ContactsBL.DeleteContactAsync(Convert.ToInt32(c));

								if (!isSuccessfull) statusDeleteContacts = false;
							}

							actionResult = new ProcessActionResult
							{
								Status = statusDeleteContacts,
								Message = statusDeleteContacts ? "Contacts have been deleted" : "Error deleting some contacts"
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion


					#region ConvertContactToLead

					case PageAction.ConvertContactToLead:
						{
							await ContactsBL.ConvertContactToLeadAsync(ActionParameters.GetInt("IdContact"),
																					(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"), typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)));

							await ContactsBL.UpdateLastActiveDateAsync(ActionParameters.GetInt("IdContact"));

							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = true });

							break;
						}

					#endregion

					#region ContactRelationshipTypes

					case PageAction.GetContactRelationshipTypes:
						{
							var contactRelationshipTypes = await ContactsBL.GetContactRelationshipTypesAsync();

							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = new { contactRelationshipTypes }
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion

					#region ContactCompany


					case PageAction.GetContactCompaniesByIdWebsite:
						{
							var contactCompanies = await ContactsBL.GetContactCompaniesAsync();

							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = new { contactCompanies }
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion

					#region ContactType

					case PageAction.GetContactTypesByIdWebsite:
						{

							var contactTypes = await ContactsBL.GetContactTypesAsync(ApplicationUserProvider.GetApplicationUser().Website.IdWebsite);

							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = new { contactTypes }
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.GetContactTypesByIdContact:
						{
							if (ActionParameters.GetInt("idcontact") == 0)
							{
								HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
							}

							var contactTypes = await ContactsBL.GetContactTypesByIdContactAsync(ActionParameters.GetInt("IdContact"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = new { contactTypes }
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion

					#region ContactPhone

					case PageAction.SetContactPhonePrimary:
						{
							//not implemented yet
							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = null
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.RemoveContactPhoneByIdContactPhone:
						{
							//not implemented yet
							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = null
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.UpdateContactPhone:
						{
							//not implemented yet
							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = null
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.GetContactPhoneTypes:
						{

							var contactPhoneTypes = await ContactsBL.GetContactPhoneTypesAsync();

							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = new { contactPhoneTypes }
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}

					#endregion

					#region GetContactListingsSummary
					case PageAction.GetContactListingsSummary:
						{
							var listingSummaryResult = await ListingsBL.GetAccountSummaryAsync(ActionParameters.GetString("email"), ActionParameters.GetInt("idcontact"));
							//question to Robert how do we know listingSummaryResult is not failed                  

							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = true,
								Data = new { listingSummaryResult },
								Message = ""
							});
							break;
						}
					#endregion

					case PageAction.GetContactFamilyMembersByIdContact:
						{
							if (ActionParameters.GetInt("idcontact") == 0)
							{
								HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
							}

							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "",
								Data = new { familyMembers = await ContactsBL.GetContactFamilyMembersByIdContactAsync(ActionParameters.GetInt("idcontact")) }
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.AddContactNote:
						{
							var contactNoteData = ActionParameters.GetString("contactNote");
							var contactNote = (ContactNote)LeadManagementHelper.Deserialize(contactNoteData, typeof(ContactNote));

							await ContactsBL.AddContactNoteAsync(contactNote);

							actionResult = new ProcessActionResult { Status = true };

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.UpdateContactNote:
						{
							var contactNoteData = ActionParameters.GetString("contactNote");
							var contactNote = (ContactNote)LeadManagementHelper.Deserialize(contactNoteData, typeof(ContactNote));

							await ContactsBL.UpdateContactNoteAsync(contactNote);

							actionResult = new ProcessActionResult { Status = true };

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.DeleteContactNote:
						{
							await ContactsBL.DeleteContactNoteAsync(ActionParameters.GetInt("idContactNote"));

							actionResult = new ProcessActionResult { Status = true };

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.GetContactsNotes:
						{
							var notes = await ContactsBL.GetContactNotesAsync(ActionParameters.GetInt("idContact"), ActionParameters.GetInt("from"), ActionParameters.GetIntOrNull("to"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new
								{
									contactNotes = notes.Item1,
									totalResults = notes.Item2,
								}
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.ConvertContactFamilyMemberToContact:
						{
							var familyMember = await ContactsBL.ConvertContactFamilyMemberToContactAsync(
															ActionParameters.GetInt("idContactFamilyMember"),
															ActionParameters.GetString("name"),
															ActionParameters.GetString("email"),
															(Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType[])
																LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes"), typeof(Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType[]))
															);

							actionResult = new ProcessActionResult { Status = true, Data = new { familyMember } };

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.GetContactMatchedListings:
					{
						var recordsFrom = ActionParameters.GetIntOrNull("recordsFrom") ?? 0;
						var recordsTo = ActionParameters.GetIntOrNull("recordsTo") ?? 15;
						var matchedListings = await ContactsBL.GetMatchedListingsAsync(
														ActionParameters.GetDecimalOrNull("minPrice"),
														ActionParameters.GetDecimalOrNull("maxPrice"),
														ActionParameters.GetIntOrNull("bedrooms"),
														ActionParameters.GetIntOrNull("bathrooms"),
														(ContactLocation[])LeadManagementHelper.Deserialize(ActionParameters.GetString("locations", "[]"), typeof(ContactLocation[])),
														(ContactArea[])LeadManagementHelper.Deserialize(ActionParameters.GetString("areas", "[]"), typeof(ContactArea[])),
														(PropertyType[])LeadManagementHelper.Deserialize(ActionParameters.GetString("propertyTypes", "[]"), typeof(PropertyType[])),
														(Channel[])LeadManagementHelper.Deserialize(ActionParameters.GetString("channels", "[]"), typeof(Channel[])),
														recordsFrom,
														recordsTo
														);

						actionResult = new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								listings = matchedListings.Item1,
								totalResults = matchedListings.Item2
							}
						};

						returnValue = LeadManagementHelper.Serialize(actionResult);

						break;
					}
					case PageAction.GetMatchingResidentialBuyersResultsFromOtherAgents:
						{
							var results = await ContactsBL.GetMatchingResidentialBuyersResultsFromOtherAgentsAsync(ActionParameters.GetInt("idContact"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new { results }
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.GetMatchingResidentialBuyersResultsByIdListing:
						{
							var results = await ContactsBL.GetMatchingResidentialBuyersResultsByIdListingAsync(ActionParameters.GetString("idListing"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new { results }
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.GetOwnMatchingResidentialBuyersResults:
						{
							var results = await ContactsBL.GetOwnMatchingResidentialBuyersResultsAsync(ActionParameters.GetInt("idContact"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new { results }
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.ContactLeadAgent:
					case PageAction.ContactRenterAgent:
						{
							var idAppUser = ActionParameters.GetInt("idAppUser");
							var idListing = ActionParameters.GetString("idListing");
							var idContact = ActionParameters.GetInt("idContact");
							var currentUser = ApplicationUserProvider.GetApplicationUser();
							var appUser = await AccountBL.GetApplicationUserInfoByIdAppUserAsync(idAppUser);
							var currentAgentInfo = await AccountBL.GetAgentInfoByAuthenticationTokenAsync(currentUser.Token);
							var agentInfo = await AccountBL.GetAgentInfoByAuthenticationTokenAsync(appUser.Token);
							var contacts = Action == PageAction.ContactLeadAgent
								? await ContactsBL.GetMatchingResidentialBuyersByAgentAsync(idAppUser, idContact)
								: await ContactsBL.GetMatchingRentersByAgentAsync(idAppUser, idContact);
							var contactsDetails = string.Join("</br>", contacts.ToList().ConvertAll(item => item.Name));
							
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
								renderData.Add("listingUrl", string.Format("http://{0}/listingdetail/{1}", HttpContext.Current.Request.Headers[HttpRequestHeader.Host.ToString()], idListing));
							}

							var notificationdata = LeadManagementHelper.Serialize(renderData);
							bool notificationSent = NotificationController.AddEmailNotification((int)NotificationType.ContactTypeMatchNotification, null, ApplicationUserProvider.GetApplicationUser().IdAppUser, notificationdata);

							actionResult = new ProcessActionResult
							{
								Status = notificationSent,
								Message = notificationSent ? "Message has been sent!" : "Message cannot be sent at this time. Please contact tech support!"
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.GetMatchingRentersResultsFromOtherAgents:
						{
							var results = await ContactsBL.GetMatchingRentersResultsFromOtherAgentsAsync(ActionParameters.GetInt("idContact"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new { results }
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.GetOwnMatchingRentersResults:
						{
							var results = await ContactsBL.GetOwnMatchingRentersResultsAsync(ActionParameters.GetInt("idContact"));

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new { results }
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					case PageAction.ContactListingAgent:
						{
							var currentUser = ApplicationUserProvider.GetApplicationUser();
							var currentAgentInfo = await AccountBL.GetAgentInfoByAuthenticationTokenAsync(currentUser.Token);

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

							var notificationdata = LeadManagementHelper.Serialize(renderData);
							bool notificationSent = NotificationController.AddEmailNotification((int)NotificationType.ContactTypeMatchNotification, null, ApplicationUserProvider.GetApplicationUser().IdAppUser, notificationdata);

							actionResult = new ProcessActionResult
							{
								Status = notificationSent,
								Message = notificationSent ? "Message has been sent!" : "Message cannot be sent at this time. Please contact tech support!"
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					#region GetETeamMembers 
					case PageAction.GetETeamMembers:
						{
							var results = await ContactsBL.GetETeamMembersAsync();

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new { results }
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					#endregion
					#region GetConsultants
					case PageAction.GetConsultants:
					{
						var results = await ContactsBL.GetConsultantsAsync();

						actionResult = new ProcessActionResult
						{
							Status = true,
							Data = new { results }
						};

						returnValue = LeadManagementHelper.Serialize(actionResult);

						break;
					}
					#endregion
					#region GetGTSConsultants
					case PageAction.GetGTSConsultants:
						{
							var results = await ContactsBL.GetGTSConsultantsAsync();

							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new { results }
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);

							break;
						}
					#endregion
				}


				if (!Response.IsClientConnected) return;
				// TODO: enable for loader testing and then remove it!
				// Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
				returnValue = returnValue.Trim();
				Response.Write(returnValue);
			}));
		}

	}
}