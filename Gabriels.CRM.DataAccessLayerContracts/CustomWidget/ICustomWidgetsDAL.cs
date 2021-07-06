using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.CustomWidgets;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.CustomWidget
{
    [Intercept(InterceptorService.Security)]
    public interface ICustomWidgetDAL
    {
        Task<IEnumerable<CustomWidgetInfo>> GetCustomWidgetConfigurationsAsnyc(int idAccount, int idAccountGroup);
        Task<CustomWidgetInfo> GetCustomWidgetByIdWidgetTemplateAsnyc(int idAccount, int idAccountGroup,int IdWidgetTemplate);
        Task<int> UpdateCustomWidgetbyIdAsync(int IdCustomWidget, string WidgetConfiguration);
    }
}
