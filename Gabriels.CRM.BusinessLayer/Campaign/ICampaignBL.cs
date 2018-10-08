using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Campaign
{
	public interface ICampaignBL
	{
		Task<bool> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime);
	}
}