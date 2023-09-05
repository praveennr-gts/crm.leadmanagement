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
				 *		colorset: [
				 *			"#cccccc", "#cc3333", "#994583", "#123456",	"#654321", "#223344"
				 *		],
				 *		presets: [
				 *			[
				 *				"#cccccc", "#cc3333", "#994583", "#123456", "#654321", "#223344"
				 *			],
				 *			[
				 *				"#cccccc", "#cc3333", "#994583", "#123456",	"#654321", "#223344"
				 *			],
				 *			[
				 *				"#cccccc", "#cc3333", "#994583", "#123456",	"#654321", "#223344"
				 *			],
				 *			[
				 *				"#cccccc", "#cc3333", "#994583", "#123456",	"#654321", "#223344"
				 *			]
				 *		]
				 *	}
				 */
				case GetCustomColor:
				{
					var colorSet = await StyleManagementBL.GetColorSet(user.IdAppUser);
					var presets = await StyleManagementBL.GetPresets(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = colorSet != null && presets != null,
						Data = new
						{
							colorset = colorSet, 
							presets
						},
						Message = colorSet != null && presets != null
							? string.Empty
							: "The custom color set and presets retrieval were not successful. Please try again or contact support."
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

					var response = await StyleManagementBL.SetColorSet(user.IdAppUser, colorSet);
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
					var fonts = await StyleManagementBL.GetFonts(user.IdAppUser);
					var fontOptions = (await StyleManagementBL.GetFontOptions(user.IdAppUser)).ToList();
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

					var response = await StyleManagementBL.SetFonts(user.IdAppUser, primaryFont, secondaryFont);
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
