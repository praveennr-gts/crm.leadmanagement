using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Sharing
{
	public class ShareOptionInfo : IEntity
	{
		public ShareType Type { get; set; }

		public List<ShareUserInfo> Users { get; set; }

	}
}