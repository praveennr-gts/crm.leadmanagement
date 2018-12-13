using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using log4net;
using System;
using System.Configuration;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Timers;
using TableDependency.SqlClient;

namespace Gabriels.CRM.Monitor
{
	public partial class ContactMonitorService : ServiceBase
	{
		private ILog Logger = LogManager.GetLogger("MonitorExceptionLogger");

		private string CRMConnectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;
		private int ActionBlockBoundedCapacity = int.Parse(ConfigurationManager.AppSettings["ActionBlockBoundedCapacity"]);
		private const string ContactChangeLogsTableName = "ContactChangeLogs";
		private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

		private SqlTableDependency<ContactChangeLog> contactChangeLogDependency;
		private ActionBlock<ContactChangeLog> contactIndexBlock;

		public ContactMonitorService()
		{
			InitializeComponent();
		}

		protected override void OnStart(string[] args)
		{
			Initialize();

			ProcessPendingContacts();
		}

		protected override void OnStop()
		{
			CleanUp();
		}

		public  void Initialize()
		{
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


				contactChangeLogDependency = new SqlTableDependency<ContactChangeLog>(CRMConnectionString, tableName: ContactChangeLogsTableName);
				contactChangeLogDependency.OnChanged += ContactChangeLogDependency_OnChanged;
				contactChangeLogDependency.OnError += ContactChangeLogDependency_OnError;
				contactChangeLogDependency.Start();
			}
			catch (Exception ex)
			{
				Logger.Error("Initialize error", ex);
			}
		}

		private void CleanUp()
		{
			try
			{
				cancellationTokenSource.Cancel();

				contactChangeLogDependency.Stop();
				contactChangeLogDependency.Dispose();

				contactIndexBlock.Complete();
			}
			catch (Exception ex)
			{
				Logger.Error("CleanUp error", ex);
			}
		}


		private static async Task ConsumeContactChangeLog(ContactChangeLog item)
		{
			if (item.IsProcessed) return;

			if (string.Equals(item.Action, "insert", StringComparison.CurrentCultureIgnoreCase) || string.Equals(item.Action, "update", StringComparison.CurrentCultureIgnoreCase))
			{
				var contactsBL = ModuleContainer.Container.Resolve<IContactsBL>();

				await contactsBL.IndexByIdContactAsync(item.IdContact);

				await contactsBL.UpdateContactChangeLogStatusAsync(item.IdContactChangeLog, true);
			}
		}

		public async Task ProcessPendingContacts()
		{
			try
			{
				var logs = await ModuleContainer.Container.Resolve<IContactsBL>().GetUnprocessedContactChangeLogsAsync();
				foreach (var log in logs)
				{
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
			if (e.ChangeType == TableDependency.SqlClient.Base.Enums.ChangeType.Insert || e.ChangeType == TableDependency.SqlClient.Base.Enums.ChangeType.Update)
			{
				var changedEntity = e.Entity;

				contactIndexBlock.SendAsync(e.Entity);
			}
		}


		private void ContactChangeLogDependency_OnError(object sender, TableDependency.SqlClient.Base.EventArgs.ErrorEventArgs e)
		{
			Logger.Error("Sql dependency error", e.Error);
		}
	}
}
