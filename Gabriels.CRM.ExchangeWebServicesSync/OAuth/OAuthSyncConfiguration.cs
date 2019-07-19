using System;
namespace Gabriels.CRM.ExchangeWebServicesSync.OAuth
{
    public class OAuthSyncConfiguration
	{
        public string auth_uri { get; set; }
        public string token_uri { get; set; }
        public string client_secret { get; set; }
        public string client_id { get; set; }
        public string scope { get; set; }
		public string crm_oauth_path { get; set; }
	}
}