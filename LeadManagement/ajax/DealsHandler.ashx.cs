using System;
using System.Threading.Tasks;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.BusinessLayer.Deals;

namespace LeadManagement.ajax
{
	public class DealsHandler : AjaxHandler
	{
		private const string GetDealTypes = "GetDealTypes";		
		private const string GetDealStatusesTypesAsync = "GetDealStatusesTypesAsync";

		public IDealsBL DealsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetDealTypes:
					{
						var dealTypes = await DealsBL.GetDealTypesAsync();

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								dealTypes
							}
						};
					}
				case GetDealStatusesTypesAsync:
					{
						var dealStatuses = await DealsBL.GetDealStatusesTypesAsync();

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								dealStatuses
							}
						};
					}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}