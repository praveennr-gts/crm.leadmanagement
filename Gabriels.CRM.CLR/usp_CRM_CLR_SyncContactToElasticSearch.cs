public partial class StoredProcedures
{
	[Microsoft.SqlServer.Server.SqlProcedure]
	public static void usp_CRM_CLR_SyncContactToElasticSearch(int idContactChangeLog, int idContact, string action, string applicationServiceUrl)
	{
		PerformRequestAndWaitForResponse(applicationServiceUrl, string.Format("idContactChangeLog={0}&idContact={1}&action={2}", idContactChangeLog, idContact, action));
	}
}



