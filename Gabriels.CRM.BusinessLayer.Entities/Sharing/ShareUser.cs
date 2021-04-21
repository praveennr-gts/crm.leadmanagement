using Gabriels.CRM.BusinessLayer.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Sharing
{
	public class ShareUser: IBusinessEntity
	{
		public int IdAppUser { get; set; }

		public string Name { get; set; }

		public string IdAgent { get; set; }
	}
}
