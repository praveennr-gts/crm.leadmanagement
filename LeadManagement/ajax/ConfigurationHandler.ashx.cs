using System;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Base;
using System.Linq;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for SAMLHandler
	/// </summary>
	public class ConfigurationHandler : BaseHttpTaskAsyncHandler
	{
		private const string GetPropertyTypesAction = "GetPropertyTypes";
		private const string GetLifeStylesAction = "GetLifeStyles";
		private const string GetChannelsAction = "GetChannels";
		private const string GetClientCustomerTypesAction = "GetClientCustomerTypes";
		private const string GetPropertyDescriptionTypesAction ="GetPropertyDescriptionTypes";
		private const string GeLeadStatusesAction ="GetLeadStatuses";

		public IConfigurationBL ConfigurationBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;

		/// <summary>
		/// When overridden in a derived class, provides code that handles a synchronous task.
		/// </summary>
		/// <param name="context">The HTTP context.</param>
		/// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
		public override void ProcessRequest(HttpContext context)
		{
			throw new Exception("The ProcessRequest method has no implementation.");
		}

		/// <summary>
		/// When overridden in a derived class, provides code that handles an asynchronous task.
		/// </summary>
		/// <returns>The asynchronous task.</returns>
		/// <param name="context">The HTTP context.</param>
		public override async Task ProcessRequestAsync(HttpContext context)
		{
			var action = context.Request["action"];

			var result = LeadManagementHelper.Serialize(await GetActionResult(action));

			context.Response.Write(result);
			context.Response.End();
		}

		public async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				case GetPropertyTypesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							propertyTypes = await ConfigurationBL.GetPropertyTypesAsync()
						}
					};
				}
				case GetLifeStylesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							lifeStyles = await ConfigurationBL.GetLifeStylesAsync()
						}
					};
				}
				case GetChannelsAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							channels = await ConfigurationBL.GetChannelsAsync()
						}
					};
				}
				case GetClientCustomerTypesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							clientCustomerTypes = await ConfigurationBL.GetClientCustomerTypesAsync(user.Website.IdWebsite)
						}
					};
				}
				case GetPropertyDescriptionTypesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							propertyDescriptionTypes = await ConfigurationBL.GetPropertyDescriptionTypesAsync()
						}
					};
				}
				case GeLeadStatusesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							leadStatuses = UserController.GetLeadStatus().Select(kvp => new {IdLeadStatus = kvp.Value, Name = kvp.Key})
						}
					};
				}
				default:
					throw new Exception(string.Format("Action implemenatation is missing for {0}.", action));

			}

		}
	}
}