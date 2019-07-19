using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Exchange.WebServices.Data;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
    static class EwsUtility
    {

        //TODO: WE CAN USE THE COMMENTED CODE TO STORE LEAD, NAME etc... 
        //private static readonly PropertyDefinitionBase AppointementIdPropertyDefinition = new ExtendedPropertyDefinition(DefaultExtendedPropertySet.PublicStrings, "AppointmentID", MapiPropertyType.String);
        //public static PropertySet MyPropertySet = new PropertySet(BasePropertySet.FirstClassProperties, AppointementIdPropertyDefinition);

        //Setting the property for the appointment 
        /*public static void SetGuidForAppointement(Appointment Appointment)
        {
            try
            {
                Appointment.SetExtendedProperty((ExtendedPropertyDefinition)AppointementIdPropertyDefinition, Guid.NewGuid().ToString());
                Appointment.Update(ConflictResolutionMode.AlwaysOverwrite, SendInvitationsOrCancellationsMode.SendToNone);
            }
            catch (Exception ex)
            {
                // logging the exception
            }
        }

        //Getting the property for the appointment
        public static string GetGuidForAppointement(Appointment Appointment)
        {
            var result = "";
            try
            {
                Appointment.Load(MyPropertySet);
                foreach (var extendedProperty in Appointment.ExtendedProperties)
                {
                    if (extendedProperty.PropertyDefinition.Name == "AppointmentID")
                    {
                        result = extendedProperty.Value.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                // logging the exception
            }
            return result;
        } */

        #region Resave Existing Folder
        public static bool FindFolderByNameAndResaveInCRM (ExchangeService Service, string AuthenticationToken)
        {
            try
            {
                var view = new FolderView(1);
                view.Traversal = FolderTraversal.Deep;
                var filter = new SearchFilter.IsEqualTo(FolderSchema.DisplayName, "Xcelerate CRM");
                var results = Service.FindFolders(Base.SyncType==SyncType.Calendar? WellKnownFolderName.Calendar:WellKnownFolderName.Contacts, filter, view);
                if (results.TotalCount == 1) //found
                {
                    FolderId id = results.Folders.Single().Id;
                    string folderid = id.UniqueId;
                    return Base.SyncType==SyncType.Calendar ? 
                        AppUserController.CreateExchangeCalendar(folderid, AuthenticationToken) : 
                        AppUserController.SaveExchangeContactFolderData(folderid, AuthenticationToken);
                }
            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("EWStility.FindFolderByNameAndResaveInCRM  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                Console.WriteLine(String.Format("{0}|EWStility.FindFolderByNameAndResaveInCRM: ERROR {1} {2}", DateTime.Now, ex.Message, System.Environment.NewLine));
            }
            return false;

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
        public static void SaveSyncLastModifiedToken(ExchangeService Service, string AuthenticationToken, string SyncFolderId, DateTime? ProcessedTimeStamp, string SyncState = null )
        {
            //always save the last saved state so, that when you pass it for the next processing in ShouldSyncExchangeFolder 
            //you get items that were modified since...
            
            FolderId folderId = new FolderId(SyncFolderId);
            string sSyncState = SyncState;
            bool moreChangesAvailable = false;
            do
            {
                ChangeCollection<ItemChange> icc = Service.SyncFolderItems(folderId, PropertySet.IdOnly, null, 512,
                                                                          SyncFolderItemsScope.NormalItems, sSyncState);
                sSyncState = icc.SyncState;
                moreChangesAvailable= icc.MoreChangesAvailable;
            } while (moreChangesAvailable);
            
            AppUserController.SaveSyncLastModifiedToken(AuthenticationToken, ProcessedTimeStamp, sSyncState);
        }
        public static void SaveSentFolderSyncState(ExchangeService Service, 
            string AuthenticationToken, 
            FolderId folderId, 
            DateTime? ProcessedTimeStamp, 
            string SyncState = null)
        {
            //always save the last saved state so, that when you pass it for the next processing in ShouldSyncExchangeFolder 
            //you get items that were modified since...
            
            string sSyncState = SyncState;
            bool moreChangesAvailable = false;
            do
            {
                ChangeCollection<ItemChange> icc = Service.SyncFolderItems(folderId, PropertySet.IdOnly, null, 512,
                                                                          SyncFolderItemsScope.NormalItems, sSyncState);
                sSyncState = icc.SyncState;
                moreChangesAvailable = icc.MoreChangesAvailable;
            } while (moreChangesAvailable);

            AppUserController.SaveSyncLastModifiedToken(AuthenticationToken, ProcessedTimeStamp, sSyncState);
        }
        public static FolderId GetSentItemFolderId(ExchangeService Service, string AuthenticationToken)
        { 
            try
            {
                Folder sentItemsFolder = Folder.Bind(Service, WellKnownFolderName.SentItems);
                return sentItemsFolder.Id;
            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.GetSentItemFolderId  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                Console.WriteLine(String.Format("{0}|GetSentItemFolderId: ERROR {1} {2}", DateTime.Now, ex.Message, System.Environment.NewLine));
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
                Console.WriteLine(String.Format("{0}|GetFolderId: ERROR {1} {2}", DateTime.Now, ex.Message, System.Environment.NewLine));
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
        //ParseSentOutlookMailMessages
        
        public static bool ParseSentOutlookMailMessages(ExchangeService Service, FolderId folderId, AppUser appUser, out string logProcess)
        {
            logProcess = "";
            
            string syncState = !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken)
                                   ? appUser.ExchangeSyncLastModifiedToken
                                   : null;

            
            if (syncState==null)
            {
                //we will write the the state to DB and exit, do not sync sent previously messages
                return true;
            }
            List<EmailMessage> Sent = new List<EmailMessage>();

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
                        Sent.AddRange(itemsCreatedResponse.Where(R => R.Item is EmailMessage).Select(R => R.Item as EmailMessage).ToList());
                    }
					syncState = icc.SyncState;
					moreChangesAvailable = icc.MoreChangesAvailable;

                } while (moreChangesAvailable);

               
                #region Created Events
                if (Sent.Count > 0)
                {
                
                    logProcess += String.Format("{0}|ParseSentOutlookMailMessages: Sent from OUTLOOK [#{1}] {2}", DateTime.Now, Sent.Count, System.Environment.NewLine);
                    Console.WriteLine(String.Format("{0}|ParseSentOutlookMailMessages: Sent from OUTLOOK [#{1}] {2}", DateTime.Now, Sent.Count, System.Environment.NewLine));

                    foreach (EmailMessage msg in Sent)
                    {
                       try
                       {
                           EmailAddress from = msg.From;
                           EmailAddressCollection to = msg.ToRecipients;
                           string contacts = String.Join(",", to.Select(r => r.Address).ToArray());
                           string subject = msg.Subject;
                           string body = msg.Body.Text;
                           body = String.IsNullOrEmpty(subject) ? body : String.Format("<h6>{0}</h6>{1}", subject, body);
                           AppUserController.LogSentMessage(appUser, contacts, body);
                           logProcess += String.Format("{0}|SyncChangedOutlookAppointments: SUCCESS Parsing sent outlook message:[{1}] {2}", DateTime.Now, msg.From, System.Environment.NewLine);
                       } catch (Exception ex)
                       {
                           ExceptionLogger.LogException(
                               new EWSException(
                                   String.Format(
                                       "{0}|SyncChangedOutlookAppointments: ERROR Parsing sent outlook message for {1}",
                                       DateTime.Now, appUser.AuthenticationToken), ex));


                       }
                        
                    }
                }
                #endregion


                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.ParseSentOutlookMailMessages  Error - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));
                return false;
            }
            

        }
        #endregion
        #region Calendar Related

        public static bool CreateCalendarFolder(ExchangeService Service, string AuthenticationToken)
        {
            bool status = false;
            try
            {
                CalendarFolder folder = new CalendarFolder(Service) { DisplayName = "Xcelerate CRM" };

				folder.Save(WellKnownFolderName.Calendar);
                FolderId id = folder.Id;
                string calendarid = id.UniqueId;
                status = AppUserController.CreateExchangeCalendar(calendarid, AuthenticationToken);
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.CreateCalendarFolder  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                Console.WriteLine(String.Format("{0}|CreateCalendarFolder: ERROR {1} {2}", DateTime.Now, ex.Message, System.Environment.NewLine));
                if (ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(AuthenticationToken, ex.Message);
                    status = false;

                }
                else if (ex.Message.Contains("A folder with the specified name already exists."))
                {
                    //lets try to find the folder and save the id againg - we are in CreateCalendarFolder only because the folder was created but not saved in AppUser table
                    status = FindFolderByNameAndResaveInCRM(Service, AuthenticationToken);
                }
                
            }
            return status;

        }
        public static bool SyncChangedOutlookAppointments(ExchangeService Service, AppUser appUser, List<CalendarEvent> crmEvents, out string logProcess)
        {
            logProcess = "";
            string syncFolderId = appUser.ExchangeSyncIdCalendar;
            string syncState = !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken)
                                   ? appUser.ExchangeSyncLastModifiedToken
                                   : null;

            List<Appointment> Updated = new List<Appointment>();
            List<String> Deleted = new List<String>();
            List<Appointment> Created = new List<Appointment>();
            
            try
            {
                bool moreChangesAvailable = false;
                FolderId folderId = new FolderId(syncFolderId);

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

                #region Updated Events
                if (Updated.Count > 0)
                {
                    int count = Updated.Count;
                    logProcess += String.Format("{0}|SyncChangedOutlookAppointments:UPDATED in Outlook EVENTS [#{1}]{2}", DateTime.Now, count, System.Environment.NewLine);
                    Console.WriteLine(String.Format("{0}|SyncChangedOutlookAppointments: UPDATED in Outlook EVENTS [#{1}]{2}", DateTime.Now, count, System.Environment.NewLine));
                    foreach (Appointment apt in Updated)
                    {
                        CalendarEvent crmEvent =
                           crmEvents.FirstOrDefault(c => c.ExternalSyncId == apt.Id.UniqueId && c.IdEventStatus > 0);


                        if (crmEvent != null)
                        {
                            //update the crm event
                            bool status = CalendarEventController.UpdateEvent(appUser.IdAppUser, 
                                                                        appUser.AuthenticationToken, 
                                                                        crmEvent.IdCalendarEvent,
                                                                        apt.LastModifiedTime, 
                                                                        crmEvent.ExternalSyncId, 
                                                                        apt.Subject,
                                                                        apt.Body,
                                                                        apt.Sensitivity == Sensitivity.Normal ? 'N' : 'Y',
                                                                        apt.Start,
                                                                        apt.End, 
                                                                        apt.IsAllDayEvent ? 'Y' : 'N');
                            
                            logProcess += String.Format("{0}|SyncChangedOutlookAppointments: EVENT UPDATED in CRM ID:[{1}] {2}", DateTime.Now, crmEvent.IdCalendarEvent, System.Environment.NewLine);
                        }
                    }
                }

                #endregion
                #region Created Events
                if (Created.Count > 0)
                {
                    logProcess += String.Format("{0}|SyncChangedOutlookAppointments: CREATED IN OUTLOOK [#{1}] {2}", DateTime.Now, Created.Count, System.Environment.NewLine);
                    Console.WriteLine(String.Format("{0}|SyncChangedOutlookAppointments: CREATED IN OUTLOOK [#{1}] {2}", DateTime.Now, Created.Count, System.Environment.NewLine));
                    
                    foreach (Appointment apt in Created)
                    {
                        CalendarEvent crmEvent =
                           crmEvents.FirstOrDefault(c => c.ExternalSyncId == apt.Id.UniqueId);
                        if (crmEvent == null)
                        {


                            int id = CalendarEventController.AddEvent(appUser.IdAppUser,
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
                            logProcess += String.Format("{0}|SyncChangedOutlookAppointments: SUCCESS CREATING CRM EVENT ID:[{1}] {2}", DateTime.Now, id, System.Environment.NewLine);
                        }
                        
                    }
                }
                #endregion
                #region Deleted Events
                if (Deleted.Count > 0)
                {
                    logProcess += String.Format("{0}|SyncChangedOutlookAppointments: Start Sync CRM with {1} Events Deleted in Outlook {2}", DateTime.Now, Deleted.Count, System.Environment.NewLine);
                    Console.WriteLine(String.Format("{0}|SyncChangedOutlookAppointments: Start Sync CRM with {1} Events Deleted in Outlook {2}", DateTime.Now, Deleted.Count, System.Environment.NewLine));
                  
                    List<CalendarEvent> toBeDeletedInCrm =
                    crmEvents.Where(e => !String.IsNullOrEmpty(e.ExternalSyncId) && e.IdEventStatus > 0 && Deleted.Any(A => A == e.ExternalSyncId)).ToList();

                    if (toBeDeletedInCrm.Count > 0)
                    {
                        //we pass outlook events to SET DATEMODIFIED to outlook appointments's last updated time
                        CalendarEventController.DeleteEvents(toBeDeletedInCrm, appUser);
                        logProcess += String.Format("{0}|SyncChangedOutlookAppointments: Deleted outlook events removed from CRM [{1}]  {2}", DateTime.Now, String.Join("|", toBeDeletedInCrm.Select(C => C.IdCalendarEvent)), System.Environment.NewLine);
                        //Console.WriteLine(String.Format("{0}|SyncChangedOutlookAppointments: Deleted outlook events removed from CRM [{1}]  {2}", DateTime.Now, String.Join("|", toBeDeletedInCrm.Select(C => C.IdCalendarEvent)), System.Environment.NewLine));
                  
                    }
                }
                #endregion

                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.SyncChangedOutlookAppointments  Error - AuthenticationToken [ {0} ]", appUser.AuthenticationToken), ex));
                if(ex.Message.Contains("The folder to be synchronized could not be found"))
                {
                    //the folder was removed by user - the user goes in the failurelog..
                    AppUserController.LogFailedExchangeSync(appUser.AuthenticationToken, ex.Message);
                }else if (ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(appUser.AuthenticationToken, ex.Message);

                }

            }
            return false;

        }
        public static bool CreateCalendarAppointments(List<CalendarEvent> NewCrmEvents, ExchangeService Service, AppUser AppUser, out string Log)
        {
            FolderId folderId = new FolderId(AppUser.ExchangeSyncIdCalendar);

            Log = "";
            //if at least one item fails to create return false - this will prevent code from saving last time processed 
            bool status = true;
            int count = NewCrmEvents.Count;
            foreach (CalendarEvent crmEvent in NewCrmEvents)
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
                        count--;
                        //Log += String.Format("{0}|CreateCalendarAppointments: SUCCESS - EXTERNAL SYNC ID [{1}]{2}", DateTime.Now, item.Id.UniqueId, System.Environment.NewLine);
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    ExceptionLogger.LogException(new EWSException("EwsUtility.CreateCalendarAppointment error ", ex));
                    Log += String.Format("{0}|CreateCalendarAppointments: ERROR[{1}] IdCalendarEvent [{2}] {3}", DateTime.Now, ex.Message, crmEvent.IdCalendarEvent, System.Environment.NewLine);
                }

            }
            return status;

        }
        public static List<Appointment> GetCalendarItems(ExchangeService Service, string IdCalendar)
        {
            try
            {
                FolderId folderId = new FolderId(IdCalendar);
                ItemView iv = new ItemView(1000);
                PropertySet prpSet = new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text };
                FindItemsResults<Item> fiResults = null;
                List<Appointment> appointments = new List<Appointment>();
                do
                {
                    fiResults = Service.FindItems(folderId, iv);

                    foreach (Item itItem in fiResults.Items)
                    {
                        if (itItem is Appointment)
                        {
                            appointments.Add((Appointment)itItem);

                        }
                    }
                    //Service.LoadPropertiesForItems(lstAppointments, prpSet);
                    iv.Offset += fiResults.Items.Count;
                } while (fiResults.MoreAvailable);

                return appointments;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.GetCalendarItems  Error - IdCalendar [ {0} ]", IdCalendar), ex));
                return null;
            }


        }
        public static bool UpdateCalendarAppointments(List<CalendarEvent> CrmEvents, ExchangeService Service, AppUser AppUser, out String Log)
        {
            Log = "";
            bool status = true;
            foreach (CalendarEvent crmEvent in CrmEvents)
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
                    //we will not update CRM - No Need
                    Log += String.Format("{0}|UpdateCalendarAppointment: SUCCESS ID [{1}]{2}", DateTime.Now, crmEvent.IdCalendarEvent, System.Environment.NewLine);

                }
                catch (Exception ex)
                {
                    status = false;
                    ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.UpdateCalendarAppointment  Error - IdCalendarEvent [ {0} ]",crmEvent.IdCalendarEvent), ex));
                    Log += String.Format("{0}|UpdateCalendarAppointment: ERROR [{1}] ID [{2}]{3}", DateTime.Now, ex.Message , crmEvent.IdCalendarEvent, System.Environment.NewLine);
                }
            }
            return status;


        }
        public static void DeleteCalendarAppointments(List<CalendarEvent> DeletedCrmEvents, ExchangeService Service, AppUser AppUser,  out string Log)
        {
            Log = "";
            
            foreach (CalendarEvent crmEvent in DeletedCrmEvents)
            {
                try
                {
                    ItemId aptid = new ItemId(crmEvent.ExternalSyncId);
                    Appointment a = Appointment.Bind(Service, aptid);
                    a.Delete(DeleteMode.HardDelete);
                    CalendarEventController.UpdateEvent(AppUser.IdAppUser, AppUser.AuthenticationToken, crmEvent.IdCalendarEvent, DateTime.Now);
                    Log += String.Format("{0}|DeleteCalendarAppointments:SUCCESS ID [{1}] CRM ID [{2}] {3}", DateTime.Now, crmEvent.IdCalendarEvent,crmEvent.IdCalendarEvent ,  System.Environment.NewLine);
                }
                catch (Exception ex)
                {
                    
                    ExceptionLogger.LogException(new EWSException("EwsUtility.DeleteCalendarAppointments error ", ex));
                    Log += String.Format("{0}|DeleteCalendarAppointments:ERROR [{1}] ID [{2}]  {3}", DateTime.Now, ex.Message , crmEvent.IdCalendarEvent,System.Environment.NewLine);
                }

            }
            
        }
        #endregion
        #region Contact Related
        public static bool CreateFolderAndContact(ExchangeService Service, string FolderName)
        {
            try
            {
                //ContactsFolder folder = new ContactsFolder(Service) { DisplayName = FolderName };
                //folder.Save(WellKnownFolderName.Contacts);
                //FolderId id = folder.Id;

                Contact contact = new Contact(Service);
                contact.GivenName = "Irina";
                contact.MiddleName = "Alex";
                contact.Surname = "Khubelashvili";
                contact.Save(WellKnownFolderName.Contacts);
                Item item = Item.Bind(Service, contact.Id, new PropertySet(BasePropertySet.FirstClassProperties));
                string uniqueId = item.Id.UniqueId;
                return true;
            }catch(Exception ex)
            {
                return false;
            }

        }
        public static bool CreateContactFolder(ExchangeService Service, string AuthenticationToken)
        {
            bool status = false;
            try
            {
                ContactsFolder folder = new ContactsFolder(Service) { DisplayName = "Xcelerate CRM Contacts" };
               
                folder.Save(WellKnownFolderName.Contacts);
                FolderId id = folder.Id;
                string contactFolderId = id.UniqueId;
                status = AppUserController.SaveExchangeContactFolderData(contactFolderId, AuthenticationToken);
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.CreateContactFolder  Error - AuthenticationToken [ {0} ]", AuthenticationToken), ex));
                Console.WriteLine(String.Format("{0}|CreateContactFolder: ERROR {1} {2}", DateTime.Now, ex.Message, System.Environment.NewLine));
                status = false;
                if(ex.Message.Contains("The SMTP address has no mailbox associated with it."))
                {
                    AppUserController.LogFailedExchangeSync(AuthenticationToken, ex.Message);
                }
                else if (ex.Message.Contains("A folder with the specified name already exists."))
                {
                    //lets try to find the folder and save the id againg - we are in CreateCalendarFolder only because the folder was created but not saved in AppUser table
                    status = FindFolderByNameAndResaveInCRM(Service, AuthenticationToken);
                }
                
            }
            return status;

        }
        public static bool SyncChangedOutlookContacts (ExchangeService Service, AppUser appUser, List<CrmContact> crmContacts, out string logProcess)
        {
            logProcess = "";
            string syncFolderId = appUser.ExchangeSyncIdContactFolder;
            string syncState = !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken)
                                   ? appUser.ExchangeSyncLastModifiedToken
                                   : null;

            List<Contact> contactsUpdated = new List<Contact>();
            List<String> contactsDeleted = new List<String>();
            List<Contact> tempDeleted = new List<Contact>();
            List<Contact> contactsCreated = new List<Contact>();
            
            try
            {
                bool moreChangesAvailable = false;
                FolderId folderId = new FolderId(syncFolderId);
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
                    //List<Contact> lstContacts = icc.OfType<Contact>().Select(Item => Item as Contact).ToList();
                    if (icc.Any(I => I.ChangeType == ChangeType.Update))
                    {
                        ServiceResponseCollection<GetItemResponse> contactsUpdatedResponse =
                        Service.BindToItems(icc.Where(I => I.ChangeType == ChangeType.Update).Select(c => c.ItemId).AsEnumerable(), new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text });
                        contactsUpdated.AddRange(contactsUpdatedResponse.Select(R => R.Item as Contact).ToList());

                    }
                    if (icc.Any(I => I.ChangeType == ChangeType.Delete))
                    {
                       contactsDeleted.AddRange(icc.Where(I => I.ChangeType == ChangeType.Delete).Select(c =>  c.ItemId.ToString()).ToList());
                    }
                    if (icc.Any(I => I.ChangeType == ChangeType.Create))
                    {
                        ServiceResponseCollection<GetItemResponse> contactsCreatedResponse =
                        Service.BindToItems(icc.Where(I => I.ChangeType == ChangeType.Create).Select(c => c.ItemId).AsEnumerable(), new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text });
                        contactsCreated.AddRange(contactsCreatedResponse.Select(R => R.Item as Contact).ToList());
                    }
                    syncState = icc.SyncState;
                    moreChangesAvailable = icc.MoreChangesAvailable;

                } while (moreChangesAvailable);

                //NOW sync with CRM ..
                //ANY ERROR in the code will resolve in returning FALSE and will not contunue processing of application...
                #region Contact Updated
                if (contactsUpdated.Count > 0)
                {
                    int count = contactsUpdated.Count;
                    logProcess += String.Format("{0}|SyncChangedOutlookContacts: Contacts UPDATED in Outlook [#{1}] {2}", DateTime.Now, count, System.Environment.NewLine);
                    foreach (Contact outlookContact in contactsUpdated)
                    {
                        
                        CrmContact crmContact =
                            crmContacts.FirstOrDefault(c => c.ExternalSyncId == outlookContact.Id.UniqueId && c.Active);
                        if (crmContact != null)
                        {
                            string phone = EwsUtility.TryGetPhone(outlookContact);
                            string email = EwsUtility.TryGetEmail(outlookContact);
                            string name = EwsUtility.TryGetName(outlookContact);

                            bool status = ContactController.UpdateContact(appUser.AuthenticationToken,
                                                            crmContact.IdContact,
                                                            outlookContact.LastModifiedTime,  
                                                            Name:name,
                                                            Email:email,
                                                            Phone:phone);
                            count--;

                            logProcess += String.Format("{0}|SyncChangedOutlookContacts: UPDATE CONTACT [IdContact:{1}] in CRM{2}", DateTime.Now, crmContact.IdContact, System.Environment.NewLine);
                            Console.WriteLine(String.Format("{0}|SyncChangedOutlookContacts:  UPDATE CONTACT [IdContact:{1}], Remaining Contacts {2} ", DateTime.Now, crmContact.IdContact, count));
                        }
                    }

                }
