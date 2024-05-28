using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.LeadManagement.ajax
{
	/// <summary>
	/// Summary description for StyleManagementHandler
	/// </summary>
	public class StyleManagementHandler : AjaxHandler
	{
		private const string GetCustomColor = "getCustomColor";
		private const string SetCustomColor = "setCustomColor";

		private const string GetFonts = "getFonts";
		private const string SetFonts = "setFonts";

		private const string GetCollections = "getCollections";
		private const string GetHeaderStyles = "getHeaderStyles";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IStyleManagementBL StyleManagementBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				/* 
				 * {
				 *		Status: true,
				 *		Data: {
				 *			ColorSet: [unchanged, array of current saved colors],
				 *			Presets: [
				 *				{
				 *					Colors: "JSON STRING OR ARRAY OF COLORS",
				 *					Collection: 1,
				 *					HeaderStyle: 2,
				 *					TopPick: true/false
				 *				}
				 *			],
				 *			Collections: [
				 *				{
				 *					Id: 1,
				 *					Name: "Top picks"
				 *				},
				 *				{
				 *					Id: 2,
				 *					Name: "Pastel Green"
				 *				}
				 *			],
				 *			HeaderStyles: [
				 *				{
				 *					Id: 1,
				 *					Name: "Light header"
				 *				},
				 *				{
				 *					Id: 2,
				 *					Name: "Dark Header"
				 *				}
				 *			]
				 *		}
				 *	}
				 */
				case GetCustomColor:
				{
					var idCollection = ActionParameters.GetIntOrNull("IdCollection");
					var idHeaderStyle = ActionParameters.GetIntOrNull("IdHeaderStyle");
					var isTopPick = ActionParameters.GetBoolOrNull("IsTopPick");
					var (colorSet, presets, collections, headerStyles) = await StyleManagementBL
						.GetCustomColorOptionsAsync(
							user.IdAppUser, idCollection, idHeaderStyle, isTopPick, !user.IsBroker);

					return new ProcessActionResult
					{
						Status = colorSet != null && collections != null && headerStyles != null,
						Data = new
						{
							ColorSet = colorSet,
							Presets = presets,
							Collections = collections,
							HeaderStyles = headerStyles
						},
						Message = colorSet != null && collections != null && headerStyles != null
							? string.Empty
							: "The custom color set, presets, collections and header styles retrieval were not successful. Please try again or contact support."
					};
				}

				case GetCollections:
				{
					var idCollection = ActionParameters.GetIntOrNull("IdCollection");
					var result = StyleManagementBL.GetColorCollectionsAsync(
						user.IdAppUser, idCollection, !user.IsBroker);

					return new ProcessActionResult
					{
						Status = result != null,
						Data = new { Collections = result },
						Message = result != null
							? string.Empty
							: "The color collections retrieval was not successful. Please try again or contact support."
					};
				}

				case GetHeaderStyles:
				{
					var idCollection = ActionParameters.GetIntOrNull("IdCollection");
					var idHeaderStyle = ActionParameters.GetIntOrNull("IdHeaderStyle");
					var result = StyleManagementBL.GetColorHeaderStylesAsync(
						user.IdAppUser, idCollection, idHeaderStyle, !user.IsBroker);

					return new ProcessActionResult
					{
						Status = result != null,
						Data = new { HeaderStyles = result },
						Message = result != null
							? string.Empty
							: "The color header styles retrieval was not successful. Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *		colorset: [
				 *			"#cccccc", "#cc3333", "#994583", "#123456", "#654321", "#223344"
				 *		]
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case SetCustomColor:
				{
					var colorSet = ActionParameters.GetString("colorset");

					var response = await StyleManagementBL.SetColorSetAsync(user.IdAppUser, colorSet, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "User's color set couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * {
				 *		Status: true,
				 *		PrimaryFont: "Arial",
				 *		SecondaryFont: "Tahoma",
				 *		FontOptions: [
				 *			"Arial",
				 *			"Montserrat",
				 *			"Open Sans",
				 *			"Roboto",
				 *			"Tahoma",
				 *			"Times New Roman",
				 *			"Verdana"
				 *		]
				 *	}
				 */
				case GetFonts:
				{
					var fonts = await StyleManagementBL.GetFontsAsync(user.IdAppUser);
					var fontOptions = (await StyleManagementBL.GetFontOptionsAsync(
						user.IdAppUser, !user.IsBroker)).ToList();
					return new ProcessActionResult
					{
						Status = fonts != null && fontOptions.Any(),
						Data = new
						{
							PrimaryFont = fonts?.Item1 ?? "Arial",
							SecondaryFont = fonts?.Item2 ?? "Tahoma",
							FontOptions = fontOptions
						},
						Message = fonts != null && fontOptions.Any()
							? string.Empty
							: "User's fonts retrieval was not successful. Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *		PrimaryFont: "Arial",
				 *		SecondaryFont: "Tahoma"
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case SetFonts:
				{
					var primaryFont = ActionParameters.GetString("PrimaryFont");
					var secondaryFont = ActionParameters.GetString("SecondaryFont");

					var response = await StyleManagementBL.SetFontsAsync(
						user.IdAppUser, primaryFont, secondaryFont, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Primary and Secondary fonts couldn't be set correctly. Please try again or contact support."
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
