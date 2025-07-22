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

		public async Task<string> GetMLSOfficesAsync(int idWebsite)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsite_GetMLSOffices", new
			{
				IdWebsite = idWebsite
			});

        public async Task<int> SaveMlsAsync(int idWebsite, int idMls, string mlsName, bool isNewMls = false)
            => await ExecuteAsync("usp_CRM_BrokerWebsite_SaveMLS", new
            {
                IdWebsite = idWebsite,
                IdMLS = idMls,
                MlsName = mlsName,
                IsNewMls = isNewMls
            });

        public async Task<int> DeleteMlsAsync(int idWebsite, int idMls)
            => await ExecuteAsync("usp_CRM_BrokerWebsite_DeleteMLS", new
            {
                IdWebsite = idWebsite,
                IdMLS = idMls
            });

        public async Task<int> SetMlsActiveStatusAsync(int idWebsite, int idMls, bool isActive)
            => await ExecuteAsync("usp_CRM_BrokerWebsite_SetMlsActiveStatus", new
            {
                IdWebsite = idWebsite,
                IdMLS = idMls,
                IsActive = isActive
            });

        public async Task<int> SetMlsAsApprovedAsync(int idWebsite, int idMls)
            => await ExecuteAsync("usp_CRM_BrokerWebsite_MLS_SetAsApproved", new
            {
                IdWebsite = idWebsite,
                IdMLS = idMls
            });
    }
}
