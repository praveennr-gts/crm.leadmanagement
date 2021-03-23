public partial class StoredProcedures
{
	[Microsoft.SqlServer.Server.SqlProcedure]
	public static void usp_CRM_CLR_RedisMailQueueBacklogZADD(int idClient, int IdEmail, string emailServiceUrl)
	{
		PerformRequestAndWaitForResponse(emailServiceUrl + "/RedisMailQueueBacklogZADD", string.Format("idClient={0}&idEmail={1}", idClient, IdEmail));
	}
}



