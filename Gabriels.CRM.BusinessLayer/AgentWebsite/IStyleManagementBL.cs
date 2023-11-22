using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IStyleManagementBL
	{
		Task<List<FontOption>> GetFontOptionsAsync(int idAppUser);

		Task<IEnumerable<ColorCollection>> GetColorCollectionsAsync(int idAppUser, int? idCollection = null);

		Task<IEnumerable<ColorHeaderStyle>> GetColorHeaderStylesAsync(int idAppUser, int? idCollection = null,
			int? idHeaderStyle = null);

		Task<Tuple<string, IEnumerable<ColorPreset>, IEnumerable<ColorCollection>, IEnumerable<ColorHeaderStyle>>>
			GetCustomColorOptionsAsync(int idAppUser, int? idCollection = null, int? idHeaderStyle = null,
				bool? isTopPick = null);

		Task<IEnumerable<ColorPreset>> GetPresetsAsync(int idAppUser, int? idCollection = null,
			int? idHeaderStyle = null, bool? isTopPick = null);

		Task<string> GetColorSetAsync(int idAppUser);

		Task<bool> SetColorSetAsync(int idAppUser, string colorSet);

		Task<Tuple<string, string>> GetFontsAsync(int idAppUser);

		Task<bool> SetFontsAsync(int idAppUser, string primaryFont, string secondaryFont);
	}
}
