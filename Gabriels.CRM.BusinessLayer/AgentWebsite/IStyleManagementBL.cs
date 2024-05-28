using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IStyleManagementBL
	{
		Task<List<FontOption>> GetFontOptionsAsync(int idAppUser, bool isAgent = true);

		Task<IEnumerable<ColorCollection>> GetColorCollectionsAsync(
			int idAppUser, int? idCollection = null, bool isAgent = true);

		Task<IEnumerable<ColorHeaderStyle>> GetColorHeaderStylesAsync(
			int idAppUser, int? idCollection = null, int? idHeaderStyle = null, bool isAgent = true);

		Task<Tuple<string, IEnumerable<ColorPreset>, IEnumerable<ColorCollection>, IEnumerable<ColorHeaderStyle>>>
			GetCustomColorOptionsAsync(int idAppUser, int? idCollection = null, int? idHeaderStyle = null,
				bool? isTopPick = null, bool isAgent = true);

		Task<IEnumerable<ColorPreset>> GetPresetsAsync(int idAppUser, int? idCollection = null,
			int? idHeaderStyle = null, bool? isTopPick = null, bool isAgent = true);

		Task<string> GetColorSetAsync(int idAppUser, bool isAgent = true);

		Task<bool> SetColorSetAsync(int idAppUser, string colorSet, bool isAgent = true);

		Task<Tuple<string, string>> GetFontsAsync(int idAppUser, bool isAgent = true);

		Task<bool> SetFontsAsync(int idAppUser, string primaryFont, string secondaryFont, bool isAgent = true);
	}
}
