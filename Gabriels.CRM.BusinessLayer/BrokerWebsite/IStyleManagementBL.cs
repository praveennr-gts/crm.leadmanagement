using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IStyleManagementBL
	{
		Task<string> GetStyleSectionAsync();

		Task<bool> SetStyleSectionAsync(string styleSection);
	}
}
