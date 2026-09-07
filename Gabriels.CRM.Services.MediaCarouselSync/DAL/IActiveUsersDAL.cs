using Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.DAL
{
	/// <summary>
	/// The list of agents and brokers eligible for the nightly Media Carousel reconciliation.
	/// </summary>
	public interface IActiveUsersDAL
	{
		Task<IEnumerable<ActiveAppUserInfo>> GetActiveAgentsAndBrokersAsync();
	}
}
