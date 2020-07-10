using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Interceptors.Attributes;
using Gabriels.CRM.DataAccessLayerContracts.Help;

namespace Gabriels.CRM.BusinessLayer.Help
{
	public class ConfluenceHelpBL : BaseBL, IConfluenceHelpBL
	{
		private readonly IConfluenceHelpDAL _confluenceHelpDAL;

		private readonly ITooltipHtmlNodesProvider _tooltipHtmlNodesProvider;

		public ConfluenceHelpBL(IConfluenceHelpDAL confluenceHelpDAL, ITooltipHtmlNodesProvider tooltipHtmlNodesProvider)
		{
			_confluenceHelpDAL = confluenceHelpDAL;
			_tooltipHtmlNodesProvider = tooltipHtmlNodesProvider;
		}

		[BypassCacheAttribute]
		public async Task<IEnumerable<Tuple<string, string>>> GetAllTooltipsAsync(string pageTitle)
		{
			var pageContent = await _confluenceHelpDAL.GetHelpPageAsync(pageTitle);

			return _tooltipHtmlNodesProvider.GetNodesFromPageContent(pageContent);
		}

		[BypassCacheAttribute]
		public async Task<string> GetTooltipAsync(string pageTitle, string tooltip)
		{
			var pageContent = await _confluenceHelpDAL.GetHelpPageAsync(pageTitle);

			var nodes = _tooltipHtmlNodesProvider.GetNodesFromPageContent(pageContent);

			foreach (var node in nodes)
			{
				if (string.Equals(tooltip, node.Item1, StringComparison.InvariantCultureIgnoreCase))
				{
					return node.Item2;
				}
			}

			return null;
		}
	}
}
