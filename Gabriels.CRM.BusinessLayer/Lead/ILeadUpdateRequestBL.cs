using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public interface ILeadUpdateRequestBL
	{
		Task<bool> RequestLeadUpdateAsync(int idLead, string comments);

		Task<bool> ReplyToLeadUpdateRequestAsync(int idLead, int idLeadActivity, string comments);		
	}
}