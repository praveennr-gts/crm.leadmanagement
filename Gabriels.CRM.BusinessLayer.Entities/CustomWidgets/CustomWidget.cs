using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.CustomWidgets
{
   public class CustomWidget  : IBusinessEntity
    {
        public int IdCustomWidget { get; set; }
        public int IdCustomWidgetTemplate { get; set; }
        public string Name { get; set; }
        public string DefaultConfiguration { get; set; }
        public string WidgetConfiguration { get; set; }
    }
}
