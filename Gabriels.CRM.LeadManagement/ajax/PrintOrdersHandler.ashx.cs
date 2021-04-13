using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.PrintManager;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for PrintOrdersHandler
	/// </summary>
	public class PrintOrdersHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string ViewAll = "ViewAll";
		private const string UpdatePrintOrderStatus = "UpdatePrintOrderStatus";
		public IPrintManagerBL PrintManagerBL { get; set; }
#pragma warning disable 1998
		public override async Task<ProcessActionResult> GetActionResult(string action)
#pragma warning restore 1998
		{
			switch (action)
			{
				case ViewAll:
				{
					var printOrders = await PrintManagerBL.GetPrintOrdersAsync();
					return new ProcessActionResult
					{
						Status = true,
						Message = string.Empty,
						Data = new {printOrders}
					};
				}

				case UpdatePrintOrderStatus:
				{
					var status = await PrintManagerBL.UpdatePrintOrderStatusAsync(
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
		}
	}
}