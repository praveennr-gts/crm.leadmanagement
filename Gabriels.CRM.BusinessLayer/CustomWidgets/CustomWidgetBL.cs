using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.CustomWidgets;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.CustomWidget;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.CustomWidgets
{
    public class CustomWidgetBL : BaseBL, ICustomWidgetBL
    {
        private readonly ICustomWidgetDAL _customWidgetDAL;
        private readonly IApplicationUserProvider _applicationUserProvider;

        public CustomWidgetBL(ICustomWidgetDAL customWidgetDAL, IApplicationUserProvider applicationUserProvider)
        {
            _customWidgetDAL = customWidgetDAL;
            _applicationUserProvider = applicationUserProvider;
        }

        public async Task<CustomWidget> GetCustomWidgetByIdWidgetTemplateAsnyc(int idWidgetTemplate)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            var result = await _customWidgetDAL.GetCustomWidgetByIdWidgetTemplateAsnyc(user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup, idWidgetTemplate);

            var customWidget = Mapper.Map<CustomWidget>(result);

            return customWidget;
        }

        public async Task<IEnumerable<CustomWidget>> GetCustomWidgetConfigurationsAsnyc()
        {
            var user = _applicationUserProvider.GetApplicationUser();
            var result = await _customWidgetDAL.GetCustomWidgetConfigurationsAsnyc(user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup);

            var customWidgets = Mapper.Map<IEnumerable<CustomWidget>>(result);

            if (customWidgets == null || !customWidgets.Any())
            {
                return new List<CustomWidget>();
            }

            return customWidgets;
        }

        public async Task<bool> UpdateCustomWidgetbyIdAsync(int idCustomWidget, string widgetConfiguration)
        {
            var success = true;
            var result = await _customWidgetDAL.UpdateCustomWidgetbyIdAsync(idCustomWidget, widgetConfiguration);
            success = result > 0;
            return success;
        }
    }
}
