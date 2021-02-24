using Gabriels.CRM.BusinessLayer.Entities.EWS;
using Gabriels.CRM.BusinessLayer.EWS;
using Gabriels.CRM.ModuleContainer;
using Microsoft.Exchange.WebServices.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	static class EwsUtility
    {

		#region Rename Existing Folder
		public static void RenameFolder(ExchangeService Service, AppUser appUser)
		{
			try
			{
				var folderId = new FolderId(Base.SyncType == SyncType.Calendar ? appUser.ExchangeSyncIdCalendar : appUser.ExchangeSyncIdContactFolder);
				Folder folder = Folder.Bind(Service, folderId);
				folder.DisplayName = Base.CRMFolderDisplayName;
				folder.Update();
			}
			catch (Exception ex)
			{
				AppUserController.LogFailedExchangeSync(appUser.AuthenticationToken, ex.Message);
				ExceptionLogger.LogException(new EWSException(String.Format("EWStility.FindFolderByIdAndRenameIt  Error - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));

			}
		}
		#endregion

		#region Resave Existing Folder
		public static string FindFolderByNameAndResaveInCRM (ExchangeService Service, string AuthenticationToken)
        {
            bool status = false;
            string folderid = null;

            try
            {
				var view = new FolderView(1)
				{
					Traversal = FolderTraversal.Deep
				};
				var filter = new SearchFilter.IsEqualTo(FolderSchema.DisplayName, Base.CRMFolderDisplayName);
                var results = Service.FindFolders(Base.SyncType==SyncType.Calendar? WellKnownFolderName.Calendar:WellKnownFolderName.Contacts, filter, view);
                if (results.TotalCount == 1) //found
                {
                    FolderId id = results.Folders.Single().Id;
                    folderid = id.UniqueId;

                    status = Base.SyncType==SyncType.Calendar ? 
                        AppUserController.CreateExchangeCalendar(folderid, AuthenticationToken) : 
                        AppUserController.SaveExchangeContactFolderData(folderid, AuthenticationToken);
                }
            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("EWStility.FindFolderByNameAndResaveInCRM  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
            }
            return status ? folderid : null;

        }
        #endregion

        #region private members
        private static CalendarFolder GetXcelerateCalendar(ExchangeService Service, string IdCalendar)
        {
            FolderId folderId = new FolderId(IdCalendar);
            CalendarFolder calendar = CalendarFolder.Bind(Service, folderId, new PropertySet(BasePropertySet.FirstClassProperties));
            return calendar;
        }
        private static ContactsFolder GetXcelerateContactFolder(ExchangeService Service, string IdContactFolder)
        {
            FolderId folderId = new FolderId(IdContactFolder);
            //return contacts folder with total count of contacts in it. 
            ContactsFolder contactsFolder = ContactsFolder.Bind(Service, folderId, new PropertySet(BasePropertySet.IdOnly, FolderSchema.TotalCount));
            return contactsFolder;
        }

        #endregion
        public static void SaveSyncLastModifiedToken(ExchangeService Service, 
            string AuthenticationToken, 
            FolderId SyncFolderId, 
            DateTime? ProcessedTimeStamp,
            string SyncState = null
            )
        {
            //always save the last saved state so, that when you pass it for the next processing in ShouldSyncExchangeFolder 
            //you get items that were modified since...
                       
            string sSyncState = SyncState;
            bool moreChangesAvailable = false;
            
            try
            {
                do
                {
                    ChangeCollection<ItemChange> icc = Service.SyncFolderItems(SyncFolderId, PropertySet.IdOnly, null, 512,
                                                                               SyncFolderItemsScope.NormalItems, sSyncState);
                    
                    sSyncState = icc.SyncState;
                    moreChangesAvailable = icc.MoreChangesAvailable;
                } while (moreChangesAvailable);
            }
            catch (ServerBusyException ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.SaveSyncLastModifiedToken  ServerBusyException - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                
                int backoff = ex.BackOffMilliseconds == 0 ? 30000 : ex.BackOffMilliseconds + 5000;
                Thread.Sleep(backoff);
                SaveSyncLastModifiedToken(Service, AuthenticationToken, SyncFolderId, ProcessedTimeStamp, sSyncState);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.SaveSyncLastModifiedToken  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                throw;
            }
            AppUserController.SaveSyncLastModifiedToken(AuthenticationToken, ProcessedTimeStamp, sSyncState);
        }

        public static FolderId GetWellKnownFolderIdByName(ExchangeService Service, string AuthenticationToken, WellKnownFolderName folderName)
        { 
            try
            {
                // Folder sentItemsFolder = Folder.Bind(Service, WellKnownFolderName.SentItems);
                Folder folder = Folder.Bind(Service, folderName);
                return folder.Id;
            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.GetSentItemFolderId  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                if (ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(AuthenticationToken, ex.Message);
                }
                return null;
            }
            
        }
        public static FolderId GetFolderId(ExchangeService Service, string AuthenticationToken, WellKnownFolderName folder)
        {
            try
            {
                Folder Folder = Folder.Bind(Service, folder);
                return Folder.Id;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.GetFolderId  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                if (ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(AuthenticationToken, ex.Message);

                }
                return null;
            }

        }

        public static void DeleteFolder(ExchangeService Service, AppUser appUser)
        {
            if (Base.SyncType == SyncType.SentMailMessages) return;

            var folderId = new FolderId(Base.SyncType == SyncType.Calendar ? appUser.ExchangeSyncIdCalendar : appUser.ExchangeSyncIdContactFolder);
            Folder folder = Folder.Bind(Service, folderId);
            folder.Delete(DeleteMode.HardDelete);
            

        }
        public static void EmptyFolder(ExchangeService Service, AppUser appUser)
        {
            if (Base.SyncType == SyncType.SentMailMessages) return;
            
            var folderId = new FolderId(Base.SyncType == SyncType.Calendar ? appUser.ExchangeSyncIdCalendar : appUser.ExchangeSyncIdContactFolder);
            if (Base.SyncType == SyncType.Calendar)
            {
                //Emptying the calendar folder or search folder isn't permitted!
                ItemView iv = new ItemView(1000);
                FindItemsResults<Item> fiResults = null;
                do
                {
                    fiResults = Service.FindItems(folderId, iv);
                    List<ItemId> idItemIds = new List<ItemId>();
                    foreach (Item itItem in fiResults.Items)
                    {
                        if (itItem is Appointment)
                        {
                            idItemIds.Add(itItem.Id);
                        }
                    }
                    ServiceResponseCollection<ServiceResponse> result =  Service.DeleteItems(idItemIds, DeleteMode.HardDelete, SendCancellationsMode.SendToNone, AffectedTaskOccurrence.AllOccurrences);
                    iv.Offset += fiResults.Items.Count;
                } while (fiResults.MoreAvailable);

            }
            else if (Base.SyncType == SyncType.Contacts)
            {

                Folder folder = Folder.Bind(Service, folderId);
                folder.Empty(DeleteMode.HardDelete, false);
            }

        }
        #region Mail Related
        //ParseOutlookMailMessages
        
        private static bool ProcessParsedOutlookMailMessages(AppUser appUser, List<EmailMessage> mailmessages, bool emailSent)
        {
			
            Parallel.ForEach(mailmessages, msg =>
            {
                try
                {
                    EmailAddress from = msg?.From;
                    EmailAddressCollection to = msg?.ToRecipients;

                    // string contacts = emailSent
                    //    ? to == null ? "" : String.Join(",", to.Where(r => r?.Address != null).Select(r => r.Address).ToArray())
                    //    : from?.Address;

                    string contacts = "";

                    if (emailSent && to != null)
                    {
                        contacts = String.Join(",", to
                            .Where(r => r?.Address != null)
                            .Select(r => String.Format("{1} <{0}>", r.Address, String.IsNullOrEmpty(r?.Name) || r.Name == r.Address ? "" : r.Name).Trim()).ToArray()
                        );
                    }
                    else
                    {
                        contacts = String.IsNullOrEmpty(from?.Address) ? "" : String.Format("{1} <{0}>", from.Address, String.IsNullOrEmpty(from?.Name) || from.Name == from.Address ? "" : from.Name).Trim();
                    }

                    bool test = contacts == null;
                    string subject = msg.Subject;
                    string body = msg.Body.Text;
                    body = String.IsNullOrEmpty(subject) ? body : String.Format("<h6>{0}</h6>{1}", subject, body);
                    AppUserController.LogMailMessage(appUser.IdAppUserContext, contacts, body, emailSent, appUser.ExchangeAutoSyncEnabled);
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(
                        new EWSException(
                            String.Format(
                                "{0}|ParseOutlookMailMessages: ERROR Parsing outlook mail message for {1} from:{2} to:{3}",
                                DateTime.Now, appUser.AuthenticationToken, msg?.From, msg?.ToRecipients?.Count), ex));


                }
            });
            
            return true;               
            
		}
        public static bool ParseOutlookMailMessages(ExchangeService Service, FolderId folderId, AppUser appUser, WellKnownFolderName folderName, string syncState, List<EmailMessage> mailmessages = null)
        {
                       
            if (Base.InitializeSyncStateOnly)
            {
                return true;
			}

            mailmessages = mailmessages ?? new List<EmailMessage>();

            try
            {
                bool moreChangesAvailable = false;                

                do
                {
                    ChangeCollection<ItemChange> icc = Service.SyncFolderItems(folderId, PropertySet.IdOnly, null, 512,
                                                                               SyncFolderItemsScope.NormalAndAssociatedItems,
                                                                               syncState);

                    //If the count of changes is zero, there are no changes to synchronize.
                    if (icc.Count == 0)
                    {
                        return true;

                    }
                    if (icc.Any(I => I.ChangeType == ChangeType.Create))
                    {
                        ServiceResponseCollection<GetItemResponse> itemsCreatedResponse =
                        Service.BindToItems(icc.Where(I => I.ChangeType == ChangeType.Create).Select(c => c.ItemId).AsEnumerable(), new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text });
                        mailmessages.AddRange(itemsCreatedResponse.Where(R => R.Item is EmailMessage).Select(R => R.Item as EmailMessage).Where(R => R != null).ToList());
                    }
					syncState = icc.SyncState;
					moreChangesAvailable = icc.MoreChangesAvailable;

                } while (moreChangesAvailable);
                
                if(mailmessages.Count == 0)
                {
                    return true;
				}

                
            }
            catch (ServerBusyException ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.ParseOutlookMailMessages  ServerBusyException - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));

                int backoff = ex.BackOffMilliseconds == 0 ? 30000 : ex.BackOffMilliseconds + 5000;
                Thread.Sleep(backoff);

                return ParseOutlookMailMessages(Service, folderId, appUser, folderName, syncState, mailmessages);


            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.ParseOutlookMailMessages  Error - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));
                return false;
            }

            bool emailSent = (folderName == WellKnownFolderName.SentItems);
            return ProcessParsedOutlookMailMessages(appUser, mailmessages, emailSent);


        }
        #endregion
        #region Calendar Related

        public static string CreateCalendarFolder(ExchangeService Service, string AuthenticationToken, bool ExchangeAutoSyncEnabled)
        {
            bool status = false;
            string calendarFolderId = null;
            try
            {
                CalendarFolder folder;
                if (!ExchangeAutoSyncEnabled)
                {
                    folder = new CalendarFolder(Service) { DisplayName = Base.CRMFolderDisplayName };
                    folder.Save(WellKnownFolderName.Calendar);
                }
                else
                {
                    folder = CalendarFolder.Bind(Service, WellKnownFolderName.Calendar);
                }

                FolderId id = folder.Id;
                calendarFolderId = id.UniqueId;
                status = AppUserController.CreateExchangeCalendar(calendarFolderId, AuthenticationToken);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.CreateCalendarFolder  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                if (ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(AuthenticationToken, ex.Message);
                    status = false;

                }
                else if (ex.Message.Contains("A folder with the specified name already exists."))
                {
                    //lets try to find the folder and save the id againg - we are in CreateCalendarFolder only because the folder was created but not saved in AppUser table
                    calendarFolderId = FindFolderByNameAndResaveInCRM(Service, AuthenticationToken);
                }
                
            }
            return status ? calendarFolderId : null;

        }
        
        private static bool ProcessChangedOutlookAppointments(AppUser appUser,
            List<CalendarEvent> crmEvents,
            List<Appointment> Updated,
            List<string> Deleted,
            List<Appointment> Created)
        {
            try
            {
                #region Updated Events
                if (Updated.Count > 0)
                {
                    int count = Updated.Count;
                    Parallel.ForEach(Updated, apt =>
                    {
                        CalendarEvent crmEvent =
                           crmEvents.FirstOrDefault(c => c.ExternalSyncId == apt.Id.UniqueId && c.IdEventStatus > 0);


                        if (crmEvent != null)
                        {
                            //update the crm event
                            bool status = CalendarEventController.UpdateEvent(appUser.IdAppUserContext,
                                                                        crmEvent.IdCalendarEvent,
                                                                        apt.LastModifiedTime,
                                                                        crmEvent.ExternalSyncId,
                                                                        apt.Subject,
                                                                        apt.Body,
                                                                        apt.Sensitivity == Sensitivity.Normal ? 'N' : 'Y',
                                                                        apt.Start,
                                                                        apt.End,
                                                                        apt.IsAllDayEvent ? 'Y' : 'N');
                        }
                    });
                }

                #endregion
                #region Created Events
                if (Created.Count > 0)
                {
                    Parallel.ForEach(Created, apt =>
                    {
                        CalendarEvent crmEvent =
                           crmEvents.FirstOrDefault(c => c.ExternalSyncId == apt.Id.UniqueId);
                        if (crmEvent == null)
                        {


                            int id = CalendarEventController.AddEvent(appUser.IdAppUserContext,
                                                                      appUser.IdAccountGroup,
                                                                      appUser.IdAccount,
                                                                      apt.Subject,
                                                                      apt.Body.Text,
                                                                      apt.Sensitivity == Sensitivity.Normal ? 'N' : 'Y',
                                                                      apt.Start,
                                                                      apt.End,
                                                                      apt.IsAllDayEvent ? 'Y' : 'N',
                                                                      appUser.IdAgent,
                                                                      apt.Id.UniqueId,
                                                                      apt.LastModifiedTime);
                        }

                    });
                }
                #endregion
                #region Deleted Events
                if (Deleted.Count > 0)
                {
                    List<CalendarEvent> toBeDeletedInCrm =
                    crmEvents.Where(e => !String.IsNullOrEmpty(e.ExternalSyncId) && e.IdEventStatus > 0 && Deleted.Any(A => A == e.ExternalSyncId)).ToList();

                    if (toBeDeletedInCrm.Count > 0)
                    {
                        //we pass outlook events to SET DATEMODIFIED to outlook appointments's last updated time
                        CalendarEventController.DeleteEvents(toBeDeletedInCrm, appUser);
                    }
                }
                #endregion

                return true;
            }
            catch(Exception)
            { 
            }
            return false;

		}
        public static bool SyncChangedOutlookAppointments(ExchangeService Service, 
            AppUser appUser,
            FolderId folderId,
            List<CalendarEvent> crmEvents,
            string syncState,
            List<Appointment> Updated = null,
            List<string> Deleted = null,
            List<Appointment> Created = null
            )
        {

            if (Base.InitializeSyncStateOnly)
            {
                return true;
            }
            Updated = Updated ?? new List<Appointment>();
            Deleted = Deleted ?? new List<string>();
            Created = Created ?? new List<Appointment>();
            
            try
            {
                bool moreChangesAvailable = false;               

                do
                {
                    ChangeCollection<ItemChange> icc = Service.SyncFolderItems(folderId, PropertySet.IdOnly, null, 512,
                                                                               SyncFolderItemsScope.NormalAndAssociatedItems,
                                                                               syncState);

                    //If the count of changes is zero, there are no changes to synchronize.
                    if (icc.Count == 0)
                    {
                        return true;                        
                    }
                    
                    if (icc.Any(I => I.ChangeType == ChangeType.Update))
                    {
                        ServiceResponseCollection<GetItemResponse> itemsUpdatedResponse =
                        Service.BindToItems(icc.Where(I => I.ChangeType == ChangeType.Update).Select(c => c.ItemId).AsEnumerable(), new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text });
                        Updated.AddRange(itemsUpdatedResponse.Where(R => R.Item as Appointment != null).Select(R => R.Item as Appointment).ToList());

                    }
                    if (icc.Any(I => I.ChangeType == ChangeType.Delete))
                    {
                       Deleted.AddRange(icc.Where(I => I.ChangeType == ChangeType.Delete).Select(c => c.ItemId.ToString()).ToList());

                    }
                    if (icc.Any(I => I.ChangeType == ChangeType.Create))
                    {
                        ServiceResponseCollection<GetItemResponse> itemsCreatedResponse =
                        Service.BindToItems(icc.Where(I => I.ChangeType == ChangeType.Create).Select(c => c.ItemId).AsEnumerable(), new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text });
                        //Run on dev with the following command lind args SyncType:10 Token:"D5251588-C23D-4E67-9BC6-185D120168E6" - the calendar returned email items instead?!
                        Created.AddRange(itemsCreatedResponse.Where(R => R.Item as Appointment != null).Select(R => R.Item as Appointment).ToList());
                    }
					syncState = icc.SyncState;
					moreChangesAvailable = icc.MoreChangesAvailable;

                } while (moreChangesAvailable);

                
            }
            catch (ServerBusyException ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.SyncChangedOutlookAppointments  ServerBusyException - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));

                int backoff = ex.BackOffMilliseconds == 0 ? 30000 : ex.BackOffMilliseconds + 5000;
                Thread.Sleep(backoff);

                //continue processing;

                return SyncChangedOutlookAppointments(Service, appUser, folderId, crmEvents, syncState, Updated, Deleted, Created);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.SyncChangedOutlookAppointments  Error - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));
                if(ex.Message.Contains("The folder to be synchronized could not be found"))
                {
                    //the folder was removed by user - the user goes in the failurelog..
                    AppUserController.LogFailedExchangeSync(appUser.AuthenticationToken, ex.Message);
                }
                else if (ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(appUser.AuthenticationToken, ex.Message);
                }
                return false;

            }

            return ProcessChangedOutlookAppointments(appUser, crmEvents, Updated, Deleted, Created);
        }

        public static bool CreateCalendarAppointments(List<CalendarEvent> NewCrmEvents, ExchangeService Service, AppUser AppUser)
        {
            FolderId folderId = new FolderId(AppUser.ExchangeSyncIdCalendar);

            //if at least one item fails to create return false - this will prevent code from saving last time processed 
            bool status = true;
			foreach (var crmEvent in NewCrmEvents)
			{
				try
				{
					string uniqueId = Guid.NewGuid().ToString();
					Appointment apt = new Appointment(Service)
					{
						Start = crmEvent.StartDate,
						End = crmEvent.EndDate,
						Importance = Importance.Normal,
						Subject = crmEvent.Title,
						IsAllDayEvent = crmEvent.IsAllDay,
						Body = new MessageBody(BodyType.Text, crmEvent.Description),
						Sensitivity = crmEvent.IsPrivate ? Sensitivity.Private : Sensitivity.Normal,
						ICalUid = uniqueId
					};
					//SetGuidForAppointement(apt);
					apt.Save(folderId, SendInvitationsMode.SendToNone);

					Item item = Item.Bind(Service, apt.Id, new PropertySet(BasePropertySet.FirstClassProperties));
					DateTime dt = item.LastModifiedTime;

					if (item.Subject == crmEvent.Title)
					{
						CalendarEventController.UpdateCalendarExternalSyncId(crmEvent.IdCalendarEvent, item.Id.UniqueId, AppUser.AuthenticationToken);
					}
				}
				catch (Exception ex)
				{
					status = false;
					ExceptionLogger.LogException(new EWSException("EwsUtility.CreateCalendarAppointment error ", ex));
				}

			}

            return status;
        }
        public static bool UpdateCalendarAppointments(List<CalendarEvent> CrmEvents, ExchangeService Service, AppUser AppUser)
        {
            bool status = true;
			foreach(var crmEvent in CrmEvents)
			{
				try
				{
					ItemId AptId = new ItemId(crmEvent.ExternalSyncId);
					Appointment a = Appointment.Bind(Service, AptId, PropertySet.FirstClassProperties);

					a.Start = crmEvent.StartDate;
					a.End = crmEvent.EndDate;
					a.Importance = Importance.Normal;
					a.Subject = crmEvent.Title;
					a.IsAllDayEvent = crmEvent.IsAllDay;
					a.Body = new MessageBody(BodyType.Text, crmEvent.Description);
					a.Sensitivity = crmEvent.IsPrivate ? Sensitivity.Private : Sensitivity.Normal;
					a.Update(ConflictResolutionMode.AlwaysOverwrite, SendInvitationsOrCancellationsMode.SendToNone);

				}
				catch (Exception ex)
				{
					status = false;
					ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.UpdateCalendarAppointment  Error - IdCalendarEvent [ {0} ]", crmEvent.IdCalendarEvent), ex));
				}
			}

            return status;
        }
        public static void DeleteCalendarAppointments(List<CalendarEvent> DeletedCrmEvents, ExchangeService Service, AppUser AppUser)
        {
			foreach(var crmEvent in DeletedCrmEvents)
			{
				try
				{
					ItemId aptid = new ItemId(crmEvent.ExternalSyncId);
					Appointment a = Appointment.Bind(Service, aptid);
					a.Delete(DeleteMode.HardDelete);
					CalendarEventController.UpdateEvent(AppUser.IdAppUserContext, crmEvent.IdCalendarEvent, DateTime.Now);
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new EWSException("EwsUtility.DeleteCalendarAppointments error ", ex));
				}
			}
        }
        #endregion
        #region Contact Related
        public static string CreateContactFolder(ExchangeService Service, string AuthenticationToken, bool ExchangeAutoSyncEnabled)
        {
            bool status = false;
            string contactFolderId = null;
            try
            {
                ContactsFolder folder;
                if (!ExchangeAutoSyncEnabled)
                {
                    folder = new ContactsFolder(Service) { DisplayName = Base.CRMFolderDisplayName };
                    folder.Save(WellKnownFolderName.Contacts);
                }
                else
                {
                    folder = ContactsFolder.Bind(Service, WellKnownFolderName.Contacts);
                }

                FolderId id = folder.Id;
                contactFolderId = id.UniqueId;
                status = AppUserController.SaveExchangeContactFolderData(contactFolderId, AuthenticationToken);
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.CreateContactFolder  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                status = false;
                if(ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(AuthenticationToken, ex.Message);
                }
                else if (ex.Message.Contains("A folder with the specified name already exists."))
                {
                    //lets try to find the folder and save the id againg - we are in CreateCalendarFolder only because the folder was created but not saved in AppUser table
                    contactFolderId =  FindFolderByNameAndResaveInCRM(Service, AuthenticationToken);
                }                
            }
            return status ? contactFolderId : null;

        }
        private static bool ProcessSyncChangedOutlookContacts(
            AppUser appUser, 
            List<CrmContact> crmContacts,            
            List<Contact> Updated,
            List<string> Deleted,
            List<Contact> Created)
        {
            //NOW sync with CRM ..
            //ANY ERROR in the code will resolve in returning FALSE and will not contunue processing of application...
            try
            {
                var ewsContactsBL = Container.Resolve<IEWSContactsBL>();

                #region Contact Updated
                if (Updated.Count > 0)
                {
                    int count = Updated.Count;
                    Parallel.ForEach(Updated, async outlookContact =>
                    {

                        CrmContact crmContact =
                            crmContacts.FirstOrDefault(c => c.ExternalSyncId == outlookContact.Id.UniqueId && c.Active);
                        if (crmContact != null)
                        {
                            string phone = EwsUtility.TryGetPhone(outlookContact);
                            string email = EwsUtility.TryGetEmail(outlookContact);
                            string name = EwsUtility.TryGetName(outlookContact);


                            bool status = await ewsContactsBL.UpdateContactAsync(crmContact.IdContact,
                                                            outlookContact.LastModifiedTime,
                                                            (int)Base.SyncProviderType,
                                                            name,
                                                            email,
                                                            phone);



                            count--;
                        }
                    });

                }
                #endregion
                #region  Created
                if (Created.Count > 0)
                {
                    //create in CRM
                    Parallel.ForEach(Created, async c =>
                    {
                        CrmContact crmContact =
                                   crmContacts.FirstOrDefault(A => A.ExternalSyncId == c.Id.UniqueId);
                        if (crmContact == null)
                        {
                            try
                            {
                                string phone = EwsUtility.TryGetPhone(c);
                                string email = EwsUtility.TryGetEmail(c);
                                string name = EwsUtility.TryGetName(c);

                                if (!string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(name))
                                {

                                    await ewsContactsBL.AddContactAsync(name, email, phone, c.Id.UniqueId, c.LastModifiedTime, (int)Base.SyncProviderType);

                                }
                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new EWSException(String.Format("AddContact for  {0} [outlook id {1}]", appUser.AuthenticationToken, c.Id.UniqueId), ex));
                                // swallow?
                                // throw;
                            }
                        }
                    });
                }
                #endregion
                #region contactsDeleted
                if (Deleted.Count > 0)
                {
                    List<CrmContact> toBeDeletedInCrm =
                    crmContacts.Where(c => !String.IsNullOrEmpty(c.ExternalSyncId) && c.Active && Deleted.Any(o => o == c.ExternalSyncId)).ToList();

                    if (toBeDeletedInCrm.Count > 0)
                    {
                        //we dont have datelastupdated on deleted items - so as an exception we will update to now..

                        Parallel.ForEach(toBeDeletedInCrm, async contact =>
                        {
                            await ewsContactsBL.DeleteContactAsync(contact.IdContact, DateTime.Now, (int)Base.SyncProviderType);
                        });
                    }

                }
                #endregion

                return true;
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("ProcessSyncChangedOutlookContacts exception {0}", appUser.AuthenticationToken), ex));
            }
            return false;
           
        }
        public static bool SyncChangedOutlookContacts (ExchangeService Service,
            AppUser appUser,
            FolderId folderId,
            List<CrmContact> crmContacts,
            string syncState,
            List<Contact> Updated = null,
            List<string> Deleted = null,
            List<Contact> Created = null
            )
        {
            if (Base.InitializeSyncStateOnly)
            {
                return true;
            }
            Updated = Updated ?? new List<Contact>();
            Deleted = Deleted ?? new List<string>();
            Created = Created ?? new List<Contact>();
            
            try
            {
                bool moreChangesAvailable = false;
                
                do
                {
                    ChangeCollection<ItemChange> icc = Service.SyncFolderItems(folderId, PropertySet.IdOnly, null, 512,
                                                                               SyncFolderItemsScope.NormalAndAssociatedItems,
                                                                               syncState);

                    // If the count of changes is zero, there are no changes to synchronize.
                    if (icc.Count == 0)
                    {
                        return true;
                    }
                   
                    if (icc.Any(I => I.ChangeType == ChangeType.Update))
                    {
                        ServiceResponseCollection<GetItemResponse> contactsUpdatedResponse =
                        Service.BindToItems(icc.Where(I => I.ChangeType == ChangeType.Update).Select(c => c.ItemId).AsEnumerable(), new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text });
                        Updated.AddRange(contactsUpdatedResponse.Select(R => R.Item as Contact).ToList());

                    }
                    if (icc.Any(I => I.ChangeType == ChangeType.Delete))
                    {
                       Deleted.AddRange(icc.Where(I => I.ChangeType == ChangeType.Delete).Select(c =>  c.ItemId.ToString()).ToList());
                    }
                    if (icc.Any(I => I.ChangeType == ChangeType.Create))
                    {
                        ServiceResponseCollection<GetItemResponse> contactsCreatedResponse =
                        Service.BindToItems(icc.Where(I => I.ChangeType == ChangeType.Create).Select(c => c.ItemId).AsEnumerable(), new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text });
                        Created.AddRange(contactsCreatedResponse.Select(R => R.Item as Contact).ToList());
						Created.RemoveAll(R => R == null);
                    }
                    syncState = icc.SyncState;
                    moreChangesAvailable = icc.MoreChangesAvailable;

                } while (moreChangesAvailable);
              
            }
            catch (ServerBusyException ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.SyncChangedOutlookContacts  ServerBusyException - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));

                int backoff = ex.BackOffMilliseconds == 0 ? 30000 : ex.BackOffMilliseconds + 5000;
                Thread.Sleep(backoff);

                //continue processing;
                return SyncChangedOutlookContacts(Service, appUser, folderId, crmContacts, syncState, Updated, Deleted, Created);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.SyncChangedOutlookContacts  Error - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));
                if (ex.Message.Contains("The folder to be synchronized could not be found"))
                {
                    //the folder was removed by user - the user goes in the failurelog..
                    AppUserController.LogFailedExchangeSync(appUser.AuthenticationToken, ex.Message);
                }
                else if (ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(appUser.AuthenticationToken, ex.Message);
                }
                return false;
            }

            return ProcessSyncChangedOutlookContacts(appUser, crmContacts, Updated, Deleted, Created);
        }
        
        public static async Task<bool> CreateContacts(List<CrmContact> NewCrmContacts, ExchangeService Service, AppUser AppUser)
        {
            FolderId folderId = new FolderId(AppUser.ExchangeSyncIdContactFolder);

            PropertySet propSet = new PropertySet(BasePropertySet.FirstClassProperties, FolderSchema.Permissions);
            Folder folder = Folder.Bind(Service, folderId, propSet);

            bool status = true;
			foreach(var crmContact in NewCrmContacts)
			{
				try
				{
					Contact contact = new Contact(Service) { DisplayName = crmContact.Name };
					string[] nameParts = crmContact.Name.Split(' ');
					switch (nameParts.Length)
					{
						case 0:
							contact.GivenName = "";
							contact.MiddleName = "";
							contact.Surname = "";
							break;
						case 1:
							contact.GivenName = nameParts[0];
							contact.MiddleName = "";
							contact.Surname = "";
							break;
						case 2:
							contact.GivenName = nameParts[0];
							contact.MiddleName = "";
							contact.Surname = nameParts[1];
							break;
						default:
							contact.GivenName = nameParts[0];
							contact.MiddleName = nameParts[1];
							contact.Surname = String.Join(" ", nameParts.Skip(2));
							break;
					}

					contact.DisplayName = String.Join(" ", nameParts);
					contact.Subject = String.Join(" ", nameParts);
					contact.FileAs = String.Join(" ", nameParts);
					contact.FileAsMapping = FileAsMapping.DisplayName;

					contact.PhoneNumbers[PhoneNumberKey.BusinessPhone] = crmContact.Phone;
					if (!String.IsNullOrEmpty(crmContact.Email))
					{
						contact.EmailAddresses[EmailAddressKey.EmailAddress1] = new EmailAddress(crmContact.Email);
					}


					contact.Save(folderId);

					Item item = Item.Bind(Service, contact.Id, new PropertySet(BasePropertySet.FirstClassProperties));
					string uniqueId = item.Id.UniqueId;
					DateTime dt = item.LastModifiedTime;

                    var ewsContactsBL = Container.Resolve<IEWSContactsBL>();

                    bool success = await ewsContactsBL.UpdateContactExternalSyncIdAsync(crmContact.IdContact, uniqueId, (int)Base.SyncProviderType);

				}
				catch (Exception ex)
				{
					status = false;
					ExceptionLogger.LogException(new EWSException("EwsUtility.CreateContact error ", ex));
				}
			}

            return status;
        }

        public static bool UpdateContacts(List<CrmContact> CRMContacts, ExchangeService Service, AppUser AppUser)
        {
            bool status = true;
			foreach (var crmContact in CRMContacts)
			{
				try
				{
					var contactId = new ItemId(crmContact.ExternalSyncId);
					Contact c = Contact.Bind(Service, contactId);
					c.DisplayName = crmContact.Name;
					string[] nameParts = crmContact.Name.Split(' ');
					switch (nameParts.Length)
					{
						case 0:
							c.GivenName = "";
							c.MiddleName = "";
							c.Surname = "";
							break;
						case 1:
							c.GivenName = nameParts[0];
							c.MiddleName = "";
							c.Surname = "";
							break;
						case 2:
							c.GivenName = nameParts[0];
							c.MiddleName = "";
							c.Surname = nameParts[1];
							break;
						default:
							c.GivenName = nameParts[0];
							c.MiddleName = nameParts[1];
							c.Surname = String.Join(" ", nameParts.Skip(2));
							break;
					}

					c.DisplayName = String.Join(" ", nameParts);
					c.Subject = String.Join(" ", nameParts);
					c.FileAs = String.Join(" ", nameParts);
					c.FileAsMapping = FileAsMapping.DisplayName;

					EmailAddress emailAddress;
					bool emailAddressFound;

					emailAddressFound = c.EmailAddresses.TryGetValue(EmailAddressKey.EmailAddress1, out emailAddress);
					if (emailAddressFound && emailAddress.Address != crmContact.Email)
					{
						emailAddress.Address = crmContact.Email == "" ? null : crmContact.Email;
						c.EmailAddresses[EmailAddressKey.EmailAddress1] = emailAddress.Address;
					}
					else if (!emailAddressFound && !string.IsNullOrEmpty(crmContact.Email))
					{
						c.EmailAddresses[EmailAddressKey.EmailAddress1] = crmContact.Email;
					}

					string number;
					bool numberFound;

					numberFound = c.PhoneNumbers.TryGetValue(PhoneNumberKey.BusinessPhone, out number);
					if ((numberFound && number != crmContact.Phone) || (!numberFound && !string.IsNullOrEmpty(crmContact.Phone)))
					{
						c.PhoneNumbers[PhoneNumberKey.BusinessPhone] = crmContact.Phone == "" ? null : crmContact.Phone;
					}
					c.Update(ConflictResolutionMode.AlwaysOverwrite);
				}
				catch (Exception ex)
				{
					status = false;
					ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.UpdateContact  Error - idcontact [{0}]", crmContact.IdContact), ex));
				}
			}

            return status;
        }
        public static void DeleteContacts(List<CrmContact> ToBeDeleted, ExchangeService Service)
        {
			foreach (var contact in ToBeDeleted)
			{
				try
				{
					ItemId contactId = new ItemId(contact.ExternalSyncId);
					Contact c = Contact.Bind(Service, contactId);
					c.Delete(DeleteMode.HardDelete);
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new EWSException(String.Format("EwsUtility.DeleteContact [{0}] error ", contact.ExternalSyncId), ex));
				}
			}
        }
        #endregion

        public static string TryGetPhone(Contact Contact)
        {
            string phone = "";
            string business = "", home = "", mobile = "", primary = "";
            List<string> phones = new List<string>();

            bool phoneExists = Contact.PhoneNumbers.TryGetValue(PhoneNumberKey.BusinessPhone, out business) ||
            Contact.PhoneNumbers.TryGetValue(PhoneNumberKey.HomePhone, out home) ||
            Contact.PhoneNumbers.TryGetValue(PhoneNumberKey.MobilePhone, out mobile) ||
            Contact.PhoneNumbers.TryGetValue(PhoneNumberKey.PrimaryPhone, out primary);
            if (phoneExists)
            {
                phones.Add(business);
                phones.Add(home);
                phones.Add(mobile);
                phones.Add(primary);
                phone = phones.FirstOrDefault(P => !String.IsNullOrEmpty(P));
            }
            return phone;
        }
        public static string TryGetEmail(Contact Contact)
        {
            string email = "";

            EmailAddress email1 = new EmailAddress(), email2 = new EmailAddress(), email3 = new EmailAddress();
            List<EmailAddress> emails = new List<EmailAddress>();

            bool emailExists = Contact.EmailAddresses.TryGetValue(EmailAddressKey.EmailAddress1, out email1) ||
                               Contact.EmailAddresses.TryGetValue(EmailAddressKey.EmailAddress2, out email2) ||
                               Contact.EmailAddresses.TryGetValue(EmailAddressKey.EmailAddress3, out email3);

            if (emailExists)
            {
                emails.Add(email1);
                emails.Add(email2);
                emails.Add(email3);

                EmailAddress emailDefined = emails.FirstOrDefault(E => !String.IsNullOrEmpty(E.Address));
                if (emailDefined != null)
                    email = emailDefined.Address;
            }
            return email;
        }
        public static string TryGetName(Contact contact)
        {
            string name = "";
            
              try
              {
                  name = contact.CompleteName.FullName;
              }catch(Exception)
              {
                  name = !String.IsNullOrEmpty(contact.DisplayName)?contact.DisplayName:"";
              }
            
            return name;
        }
    }


}
