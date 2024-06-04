using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite
{
    public class BrokerDomainInfo : DomainInfo
    {
        public string SSLCertificateFileName { get; set; }

        public string SSLCertificateFilePath { get; set; }
    }
}
