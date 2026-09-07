using Autofac;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Services.MediaCarouselSync.Composition;
using Gabriels.CRM.Services.MediaCarouselSync.Configuration;
using Gabriels.CRM.Services.MediaCarouselSync.Core;
using Gabriels.CRM.Services.MediaCarouselSync.Workers;
using log4net.Config;
using System;
using System.ServiceProcess;

namespace Gabriels.CRM.Services.MediaCarouselSync.Hosting
{
	/// <summary>
	/// The actual Windows Service shell. Lifecycle:
	///   OnStart →  configure log4net, build container, start scheduler + listener
	///   OnStop  →  stop listener + scheduler, wait briefly for any in-flight run
	/// </summary>
	public class MediaCarouselSyncService : ServiceBase
	{
		public const string Name = "Gabriels.CRM.Services.MediaCarouselSync";
		public const string DisplayName = "CRM - Media Carousel Sync";

		private IContainer _container;
		private DailyScheduler _scheduler;
		private TriggerHttpListener _httpListener;

		public MediaCarouselSyncService()
		{
			ServiceName = Name;
			CanStop = true;
			CanShutdown = true;
		}

		protected override void OnStart(string[] args)
		{
			try
			{
				// 1. Logging — read log4net section from App.config
				XmlConfigurator.Configure();
				ExceptionLogger.LogInfo(new CRMException(
					$"{Name}: OnStart begin."));

				// 2. Settings — fail fast if misconfigured
				var settings = SyncServiceSettings.Load();

				// 3. Autofac container
				_container = ContainerFactory.Build(settings);

				// 4. JobRunner (singleton, lives on the root container)
				var jobRunner = _container.Resolve<JobRunner>();

				// 5. Scheduler
				_scheduler = new DailyScheduler(jobRunner, settings);
				_scheduler.Start();

				// 6. HTTP control endpoint
				_httpListener = new TriggerHttpListener(jobRunner, settings.HttpPrefix);
				_httpListener.Start();

				ExceptionLogger.LogInfo(new CRMException(
					$"{Name}: OnStart complete. Service is running."));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"{Name}: OnStart failed.", ex));
				// Rethrowing causes the SCM to mark the service as failed.
				throw;
			}
		}

		protected override void OnStop()
		{
			ExceptionLogger.LogInfo(new CRMException($"{Name}: OnStop begin."));
			SafeStop();
			ExceptionLogger.LogInfo(new CRMException($"{Name}: OnStop complete."));
		}

		protected override void OnShutdown()
		{
			ExceptionLogger.LogInfo(new CRMException($"{Name}: OnShutdown begin."));
			SafeStop();
		}

		private void SafeStop()
		{
			try { _httpListener?.Stop(); } catch (Exception ex) { LogIgnored("httpListener.Stop", ex); }
			try { _scheduler?.Stop();   } catch (Exception ex) { LogIgnored("scheduler.Stop",   ex); }
			try { _httpListener?.Dispose(); } catch (Exception ex) { LogIgnored("httpListener.Dispose", ex); }
			try { _scheduler?.Dispose();    } catch (Exception ex) { LogIgnored("scheduler.Dispose",    ex); }
			try { _container?.Dispose();    } catch (Exception ex) { LogIgnored("container.Dispose",    ex); }
		}

		private static void LogIgnored(string what, Exception ex)
		{
			ExceptionLogger.LogInfo(new CRMException(
				$"MediaCarouselSyncService: '{what}' threw during shutdown (ignored): {ex.Message}"));
		}
	}
}
