using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
	public class Theme : IBusinessEntity
	{
		public string IdTheme { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public string ThemeGroup { get; set; }
		public string PreviewImageUrl { get; set; }
		public string Font { get; set; }
		public string ThemeFlag { get; set; }
	}
}
