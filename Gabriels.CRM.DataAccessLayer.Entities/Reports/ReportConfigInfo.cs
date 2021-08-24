namespace Gabriels.CRM.DataAccessLayer.Entities.Reports
{
	public class ReportConfigInfo
	{
		public string StoredProcedureParams { get; set; }
		public string ReportName { get; set; }
		public string StoredProcedureName { get; set; }
		public string ReportGroupName { get; set; }
		public int? IdReport { get; set; }
		public bool? AutoPopulate { get; set; }
	}
}
