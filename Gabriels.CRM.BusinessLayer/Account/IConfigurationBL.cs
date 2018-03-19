using Gabriels.CRM.BusinessLayer.Entities.Account;
using Newtonsoft.Json.Linq;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public interface IConfigurationBL
	{
		string GetJsonConfiguration(Configuration configuration);

		Configuration GetConfiguration(string configuration = "{}",
			JToken leadType = null,
			JToken leadFlag = null,
			JToken leadStatus = null,
			JToken templates = null,
			int idAccountGroup = -1, int idAccount = -1);

		bool IsConfigurationFeatureEnabled(Configuration configuration, string key);

		bool ExistsKeyInConfiguration(Configuration configuration, string key);
	}
}