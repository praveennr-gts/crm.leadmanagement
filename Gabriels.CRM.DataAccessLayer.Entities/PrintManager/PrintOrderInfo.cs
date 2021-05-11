namespace Gabriels.CRM.DataAccessLayer.Entities.PrintManager
{
	public class PrintOrderInfo
	{
		public int IdPrintOrder { get; set; }
		public string IdPrintOrderDisplay { get; set; }
		public int ProcessStatus { get; set; }
		public string TransactionAmount { get; set; }
		public int IdDocument { get; set; }
		public string IdListing { get; set; }
		public string DocumentContent { get; set; }
		public string DocumentName { get; set; }
		public string Date { get; set; }
	}
}
