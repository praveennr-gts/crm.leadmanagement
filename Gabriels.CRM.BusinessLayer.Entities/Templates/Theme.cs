using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
	public class Theme : IBusinessEntity
	{
		public string id { get; set; }
		public string title { get; set; }
		public string description { get; set; }
		public string themeGroup { get; set; }
		public string img { get; set; }
		public string font { get; set; }
		public string ThemeFlag { get; set; }
	}
}