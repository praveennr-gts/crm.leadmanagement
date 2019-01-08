using StackExchange.Redis;

namespace Gabriels.CRM.CLR.RedisProxy
{
	public static class RedisProxy
    {
		public static void ListLeftPush(string host, int port, string key, string value){
			using (var redis = ConnectionMultiplexer.Connect(@"{host}:{port}")){
				var database = redis.GetDatabase();
				database.ListLeftPush(key, value);
			}
		}
    }
}
