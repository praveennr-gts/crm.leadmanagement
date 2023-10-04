using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class StyleManagementBL : BaseBL, IStyleManagementBL
	{
		private const string DefaultColorSet = "[\"#001058\",\"#F0F0F8\",\"#444444\",\"#F7F7F7\",\"#000F58\",\"#F0F0F8\"]";

		private const string DefaultPresets = "[ [\"#001058\", \"#f0f0f8\", \"#444444\", \"#f7f7f7\", \"#000f58\", \"#f0f0f8\"], [\"#d2071b\", \"#ff8b95\", \"#010101\", \"#ffffff\", \"#444444\", \"#ff8b95\"], [\"#007216\", \"#b5ffd5\", \"#6f6f6f\", \"#ffffff\", \"#007216\", \"#b5ffd5\"] ]";

		private readonly IStyleManagementDAL _styleManagementDAL;

		public StyleManagementBL(IStyleManagementDAL styleManagementDAL)
		{
			_styleManagementDAL = styleManagementDAL;
		}

		public async Task<List<FontOption>> GetFontOptions(int idAppUser)
		{
			var fontOptionInfos = (await _styleManagementDAL.GetFontOptions(idAppUser)).ToList();

			if (!fontOptionInfos.Any())
			{
				return new List<FontOption>();
			}

			var fontOptions = new Dictionary<string, FontOption>();

			foreach (var fontOptionInfo in fontOptionInfos)
			{
				FontOption tempFontOption;

				if (!fontOptions.TryGetValue(fontOptionInfo.Name, out tempFontOption))
				{
					tempFontOption = new FontOption
					{
						Name = fontOptionInfo.Name
					};
				}

				if (fontOptionInfo.Type != null && fontOptionInfo.Url != null)
				{
					tempFontOption.SourceList.Add(new FontSource
					{
						Type = fontOptionInfo.Type,
						Url = fontOptionInfo.Url
					});
				}

				fontOptions[fontOptionInfo.Name] = tempFontOption;
			}

			return fontOptions.Values.ToList();
		}

		public async Task<string> GetPresets(int idAppUser)
		{
			var colorPresets = await _styleManagementDAL.GetPresets(idAppUser);
			return !string.IsNullOrWhiteSpace(colorPresets)
				? colorPresets
				: DefaultPresets;
		}

		public async Task<string> GetColorSet(int idAppUser)
		{
			var colorSet = await _styleManagementDAL.GetColorSet(idAppUser);
			return !string.IsNullOrWhiteSpace(colorSet)
				? colorSet
				: DefaultColorSet;
		}

		public async Task<bool> SetColorSet(int idAppUser, string colorSet)
		{
			var colorSetLabels = new ColorSetInfo();
			var trimmedColorSet = colorSet.Trim('[', ']');
			if (string.IsNullOrWhiteSpace(trimmedColorSet))
			{
				return await _styleManagementDAL.SetColorSet(idAppUser, colorSet, colorSetLabels) > 0;
			}

			var replacedColorSet = trimmedColorSet.Replace("\"", "");
			if (string.IsNullOrWhiteSpace(replacedColorSet))
			{
				return await _styleManagementDAL.SetColorSet(idAppUser, colorSet, colorSetLabels) > 0;
			}

			var colorSetList = replacedColorSet.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			if (colorSetList.Length == 6)
			{
				colorSetLabels = new ColorSetInfo
				{
					PrimaryColor = colorSetList[0],
					SecondaryColor = colorSetList[1],
					BackgroundAccent = colorSetList[2],
					SectionTitle = colorSetList[3],
					HeaderText = colorSetList[4],
					HeaderBackground = colorSetList[5]
				};
			}

			return await _styleManagementDAL.SetColorSet(idAppUser, colorSet, colorSetLabels) > 0;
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
			var fonts = (await _styleManagementDAL.GetFontOptions(idAppUser)).ToList();
			if (!fonts.Any())
			{
				return false;
			}

			var fontNames = fonts.Where(
					fontOption => !string.IsNullOrWhiteSpace(fontOption?.Name))
				.Select(font => font.Name).ToList();

			return fontNames.Contains(primaryFont) && fontNames.Contains(secondaryFont) &&
			       await _styleManagementDAL.SetFonts(idAppUser, $"{primaryFont},{secondaryFont}") > 0;
		}
	}
}
