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

		private readonly IStyleManagementDAL _styleManagementDAL;

		public StyleManagementBL(IStyleManagementDAL styleManagementDAL)
		{
			_styleManagementDAL = styleManagementDAL;
		}

		public async Task<List<FontOption>> GetFontOptionsAsync(int idAppUser, bool isAgent = true)
		{
			var fontOptionInfos = (await _styleManagementDAL.GetFontOptionsAsync(idAppUser, isAgent)).ToList();

			if (!fontOptionInfos.Any())
			{
				return new List<FontOption>();
			}

			var fontOptions = new Dictionary<string, FontOption>();

			foreach (var fontOptionInfo in fontOptionInfos)
			{

				if (!fontOptions.TryGetValue(fontOptionInfo.Name, out var tempFontOption))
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

		public async Task<IEnumerable<ColorCollection>> GetColorCollectionsAsync(
			int idAppUser, int? idCollection = null, bool isAgent = true)
		{
			var result = await _styleManagementDAL.GetColorCollectionsAsync(idAppUser, idCollection, isAgent);
			return Mapper.Map<IEnumerable<ColorCollection>>(result);
		}

		public async Task<IEnumerable<ColorHeaderStyle>> GetColorHeaderStylesAsync(
			int idAppUser, int? idCollection = null, int? idHeaderStyle = null, bool isAgent = true)
		{
			var result = await _styleManagementDAL.GetColorHeaderStylesAsync(
				idAppUser, idCollection, idHeaderStyle, isAgent);
			return Mapper.Map<IEnumerable<ColorHeaderStyle>>(result);
		}

		public async Task<Tuple<string, IEnumerable<ColorPreset>, IEnumerable<ColorCollection>,
			IEnumerable<ColorHeaderStyle>>> GetCustomColorOptionsAsync(int idAppUser, int? idCollection = null,
			int? idHeaderStyle = null, bool? isTopPick = null, bool isAgent = true)
		{
			var colorSet = await GetColorSetAsync(idAppUser, isAgent);
			var presets = await GetPresetsAsync(idAppUser, idCollection, idHeaderStyle, isTopPick, isAgent);
			var collections = await GetColorCollectionsAsync(idAppUser, idCollection, isAgent);
			var headerStyles = await GetColorHeaderStylesAsync(idAppUser, idCollection, idHeaderStyle, isAgent);

			return new Tuple<string, IEnumerable<ColorPreset>, IEnumerable<ColorCollection>,
				IEnumerable<ColorHeaderStyle>>(colorSet, presets, collections, headerStyles);
		}

		public async Task<IEnumerable<ColorPreset>> GetPresetsAsync(int idAppUser, int? idCollection = null,
			int? idHeaderStyle = null, bool? isTopPick = null, bool isAgent = true)
		{
			var result = await _styleManagementDAL.GetColorPresetsAsync(
				idAppUser, idCollection, idHeaderStyle, isTopPick, isAgent);
			return Mapper.Map<IEnumerable<ColorPreset>>(result);
		}

		public async Task<string> GetColorSetAsync(int idAppUser, bool isAgent = true)
		{
			var colorSet = await _styleManagementDAL.GetColorSetAsync(idAppUser, isAgent);
			return !string.IsNullOrWhiteSpace(colorSet)
				? colorSet
				: DefaultColorSet;
		}

		public async Task<bool> SetColorSetAsync(int idAppUser, string colorSet, bool isAgent = true)
		{
			var colorSetLabels = new ColorSetInfo();
			var trimmedColorSet = colorSet.Trim('[', ']');
			if (string.IsNullOrWhiteSpace(trimmedColorSet))
			{
				return await _styleManagementDAL.SetColorSetAsync(idAppUser, colorSet, colorSetLabels, isAgent) > 0;
			}

			var replacedColorSet = trimmedColorSet.Replace("\"", "");
			if (string.IsNullOrWhiteSpace(replacedColorSet))
			{
				return await _styleManagementDAL.SetColorSetAsync(idAppUser, colorSet, colorSetLabels, isAgent) > 0;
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

			return await _styleManagementDAL.SetColorSetAsync(idAppUser, colorSet, colorSetLabels, isAgent) > 0;
		}

		public async Task<Tuple<string, string>> GetFontsAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _styleManagementDAL.GetFontsAsync(idAppUser, isAgent);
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

		public async Task<bool> SetFontsAsync(
			int idAppUser, string primaryFont, string secondaryFont, bool isAgent = true)
		{
			var fonts = (await _styleManagementDAL.GetFontOptionsAsync(idAppUser, isAgent)).ToList();
			if (!fonts.Any())
			{
				return false;
			}

			var fontNames = fonts.Where(
					fontOption => !string.IsNullOrWhiteSpace(fontOption?.Name))
				.Select(font => font.Name).ToList();

			return fontNames.Contains(primaryFont) && fontNames.Contains(secondaryFont) &&
			       await _styleManagementDAL.SetFontsAsync(idAppUser, $"{primaryFont},{secondaryFont}") > 0;
		}
	}
}
