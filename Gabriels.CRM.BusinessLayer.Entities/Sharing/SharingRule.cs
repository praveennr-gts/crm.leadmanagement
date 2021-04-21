using Gabriels.CRM.BusinessLayer.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Sharing
{
	public class SharingRule : IBusinessEntity
	{
		public int Id { get; set; }

		public int IdRegion { get; set; }
		public string RegionName { get; set; }

		public int IdAccount { get; set; }
		public string AccountName { get; set; }

		public int IdRole { get; set; }
		public string RoleName { get; set; }
	}
}
