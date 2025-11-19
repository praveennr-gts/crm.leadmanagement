using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
	public interface IMlsDAL
	{
		Task<int> SaveOfficeAsync(int idAppUser, int? idMLS, List<StringValueInfo> officeIds, 
			bool? officeStatus, bool isDeleted = false);

		Task<string> GetMLSOfficesAsync(int idWebsite);

		Task<int> SaveMlsAsync(int idWebsite, int idMls, string mlsName, bool isNewMls = false);

		Task<int> DeleteMlsAsync(int idWebsite, int idMls);

		Task<int> SetMlsActiveStatusAsync(int idWebsite, int idMls, bool isActive);

		Task<int> SetMlsAsApprovedAsync(int idWebsite, int idMls);

		Task<IEnumerable<MlsInfo>> GetMLSWithoutSelectedOfficesAsync(int idAppUser);
	}
}
