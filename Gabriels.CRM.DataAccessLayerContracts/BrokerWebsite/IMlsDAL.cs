using Gabriels.CRM.DataAccessLayer.Entities.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
    public interface IMlsDAL
    {
        Task<int> SaveOfficeAsync(int idAppUser,
            int? idMLS, List<StringValueInfo> officeIds, bool? officeStatus, bool isDeleted = false);

        Task<string> GetMLSOfficesAsync(int idAppUser);
    }
}
