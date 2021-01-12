using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.ListingSearch
{
	public class ListingSearchTemplate : IBusinessEntity
	{
		public int IdTemplate { get; set; }
		public string TemplateName { get; set; }
		public int IdAlertType { get; set; }

	}
}
