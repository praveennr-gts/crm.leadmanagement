using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;

namespace Gabriels.CRM.BusinessLayer.EWS.Getters
{
	public interface ICrmContactInfoByContactESInfoGetter
	{
		CrmContactInfo GetRecordAsync(ContactESInfo contactESInfo, int syncType);
	}
}