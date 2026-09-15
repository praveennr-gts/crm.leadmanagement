using Autofac;
using Gabriels.CRM.BusinessLayer;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer;
using Gabriels.CRM.Services.MediaCarouselSync.Configuration;

namespace Gabriels.CRM.Services.MediaCarouselSync.Composition
{
	/// <summary>
	/// Builds the container for the service.
	/// </summary>
	/// <remarks>
	/// Registration order matters. The two existing-solution modules go in first and this
	/// project's module last, because Autofac lets a later registration win - which is how the
	/// interceptor override below works.
	/// </remarks>
	public static class ContainerFactory
	{
		public static IContainer Build(SyncServiceSettings settings)
		{
			var builder = new ContainerBuilder();

			// 1. The existing solution. BusinessLayerModule brings IMediaCarouselBL and
			//    IListingsBL; DataAccessLayerModule brings IMediaCarouselDAL and IFeedSnapshotDAL.
			builder.RegisterModule(new BusinessLayerModule());
			builder.RegisterModule(new DataAccessLayerModule());

			// 2. Batch-mode overrides for things the web application supplies but a service cannot.
			RegisterBatchOverrides(builder);

			// 3. This project.
			builder.RegisterModule(new MediaCarouselSyncModule(settings));

			return builder.Build();
		}

		/// <summary>
		/// Replaces registrations that only make sense inside an authenticated web request.
		/// </summary>
		/// <remarks>
		/// ! READ BEFORE THE FIRST RUN - this is the part most likely to need adjusting.
		///
		/// IListingsBL is declared [Intercept(InterceptorService.Security)] and BusinessLayerModule
		/// registers it with EnableInterfaceInterceptors, so every call normally passes through a
		/// security interceptor that expects a logged-in user. There is no such user here. The
		/// re-registration below drops the interceptor for the service only; the web application is
		/// untouched.
		///
		/// That is safe for this particular use because the sync never relies on ambient identity -
		/// it passes an explicit ListingsQueryContext built from the stored procedure row, so the
		/// account scoping the interceptor would enforce is already part of the query. It does mean
		/// the service is trusted code: anything added here that queries listings must keep
		/// supplying a context.
		///
		/// If the security interceptor turns out to tolerate a missing user, delete this method and
		/// let the module's own registration stand.
		/// </remarks>
		private static void RegisterBatchOverrides(ContainerBuilder builder)
		{
			// Same implementation, no interface proxy.
			builder.RegisterType<ListingsBL>()
				.As<IListingsBL>()
				.InstancePerLifetimeScope();

			// The web application registers this per request; nothing registers it here, and the
			// business layer will not construct without it. See the class for why it throws when
			// something actually asks for a user.
			builder.RegisterType<ServiceApplicationUserProvider>()
				.As<IApplicationUserProvider>()
				.SingleInstance();

			// Anything else the web layer registers that the business layer depends on - session,
			// request context, culture providers - would need the same treatment. Running with
			// --console surfaces a missing one immediately as a DependencyResolutionException
			// naming the interface.
		}
	}
}
