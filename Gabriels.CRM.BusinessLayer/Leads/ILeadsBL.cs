using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Leads;

namespace Gabriels.CRM.BusinessLayer.Leads
{
	public interface ILeadsBL
	{
		Task<Lead> GetLeadAsync(int idLead);
		Task<LeadResult> CreateLeadAsync(Lead lead);
		Task UpdateLeadAsync(Lead lead);
	}
}