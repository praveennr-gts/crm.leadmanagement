using Microsoft.Exchange.WebServices.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;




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

		[STAThread]
		private static int Main(string[] Args)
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
				}
				#endregion


				Program p = new Program();
				CredentialElementCollection credentials = p.LoadCredentials();

				if (credentials != null && credentials.Count > 0)
				{
					Service.Credentials = credentials;

					if (ClearExchangeFolder)
					{
						return (int)EmptyExchangeFolder(token, false);
					}
					if (ClearAndDeleteExchangeFolder)
					{

						return (int)EmptyExchangeFolder(token, true);
					}

					switch (Base.SyncType)
					{
						case SyncType.Calendar:
							{
								if (CreateXcelerateCalendar(token) == ProcessCode.Success)
									return (int)CalendarProcessSyncAppUsers(ProcessedTimeStamp, token);
								else
									return (int)ProcessCode.CreateUserCalendarFolderError;
							}
						case SyncType.Contacts:
							{
								if (CreateXcelerateContactFolder(token) == ProcessCode.Success)
									return (int)ContactsProcessSyncAppUsers(ProcessedTimeStamp, token);
								else
									return (int)ProcessCode.CreateUserContactFolderError;
							}
						case SyncType.SentMailMessages:
							{
								return (int)SentMailProcessSyncAppUsers(ProcessedTimeStamp, token);
							}
						default:
							return (int)ProcessCode.SyncTypeNotSupportedError;


					}


					/* if (Base.SyncType == SyncType.Calendar)
					 {
						 if (CreateXcelerateCalendar(token) == ProcessCode.Success)
							 return (int)CalendarProcessSyncAppUsers(ProcessedTimeStamp, token);
						 else
							 return (int) ProcessCode.CreateUserCalendarFolderError;
					 }
					 else if (Base.SyncType == SyncType.Contacts)
					 {
						 if(CreateXcelerateContactFolder(token)==ProcessCode.Success)
							 return (int)ContactsProcessSyncAppUsers(ProcessedTimeStamp, token);
						 else
							 return (int)ProcessCode.CreateUserContactFolderError;

					 }*/
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException("Exception occured while processing main thread ", ex));
				return (int)ProcessCode.UnhandledError;
			}

			return (int)ProcessCode.Success;
		}

		private CredentialElementCollection LoadCredentials()
		{
			CredentialElementCollection credentials = null;
			var section = ConfigurationManager.GetSection("credentialSection");
			if (section != null)
			{
				CredentialSection credentialSection = section as CredentialSection;
				if (credentialSection != null)
				{
					credentials = credentialSection.Credentials;
					/*foreach(CredentialElement c in credentials )
                    {
                        Console.WriteLine("Loaded Credentials for " + c.Key);
                    }*/
				}
			}
			return credentials;
		}

		static ProcessCode SentMailProcessSyncAppUsers(DateTime ProcessedTimeStamp, string AuthenticationToken)
		{

			if (String.IsNullOrEmpty(AuthenticationToken))
			{
				return ProcessCode.UnhandledError;
			}
			AppUser appUser = AppUserController.GetSyncAppUser(AuthenticationToken);
			if (appUser == null)
			{
				return ProcessCode.UnhandledError;
			}

			//AppUser appUser = AppUserController.GetTestAppUser();
			Console.WriteLine(String.Format("{0}|SentMailProcessSyncAppUsers:Start Parsing Process for User [{1}]",
											DateTime.Now, appUser.AuthenticationToken));
			string logProcess = "";
			try
			{
				ExchangeService service = Service.ConnectToService(appUser, null);// new TraceListener());
				if (service == null) return ProcessCode.CredentialsNotFound;

				FolderId folderId = EwsUtility.GetSentItemFolderId(service, appUser.AuthenticationToken);
				if (folderId == null)
				{
					return ProcessCode.GetSentItemFolderIdError;
				}
				bool status = EwsUtility.ParseSentOutlookMailMessages(service, folderId, appUser, out logProcess);
				if (status)
				{
					EwsUtility.SaveSentFolderSyncState(service, appUser.AuthenticationToken, folderId, ProcessedTimeStamp, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("SentMailProcessSyncAppUsers  try/catch exception for IdAppUser {0}", appUser.IdAppUser), ex));
				return ProcessCode.UnhandledError;
			}

			return ProcessCode.Success;

		}

		static ProcessCode CreateXcelerateCalendar(string AuthenticationToken)
		{
			if (String.IsNullOrEmpty(AuthenticationToken))
			{
				return ProcessCode.UnhandledError;
			}

			AppUser user = AppUserController.GetCreateCalendarUser(AuthenticationToken);
			if (user != null)
			{
				try
				{
					//TODO: if you need to trace the requests and responses make sure to use new TraceListener, null will not trace any requests/responses to EWS

					ExchangeService service = Service.ConnectToService(user, null);// new TraceListener());
					if (service == null) return ProcessCode.CredentialsNotFound;

					bool status = EwsUtility.CreateCalendarFolder(service, user.AuthenticationToken);
					return status ? ProcessCode.Success : ProcessCode.CreateUserCalendarFolderError;

				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new EWSException(String.Format("Integration CalendarEventController.CreateXcelerateCalendar  Error for IdAppUser {0}", user.IdAppUser), ex));
					return ProcessCode.CreateUserCalendarFolderError;
				}

			}

			return ProcessCode.Success;
		}
		static ProcessCode CreateXcelerateContactFolder(string AuthenticationToken)
		{
			if (String.IsNullOrEmpty(AuthenticationToken))
			{
				return ProcessCode.CreateUserContactFolderError;
			}
			AppUser user = AppUserController.GetCreateExchangeContactFolderUser(AuthenticationToken);
			if (user != null)
			{
				try
				{
					//TODO: if you need to trace the requests and responses make sure to use new TraceListener, null will not trace any requests/responses to EWS
					ExchangeService service = Service.ConnectToService(user, null);// new TraceListener());
					if (service == null) return ProcessCode.CredentialsNotFound;

					bool status = EwsUtility.CreateContactFolder(service, user.AuthenticationToken);
					return status ? ProcessCode.Success : ProcessCode.CreateUserContactFolderError;

				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new EWSException(String.Format("CreateXcelerateContactFolder  Error for IdAppUser {0}", user.IdAppUser), ex));
					return ProcessCode.CreateUserContactFolderError;
				}

			}
			return ProcessCode.Success;
		}

		static ProcessCode CalendarProcessSyncAppUsers(DateTime ProcessedTimeStamp, string AuthenticationToken)
		{
			if (String.IsNullOrEmpty(AuthenticationToken))
			{
				return ProcessCode.UnhandledError;
			}
			AppUser appUser = AppUserController.GetSyncAppUser(AuthenticationToken);

			if (appUser == null)
			{
				return ProcessCode.UnhandledError;
			}

			Console.WriteLine(String.Format("{0}|CalendarProcessSyncAppUsers:Start Sync Process for User [{1}]", DateTime.Now, appUser.AuthenticationToken));
			string logProcess = "";
			try
			{
				ExchangeService service = Service.ConnectToService(appUser, null);// new TraceListener());

				if (service == null) return ProcessCode.CredentialsNotFound;

				List<CalendarEvent> crmEvents = CalendarEventController.GetEvents(appUser.AuthenticationToken);

				if (crmEvents == null)
				{
					Console.WriteLine(String.Format("Error loading  crm events for {0} user. User will not sync. ", appUser.AuthenticationToken));
					return ProcessCode.GetEventsError;

				}
				Console.WriteLine(String.Format("{0}|CalendarProcessSyncAppUsers:Loaded {0} crm events for {1} user", crmEvents.Count, appUser.AuthenticationToken));
				bool syncStatus = EwsUtility.SyncChangedOutlookAppointments(service, appUser, crmEvents, out logProcess);
				if (!syncStatus)
				{
					return ProcessCode.SyncOutlookEventsError;
				}
				bool statusCreateOrUpdate = true;
				var s = new DateTime();

				if (appUser.ShouldSyncXceleratetoExchange || String.IsNullOrEmpty(appUser.ExchangeSyncIdCalendar))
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
						logProcess += String.Format("{0}|CalendarProcessSyncAppUsers:Start Creating New CRM Events In Outlook [{1}]  {2}", DateTime.Now, newCrmEvents.Count, System.Environment.NewLine);
						Console.WriteLine(String.Format("{0}|CalendarProcessSyncAppUsers:Start Creating New CRM Events In Outlook [{1}]  {2}", DateTime.Now, newCrmEvents.Count, System.Environment.NewLine));
						string logcreate = "";
						statusCreateOrUpdate = EwsUtility.CreateCalendarAppointments(newCrmEvents, service, appUser, out logcreate);
						if (!String.IsNullOrEmpty(logcreate))
						{
							logProcess += logcreate;
						}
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
						logProcess += String.Format("{0}|CalendarProcessSyncAppUsers:Start Deleting From Outlook  {1}", DateTime.Now, System.Environment.NewLine);
						Console.WriteLine(String.Format("{0}|CalendarProcessSyncAppUsers:Start Deleting From Outlook   {1}", DateTime.Now, System.Environment.NewLine));
						string logDelete = "";

						EwsUtility.DeleteCalendarAppointments(deletedInCrmEvents, service, appUser, out logDelete);
						if (!String.IsNullOrEmpty(logDelete))
						{
							logProcess += logDelete;
						}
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
						logProcess += String.Format("{0}|CalendarProcessSyncAppUsers:Start Updating CRM Events in Outlook{1}", DateTime.Now, System.Environment.NewLine);
						Console.WriteLine(String.Format("{0}|CalendarProcessSyncAppUsers:Start Updating CRM Events in Outlook{1}", DateTime.Now, System.Environment.NewLine));
						string logUpdate = "";
						statusCreateOrUpdate = EwsUtility.UpdateCalendarAppointments(eventsToSync, service, appUser, out logUpdate);
						if (!String.IsNullOrEmpty(logUpdate))
						{
							logProcess += logUpdate;
						}
					}

					#endregion
				}
				//if (statusCreateOrUpdate)
				//{
				EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, appUser.ExchangeSyncIdCalendar, ProcessedTimeStamp, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				//}else
				//{
				//    EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, appUser.ExchangeSyncIdCalendar, null, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				//}


				WriteLog(logProcess, appUser, "10");
				Console.WriteLine(String.Format("{0}|CalendarProcessSyncAppUsers:Successful End Process User [{1}]", DateTime.Now, AuthenticationToken));

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("Progam CalendarProcessSyncAppUsers  try/catch exception for IdAppUser {0}", appUser.IdAppUser), ex));
				return ProcessCode.UnhandledError;
			}


			return ProcessCode.Success;
		}
		static ProcessCode ContactsProcessSyncAppUsers(DateTime ProcessedTimeStamp, string AuthenticationToken)
		{
			if (String.IsNullOrEmpty(AuthenticationToken))
			{
				return ProcessCode.UnhandledError;
			}
			AppUser appUser = AppUserController.GetSyncAppUser(AuthenticationToken);
			if (appUser == null)
			{
				return ProcessCode.UnhandledError;
			}

			Console.WriteLine(String.Format("{0}|ContactsProcessSyncAppUsers:Start Sync Process for User [{1}]", DateTime.Now, appUser.AuthenticationToken));
			string logProcess = "";
			try
			{
				ExchangeService service = Service.ConnectToService(appUser, null);// new TraceListener());
				if (service == null) return ProcessCode.CredentialsNotFound;

				List<CrmContact> crmContacts = ContactController.GetContacts(appUser.AuthenticationToken);

				if (crmContacts == null)
				{
					Console.WriteLine(String.Format("Error loading  crm contacts for {0} user. User will not sync.", appUser.AuthenticationToken));
					return ProcessCode.GetContactsError;
				}
				Console.WriteLine(String.Format("{0}|ContactsProcessSyncAppUsers:Loaded {0} crm contacts for user {1}", crmContacts.Count, appUser.AuthenticationToken));

				bool syncSucess = EwsUtility.SyncChangedOutlookContacts(service, appUser, crmContacts, out logProcess);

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
						logProcess += String.Format("{0}|ContactsProcessSyncAppUsers:Contacts CREATED  in CRM [#{1}] {2}", DateTime.Now, newCrmContacts.Count, System.Environment.NewLine);
						Console.WriteLine(String.Format("{0}|ContactsProcessSyncAppUsers:Contacts CREATED  in CRM [#{1}] {2}", DateTime.Now, newCrmContacts.Count, System.Environment.NewLine));
						string logCreate = "";
						statusCreateOrUpdate = EwsUtility.CreateContacts(newCrmContacts, service, appUser, out logCreate);
						if (!String.IsNullOrEmpty(logCreate))
						{
							logProcess += logCreate;
						}
						logProcess += System.Environment.NewLine;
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
						logProcess += String.Format("{0}|ContactsProcessSyncAppUsers:Contacts CREATED  in CRM [#{1}]  {2}", DateTime.Now, deletedInCrmContacts.Count, System.Environment.NewLine);
						string logDelete = "";
						EwsUtility.DeleteContacts(deletedInCrmContacts, service, out logDelete);
						if (!String.IsNullOrEmpty(logDelete))
						{
							logProcess += logDelete;
						}
						logProcess += System.Environment.NewLine;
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
						logProcess += String.Format("{0}|ContactsProcessSyncAppUsers:START UPDATING CONTACTS [#{1}]  in Outlook{2}", DateTime.Now, contactsToSync.Count, System.Environment.NewLine);
						Console.WriteLine(String.Format("{0}|ContactsProcessSyncAppUsers:START UPDATING CONTACTS [#{1}]  in Outlook{2}", DateTime.Now, contactsToSync.Count, System.Environment.NewLine));
						string logUpdate = "";
						statusCreateOrUpdate = EwsUtility.UpdateContacts(contactsToSync, service, appUser, out logUpdate);
						if (!String.IsNullOrEmpty(logUpdate))
						{
							logProcess += logUpdate;
						}
						logProcess += System.Environment.NewLine;
					}
					#endregion
				}

				//if (statusCreateOrUpdate)
				//{
				EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, appUser.ExchangeSyncIdContactFolder, ProcessedTimeStamp, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				//}
				//else
				//{
				//	EwsUtility.SaveSyncLastModifiedToken(service, appUser.AuthenticationToken, appUser.ExchangeSyncIdContactFolder, null, !String.IsNullOrEmpty(appUser.ExchangeSyncLastModifiedToken) ? appUser.ExchangeSyncLastModifiedToken : null);
				//}

				Console.WriteLine(String.Format("{0}|ContactsProcessSyncAppUsers:End Process User [{1}]", DateTime.Now, AuthenticationToken));
				WriteLog(logProcess, appUser, "20");
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("Progam ContactsProcessSyncAppUsers try/catch Exception for  IdAppUser {0}", appUser.IdAppUser), ex));
				return ProcessCode.UnhandledError;
			}


			return ProcessCode.Success;
		}


		static ProcessCode EmptyExchangeFolder(String authenticationToken, bool deleteExchangeFolder = false)
		{
			if (String.IsNullOrEmpty(authenticationToken))
			{
				return ProcessCode.DeleteExchangeFolderError;
			}

			AppUser appUser = AppUserController.GetSyncAppUser(authenticationToken);
			if (appUser == null)
			{
				return ProcessCode.DeleteExchangeFolderError;
			}

			string logProcess = "";
			bool status = false;

			try
			{
				ExchangeService service = Service.ConnectToService(appUser, null);// new TraceListener());
				if (service == null) return ProcessCode.CredentialsNotFound;

				EwsUtility.EmptyFolder(service, appUser);
				if (deleteExchangeFolder)
				{
					EwsUtility.DeleteFolder(service, appUser);
				}
				status = AppUserController.ResetExchangeSync(appUser.AuthenticationToken, (int)Base.SyncType, deleteExchangeFolder);

				string success = String.Format("{0}|EmptyExchangeFolder User [{1}] SUCCESS; {2} RESETING USER EXCHANGE DATA {3}", DateTime.Now,
					appUser.AuthenticationToken, (status ? "SUCCESS" : "ERROR"), System.Environment.NewLine);
				logProcess += success;

				WriteLog(success, String.Format("EmptyExchangeFolder{0}", (int)Base.SyncType));
				Console.WriteLine(success);
			}
			catch (Exception ex)
			{
				string msg = String.Format("{0}|EmptyExchangeFolder User [{1}] ERROR [{2}]{3}", DateTime.Now,
											appUser.AuthenticationToken, ex.Message, System.Environment.NewLine);

				logProcess += msg;
				WriteLog(msg, String.Format("EmptyExchangeFolder{0}", (int)Base.SyncType));
				Console.WriteLine(msg);
			}



			return ProcessCode.Success;
		}
		static void WriteLog(String logProcess, AppUser appUser, string syncType)
		{

			if (!String.IsNullOrEmpty(logProcess))
			{
				string logDirectory = AppDomain.CurrentDomain.BaseDirectory + Path.DirectorySeparatorChar + "EWSProcessLogs";
				DirectoryInfo directory = System.IO.Directory.CreateDirectory(logDirectory);

				string path = string.Format("{0}{1}{2}_{3}.log", logDirectory, Path.DirectorySeparatorChar, syncType,
											appUser.AuthenticationToken);

				if (!File.Exists(path))
				{
					System.IO.File.WriteAllText(path, logProcess);
				}
				else if (File.Exists(path))
				{
					TextWriter tw = new StreamWriter(path, true);
					tw.WriteLine(logProcess);
					tw.Close();
				}
			}
		}
		static void WriteLog(String logProcess, string fileName)
		{

			if (!String.IsNullOrEmpty(logProcess))
			{
				string logDirectory = AppDomain.CurrentDomain.BaseDirectory + Path.DirectorySeparatorChar + "EWSProcessLogs";
				DirectoryInfo directory = System.IO.Directory.CreateDirectory(logDirectory);

				string path = string.Format("{0}{1}{2}.log", logDirectory, Path.DirectorySeparatorChar, fileName);

				if (!File.Exists(path))
				{
					System.IO.File.WriteAllText(path, logProcess);
				}
				else if (File.Exists(path))
				{
					TextWriter tw = new StreamWriter(path, true);
					tw.WriteLine(logProcess);
					tw.Close();
				}
			}
		}

	}
}



