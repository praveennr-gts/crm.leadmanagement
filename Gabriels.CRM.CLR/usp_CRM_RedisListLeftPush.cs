using Gabriels.CRM.CLR.RedisProxy;

public partial class StoredProcedures
{
    [Microsoft.SqlServer.Server.SqlProcedure]
    public static void usp_CRM_RedisListLeftPush(string host, int port, string key, string value)
    {
		RedisProxy.ListLeftPush(host, port, key, value);
    }
}
