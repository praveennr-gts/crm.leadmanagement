using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class StyleManagementBL : BaseBL, IStyleManagementBL
	{
		private string[] ColorPresets { get; }

		private string[] FontOptions { get; }

		private readonly IStyleManagementDAL _styleManagementDAL;

		public StyleManagementBL(IStyleManagementDAL styleManagementDAL)
		{
			_styleManagementDAL = styleManagementDAL;
			ColorPresets = new string[]
			{
				"[\"#cccccc\", \"#cc3333\", \"#994583\", \"#123456\", \"#654321\", \"#223344\"]",
				"[\"#cccccc\", \"#cc3333\", \"#994583\", \"#123456\", \"#654321\", \"#223344\"]",
				"[\"#cccccc\", \"#cc3333\", \"#994583\", \"#123456\", \"#654321\", \"#223344\"]",
				"[\"#cccccc\", \"#cc3333\", \"#994583\", \"#123456\", \"#654321\", \"#223344\"]"
			};
			FontOptions = new string[]
				{ "Arial", "Montserrat", "Open Sans", "Roboto", "Tahoma", "Times New Roman", "Verdana" };
		}

		public string[] GetFontOptions()
		{
			return FontOptions;
		}

		public string[] GetPresets()
		{
			return ColorPresets;
		}

		public async Task<string> GetColorSet(int idAppUser)
		{
			return await _styleManagementDAL.GetColorSet(idAppUser);
		}

		public async Task<bool> SetColorSet(int idAppUser, string colorSet)
		{
			return await _styleManagementDAL.SetColorSet(idAppUser, colorSet) > 0;
		}

		public async Task<Tuple<string, string>> GetFonts(int idAppUser)
		{
			var result = await _styleManagementDAL.GetFonts(idAppUser);
			if (string.IsNullOrWhiteSpace(result))
			{
				return new Tuple<string, string>(null, null);
			}

			if (!result.Contains(","))
			{
				return new Tuple<string, string>(result, null);
			}

			var fonts = result.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			return fonts.Length > 1
				? new Tuple<string, string>(fonts[0], fonts[1])
				: fonts.Length == 1
					? new Tuple<string, string>(fonts[0], null)
					: new Tuple<string, string>(null, null);
		}
		
		public async Task<bool> SetFonts(int idAppUser, string primaryFont, string secondaryFont)
		{
			return FontOptions.Contains(primaryFont) && 
			       FontOptions.Contains(secondaryFont) &&
			       await _styleManagementDAL.SetFonts(idAppUser, $"{primaryFont},{secondaryFont}") > 0;
		}
	}
}
