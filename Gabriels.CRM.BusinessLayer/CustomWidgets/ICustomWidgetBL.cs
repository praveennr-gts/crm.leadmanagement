using Gabriels.CRM.BusinessLayer.Entities.CustomWidgets;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.CustomWidgets
{
	public interface ICustomWidgetBL
	{
		Task<IEnumerable<CustomWidget>> GetCustomWidgetConfigurationsAsync();
		Task<CustomWidget> GetCustomWidgetByIdWidgetTemplateAsync(int idWidgetTemplate);
		Task<bool> UpdateCustomWidgetbyIdAsync(int idCustomWidget, string widgetConfiguration);
	}
}
