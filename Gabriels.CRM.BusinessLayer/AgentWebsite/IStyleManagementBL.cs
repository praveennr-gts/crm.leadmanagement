using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IStyleManagementBL
	{
		string[] GetFontOptions();

		Task<List<FontOption>> GetFontOptions(int idAppUser);

		Task<string> GetPresets(int idAppUser);

		Task<string> GetColorSet(int idAppUser);

		Task<bool> SetColorSet(int idAppUser, string colorSet);

		Task<Tuple<string, string>> GetFonts(int idAppUser);

		Task<bool> SetFonts(int idAppUser, string primaryFont, string secondaryFont);
	}
}
