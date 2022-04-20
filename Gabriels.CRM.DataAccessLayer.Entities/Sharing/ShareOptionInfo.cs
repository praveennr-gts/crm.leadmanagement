using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Gabriels.CRM.Common.Entities.Enums;

namespace Gabriels.CRM.DataAccessLayer.Entities.Sharing
{

	public class ShareOptionInfo : IEntity
	{
		public ShareType Type { get; set; }

		public List<ShareUserInfo> Users { get; set; }

		public int IsUserAll { get; set; }

	}
}