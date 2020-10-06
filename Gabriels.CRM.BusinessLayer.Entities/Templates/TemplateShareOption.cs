using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
	public class TemplateShareOption : IBusinessEntity
	{
		public ShareType Type { get; set; }

		public List<TemplateShareUser> Users { get; set; }

	}
}
