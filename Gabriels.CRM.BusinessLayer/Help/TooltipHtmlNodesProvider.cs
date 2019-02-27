using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Help
{
	public class TooltipHtmlNodesProvider : ITooltipHtmlNodesProvider
	{
		public IEnumerable<Tuple<string, string>> GetNodesFromPageContent(string pageContent)
		{
			var doc = new HtmlDocument();

			doc.LoadHtml(pageContent);

			return doc?.DocumentNode?.ChildNodes?.FindFirst("table")?.ChildNodes?.FindFirst("tbody")?.ChildNodes?.
				ToList().ConvertAll(item => new Tuple<string, string>(item.FirstChild.InnerText, item.LastChild.InnerHtml));
		}
	}
}
