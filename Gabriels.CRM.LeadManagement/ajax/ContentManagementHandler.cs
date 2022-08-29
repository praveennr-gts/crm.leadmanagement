using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax
{
	/// <summary>
	/// Summary description for MediaCarouselHandler
	/// </summary>
	public class ContentManagementHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetContentSections = "getContentSections";
		private const string SetContentSectionStatus = "setContentSectionStatus";

		private const string GetContentCustomTiles = "getContentCustomTiles";
		private const string SetContentCustomTiles = "setContentCustomTiles";
		
		private const string GetContentPropertyWidgets = "getContentPropertyWidgets";
		private const string SetContentPropertyWidgets = "setContentPropertyWidgets";

		private const string UpdateProfile = "UpdateProfile";


		public IApplicationUserProvider ApplicationUserProvider { get; set; }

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
					var response = false;//await ContentBL.GetContentSectionsSync(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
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
					var id = ActionParameters.GetString("Id");
					var active = ActionParameters.GetBool("active");
						
					var response = false;//await ContentBL.SetContentSectionStatusSync(user.IdAppUser, id, active);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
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
					var response = false;//await ContentBL.GetContentCustomTilesSync(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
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
					var tiles = ActionParameters.GetString("Tiles");

					var response = false;//await ContentBL.SetContentCustomTilesSync(user.IdAppUser, tiles);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * {
				 *		Status: true,
				 *		Widgets: [{
				 *			Id: "wg1",
				 *			WidgetTitle: "Active Properties Widget",
				 *			Title: "Excludive Properties",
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
					var response = false;//await ContentBL.GetContentPropertyWidgetsSync(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *		Widgets: [{
				 *			Id: "wg1",
				 *			Title: "Excludive Properties",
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
					var widgets = ActionParameters.GetString("Widgets");

					var response = false;//await ContentBL.SetContentPropertyWidgetsSync(user.IdAppUser, widgets);
						return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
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
