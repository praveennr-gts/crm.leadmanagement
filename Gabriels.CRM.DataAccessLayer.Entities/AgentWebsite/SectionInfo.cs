namespace Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite
{
	public class SectionInfo
	{
		public int? Id { get; set; }

		public string Title { get; set; }

		public string Key { get; set; }

		public string PreviewImage { get; set; }

		public bool IsPlaceholder { get; set; }

		public bool FixedSection { get; set; }

		public int Order { get; set; }

		public int OriginalOrder { get; set; }

		public bool Enabled { get; set; }
	}
}
