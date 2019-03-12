using HtmlAgilityPack;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Help
{
	public interface ITooltipHtmlNodesProvider
	{
		IEnumerable<Tuple<string, string>> GetNodesFromPageContent(string pageContent);
	}
}