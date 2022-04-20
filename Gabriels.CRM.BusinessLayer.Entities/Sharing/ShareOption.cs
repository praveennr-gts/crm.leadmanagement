using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Sharing
{
	using Gabriels.CRM.Common.Entities.Enums;

	public class ShareOption : IBusinessEntity
	{
		public ShareType Type { get; set; }

		public List<ShareUser> Users { get; set; }

		public int IsUserAll { get; set; }

	}
}
