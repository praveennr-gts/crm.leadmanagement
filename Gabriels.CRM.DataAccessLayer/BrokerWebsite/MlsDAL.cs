using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.BrokerWebsite
{
    public class MlsDAL : BaseDataAccessLayer, IMlsDAL
    {
        public MlsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
            IQueryStatsMessageProvider queryStatsMessageProvider)
            : base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<int> SaveOfficeAsync(int idAppUser,
            int? idMLS, List<StringValueInfo> idOffices, bool? officeStatus, bool isDeleted = false)
            => await ExecuteAsync("usp_CRM_BrokerWebsite_SaveMLSOffices", new
            {
                IdAppUser = idAppUser,
                IdMLS = idMLS,
                IdOffices = (idOffices ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
                OfficeStatus = officeStatus,
                IsDeleted = isDeleted
            });

        public async Task<string> GetMLSOfficesAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsite_GetMLSOffices", new
            {
                IdAppUser = idAppUser
            });
    }
}
