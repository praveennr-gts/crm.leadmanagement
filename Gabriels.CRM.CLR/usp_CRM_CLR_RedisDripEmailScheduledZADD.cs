using System;

public partial class StoredProcedures
{
	[Microsoft.SqlServer.Server.SqlProcedure]
	public static void usp_CRM_CLR_RedisDripEmailScheduledZADD(int idClient, int idDripEmail, DateTime scheduledDateTime, string emailServiceUrl)
	{
		var score = (int)scheduledDateTime.ToUniversalTime().Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		PerformRequestAndWaitForResponse(emailServiceUrl + "/RedisDripEmailScheduledZADD", string.Format("idClient={0}&idDripEmail={1}&score={2}", idClient, idDripEmail, score));
	}
}



