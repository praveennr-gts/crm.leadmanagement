using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	
	public enum SyncProviderType
	{
		ExchangeOffice365 = 1,
		ExchangeServer = 3
	}

	public enum  SyncType
    { 
        Undefined = 0,
        Calendar = 10,
        Contacts = 20,
        SentMailMessages=30
    }

	public enum ProcessCode
    {
        Success = 0,
        UnhandledError = 1, 
        CredentialsNotFound = 2,
        SyncTypeNotSupportedError = 3,
        CreateUserCalendarFolderError = 10,
        CreateUserContactFolderError = 20,
        SyncOutlookContactsError = 30,
        SyncCRMContactsError = 40,
        SyncOutlookEventsError = 50,
        SyncCRMEventsError = 60,
        GetEventsError = 70,
        GetContactsError = 80,
        GetSentItemFolderIdError = 90,
        DeleteExchangeFolderError = 100,
        GetInboxFolderIdError = 110,
        
    }

    public static class Base
    {
        public static SyncType SyncType = SyncType.Undefined;

		public static bool IsExchangeServerSync = false;

		public static string EWSDefaultUrl { get { return ConfigurationManager.AppSettings["EWSDefaultUrl"]; } }

		public static SyncProviderType SyncProviderType { get { return IsExchangeServerSync ? SyncProviderType.ExchangeServer : SyncProviderType.ExchangeOffice365; } }

		public const string CRMFolderDisplayName = "CRM";

	}
}
