using Gabriels.CRM.BusinessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
    public class AgentDomain : Domain
    {
        public string SubDomainName { get; set; }

        public bool IsYourDomain { get; set; }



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
