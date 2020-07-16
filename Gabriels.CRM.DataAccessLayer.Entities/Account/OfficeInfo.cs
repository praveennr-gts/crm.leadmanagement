using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	public class OfficeInfo
	{
		public int IdAccountGroup { get; set; }

		public int IdAccount { get; set; }

		public string AccountName { get; set; }

		public string AccountHierarchy { get; set; }
	}
}
