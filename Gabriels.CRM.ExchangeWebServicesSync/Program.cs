using Autofac;
using Gabriels.CRM.BusinessLayer.EWS;
using Gabriels.CRM.BusinessLayer.Entities.EWS;
using Gabriels.CRM.ModuleContainer;
using Microsoft.Exchange.WebServices.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;


namespace Gabriels.CRM.ExchangeWebServicesSync
{
	internal class Program
	{
		//private static string LastSyncTimeStamp = null;

		#region Test Parameters - Utility Scheduled Run
		//SyncType:10 Token:"DFD85F21-8775-4A0A-90C4-9A9980459B6D"
		//ConnectionString:"Data Source=172.20.0.21;Initial Catalog=CRM;User Id=crm;Password=gabrielsmib;"  SyncType:20 Token:"BE675FC4-6488-4644-9E7C-05E5640795BA"
		#endregion
		#region To Encrypt password use 
		//Encrypt:[PasswordToEncrypt]
		#endregion
		#region Clear Items from Exchange Folder

		//ClearExchangeFolder:"Y"  SyncType:20 Token:"BE675FC4-6488-4644-9E7C-05E5640795BA"
		//ClearAndDeleteExchangeFolder:"Y"  SyncType:20 Token:"BE675FC4-6488-4644-9E7C-05E5640795BA"
		//to delete exchange folder use only synctype 10 and 20
		#endregion
		#region Rename exchage folder
		// RenameExchangeFolders:"Y" SyncType:(10 or 20) IsExchangeServerSync:(true or false)