#endregion
                #region contactCreated
                if (contactsCreated.Count > 0)
                {
                    //create in CRM
                    
                    
                    logProcess += String.Format("{0}|SyncChangedOutlookContacts: Contacts CREATED  in Outlook [#{1}] {2}", DateTime.Now, contactsCreated.Count, System.Environment.NewLine);
                    Console.WriteLine(String.Format("{0}|SyncChangedOutlookContacts:Contacts CREATED  in Outlook [#{1}] {2}", DateTime.Now, contactsCreated.Count, System.Environment.NewLine));
                    List<int> newids = ContactController.AddContacts(contactsCreated, appUser, crmContacts);
                    logProcess += String.Format("{0}|SyncChangedOutlookContacts: CREATED CONTACTS in CRM [{1}] {2}", DateTime.Now, String.Join("|", newids.ToArray()), System.Environment.NewLine);
                    Console.WriteLine(String.Format("{0}|SyncChangedOutlookContacts: CREATED CONTACTS in CRM [{1}] {2}", DateTime.Now, String.Join("|", newids.ToArray()), System.Environment.NewLine));

                }
                #endregion
                #region contactsDeleted
                if (contactsDeleted.Count > 0)
                {
                    logProcess += String.Format("{0}|SyncChangedOutlookContacts:Contacts DELETED in Outlook [#{1}] {2}", DateTime.Now, contactsDeleted.Count, System.Environment.NewLine);
                    Console.WriteLine(String.Format("{0}|SyncChangedOutlookContacts: Contacts DELETED in Outlook [#{1}] {2}", DateTime.Now, contactsDeleted.Count, System.Environment.NewLine));
                  
                    List<CrmContact> toBeDeletedInCrm =
                    crmContacts.Where(c => !String.IsNullOrEmpty(c.ExternalSyncId) && c.Active && contactsDeleted.Any(o => o == c.ExternalSyncId)).ToList();

                    if (toBeDeletedInCrm.Count > 0)
                    {
                        //we dont have datelastupdated on deleted items - so as an exception we will update to now..
                        ContactController.DeleteContacts(appUser.AuthenticationToken, toBeDeletedInCrm);
                        logProcess += String.Format("{0}|SyncChangedOutlookContacts: DELETED CONTACTS from CRM [{1}]  {2}", DateTime.Now, String.Join("|", toBeDeletedInCrm.Select(C => C.IdContact)), System.Environment.NewLine);
                        Console.WriteLine(String.Format("{0}|SyncChangedOutlookContacts: DELETED CONTACTS from CRM [{1}]  {2}", DateTime.Now, String.Join("|", toBeDeletedInCrm.Select(C => C.IdContact)), System.Environment.NewLine));
                  
                    }

                }
                #endregion

                return true;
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
            }
            return false;
        }
        
        public static bool CreateContacts(List<CrmContact> NewCrmContacts, ExchangeService Service, AppUser AppUser, out String Log)
        {
            FolderId folderId = new FolderId(AppUser.ExchangeSyncIdContactFolder);

            PropertySet propSet = new PropertySet(BasePropertySet.FirstClassProperties, FolderSchema.Permissions);
            Folder folder = Folder.Bind(Service, folderId, propSet);

            Log = "";
            bool status = true;
            foreach (CrmContact crmContact in NewCrmContacts)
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

                    bool success = ContactController.UpdateContactExternalSyncId(AppUser.AuthenticationToken, crmContact.IdContact, uniqueId);
                    Log += String.Format("{0}|CreateContacts:  CREATED CONTACT in OUTLOOK [SyncId:{1}] {2}", DateTime.Now, uniqueId, System.Environment.NewLine);

                }
                catch (Exception ex)
                {
                    status = false;
                    ExceptionLogger.LogException(new EWSException("EwsUtility.CreateContact error ", ex));
                    Log += String.Format("{0}|CreateContacts: ERROR Creating new outlook contact [ id {1}]{2}", DateTime.Now, crmContact.IdContact, System.Environment.NewLine);

                }


            }
            return status;

        }
        public static List<Contact> GetContacts(ExchangeService Service, string IdContactFolder)
        {
            try
            {
                ContactsFolder contactsfolder = GetXcelerateContactFolder(Service, IdContactFolder);


                int pageSize = 500;
                int offset = 0;
                List<Contact> result = new List<Contact>();
                ItemView view = new ItemView(pageSize, offset) { PropertySet = new PropertySet(BasePropertySet.FirstClassProperties), Traversal = ItemTraversal.Shallow };
                bool moreItems = true;
                while (moreItems)
                {
                    try
                    {
                        FindItemsResults<Item> contactItems = contactsfolder.FindItems(view);
                        moreItems = contactItems.MoreAvailable;
                        if (moreItems)
                            view.Offset += pageSize;

                        List<Contact> lstContacts = contactItems.OfType<Contact>().Select(Item => Item as Contact).ToList();
                        if (lstContacts.Count > 0)
                        {
                            PropertySet prpSet = new PropertySet(BasePropertySet.FirstClassProperties) { RequestedBodyType = BodyType.Text };
                            Service.LoadPropertiesForItems(lstContacts, prpSet);
                            result.AddRange(lstContacts);
                        }

                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.GetContacts  Error - IdContactFolder [{0}] Offset [{1}]", IdContactFolder, offset), ex));
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.GetContacts  Error - IdContactFolder [ {0} ]", IdContactFolder), ex));
                return null;
            }

        }
        public static bool UpdateContacts(List<CrmContact> CRMContacts, ExchangeService Service, AppUser AppUser, out String Log)
        {
            Log = "";
            bool status = true;
            foreach(CrmContact crmContact in CRMContacts)
            {
                try
                {
                    var contactId = new ItemId(crmContact.ExternalSyncId);
                    Contact c = Contact.Bind(Service, contactId);
                    c.DisplayName = crmContact.Name;
                    string[] nameParts = crmContact.Name.Split(' ');
                    switch(nameParts.Length)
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
                    Log += String.Format("{0}|UpdateContacts: SUCCESS Updating outlook contact -  ID[{1}]{2}", DateTime.Now, crmContact.IdContact, crmContact.ExternalSyncId, System.Environment.NewLine);
                    

                }catch(Exception ex)
                {
                    status = false;
                    ExceptionLogger.LogException(new EWSException(String.Format("Integration EWStility.UpdateContact  Error - idcontact [{0}]", crmContact.IdContact ), ex));
                    Log += String.Format("{0}|UpdateContacts: ERROR [{1}] Updating outlook contact -  ID[{2}]{3}", DateTime.Now, ex.Message, crmContact.IdContact, System.Environment.NewLine);
                }
            }
            return status;

        }
        public static void DeleteContacts(List<CrmContact> ToBeDeleted, ExchangeService Service, out String Log)
        {
            Log = "";
            foreach (CrmContact contact in ToBeDeleted)
            {
                try
                {
                    ItemId contactId = new ItemId(contact.ExternalSyncId);
                    Contact c = Contact.Bind(Service, contactId);
                    c.Delete(DeleteMode.HardDelete);

                    Log += String.Format("{0}|DeleteContacts: DELETED CONTACT from OUTLOOK [sync id {1}]{2}", DateTime.Now, contact.ExternalSyncId, System.Environment.NewLine);
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new EWSException(String.Format("EwsUtility.DeleteContact [{0}] error ", contact.ExternalSyncId), ex));
                    Log += String.Format("{0}|DeleteContacts: ERROR [{1}] ID[{2}]{3}", DateTime.Now, ex.Message, contact.IdContact, System.Environment.NewLine);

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
              }catch(Exception ex)
              {
                  name = !String.IsNullOrEmpty(contact.DisplayName)?contact.DisplayName:"";
              }
            
            return name;
        }
    }


}
