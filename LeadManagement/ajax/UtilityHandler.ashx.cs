using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for StatsHandler
	/// </summary>
	public class UtilityHandler : AjaxHandler
	{
		public IContactsBL ContactsBL { get; set; }

		/// <inheritdoc />
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{




				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}

			if (!HttpContext.Current.Response.IsClientConnected)
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = "Error Processing Contacts - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Contacts."
			};
		}
	}
}