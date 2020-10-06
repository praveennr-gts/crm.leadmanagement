using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
	public class TemplateShareOptionInfo : IEntity
	{
		public ShareType Type { get; set; }

		public List<TemplateShareUserInfo> Users { get; set; }

	}
}
