using System;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class ConfigurationBL : IConfigurationBL
	{
		public string GetJsonConfiguration(Configuration configuration)
		{
			return configuration != null ? JsonConvert.SerializeObject(configuration.Current) : "null";
		}

		public Configuration GetConfiguration(string configuration = "{}",
			JToken leadType = null,
			JToken leadFlag = null,
			JToken leadStatus = null,
			JToken templates = null,
			int idAccountGroup = -1, int idAccount = -1)
		{
			// parse the seed configuration
			var configurationJson = JObject.Parse(configuration);

			// if account and account group are specified
			if (idAccount > -1 && idAccountGroup > -1)
			{
				configurationJson.Add("leadType", leadType);
				configurationJson.Add("leadFlag", leadFlag);
				configurationJson.Add("leadStatus", leadStatus);
			}

			// add website custom templates if they exist
			if (templates != null)
			{
				configurationJson.Add("templates", templates);
			}

			// get the default configuration JSON
			var defaultConfigurationJson = JObject.FromObject(Configuration.DefaultConfiguration);

			// merge account features with user features
			defaultConfigurationJson.Merge(configurationJson, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Union });

			// return the current configuration
			return new Configuration { Current = defaultConfigurationJson.ToObject<Dictionary<string, object>>() };
		}

		public bool IsConfigurationFeatureEnabled(Configuration configuration, string key)
		{
			return ExistsKeyInConfiguration(configuration, key) && Convert.ToBoolean(configuration.Current[key]);
		}

		public bool ExistsKeyInConfiguration(Configuration configuration, string key)
		{
			return configuration != null && configuration.Current.ContainsKey(key);
		}
	}
}
