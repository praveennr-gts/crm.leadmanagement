using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
	public class ThemeInfo : IEntity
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
