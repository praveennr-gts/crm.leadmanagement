using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
	public class ListingsHandler : AjaxHandler
	{
		private const string GetListingExpenseCategories = "GetListingExpenseCategories";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public IListingsBL ListingsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetListingExpenseCategories:
				{
					var idWebsite = ApplicationUserProvider.GetApplicationUser().Website.IdWebsite;
					var result = await ListingsBL.GetListingExpenseCategoriesByIdWebsiteAsync(idWebsite);
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							result = result
						}
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}