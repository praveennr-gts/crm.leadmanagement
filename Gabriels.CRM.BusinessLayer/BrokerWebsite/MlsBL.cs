using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public class MlsBL : BaseBL, IMlsBL
    {
        private readonly IMlsDAL _mlsDAL;
        private readonly int _idAppUser;

        public MlsBL(IMlsDAL mlsDAL,
            IApplicationUserProvider applicationUserProvider)
        {
            _mlsDAL = mlsDAL;
            _idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
        }

        public async Task<bool> AddOfficeAsync(int idMLS, List<StringValue> idOffices)
            => await _mlsDAL.SaveOfficeAsync(_idAppUser, idMLS, Mapper.Map<List<StringValueInfo>>(idOffices), true) > 0;

        public async Task<bool> DeleteOfficeAsync(string idOffice)
        {
            var idOffices = new List<StringValueInfo> { new StringValueInfo { Value = idOffice } };
            return await _mlsDAL.SaveOfficeAsync(_idAppUser, null, idOffices, null, true) > 0;
        }

        public async Task<bool> UpdateOfficeAsync(int idMLS, string idOffice, bool officeStatus)
        {
            var idOffices = new List<StringValueInfo> { new StringValueInfo { Value = idOffice } };
            return await _mlsDAL.SaveOfficeAsync(_idAppUser, idMLS, idOffices, officeStatus) > 0;
        }

        public async Task<bool> UpdateOfficeStatusAsync(string idOffice, bool officeStatus)
        {
            var idOffices = new List<StringValueInfo> { new StringValueInfo { Value = idOffice } };
            return await _mlsDAL.SaveOfficeAsync(_idAppUser, null, idOffices, officeStatus) > 0;
        }
    }
}
