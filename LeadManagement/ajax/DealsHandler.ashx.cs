using System;
using System.Threading.Tasks;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.BusinessLayer.Deals;

namespace LeadManagement.ajax
{
	public class DealsHandler : AjaxHandler
	{
		private const string GetDealTypesStatusesAction = "GetDealTypesStatuses";

		public IDealsBL DealsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetDealTypesStatusesAction:
					{
						var dealTypes = await DealsBL.GetDealTypesStatusesAsync();

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								dealTypes
							}
						};
					}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}