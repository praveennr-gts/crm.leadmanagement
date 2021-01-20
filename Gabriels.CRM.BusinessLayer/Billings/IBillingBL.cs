using Gabriels.CRM.BusinessLayer.Entities.Billings;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Billings
{
	public interface IBillingBL
	{
		Task<IEnumerable<Billing>> GetCustomerBillingAsync(int idContact);
		Task<bool> SetCustomerBillingAsync(int idContact, List<Billing> billingList);
	}
}
