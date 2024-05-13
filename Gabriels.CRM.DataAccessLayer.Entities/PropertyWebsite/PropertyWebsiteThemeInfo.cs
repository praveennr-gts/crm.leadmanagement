using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite
{
	public class PropertyWebsiteThemeInfo : IEntity
	{
		public int IdPropertyWebsiteTheme { get; set; }
		public string ThemeName { get; set; }
		public string PreviewURL { get; set; }
		public string PreviewThumbnail { get; set; }
		public string PrimaryColor { get; set; }
	}
}
