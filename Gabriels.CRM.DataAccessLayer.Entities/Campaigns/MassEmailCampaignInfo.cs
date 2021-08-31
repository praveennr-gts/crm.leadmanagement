using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Campaigns
{
	public class MassEmailCampaignInfo : CampaignInfo
	{
		public int ProcessStatus { get; set; }
		public string ScheduledDateTime { get; set; }
		public string PublicAccessToken { get; set; }
	}
}
