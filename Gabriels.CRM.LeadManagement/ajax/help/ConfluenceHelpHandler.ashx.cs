using Gabriels.CRM.BusinessLayer.Help;
using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;

namespace LeadManagement.ajax.help
{
	public class ConfluenceHelpHandler : AjaxHandler
	{
		private const string GetAllTooltips = "GetAllTooltips";
		private const string GetTooltip = "GetTooltip";

		public IConfluenceHelpBL ConfluenceHelpBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetAllTooltips:
					{
						var pageTitle = ActionParameters.GetString("pageTitle");

						var result = await ConfluenceHelpBL.GetAllTooltipsAsync(pageTitle);

						return new ProcessActionResult
						{
							Status = true,
							Data = result
						};
					}
				case GetTooltip:
					{
						var pageTitle = ActionParameters.GetString("pageTitle");
						var tooltip = ActionParameters.GetString("tooltip");

						var result = await ConfluenceHelpBL.GetTooltipAsync(pageTitle, tooltip);

						return new ProcessActionResult
						{
							Status = true,
							Data = result
						};
					}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}