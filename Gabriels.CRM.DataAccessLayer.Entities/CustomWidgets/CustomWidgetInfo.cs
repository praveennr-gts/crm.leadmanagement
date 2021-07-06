using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.CustomWidgets
{
    public class CustomWidgetInfo : IEntity
    {
        public int IdCustomWidget { get; set; }
        public int IdCustomWidgetTemplate { get; set; }
        public string Name { get; set; }
        public string DefaultConfiguration { get; set; }
        public string WidgetConfiguration { get; set; }
    }
}
