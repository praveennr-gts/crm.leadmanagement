using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for PrintOrdersHandler
	/// </summary>
	public class PrintOrdersHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string ViewAll = "ViewAll";
		private const string UpdatePrintOrderStatus = "UpdatePrintOrderStatus";

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case ViewAll:
				{
					var printOrders = PrintController.GetPrintOrders();
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new {printOrders}
					};
				}

				case UpdatePrintOrderStatus:
				{
					var status = PrintController.UpdatePrintOrderStatus(
						ActionParameters.GetInt("IdPrintOrder"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status
							? "Print order was resent"
							: "Error resending print order"
					};
				}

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
					Message = "Error Processing Print Orders - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Print Orders."
			};
		}
	}
}