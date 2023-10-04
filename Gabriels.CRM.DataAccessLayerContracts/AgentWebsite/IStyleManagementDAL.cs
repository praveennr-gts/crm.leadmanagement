using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IStyleManagementDAL
	{
		Task<IEnumerable<FontOptionInfo>> GetFontOptions(int idAppUser);

		Task<string> GetPresets(int idAppUser);

		Task<string> GetColorSet(int idAppUser);

		Task<int> SetColorSet(int idAppUser, string colorSet, ColorSetInfo colorSetLabels);

		Task<string> GetFonts(int idAppUser);

		Task<int> SetFonts(int idAppUser, string fonts);
	}
}
