using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IStyleManagementDAL
	{
		Task<IEnumerable<FontOptionInfo>> GetFontOptionsAsync(int idAppUser);

		Task<IEnumerable<ColorHeaderStyleInfo>> GetColorHeaderStylesAsync(int idAppUser, int? idCollection = null, int? idHeaderStyle = null);	

		Task<IEnumerable<ColorCollectionInfo>> GetColorCollectionsAsync(int idAppUser, int? idCollection = null);

		Task<IEnumerable<ColorPresetInfo>> GetColorPresetsAsync(int idAppUser, int? idCollection = null, int? idHeaderStyle = null, bool? isTopPick = null);

		Task<string> GetColorSetAsync(int idAppUser);

		Task<int> SetColorSetAsync(int idAppUser, string colorSet, ColorSetInfo colorSetLabels);

		Task<string> GetFontsAsync(int idAppUser);

		Task<int> SetFontsAsync(int idAppUser, string fonts);
	}
}
