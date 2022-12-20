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
		private const string SetContentSectionStatus = "setContentSectionStatus";

		private const string GetContentCustomTiles = "getContentCustomTiles";
		private const string SetContentCustomTiles = "setContentCustomTiles";
		private const string ReorderTiles = "reorderTiles";

		private const string GetContentPropertyWidgets = "getContentPropertyWidgets";
		private const string SetContentPropertyWidgets = "setContentPropertyWidgets";

		private const string GetCustomContent = "getCustomContent";
		private const string SetCustomContent = "setCustomContent";
		
		private const string UpdateProfile = "UpdateProfile";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IContentManagementBL ContentManagementBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				/*
				 * {
				 *		Status: true,
				 *		Sections: [{
				 *			Id: "123456",
				 *			// Any other relevant information - Edit missing from design
				 *		}, {
				 *			Id: "123456",
				 *			// Any other relevant information - Edit missing from design
				 *		}]
				 *	}
				 */
				case GetContentSections:
				{
					var response = (await ContentManagementBL.GetContentSectionsAsync(user.IdAppUser)).ToList();
					return new ProcessActionResult
					{
						Status = response.Any(),
						Data = response,
						Message = response.Any()
							? string.Empty
							: "Content sections retrieval was not successful. Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *		Id: "123456",
				 *		active: true
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case SetContentSectionStatus:
				{
					var id = ActionParameters.GetInt("Id");
					var active = ActionParameters.GetBool("active");

					var response = await ContentManagementBL.SetContentSectionStatusAsync(user.IdAppUser, id, active);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Content section status couldn't be set correctly. Please try again or contact support."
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
					var response = (await ContentManagementBL.GetContentCustomTilesAsync(user.IdAppUser)).ToList();
					return new ProcessActionResult
					{
						Status = response.Any(),
						Data = response,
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

					var response = await ContentManagementBL.SetContentCustomTilesAsync(user.IdAppUser, tiles);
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

					var response = await ContentManagementBL.ReorderTilesAsync(user.IdAppUser, id, index);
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
					var response = (await ContentManagementBL.GetContentPropertyWidgetsAsync(user.IdAppUser)).ToList();
					return new ProcessActionResult
					{
						Status = response.Any(),
						Data = response,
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

					var response = await ContentManagementBL.SetContentPropertyWidgets(user.IdAppUser, widgets);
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
					var customContent = (await ContentManagementBL.GetCustomContentAsync(user.IdAppUser, contentId)).ToList();

					return new ProcessActionResult
					{
						Status = true,
						Data = customContent,
						Message = customContent.Any()
							? string.Empty
							: "The custom pages retrieval was empty. If this was not expected, please try again or contact support."
					};
				}

				case SetCustomContent:
				{
					var customContent = (CustomContent)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("CustomContent", "null"),
						typeof(CustomContent)) ?? new CustomContent();

					var response = await ContentManagementBL.SaveCustomContentAsync(user.IdAppUser, customContent);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Testimonial saving was unsuccessful! Please try again or contact support."
					};
				}

				case UpdateProfile:
				/*
				 * This shouldn't be implemented and we should use the same one we have for My Profile - if possible!
				 */

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