		#endregion

				
		[STAThread]
		private static int Main(string[] Args)
        {
			return MainAsync(Args).GetAwaiter().GetResult();
		}
		private static async Task<int> MainAsync(string[] Args)
		{

			try
			{
				
				log4net.GlobalContext.Properties["LogPath"] = AppDomain.CurrentDomain.BaseDirectory;
				log4net.Config.XmlConfigurator.Configure();

				#region Command line args

				string token = null;
				DateTime ProcessedTimeStamp = AppUserController.GetServerCurrentDate();

				bool ClearExchangeFolder = false;
				bool ClearAndDeleteExchangeFolder = false;
				bool RenameExchangeFolders = false;

				foreach (string arg in Args)
				{
					//IMPORTANT: do not lower the original string; use Encrypt 

					if (arg.StartsWith("Encrypt:"))
					{
						string[] temp = arg.Replace("Encrypt:", "").Split(',');
						foreach (string s in temp)
						{
							Console.WriteLine(s + "-->" + Encrypt.EncryptString(s));
						}

						Console.ReadKey();
						return 0;
					}
					if (arg.ToLower().StartsWith("clearexchangefolder:"))
					{
						ClearExchangeFolder = (arg.ToLower().Replace("clearexchangefolder:", "") == "y") ? true : false;
					}
					if (arg.ToLower().StartsWith("clearanddeleteexchangefolder:"))
					{
						ClearAndDeleteExchangeFolder = (arg.ToLower().Replace("clearanddeleteexchangefolder:", "") == "y") ? true : false;
					}
					if (arg.ToLower().StartsWith("renameexchangefolders:"))
					{
						RenameExchangeFolders = (arg.ToLower().Replace("renameexchangefolders:", "") == "y") ? true : false;
					}
					else if (arg.StartsWith("Token:"))
					{
						//IMPORTANT: do not lower the original string; use Encrypt 
						token = arg.Replace("Token:", "");
					}
					else if (arg.ToLower().StartsWith("synctype:"))
					{
						int syncType = Convert.ToInt32(arg.ToLower().Replace("synctype:", ""));
						Base.SyncType = (SyncType)syncType;
					}
					else if (arg.ToLower().StartsWith("isexchangeserversync:"))
					{
						Base.IsExchangeServerSync = Convert.ToBoolean(arg.ToLower().Replace("isexchangeserversync:", ""));
					}
					else if (arg.ToLower().StartsWith("initsyncstateonly:"))
					{
						Base.InitializeSyncStateOnly = Convert.ToBoolean(arg.ToLower().Replace("initsyncstateonly:", ""));
					}
				}
				#endregion

				CredentialElementCollection credentials = LoadCredentials();

				if (credentials != null && credentials.Count > 0)
				{
					Service.Credentials = credentials;

					AppUser appUser = AppUserController.GetSyncAppUser(token);
					if (appUser == null)
					{
						throw new Exception("Main:GetSyncAppUser");
					}

					Base.IdWebsite = appUser.IdWebsite;
					Base.AccountHierarchy = appUser.AccountHierarchy;
					Base.IdAppUser = appUser.IdAppUser;
					Base.IdAgent = appUser.IdAgent;
					Base.IdAppUserContext = appUser.IdAppUserContext;
					Base.AuthenticationToken = token;

					// run initial sync only for users with no syncstate saved - except contacts, all other can be scheduled to 
					// run more often ..

					Base.InitializeSyncStateOnly = Base.InitializeSyncStateOnly
						&& String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken);
						

					if (ClearExchangeFolder)
					{
						return (int)(await EmptyExchangeFolder(appUser, false));
					}
					if (ClearAndDeleteExchangeFolder)
					{
						return (int)(await EmptyExchangeFolder(appUser, true));
					}
					if (RenameExchangeFolders)
					{
						return (int)RenameUserFolders();
					}

					Container.Initialize(new List<Module> { new ExchangeWebServicesSyncModule() });
										
					switch (Base.SyncType)
					{
						case SyncType.Calendar:
							{
								var newSyncCalendarUser = AppUserController.GetCreateCalendarUser(token);
								if (newSyncCalendarUser != null)
								{
									// we need to create/return the ref to the user calendar
									string calendarId = await CreateXcelerateCalendar(newSyncCalendarUser);

									if(string.IsNullOrEmpty(calendarId))
									{
										return (int)ProcessCode.CreateUserCalendarFolderError;
									}

									appUser.ExchangeSyncIdCalendar = calendarId;

								}
								return (int)(await CalendarProcessSyncAppUsers(ProcessedTimeStamp, appUser));
								
							}
						case SyncType.Contacts:
							{
								var newSyncContactUser = AppUserController.GetCreateExchangeContactFolderUser(token);
								if (newSyncContactUser != null)
								{
									// we need to create/return the ref to the user contacts folder
									var folderId = await CreateXcelerateContactFolder(newSyncContactUser);
									if (string.IsNullOrEmpty(folderId))
									{
										return (int)ProcessCode.CreateUserContactFolderError;
									}
									appUser.ExchangeSyncIdContactFolder = folderId;
								}
								// for contacts we will create or obtain the folder reference to initialize the syncronization
								// we need to sync the entire folder first time - since "beg." of folder..
								if (Base.InitializeSyncStateOnly)
								{
									return (int)ProcessCode.Success;
								}									
								return (int)(await ContactsProcessSyncAppUsers(ProcessedTimeStamp, appUser));
								
							}
						case SyncType.SentMailMessages:
							{
								return (int)(await OutlookMailProcessSyncAppUsers(ProcessedTimeStamp, appUser, WellKnownFolderName.SentItems));
							}
						case SyncType.InboxMailMessages:
							{
								return (int)(await OutlookMailProcessSyncAppUsers(ProcessedTimeStamp, appUser, WellKnownFolderName.Inbox));
							}
						default:
							return (int)ProcessCode.SyncTypeNotSupportedError;


					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException("Exception occured while processing main thread ", ex));
				return (int)ProcessCode.UnhandledError;
			}

			return (int)ProcessCode.Success;
		}

		private static CredentialElementCollection LoadCredentials()
		{
			CredentialElementCollection credentials = null;
			var section = ConfigurationManager.GetSection("credentialSection");
			if (section != null)
			{
				CredentialSection credentialSection = section as CredentialSection;
				if (credentialSection != null)
				{
					credentials = credentialSection.Credentials;
				}
			}
			return credentials;
		}

		static async Task<ProcessCode> OutlookMailProcessSyncAppUsers(DateTime ProcessedTimeStamp, AppUser appUser, WellKnownFolderName folderName)
		{
					
			try
			{
				ExchangeService service = await Service.ConnectToService(appUser, null); // new TraceListener());
				if (service == null) return ProcessCode.CredentialsNotFound;

				FolderId folderId = EwsUtility.GetWellKnownFolderIdByName(service, appUser.AuthenticationToken, folderName);
				if (folderId == null)
				{
					return ProcessCode.GetWellKnownFolderIdByName;
				}

				if (Base.InitializeSyncStateOnly)
				{
					EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, folderId, ProcessedTimeStamp);
					return ProcessCode.Success;

				}

				string syncState = !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken)
								  ? appUser.ExchangeSyncLastModifiedToken
								  : null;

