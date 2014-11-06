using System;
namespace Gabriels.CRM.LeadManagement
{
    public class GoogleSyncResponse
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string refresh_token { get; set; }
    }
    public class GoogleSyncConfiguration
    {
        public string auth_uri { get; set; }
        public string token_uri { get; set; }
        public string client_email { get; set; }
        public string client_x509_cert_url { get; set; }
        public string client_secret { get; set; }
        public string client_id { get; set; }
        public string auth_provider_x509_cert_url { get; set; }

    }
}