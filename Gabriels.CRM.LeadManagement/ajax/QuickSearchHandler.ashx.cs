using System;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.BusinessLayer.QuickSearch;

namespace LeadManagement.ajax
{
	public class QuickSearchHandler : AjaxHandler
	{
		private const string GetQuickSearchConfiguration = "GetQuickSearchConfiguration";
		private const string GetQuickSearchResults = "GetQuickSearchResults";

		public IQuickSearchConfigurationBL QuickSearchConfigurationBL{ get; set; }
		
		public IQuickSearchBL QuickSearchBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetQuickSearchConfiguration:
				{
					var quickSearchConfiguration = await QuickSearchConfigurationBL.GetQuickSearchConfigurationAsync();
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							quickSearchConfiguration
						}
					};
				}
				case GetQuickSearchResults:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							quickSearchResults = await QuickSearchBL.GetQuickSearchResultAsync(ActionParameters.GetString("searchTerm"), HttpContext.Current.Response.ClientDisconnectedToken)
						}
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}