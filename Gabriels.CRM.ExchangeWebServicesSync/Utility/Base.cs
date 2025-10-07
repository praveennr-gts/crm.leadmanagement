using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System.Configuration;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Forms;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	public enum SyncType
	{
		Undefined = 0,
		Calendar = 10,
		Contacts = 20,
		SentMailMessages = 30,
		InboxMailMessages = 40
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
		GetWellKnownFolderIdByName = 120

	}

	public static class Base
	{
		public static SyncType SyncType = SyncType.Undefined;

		public static bool IsExchangeServerSync = false;

		public static bool InitializeSyncStateOnly = false;
		// set fields to create fakes/ApplicationUserProvider

		public static string AuthenticationToken = string.Empty;

		public static int IdWebsite = 0;

		public static string AccountHierarchy = string.Empty;

		public static int IdAccountGroup = 0;

		public static int IdAccount = 0;

		public static int IdAppUser = 0;

		public static string IdAgent = null;

		public static int IdAppUserContext = 0;

		public static AppUser EWSAppUser = null; // set it in program.cs once the token is available...

		public static string EWSDefaultUrl
		{
			get
			{
				//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example

				return ConfigurationManager.AppSettings["EWSDefaultUrl"];
			}
		}

		public static SyncProviderType SyncProviderType
		{
			get { return IsExchangeServerSync ? SyncProviderType.ExchangeServer : SyncProviderType.ExchangeOffice365; }
		}

		public const string CRMFolderDisplayName = "CRM";

	}
}