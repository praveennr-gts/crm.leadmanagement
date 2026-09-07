using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.BL
{
	public interface IActiveUsersBL
	{
		Task<IEnumerable<ActiveAppUser>> GetActiveAgentsAndBrokersAsync();
	}
}
