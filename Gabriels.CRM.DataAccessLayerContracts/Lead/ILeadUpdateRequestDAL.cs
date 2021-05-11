using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Lead
{
	public interface ILeadUpdateRequestDAL
	{
		Task<int> RequestLeadUpdateAsync(int idAppUser, int idLead, string comments);

		Task<int> ReplyToLeadUpdateRequestAsync(int idAppUser, int idLead, int idLeadActivity, string comments);
	}
}
