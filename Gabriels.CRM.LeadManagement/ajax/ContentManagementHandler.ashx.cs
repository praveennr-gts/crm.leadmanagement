using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax
{
	/// <summary>
	/// Summary description for ContentManagementHandler
	/// </summary>
	public class ContentManagementHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetContentSections = "getContentSections";
		private const string SetContentSections = "setContentSections"; // new
		private const string SetContentSectionStatus = "setContentSectionStatus"; // obsolete

		private const string GetContentCustomTiles = "getContentCustomTiles";
		private const string SetContentCustomTiles = "setContentCustomTiles";
		private const string ReorderTiles = "reorderTiles"; // new - implemented

		private const string GetContentPropertyWidgets = "getContentPropertyWidgets";
		private const string SetContentPropertyWidgets = "setContentPropertyWidgets";

		private const string GetCustomContent = "getContentCustomContent";
		private const string SetCustomContent = "setContentCustomContent";
		private const string SetContentCustomContentStatus = "setContentCustomContentStatus"; // new

		private const string GetAboutUs = "getAboutUs";
		private const string SetAboutUs = "setAboutUs";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IContentManagementBL ContentManagementBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				case GetContentSections:
				{
					var response = (await ContentManagementBL.GetContentSectionsAsync(
						user.IdAppUser, !user.IsBroker)).ToList();
					return new ProcessActionResult
					{
						Status = response.Any(),
						Data = new { Sections = response },
						Message = response.Any()
							? string.Empty
							: "Content sections retrieval was not successful. Please try again or contact support."
					};
				}

				case SetContentSections:
				{
					var sections = (List<Section>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("Sections", "[]"), typeof(List<Section>)) ?? new List<Section>();

					var response = await ContentManagementBL.SetContentSectionsAsync(
						user.IdAppUser, sections, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Data = null,
						Message = response
							? string.Empty
							: "Content sections couldn't be set correctly. Please try again or contact support."
					};
				}

				case SetContentSectionStatus:
				{
					var id = ActionParameters.GetInt("id");
					var active = ActionParameters.GetBool("active");

					var response = await ContentManagementBL.SetContentSectionStatusAsync(
						user.IdAppUser, id, active, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Content section's status couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * {
				 *		Status: true,
				 *		Tiles: [{
				 *			Id: "1234",
				 *			Title: "Some title",
				 *			Url: "https://somecoolurl.com",
				 *			Image: "https://somecoolurl.com/upoads/my/image/path.png"
				 *		}]
				 *	}
				 */
				case GetContentCustomTiles:
				{
					var response = (await ContentManagementBL.GetContentCustomTilesAsync(
						user.IdAppUser, !user.IsBroker)).ToList();
					return new ProcessActionResult
					{
						Status = response.Any(),
						Data = new { Tiles = response },
						Message = response.Any()
							? string.Empty
							: "Content custom tiles retrieval was not successful. Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *		Tiles: [{
				 *			Id: "1234",
				 *			Title: "Some title",
				 *			Url: "https://somecoolurl.com",
				 *			Image: "https://somecoolurl.com/upoads/my/image/path.png"
				 *		}]
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case SetContentCustomTiles:
				{
					var tiles = (List<Tile>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("Tiles", "[]"), typeof(List<Tile>)) ?? new List<Tile>();

					var response = await ContentManagementBL.SetContentCustomTilesAsync(
						user.IdAppUser, tiles, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Content custom tiles couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * action: "reorderTiles"
				 * params: {
				 *		"id": 433,
				 *		"index": 4 // new position
				 * }
				 */
				case ReorderTiles:
				{
					var id = ActionParameters.GetInt("id");
					var index = ActionParameters.GetInt("index");

					var response = await ContentManagementBL.ReorderTilesAsync(
						user.IdAppUser, id, index, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Tiles reordering was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * {
				 *		Status: true,
				 *		Widgets: [{
				 *			Id: "wg1",
				 *			WidgetTitle: "Active Properties Widget",
				 *			Title: "Exclusive Properties",
				 *			Rows: 2
				 *		}, {
				 *			Id: "wg2",
				 *			WidgetTitle: "Transaction Widget",
				 *			Title: "My Transactions",
				 *			Rows: 2
				 *		}]
				 *	}
				 */
				case GetContentPropertyWidgets:
				{
					var response = (await ContentManagementBL.GetContentPropertyWidgetsAsync(
						user.IdAppUser, !user.IsBroker)).ToList();
					return new ProcessActionResult
					{
						Status = response.Any(),
						Data = new { Widgets = response },
						Message = response.Any()
							? string.Empty
							: "Content property widgets retrieval was not successful. Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *		Widgets: [{
				 *			Id: "wg1",
				 *			Title: "Exclusive Properties",
				 *			Rows: 2
				 *		}, {
				 *			Id: "wg2",
				 *			Title: "My Transactions",
				 *			Rows: 2
				 *		}]
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case SetContentPropertyWidgets:
				{
					var widgets = (List<Widget>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("Widgets", "[]"), typeof(List<Widget>)) ?? new List<Widget>();

					var response = await ContentManagementBL.SetContentPropertyWidgets(
						user.IdAppUser, widgets, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Content property widgets couldn't be set correctly. Please try again or contact support."
					};
				}

				case GetCustomContent:
				{
					var contentId = ActionParameters.GetIntOrNull("contentId");
					var response = (await ContentManagementBL.GetCustomContentAsync(
						user.IdAppUser, contentId, !user.IsBroker)).ToList();

					return new ProcessActionResult
					{
						Status = response.Any(),
						Data = new { CustomContent = response },
						Message = response.Any()
							? string.Empty
							: "The custom content retrieval was empty. If this was not expected, please try again or contact support."
					};
				}

				case SetCustomContent:
				{
					var customContent = (List<CustomContent>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("CustomContent", "[]"),
						typeof(List<CustomContent>)) ?? new List<CustomContent>();

					var response = await ContentManagementBL.SaveCustomContentAsync(
						user.IdAppUser, customContent, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The custom content saving was unsuccessful! Please try again or contact support."
					};
				}

				case SetContentCustomContentStatus:
				{
					var customContent = (CustomContent)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("CustomContent", "null"),
						typeof(CustomContent)) ?? new CustomContent();

					var response = await ContentManagementBL.SaveCustomContentStatusAsync(
						user.IdAppUser, customContent, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The custom content's status saving was unsuccessful! Please try again or contact support."
					};
				}

				case GetAboutUs:
				{
					var (idWebsite, title, text, backgroundImageUrl) = await ContentManagementBL.GetAboutUsAsync(
						user.IdAppUser);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							IdWebsite = idWebsite,
							Title = title,
							Text = text,
							BackgroundImageURL = backgroundImageUrl
						}
					};
				}

				case SetAboutUs:
				{
					var title = ActionParameters.GetString("title");
					var text = ActionParameters.GetString("text");
					var backgroundImageUrl = ActionParameters.GetString("backgroundImageURL");

					var response = await ContentManagementBL.SetAboutUsAsync(user.IdAppUser, title, text, backgroundImageUrl);

					return new ProcessActionResult
					{
						Status = response,
						Data = null,
						Message = response
							? string.Empty
							: "About Us values couldn't be set correctly. Please try again or contact support."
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
