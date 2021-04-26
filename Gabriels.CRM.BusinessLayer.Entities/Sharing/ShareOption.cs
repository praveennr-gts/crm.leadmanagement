using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Sharing
{
	using Gabriels.CRM.Common.Entities.Enums;

	public class ShareOption : IBusinessEntity
	{
		public ShareType Type { get; set; }

		public List<ShareUser> Users { get; set; }

	}
}
