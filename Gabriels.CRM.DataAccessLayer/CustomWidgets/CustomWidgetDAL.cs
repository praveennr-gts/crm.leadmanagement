using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.CustomWidgets;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.CustomWidget;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.CustomWidgets
{

    class CustomWidgetDAL : BaseDataAccessLayer, ICustomWidgetDAL
    {
        public CustomWidgetDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) :
            base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<IEnumerable<CustomWidgetInfo>> GetCustomWidgetConfigurationsAsnyc(int idAccount, int idAccountGroup)
        {
            return await QueryAsync<CustomWidgetInfo>("usp_CRM_GetCustomWidgets", new
            {
                IdAccount = idAccount,
                IdAccountGroup = idAccountGroup
            });
        }

        public async Task<CustomWidgetInfo> GetCustomWidgetByIdWidgetTemplateAsnyc(int idAccount, int idAccountGroup,int idWidgetTemplate)
        {
            return await QueryFirstOrDefaultAsync<CustomWidgetInfo>("usp_CRM_GetCustomWidgetConfigurationByIdWidgetTemplate", new
            {
                IdAccount = idAccount,
                IdAccountGroup = idAccountGroup,
                IdWidgetTemplate = idWidgetTemplate 
            });
        }

        public async Task<int> UpdateCustomWidgetbyIdAsync(int idCustomWidget, string widgetConfiguration)
        {
            return await ExecuteAsync("usp_CRM_UpdateCustomWidgetConfigurationById", new
            {
                IdCustomWidget = idCustomWidget,
                WidgetConfiguration = widgetConfiguration
            });
        }


    }
}
