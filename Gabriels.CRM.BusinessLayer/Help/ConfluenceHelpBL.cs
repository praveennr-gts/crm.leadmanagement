using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Help;
using HtmlAgilityPack;

namespace Gabriels.CRM.BusinessLayer.Help
{
	public class ConfluenceHelpBL : BaseBL, IConfluenceHelpBL
	{
		private readonly IConfluenceHelpDAL _confluenceHelpDAL;

		public ConfluenceHelpBL(IConfluenceHelpDAL confluenceHelpDAL)
		{
			_confluenceHelpDAL = confluenceHelpDAL;
		}

		public async Task<string> GetTooltipAsync(string pageTitle, string tooltip) {
			var pageContent = await _confluenceHelpDAL.GetHelpPageAsync(pageTitle);

			var doc = new HtmlDocument();
			doc.LoadHtml(pageContent);
			
			foreach (var node in doc.DocumentNode.ChildNodes.FindFirst("table").ChildNodes.FindFirst("tbody").ChildNodes)
			{
				if(string.Equals(tooltip, node.FirstChild.InnerText, StringComparison.InvariantCultureIgnoreCase))
				{
					return node.LastChild.InnerHtml;
				}	
			}

			return null;
		}
	}
}
