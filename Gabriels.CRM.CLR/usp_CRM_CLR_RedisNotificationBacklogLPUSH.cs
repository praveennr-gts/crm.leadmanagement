public partial class StoredProcedures
{
	[Microsoft.SqlServer.Server.SqlProcedure]
	public static void usp_CRM_CLR_RedisNotificationBacklogLPUSH(int idClient, int idNotificationEmail, string fileServiceUrl)
	{
		Common(fileServiceUrl + "/RedisNotificationBacklogLPUSH", string.Format("idClient={0}&idNotificationEmail={1}", idClient, idNotificationEmail));
	}
}



