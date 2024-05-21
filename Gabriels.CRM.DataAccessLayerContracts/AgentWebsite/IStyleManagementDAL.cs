using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IStyleManagementDAL
	{
		Task<IEnumerable<FontOptionInfo>> GetFontOptionsAsync(int idAppUser, bool isAgent = true);

		Task<IEnumerable<ColorHeaderStyleInfo>> GetColorHeaderStylesAsync(
			int idAppUser, int? idCollection = null, int? idHeaderStyle = null, bool isAgent = true);

		Task<IEnumerable<ColorCollectionInfo>> GetColorCollectionsAsync(
			int idAppUser, int? idCollection = null, bool isAgent = true);

		Task<IEnumerable<ColorPresetInfo>> GetColorPresetsAsync(int idAppUser, int? idCollection = null,
			int? idHeaderStyle = null, bool? isTopPick = null, bool isAgent = true);

		Task<string> GetColorSetAsync(int idAppUser, bool isAgent = true);

		Task<int> SetColorSetAsync(int idAppUser, string colorSet, ColorSetInfo colorSetLabels, bool isAgent = true);

		Task<string> GetFontsAsync(int idAppUser, bool isAgent = true);

		Task<int> SetFontsAsync(int idAppUser, string fonts, bool isAgent = true);
	}
}
