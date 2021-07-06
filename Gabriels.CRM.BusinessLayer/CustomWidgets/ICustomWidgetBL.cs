using Gabriels.CRM.BusinessLayer.Entities.CustomWidgets;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.CustomWidgets
{
    public interface ICustomWidgetBL
    {
        Task<IEnumerable<CustomWidget>> GetCustomWidgetConfigurationsAsnyc();
        Task<CustomWidget> GetCustomWidgetByIdWidgetTemplateAsnyc(int idWidgetTemplate);
        Task<bool> UpdateCustomWidgetbyIdAsync(int idCustomWidget, string widgetConfiguration);
    }
}
