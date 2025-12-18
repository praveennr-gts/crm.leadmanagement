using Gabriels.CRM.DataAccessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite
{
	public class BrokerDomainInfo : DomainInfo
    {
	    public int IdAppUser { get; set; }

	    public bool IsOwnDomain { get; set; }

	    public bool IsSslEnabled { get; set; }

	    public bool IsSslAdded { get; set; }

		[Obsolete]
		public string SSLCertificateFileName { get; set; }

		[Obsolete]
		public string SSLCertificateFilePath { get; set; }

        public string PreLaunchSite { get; set; }
    }
}