				bool status = syncState == null || EwsUtility.ParseOutlookMailMessages(service, folderId, appUser, folderName, syncState);
				
				if (status)
				{
					EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, folderId, ProcessedTimeStamp, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("OutlookMailProcessSyncAppUsers  try/catch exception for IdAppUser {0}", appUser.IdAppUser), ex));
				return ProcessCode.UnhandledError;
			}

			return ProcessCode.Success;

		}

		static async Task<string> CreateXcelerateCalendar(AppUser user)
		{

			try
			{
				//TODO: if you need to trace the requests and responses make sure to use new TraceListener, null will not trace any requests/responses to EWS

				ExchangeService service = await Service.ConnectToService(user, null);// new TraceListener());
				if (service == null)
				{
					ExceptionLogger.LogException(new EWSException(String.Format("Integration CalendarEventController.CreateXcelerateCalendar  ConnectToService Error for IdAppUser {0}", user.IdAppUser)));
					return null;
				}

				return EwsUtility.CreateCalendarFolder(service, user.AuthenticationToken, user.ExchangeAutoSyncEnabled);

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("Integration CalendarEventController.CreateXcelerateCalendar  Error for IdAppUser {0}", user.IdAppUser), ex));
				return null;
			}			
		}
		static async Task<string> CreateXcelerateContactFolder(AppUser user)
		{
			try
			{
				//TODO: if you need to trace the requests and responses make sure to use new TraceListener, null will not trace any requests/responses to EWS
				ExchangeService service = await Service.ConnectToService(user, null);// new TraceListener());
				if (service == null)
				{
					ExceptionLogger.LogException(new EWSException(String.Format("CreateXcelerateContactFolder  ConnectToService Error for IdAppUser {0}", user.IdAppUser)));
					return null;
				}

				return EwsUtility.CreateContactFolder(service, user.AuthenticationToken, user.ExchangeAutoSyncEnabled);				

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("CreateXcelerateContactFolder  Error for IdAppUser {0}", user.IdAppUser), ex));
				return null;
			}
		}

		static async Task<ProcessCode> CalendarProcessSyncAppUsers(DateTime ProcessedTimeStamp, AppUser appUser)
		{
			//if (String.IsNullOrEmpty(AuthenticationToken))
			//{
			//	return ProcessCode.UnhandledError;
			//}
			//AppUser appUser = AppUserController.GetSyncAppUser(AuthenticationToken);

			//if (appUser == null)
			//{
			//	return ProcessCode.UnhandledError;
			//}

			try
			{
				ExchangeService service = await Service.ConnectToService(appUser, null);// new TraceListener());

				if (service == null) return ProcessCode.CredentialsNotFound;

				FolderId folderId = new FolderId(appUser.ExchangeSyncIdCalendar);

				if (Base.InitializeSyncStateOnly)
				{
					EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, folderId, ProcessedTimeStamp);
					return ProcessCode.Success;
				}

				string syncState = !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken)
									   ? appUser.ExchangeSyncLastModifiedToken
									   : null;
				List<CalendarEvent> crmEvents = CalendarEventController.GetEvents(appUser.AuthenticationToken);

				if (crmEvents == null)
				{
					return ProcessCode.GetEventsError;

				}				

				bool syncStatus = EwsUtility.SyncChangedOutlookAppointments(service, appUser, folderId, crmEvents, syncState);
				if (!syncStatus)
				{
					return ProcessCode.SyncOutlookEventsError;
				}
				bool statusCreateOrUpdate = true;
				var s = new DateTime();

				if (appUser.ShouldSyncXceleratetoExchange)
				{
					bool validDate = false;

					//IMPORTANT - when saving LastSyncTimeStamp at the end of processing
					//make sure the Created in CRM && Updated in CRM Events Sync with no errors in Exchange
					//otherwise do not save...

					if (appUser.LastSyncTimeStamp != "")
					{
						validDate = DateTime.TryParse(appUser.LastSyncTimeStamp, out s);
					}

					#region New CRM Events

					//1. lets see the group of crm events that have no syncid and (not deleted as well)
					//   this group of crm events are to be created in outlook

					List<CalendarEvent> newCrmEvents =
						crmEvents.Where(E => String.IsNullOrEmpty(E.ExternalSyncId) && E.IdEventStatus > 0).ToList();
					if (validDate)
					{
						//events created since last time process ran (or from the beg. of time)
						newCrmEvents = newCrmEvents.Where(c => DateTime.Compare(c.DateModified, s) > 0).ToList();
					}
					if (newCrmEvents.Count > 0)
					{
						statusCreateOrUpdate = EwsUtility.CreateCalendarAppointments(newCrmEvents, service, appUser);
					}


					#endregion

					#region Deleted From CRM Events

					//2. check the events that were deleted from crm
					List<CalendarEvent> deletedInCrmEvents =
						crmEvents.Where(E => !String.IsNullOrEmpty(E.ExternalSyncId) && E.IdEventStatus < 0).ToList();

					if (validDate)
					{
						deletedInCrmEvents = deletedInCrmEvents.Where(c => DateTime.Compare(c.DateModified, s) > 0).ToList();
					}
					if (deletedInCrmEvents.Count > 0)
					{
						EwsUtility.DeleteCalendarAppointments(deletedInCrmEvents, service, appUser);
					}

					#endregion

					#region Updated  Events

					List<CalendarEvent> eventsToSync =
						crmEvents.Where(e => !String.IsNullOrEmpty(e.ExternalSyncId) &&
												e.IdEventStatus > 0).ToList();

					if (validDate)
					{
						eventsToSync = eventsToSync.Where(c => DateTime.Compare(c.DateModified, s) > 0).ToList();
					}
					if (eventsToSync.Count > 0)
					{
						statusCreateOrUpdate = EwsUtility.UpdateCalendarAppointments(eventsToSync, service, appUser);
					}

					#endregion
				}
				//if (statusCreateOrUpdate)
				//{
				
				EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, folderId, ProcessedTimeStamp, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				//}else
				//{
				//    EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, appUser.ExchangeSyncIdCalendar, null, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				//}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("Progam CalendarProcessSyncAppUsers  try/catch exception for IdAppUser {0}", appUser.IdAppUser), ex));
				return ProcessCode.UnhandledError;
			}

			return ProcessCode.Success;
		}
		static async Task<ProcessCode> ContactsProcessSyncAppUsers(DateTime ProcessedTimeStamp, AppUser appUser)
		{
			try
			{
				var ewsContactsBL = Container.Resolve<IEWSContactsBL>();
				
				DateTime startDateModified;
				appUser.ShouldSyncXceleratetoExchange = false;
				if (DateTime.TryParse(appUser.LastSyncTimeStamp, out startDateModified))
				{
					appUser.ShouldSyncXceleratetoExchange = await ewsContactsBL.ShouldSyncXcelerateToExchange(startDateModified, DateTime.Now);
				}
				

				ExchangeService service = await Service.ConnectToService(appUser, null);// new TraceListener());
				if (service == null) return ProcessCode.CredentialsNotFound;

				var crmContacts = await ewsContactsBL.GetCrmContactsAsync((int)Base.SyncProviderType);

				if (crmContacts == null)
				{
					return ProcessCode.GetContactsError;
				}

				FolderId folderId = new FolderId(appUser.ExchangeSyncIdContactFolder);
								
				string syncState = !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken)
								  ? appUser.ExchangeSyncLastModifiedToken
								  : null;

				bool syncSucess = EwsUtility.SyncChangedOutlookContacts(service, appUser, folderId, crmContacts.ToList(), syncState);

				if (!syncSucess)
				{
					return ProcessCode.SyncOutlookContactsError;

				}
				bool statusCreateOrUpdate = true;
				// User that has  modified contacts ever since running sync process or never ran sync process before 
				if (appUser.ShouldSyncXceleratetoExchange || String.IsNullOrEmpty(appUser.ExchangeSyncIdContactFolder))
				{
					var s = new DateTime();
					bool validDate = false;
					if (appUser.LastSyncTimeStamp != "")
					{
						validDate = DateTime.TryParse(appUser.LastSyncTimeStamp, out s);
					}
					#region New CRM Contacts
					//1. lets see the contacts that are active and were not synced - these are new contacts

					List<CrmContact> newCrmContacts = crmContacts.Where(E => String.IsNullOrEmpty(E.ExternalSyncId) && E.Active).ToList();
					if (validDate)
					{
						newCrmContacts = newCrmContacts.Where(c => DateTime.Compare(c.DateModified, s) > 0).ToList();
					}
					if (newCrmContacts.Count > 0)
					{
						statusCreateOrUpdate = await EwsUtility.CreateContacts(newCrmContacts, service, appUser);
					}

					#endregion

					#region Deleted From CRM Contacts
					//2. check synced contacts that were deleted from crm 
					List<CrmContact> deletedInCrmContacts =
						crmContacts.Where(E => !String.IsNullOrEmpty(E.ExternalSyncId) && !E.Active).ToList();

					if (validDate)
					{
						deletedInCrmContacts = deletedInCrmContacts.Where(c => DateTime.Compare(c.DateModified, s) > 0).ToList();
					}

					if (deletedInCrmContacts.Count > 0)
					{
						EwsUtility.DeleteContacts(deletedInCrmContacts, service);
					}
					#endregion

					#region Updated Contacts Since Last Sync Process

					List<CrmContact> contactsToSync = crmContacts.Where(e => !String.IsNullOrEmpty(e.ExternalSyncId) && e.Active).ToList();

					if (validDate)
					{
						contactsToSync = contactsToSync.Where(c => DateTime.Compare(c.DateModified, s) > 0).ToList();
					}

					if (contactsToSync.Count > 0)
					{
						statusCreateOrUpdate = EwsUtility.UpdateContacts(contactsToSync, service, appUser);
					}
					#endregion
				}

				//if (statusCreateOrUpdate)
				//{
				
					EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, folderId, ProcessedTimeStamp, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				//}
				//else
				//{
				//	EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, appUser.ExchangeSyncIdContactFolder, null, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				//}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("Progam ContactsProcessSyncAppUsers try/catch Exception for  IdAppUser {0}", appUser.IdAppUser), ex));
				return ProcessCode.UnhandledError;
			}


			return ProcessCode.Success;
		}
		static async Task<ProcessCode> EmptyExchangeFolder(AppUser appUser, bool deleteExchangeFolder = false)
		{
			bool status = false;

			try
			{
				ExchangeService service = await Service.ConnectToService(appUser, null);// new TraceListener());
				if (service == null) return ProcessCode.CredentialsNotFound;

				EwsUtility.EmptyFolder(service, appUser);
				if (deleteExchangeFolder)
				{
					EwsUtility.DeleteFolder(service, appUser);
				}
				status = AppUserController.ResetExchangeSync(appUser.AuthenticationToken, (int)Base.SyncType, deleteExchangeFolder);

				string success = String.Format("{0}|EmptyExchangeFolder User [{1}] SUCCESS; {2} RESETING USER EXCHANGE DATA {3}", DateTime.Now,
					appUser.AuthenticationToken, (status ? "SUCCESS" : "ERROR"), System.Environment.NewLine);
			}
			catch (Exception ex)
			{
				string msg = String.Format("{0}|EmptyExchangeFolder User [{1}] ERROR [{2}]{3}", DateTime.Now,
											appUser.AuthenticationToken, ex.Message, System.Environment.NewLine);
			}



			return ProcessCode.Success;
		}
		private static ProcessCode RenameUserFolders()
		{
			List<AppUser> users = AppUserController.GetRenameExchangeFolderAppUsers();
			if (users.Count == 0) return ProcessCode.UnhandledError;

			Parallel.ForEach(users, async user =>
			{
				AppUser appUser = AppUserController.GetSyncAppUser(user.AuthenticationToken);
				try
				{
					if (appUser == null)
					{
						throw new Exception("RenameUserFolders:GetSyncAppUser");
					}

					ExchangeService service = await Service.ConnectToService(appUser, null);

					if (service == null)
					{
						throw new Exception("RenameUserFolders:ConnectToService");
					}
					
					EwsUtility.RenameFolder(service, appUser);

					// log user details for successful rename - update usp_Utility_GetRenameExchangeFolderAppUsers not to return those who we successfully renamed? 

				}
				catch (Exception ex)
				{
					AppUserController.LogFailedExchangeSync(appUser.AuthenticationToken, ex.Message);
				}
			});
			
			return ProcessCode.Success;
		}
	}
}



