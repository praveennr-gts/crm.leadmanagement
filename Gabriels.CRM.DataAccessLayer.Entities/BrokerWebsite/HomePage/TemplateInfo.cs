using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage
{
	public class TemplateInfo
	{
		public int TemplateId { get; set; }
		public string PrimaryColor { get; set; }
		public string SecondaryColor { get; set; }
		public string TertiaryColor { get; set; }
		public string AccentColor { get; set; }
		public string PrimaryFont { get; set; }
		public string SecondaryFont { get; set; }
		public int? IdCategory { get; set; }
		public string Title { get; set; }
		public bool? UserTheme { get; set; }
		public bool IsCurrentTemplate { get; set; }
		public DateTime? DateCreated { get; set; }
		public int? DateUpdated { get; set; }
		public DateTime? DateActivated { get; set; }
		public string Sections { get; set; }
		public string PreviewImage { get; set; }
	}
}
