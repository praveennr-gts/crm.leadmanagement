using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactRankInfo
	{
		public int IdContact { get; set; }
		public int Rank { get; set; }
		public int MatchType { get; set; }

	}
}
