using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using log4net;
using System;
using System.Configuration;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using TableDependency.SqlClient;
using System.Timers;
using Timer = System.Timers.Timer;

namespace Gabriels.CRM.Monitor
{
	public partial class ContactMonitorService : ServiceBase
	{
		private static ILog Logger = LogManager.GetLogger("MonitorExceptionLogger");

		private string CRMConnectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;
		private int ActionBlockBoundedCapacity = int.Parse(ConfigurationManager.AppSettings["ActionBlockBoundedCapacity"]);
		private const string ContactChangeLogsTableName = "ContactChangeLogs";
		private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

		private SqlTableDependency<ContactChangeLog> contactChangeLogDependency;
		private ActionBlock<ContactChangeLog> contactIndexBlock;

		private const string InsertAction = "insert";
		private const string UpdateAction = "update";
		private const string DeleteAction = "delete";

		private Timer processPendingContactsTimer = new Timer(int.Parse(ConfigurationManager.AppSettings["ProcessPendingContactsIntervalSeconds"]) * 1000) { AutoReset = true, Enabled = true };

		private bool EnableSQLServerServiceBrokerEnabled = bool.Parse(ConfigurationManager.AppSettings["EnableSQLServerServiceBroker"]);

		public ContactMonitorService()
		{
			InitializeComponent();
		}

		protected override void OnStart(string[] args)
		{
			Logger.Info("Starting service.");

			Initialize();

#pragma warning disable 4014
			ProcessPendingContacts();
#pragma warning restore 4014

			processPendingContactsTimer.Elapsed += async (sender, e) => await ProcessPendingContacts();
			processPendingContactsTimer.Start();
		}

		protected override void OnStop()
		{
			Logger.Info("Stopping service.");

			CleanUp();
		}

		public void Initialize()
		{
			Logger.Info("Initializing service.");
			try
			{
				contactIndexBlock = new ActionBlock<ContactChangeLog>(
													async item =>
													{
														await ConsumeContactChangeLog(item);
													},
													new ExecutionDataflowBlockOptions
													{
														BoundedCapacity = ActionBlockBoundedCapacity,
														MaxDegreeOfParallelism = Environment.ProcessorCount,
													});

				if (EnableSQLServerServiceBrokerEnabled)
				{
					contactChangeLogDependency = new SqlTableDependency<ContactChangeLog>(CRMConnectionString, tableName: ContactChangeLogsTableName);
					contactChangeLogDependency.OnChanged += ContactChangeLogDependency_OnChanged;
					contactChangeLogDependency.OnError += ContactChangeLogDependency_OnError;
					contactChangeLogDependency.Start();
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Initialize error", ex);

				throw;
			}
		}

		private void CleanUp()
		{
			Logger.Info("CleanUp service.");

			try
			{
				cancellationTokenSource.Cancel();

				if (EnableSQLServerServiceBrokerEnabled)
				{
					contactChangeLogDependency.Stop();
					contactChangeLogDependency.Dispose();
				}

				contactIndexBlock.Complete();

				processPendingContactsTimer.Stop();
				processPendingContactsTimer.Dispose();
			}
			catch (Exception ex)
			{
				Logger.Error("CleanUp error", ex);
			}
		}


		private static async Task ConsumeContactChangeLog(ContactChangeLog item)
		{
			if (item.IsProcessed) return;

			Logger.InfoFormat("ConsumeContactChangeLog: {0} {1}", item.IdContact, item.Action.ToString());

			try
			{
				if (string.Equals(item.Action, InsertAction, StringComparison.CurrentCultureIgnoreCase))
				{
					var contactsBL = ModuleContainer.Container.Resolve<IContactsBL>();

					await contactsBL.IndexByIdContactAsync(item.IdContact);

					await contactsBL.UpdateContactChangeLogStatusAsync(item.IdContactChangeLog, true);
				}
				else if (string.Equals(item.Action, UpdateAction, StringComparison.CurrentCultureIgnoreCase))
				{
					var contactsBL = ModuleContainer.Container.Resolve<IContactsBL>();

					await contactsBL.UpdatePartialByIdContactAsync(item.IdContact);

					await contactsBL.UpdateContactChangeLogStatusAsync(item.IdContactChangeLog, true);
				}
				else if (string.Equals(item.Action, DeleteAction, StringComparison.CurrentCultureIgnoreCase))
				{
					var contactsBL = ModuleContainer.Container.Resolve<IContactsBL>();

					await contactsBL.DeleteContactAsync(item.IdContact, true);

					await contactsBL.UpdateContactChangeLogStatusAsync(item.IdContactChangeLog, true);
				}
				else
				{
					Logger.InfoFormat("ConsumeContactChangeLog: no handler defined for action '{0}'", item.Action);
				}
			}
			catch (Exception ex)
			{
				Logger.Error("ConsumeContactChangeLog error", ex);
			}
		}

		public async Task ProcessPendingContacts()
		{
			Logger.Info("ProcessPendingContacts started.");

			try
			{
				var logs = await ModuleContainer.Container.Resolve<IContactsBL>().GetUnprocessedContactChangeLogsAsync();
				Logger.InfoFormat("ProcessPendingContacts: {0}", logs != null ? logs.Count() : 0);

				foreach (var log in logs)
				{
					Logger.InfoFormat("ProcessPendingContacts: {0} {1}", log.IdContact, log.Action.ToString());

					//await ConsumeContactChangeLog(log);
					await contactIndexBlock.SendAsync(log);
				}

				//await Task.Delay(Timeout.Infinite, cancellationTokenSource.Token);
			}
			catch (Exception ex)
			{
				Logger.Error("Execute error", ex);
			}
		}

		private void ContactChangeLogDependency_OnChanged(object sender, TableDependency.SqlClient.Base.EventArgs.RecordChangedEventArgs<ContactChangeLog> e)
		{
			Logger.InfoFormat("ContactChangeLogDependency_OnChanged: {0} {1} {2}", e.Entity.IdContact, e.Entity.Action.ToString(), e.ChangeType);

			if (e.ChangeType == TableDependency.SqlClient.Base.Enums.ChangeType.Insert || e.ChangeType == TableDependency.SqlClient.Base.Enums.ChangeType.Update)
			{
				contactIndexBlock.SendAsync(e.Entity);

				//ConsumeContactChangeLog(e.Entity);
			}
		}

		private void ContactChangeLogDependency_OnError(object sender, TableDependency.SqlClient.Base.EventArgs.ErrorEventArgs e)
		{
			Logger.Error("Sql dependency error", e.Error);

			Environment.Exit(1);
		}
	}
}
