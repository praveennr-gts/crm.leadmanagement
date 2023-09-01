namespace Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite
{
	public class WidgetInfo
	{
		public int? Id { get; set; }

		public string WidgetTitle { get; set; }

		public string Title { get; set; }

		public int Rows { get; set; }

        public string SortOrder { get; set; }

        public string DisplayListings { get; set; }
    }
}
