using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using System;

namespace Gabriels.CRM.Services.MediaCarouselSync.Composition
{
	/// <summary>
	/// Stands in for the web application's request-scoped application user provider.
	/// </summary>
	/// <remarks>
	/// The business layer resolves this to answer "who is logged in", which has no meaning in a
	/// scheduled service. Every listings call the sync makes supplies an explicit
	/// ListingsQueryContext, so nothing should ever reach ambient user resolution.
	///
	/// It throws rather than returning null on purpose. A null user does not stop the calling code:
	/// it carries on with no account scoping and returns listings for the wrong accounts, which is
	/// far worse than a failure. Throwing keeps that contained - the per-user retry catches it, that
	/// one user is recorded as failed with this message, and the run continues.
	/// </remarks>
	public class ServiceApplicationUserProvider : IApplicationUserProvider
	{
		private const string NoAmbientUserMessage =
			"MediaCarouselSync runs with no logged-in user. Something asked for the ambient " +
			"ApplicationUser, which means it would run with no account scoping. Pass an explicit " +
			"ListingsQueryContext instead - see MediaCarouselSyncBL.BuildListingsQueryContext.";

		public ApplicationUser GetApplicationUser()
		{
			ExceptionLogger.LogException(new CRMException(NoAmbientUserMessage));
			throw new InvalidOperationException(NoAmbientUserMessage);
		}
	}
}
