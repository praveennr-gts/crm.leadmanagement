using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IMlsBL
	{
		Task<bool> AddOfficeAsync(int idMLS, List<StringValue> idOffices);

		Task<bool> DeleteOfficeAsync(string idOffice);

		Task<bool> UpdateOfficeAsync(int idMLS, string idOffice, bool officeStatus);

		Task<bool> UpdateOfficeStatusAsync(string idOffice, bool officeStatus);

		Task<bool> SaveMlsAsync(int idMls, string mlsName, bool isNewMls);

		Task<bool> DeleteMlsAsync(int idMls);

		Task<bool> SetMlsActiveStatusAsync(int idMls, bool isActive);

		Task<bool> SetMlsAsApprovedAsync(string adminAPIUrl, int idWebsite, int idMls);

		Task<bool> IsMlsApproved(string adminAPIUrl, int idWebsite, int idMls);

		Task<IEnumerable<Mls>> GetMLSWithoutSelectedOfficesAsync();
	}
}
