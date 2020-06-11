using System.Threading.Tasks;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using JetBrains.Annotations;
using Microsoft.AspNet.SignalR;

namespace LeadManagement.Utilities
{
	[Authorize(RequireOutgoing = false)]
	public class NotificationsHub : Hub
	{
		/// <summary>
		/// Used to send a platform wide notification.
		/// </summary>
		/// <param name="message">The notification message to send.</param>
		[UsedImplicitly]
		public void NotifyAll(string message)
		{
			var user = AuthenticationManager.CurrentUser;
			if (user == null)
			{
				Clients.Caller.LogError("error: user is null");
				return;
			}

			Clients.All.Notify(string.Format("{0} ({1}): {2}", Context.User.Identity.Name, user.Name, message));
		}

		/// <summary>
		/// Used to send a notification to the IdAccountGroup that the user belongs to.
		/// </summary>
		/// <param name="message">The notification message to send.</param>
		[UsedImplicitly]
		public void NotifyGroup(string message)
		{
			var user = AuthenticationManager.CurrentUser;
			if (user == null)
			{
				Clients.Caller.LogError("error: user is null");
				return;
			}

			Clients.Groups(new[] { string.Format("IdAccountGroup:{0}", user.IdAccountGroup) }).Notify(string.Format("{0} ({1}): {2}", Context.User.Identity.Name, user.Name, message));
		}

		/// <summary>
		/// Used to send a notification to the IdAccount that the user belongs to.
		/// </summary>
		/// <param name="message">The notification message to send.</param>
		[UsedImplicitly]
		public void NotifyAccount(string message)
		{
			var user = AuthenticationManager.CurrentUser;
			if (user == null)
			{
				Clients.Caller.LogError("error: user is null");
				return;
			}

			Clients.Groups(new[] { string.Format("IdAccountGroup:{0},IdAccount:{1}", user.IdAccountGroup, user.IdAccount) }).Notify(string.Format("{0} ({1}): {2}", Context.User.Identity.Name, user.Name, message));
		}

		[UsedImplicitly]
		public void LogAuthorizationException(string[] permissions)
		{
			var user = AuthenticationManager.CurrentUser;

			if (user == null)
			{
				Clients.Caller.LogError("error: user is null");
				return;
			}

			ExceptionLogger.LogInfo(new AuthorizationException(user.IdAppUser,
				permissions != null
					? string.Join(",", permissions)
					: "NULL permission"));
		}

		/// <summary>
		/// Used to send a notification to a specific user.
		/// </summary>
		/// <param name="idAppUser">The id of the user to which to send the message.</param>
		/// <param name="message">The notification message to send.</param>
		[UsedImplicitly]
		public void NotifyUser(string idAppUser, string message)
		{
			var user = AuthenticationManager.CurrentUser;
			if (user == null)
			{
				Clients.Caller.LogError("error: user is null");
				return;
			}

			// get client for idAppUser
			Clients.User(idAppUser).Notify(string.Format("{0} ({1}): {2}", Context.User.Identity.Name, user.Name, message));
		}

		#region OnConnect

		/// <summary>
		/// Override OnConnected in order to add the user to the groups for the IdAccountGroup and IdAccount.
		/// </summary>
		/// <returns></returns>
		public override Task OnConnected()
		{
			// get current user
			var user = AuthenticationManager.CurrentUser;

			if (user != null)
			{
				// id account group
				Groups.Add(Context.ConnectionId, string.Format("IdAccountGroup:{0}", user.IdAccountGroup));
				// id account, account group
				Groups.Add(Context.ConnectionId, string.Format("IdAccountGroup:{0},IdAccount:{1}", user.IdAccountGroup, user.IdAccount));

				// TODO: add user to any custom defined groups (like those from the message center)
			}

			return base.OnConnected();
		}

		#endregion
	}
}