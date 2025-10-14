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
using System.Timers;
using Timer = System.Timers.Timer;

namespace Gabriels.CRM.Monitor
{
	public partial class ContactMonitorService
	{
		private static ILog Logger = LogManager.GetLogger("MonitorExceptionLogger");

		//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example

		private int ActionBlockBoundedCapacity = int.Parse(ConfigurationManager.AppSettings["ActionBlockBoundedCapacity"]);
		private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

		private ActionBlock<ContactChangeLog> contactIndexBlock;

		private const string InsertAction = "insert";
		private const string UpdateAction = "update";
		private const string DeleteAction = "delete";

		//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example

		private Timer processPendingContactsTimer = new Timer(int.Parse(ConfigurationManager.AppSettings["ProcessPendingContactsIntervalSeconds"]) * 1000) { AutoReset = true, Enabled = true };

		public void Start()
		{
			Logger.Info("Starting service.");

			Initialize();

#pragma warning disable 4014
			ProcessPendingContacts();
#pragma warning restore 4014

			processPendingContactsTimer.Elapsed += async (sender, e) => await ProcessPendingContacts();
			processPendingContactsTimer.Start();
		}

		public void Stop()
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
	}
}
