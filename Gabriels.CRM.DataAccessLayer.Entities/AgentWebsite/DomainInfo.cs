namespace Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite
{
    public class DomainInfo
    {
        public string DomainName { get; set; }

        public string SubDomainName { get; set; }

		public bool SSLCertificate { get; set; }

        public bool IsYourDomain { get; set; }
    }
}
