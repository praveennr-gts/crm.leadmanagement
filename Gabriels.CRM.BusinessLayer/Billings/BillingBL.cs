using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Billings;
using Gabriels.CRM.DataAccessLayer.Entities.Billings;
using Gabriels.CRM.DataAccessLayerContracts.Billing;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Billings
{
	public class BillingBL: BaseBL, IBillingBL
	{
		private readonly IBillingDAL _billingDAL;

		public BillingBL(IBillingDAL billingDAL)
		{
			_billingDAL = billingDAL;	
		}

		public async Task<IEnumerable<Billing>> GetCustomerBillingAsync(int idContact)
		{
			var value = Mapper.Map<IEnumerable<Billing>>(await _billingDAL.GetContractTermsAsync(idContact));
			return value;
		}

		public async Task<bool> SetCustomerBillingAsync(int idContact, List<Billing> billingList)
		{
			await _billingDAL.PurgeContractTermsAsync(idContact);

			var success = true;
			foreach (var billingItem in billingList)
			{
				var billingInfo = Mapper.Map<BillingInfo>(billingItem);

				success &= await _billingDAL.SetCustomerBillingsDataAsync(idContact, billingInfo) > 0;
			}
			return success;
		}
	}
}
