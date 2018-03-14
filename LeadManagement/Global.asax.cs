using System;
using System.IdentityModel.Services;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using Autofac;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using log4net;
using log4net.Config;

// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
	public class Global : HttpApplication
	{
		private static IContainer container;

		public static IContainer Container
		{
			get { return container; }
		}

		void Application_Start(object sender, EventArgs e)
		{
			// set log4net variables
			GlobalContext.Properties["CRM_LogPath"] = Server.MapPath("~");
			XmlConfigurator.Configure();

			// define connection string
			DbHelperSQL.ConnectionString = BaseConfiguration.CRMConnectionString;

			// set resource version
			var version = LeadManagementHelper.GetEnvironmentVariable("ApplicationResourceVersion");
			// insert into cache
			HttpContext.Current.Cache.Insert("Version", version, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);

			// define helper values
			LeadManagementHelper.CustomTemplateCollection = LeadManagementHelper.GetCustomTemplates(Server.MapPath("~/includes/templates/custom/"));
			LeadManagementHelper.FileServiceUrl = HttpContext.Current.IsDebuggingEnabled ? "http://localhost:9411" : LeadManagementHelper.GetEnvironmentVariable("FileServiceUrl");
			LeadManagementHelper.ChartingServiceUrl = LeadManagementHelper.GetEnvironmentVariable("ChartingServiceUrl");
			LeadManagementHelper.EmailServiceUrl = LeadManagementHelper.GetEnvironmentVariable("EmailServiceUrl");
			LeadManagementHelper.XcelerateConnectUrl = LeadManagementHelper.GetEnvironmentVariable("XcelerateConnectUrl");
			LeadManagementHelper.AdminV4SSOUrl = LeadManagementHelper.GetEnvironmentVariable("AdminV4SSOUrl");
			LeadManagementHelper.IsDebugEnabled = HttpContext.Current.IsDebuggingEnabled;

			try
			{
				// get the google sync configuration
				LeadManagementHelper.GoogleSyncConfiguration =
					(GoogleSyncConfiguration)
						LeadManagementHelper.Deserialize(LeadManagementHelper.GetEnvironmentVariable("GoogleSyncConfiguration"),
							typeof(GoogleSyncConfiguration));
			}
			catch (Exception ex)
			{
				LeadManagementHelper.GoogleSyncConfiguration = null;
				ExceptionLogger.LogException(new CRMException("GoogleSyncConfiguration Deserialization error", ex));
			}

			BuildAutofacContainer();
		}

		void Application_End(object sender, EventArgs e)
		{
			//  Code that runs on application shutdown
		}

		void Application_Error(object sender, EventArgs e)
		{
			// Code that runs when an unhandled error occurs

			// handle cryptographic exception due to cookie machine key difference
			if (Server.GetLastError() is CryptographicException)
			{
				// sign out user
				FederatedAuthentication.SessionAuthenticationModule.SignOut();
				Server.ClearError();
			}
		}

		void Session_Start(object sender, EventArgs e)
		{
			// Code that runs when a new session is started
		}

		void Session_End(object sender, EventArgs e)
		{
			// Code that runs when a session ends. 
			// Note: The Session_End event is raised only when the sessionstate mode
			// is set to InProc in the Web.config file. If session mode is set to StateServer 
			// or SQLServer, the event is not raised.
		}

		private void BuildAutofacContainer()
		{
			var crmAssemblies = AppDomain.CurrentDomain.GetAssemblies().ToList().Where(assembly => assembly.FullName.Contains("Gabriels.CRM.")).ToArray();

			var builder = new ContainerBuilder();

			builder.RegisterAssemblyTypes(crmAssemblies)
					.AsImplementedInterfaces()
					.SingleInstance();

			container = builder.Build();
		}
	}
}
