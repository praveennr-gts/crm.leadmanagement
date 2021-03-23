public partial class StoredProcedures
{
	[Microsoft.SqlServer.Server.SqlProcedure]
	public static void usp_CRM_CLR_RedisDripEmailBacklogLPUSH(int idClient, int idDripEmail, string emailServiceUrl)
	{
		PerformRequestAndWaitForResponse(emailServiceUrl + "/RedisDripEmailBacklogLPUSH", string.Format("idClient={0}&idDripEmail={1}", idClient, idDripEmail));
	}
}



