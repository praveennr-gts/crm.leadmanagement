using Autofac;
using Gabriels.CRM.Services.MediaCarouselSync.BL;
using Gabriels.CRM.Services.MediaCarouselSync.Configuration;
using Gabriels.CRM.Services.MediaCarouselSync.Core;
using Gabriels.CRM.Services.MediaCarouselSync.DAL;
using Gabriels.CRM.Services.MediaCarouselSync.Notifications;
using Module = Autofac.Module;

namespace Gabriels.CRM.Services.MediaCarouselSync.Composition
{
	/// <summary>
	/// Registers everything this project owns.
	/// </summary>
	/// <remarks>
	/// The existing solution's registrations - IMediaCarouselBL, IListingsBL, IFeedSnapshotDAL,
	/// the providers they depend on - come from the module(s) wired up in ContainerFactory.
	/// </remarks>
	public class MediaCarouselSyncModule : Module
	{
		private readonly SyncServiceSettings _settings;

		public MediaCarouselSyncModule(SyncServiceSettings settings)
		{
			_settings = settings;
		}

		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterInstance(_settings)
				.AsSelf()
				.SingleInstance();

			builder.RegisterType<ActiveUsersDAL>()
				.As<IActiveUsersDAL>()
				.InstancePerLifetimeScope();

			builder.RegisterType<MediaCarouselSyncDAL>()
				.As<IMediaCarouselSyncDAL>()
				.InstancePerLifetimeScope();

			builder.RegisterType<ActiveUsersBL>()
				.As<IActiveUsersBL>()
				.InstancePerLifetimeScope();

			builder.RegisterType<MediaCarouselSyncBL>()
				.As<IMediaCarouselSyncBL>()
				.InstancePerLifetimeScope();

			builder.RegisterType<EmailNotifier>()
				.As<IEmailNotifier>()
				.InstancePerLifetimeScope();

			// Singleton - the run gate has to be shared between the scheduler and the endpoint.
			builder.RegisterType<JobRunner>()
				.AsSelf()
				.SingleInstance();
		}
	}
}
