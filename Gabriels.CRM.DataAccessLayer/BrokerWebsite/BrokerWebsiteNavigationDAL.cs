using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.BrokerWebsite
{
    public class BrokerWebsiteNavigationDAL : BaseDataAccessLayer, IBrokerWebsiteNavigationDAL
    {
        public BrokerWebsiteNavigationDAL(ISqlConfigurationProvider sqlConfigurationProvider,
            IQueryStatsMessageProvider queryStatsMessageProvider)
            : base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<string> GetNavigationAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsiteNavigation_GetNavigation", new
            {
                IdAppUser = idAppUser
            });

        public async Task<int> SaveNavigationAsync(int idAppUser, string currentPages)
            => await ExecuteAsync("usp_CRM_BrokerWebsiteNavigation_SaveNavigation", new
            {
                IdAppUser = idAppUser,
                CurrentPages = currentPages
            });

        public async Task<IEnumerable<CustomPageInfo>> GetCustomPageAsync(
            int idAppUser, int? pageId)
        {
            var storedProcedure = "usp_CRM_BrokerWebsiteNavigation_GetCustomPages";
            if (pageId.HasValue)
            {
                return await QueryAsync<CustomPageInfo>(storedProcedure, new
                {
                    IdAppUser = idAppUser,
                    PageId = pageId
                });
            }

            return await QueryAsync<CustomPageInfo>(storedProcedure, new
            {
                IdAppUser = idAppUser
            });
        }

        public async Task<int> SaveCustomPageAsync(int idAppUser, CustomPageInfo customPageInfo)
            => customPageInfo == null
                ? -1
                : await ExecuteAsync("usp_CRM_BrokerWebsiteContent_SaveCustomPages", new
                {
                    IdAppUser = idAppUser,
                    CustomPages = new List<CustomPageInfo> { customPageInfo }
                        .AsTableValuedParameter(
                            TVPType.CustomPage,
                            TVPColumnDefinition.CustomPageType)
                });

        public async Task<int> RemoveCustomPageAsync(int idAppUser, int pageId)
            => await ExecuteAsync("usp_CRM_BrokerWebsiteContent_RemoveCustomPage", new
            {
                IdAppUser = idAppUser,
                PageId = pageId
            });

        public async Task<string> GetCustomPageMetaAsync(int idAppUser, int pageId)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsiteNavigation_GetCustomPageMeta", new
            {
                IdAppUser = idAppUser,
                PageId = pageId
            });

        public async Task<int> SetCustomPageMetaAsync(int idAppUser, int pageId, string meta)
            => await ExecuteAsync("usp_CRM_BrokerWebsiteNavigation_SetCustomPageMeta", new
            {
                IdAppUser = idAppUser,
                PageId = pageId,
                Meta = meta
            });

        public async Task<CustomPageInfo> SaveCustomPageWithResponseAsync(int idAppUser, CustomPageInfo customPageInfo)
            => await QueryFirstOrDefaultAsync<CustomPageInfo>("usp_CRM_BrokerWebsiteContent_SaveCustomPageWithResponse", new
            {
                IdAppUser = idAppUser,
                customPageInfo.Id,
                customPageInfo.Title,
                customPageInfo.Text,
                customPageInfo.Enabled,
                LastUpdated = customPageInfo.LastUpdated ?? DateTime.Now,
                customPageInfo.PreviewUrl,
                customPageInfo.Uuid,
            });

        public async Task<IEnumerable<VendorPageInfo>> GetVendorPagesAsync(int idAppUser, int? idSource = null)
            => await QueryAsync<VendorPageInfo>("usp_CRM_BrokerWebsiteContent_GetCustomPagesLibrary", new
            {
                IdAppUser = idAppUser,
                IdSource = idSource
            });
    }
}
