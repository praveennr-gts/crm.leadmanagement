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
	/// Summary description for NavigationManagementHandler
	/// </summary>
	public class NavigationManagementHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetNavigation = "getNavigation";
		private const string SaveNavigation = "saveNavigation";
        private const string GetAgentDefaultNavigation = "getAgentDefaultNavigation";
        private const string GetBrokerDefaultNavigation = "getBrokerDefaultNavigation";

        private const string GetTestimonials = "getTestimonials";
		private const string SaveTestimonial = "saveTestimonial";
		private const string RemoveTestimonial = "removeTestimonial";

		private const string GetPress = "getPress";
		private const string SavePress = "savePress";
		private const string RemovePress = "removePress";

		private const string GetCustomPage = "getCustomPage";
		private const string SaveCustomPage = "saveCustomPage";
		private const string SaveAllCustomPages = "saveAllCustomPages";
		private const string RemoveCustomPage = "removeCustomPage";

		private const string ActivateCustomPage = "activateCustomPage";
		private const string InactivateCustomPage = "inactivateCustomPage";
		private const string GetCustomPageMeta = "getCustomPageMeta";
		private const string SetCustomPageMeta = "setCustomPageMeta";

		private const string GetCustomPageLibrarySources = "getCustomPageLibrarySources";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public INavigationManagementBL NavigationManagementBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				/*
				 * {
				 *		Status: true,
				 *		currentPages:
				 *      [{
				 *          name: "Home",
				 *          url: "https://myurl.net",
				 *          type: "page",
				 *          children:  []
				 *      }, {
				 *          name: "My Listings",
				 *          url: "https://myurl.net",
				 *          type: "page",
				 *          children:
				 *          [{
				 *              name: "Sales",
				 *              url: "https://myurl.net",
				 *              type: "page",
				 *              children:  []
				 *          }, {
				 *              name: "Rentals",
				 *              url: "https://myurl.net",
				 *              type: "page",
				 *              children:  []
				 *          }, {
				 *              name: "Open Houses",
				 *              url: "https://myurl.net",
				 *              type: "page",
				 *              children: []
				 *          }]
				 *      }, {
				 *          name: "SALES",
				 *          url: "https://myurl.net",
				 *          type: "placeholder",
				 *          isSortable: true,
				 *          children:
				 *          [{
				 *              name: "Manhattan",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children:  []
				 *          }, {
				 *              name: "Brooklyn",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children:  []
				 *          }, {
				 *              name: "Queens",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children: []
				 *          }, {
				 *              name: "Bronx",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children: []
				 *          }, {
				 *              name: "Staten Island",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children: []
				 *          }, {
				 *              name: "Add +",
				 *              url: "https://myurl.net",
				 *              type: "add-location",
				 *              itemClass: "no-sort",
				 *              linkClass: "js-add-location",
				 *              children: []
				 *          }]
				 *      }, {
				 *          name: "RENTALS",
				 *          url: "https://myurl.net",
				 *          type: "placeholder",
				 *          isSortable: true,
				 *          children:
				 *          [{
				 *              name: "Manhattan",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children:  []
				 *          }, {
				 *              name: "Brooklyn",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children: []
				 *          }, {
				 *              name: "Queens",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children: []
				 *          }, {
				 *              name: "Bronx",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children: []
				 *          }, {
				 *              name: "Staten Island",
				 *              url: "https://myurl.net",
				 *              type: "location",
				 *              IdRegion: 2000220000326,
				 *              editable: true,
				 *              children: []
				 *          }]
				 *      }, {
				 *          name: "ABOUT",
				 *          url: "https://myurl.net",
				 *          type: "page",
				 *          children:  []
				 *      }, {
				 *          name: "Custom page #1",
				 *          url: "https://myurl.net",
				 *          editable: true,
				 *          type: "page",
				 *          children:  []
				 *      }]
				 *	}
				 */
				case GetNavigation:
				{
					var currentPages = await NavigationManagementBL.GetNavigationAsync(
						LeadManagementHelper.AdminAPIUrl, user);

					return new ProcessActionResult
					{
						Status = !string.IsNullOrWhiteSpace(currentPages),
						Data = !string.IsNullOrWhiteSpace(currentPages)
							? new { currentPages }
							: null,
						Message = !string.IsNullOrWhiteSpace(currentPages)
							? string.Empty
							: "The navigation retrieval, with its current pages, was not successful. Please try again or contact support."
					};
				}

				case GetAgentDefaultNavigation:
				{
					var agentDefaultPages = await NavigationManagementBL.GetAgentDefaultNavigationAsync(user);

					return new ProcessActionResult
					{
						Status = !string.IsNullOrWhiteSpace(agentDefaultPages),
						Data = !string.IsNullOrWhiteSpace(agentDefaultPages)
							? new { agentDefaultPages }
							: null,
						Message = !string.IsNullOrWhiteSpace(agentDefaultPages)
							? string.Empty
							: "The navigation retrieval, with its agent default pages, was not successful. Please try again or contact support."
					};
				}

				case GetBrokerDefaultNavigation:
				{
					var brokerDefaultPages = await NavigationManagementBL.GetBrokersDefaultNavigationAsync(user);

					return new ProcessActionResult
					{
						Status = !string.IsNullOrWhiteSpace(brokerDefaultPages),
						Data = !string.IsNullOrWhiteSpace(brokerDefaultPages)
							? new { brokerDefaultPages }
							: null,
						Message = !string.IsNullOrWhiteSpace(brokerDefaultPages)
							? string.Empty
							: "The navigation retrieval, with its broker default pages, was not successful. Please try again or contact support."
                    };
				}

				/*
				 * currentPages (same object structure like on getNavigation)
				 */
				case SaveNavigation:
				{
					var currentPages = ActionParameters.GetString("currentPages");
					if (string.IsNullOrWhiteSpace(currentPages))
					{
						return new ProcessActionResult()
						{
							Status = false,
							Message =
								"The currentPages object provided is not valid. Please try again or contact support."
						};
					}

					var response = await NavigationManagementBL.SaveNavigationAsync(user.IdAppUser, currentPages);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The currentPages provided couldn't be save correctly. Please try again or contact support."
					};
				}

				/*
				 * 	request:
				 *	{
				 *		testimonialId: 213  // Missing testimonialId from request will get all available testimonials
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true,
				 *      Testimonials:
				 *      [{
				 *          Id: 112,
				 *          Title: "Testimonial title 1",
				 *          DatePosted: "2021-06-15",
				 *          Text: "Testimonial content 1"
				 *      }, {
				 *          Id: 113,
				 *          Title: "Testimonial title 2",
				 *          DatePosted: "2021-06-15",
				 *          Text: "Testimonial content 2"
				 *      }]
				 *	}
				 */
				case GetTestimonials:
				{
					var testimonialId = ActionParameters.GetIntOrNull("testimonialId");
					var testimonials =
						(await NavigationManagementBL.GetTestimonialsAsync(user.IdAppUser, testimonialId)).ToList();

					return new ProcessActionResult
					{
						Status = true,
						Data = testimonials,
						Message = testimonials.Any()
							? string.Empty
							: "The testimonial retrieval was empty. If this was not expected, please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *		Testimonial:
				 *      {
				 *          Id: 112, //Missing Id or send Id = 0 from save requests creates a new item
				 *          Title: "Testimonial title 1",
				 *          DatePosted: "2021-06-15",
				 *          Text: "Testimonial content 1"
				 *      },
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case SaveTestimonial:
				{
					var testimonial = (Testimonial)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("Testimonial", "null"), typeof(Testimonial)) ?? new Testimonial();

					var response = await NavigationManagementBL.SaveTestimonialAsync(user.IdAppUser, testimonial);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Testimonial saving was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *      Testimonial:
				 *      {
				 *          Id: 112
				 *      }
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case RemoveTestimonial:
				{
					var testimonialId = ActionParameters.GetInt("testimonialId");

					var response = await NavigationManagementBL.RemoveTestimonialAsync(user.IdAppUser, testimonialId);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Testimonial removal was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * 	request:
				 *	{
				 *		pressId: 213  //Missing pressId from request will get all available press
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true,
				 *      Press:
				 *      [{
				 *          Id: 123,
				 *          Title: "Press #1 title",
				 *          DatePosted: "2022-06-06",
				 *          Text: "Press #1 content",
				 *          Source: "Business",
				 *          Url: "https://mysourceurl.net",
				 *          Image: "https://mysourceimageurl.net/someimage.jpg"
				 *      }, {
				 *          Id: 124,
				 *          Title: "Press #2 title",
				 *          DatePosted: "2022-06-06",
				 *          Text: "Press #2 content",
				 *          Source: "Business",
				 *          Url: "https://mysourceurl.net",
				 *          Image: "https://mysourceimageurl.net/someimage.jpg"
				 *      }]
				 *	}
				 */
				case GetPress:
				{
					var pressId = ActionParameters.GetIntOrNull("pressId");
					var press = (await NavigationManagementBL.GetPressAsync(user.IdAppUser, pressId)).ToList();

					return new ProcessActionResult
					{
						Status = true,
						Data = press,
						Message = press.Any()
							? string.Empty
							: "The press retrieval was empty. If this was not expected, please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *		Press:
				 *      {
				 *          Id: 123,
				 *          Title: "Press #1 title",
				 *          DatePosted: "2022-06-06",
				 *          Text: "Press #1 content",
				 *          Source: "Business",
				 *          Url: "https://mysourceurl.net",
				 *          Image: "https://mysourceimageurl.net/someimage.jpg"
				 *      }
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case SavePress:
				{
					var press = (Press)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("Press", "null"), typeof(Press)) ?? new Press();

					var response = await NavigationManagementBL.SavePressAsync(user.IdAppUser, press);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Press saving was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *      Press:
				 *      {
				 *          pressId: 123
				 *      }
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case RemovePress:
				{
					var pressId = ActionParameters.GetInt("pressId");

					var response = await NavigationManagementBL.RemovePressAsync(user.IdAppUser, pressId);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Press removal was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * 	request:
				 *	{
				 *		pageId: 213  //Missing pageId from request will get all available custom pages
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true,
				 *      customPage:
				 *      [{
				 *          Id: 123,
				 *          Title: "Page 1",
				 *          Text: "Custom page text",
				 *          Enabled: true,
				 *          LastUpdated: "2023-08-21 14:55:34"
				 *      }, {
				 *          Id: 124,
				 *          Title: "Page 2",
				 *          Text: "Custom page text",
				 *          Enabled: false,
				 *          LastUpdated: "2023-08-21 14:55:34"
				 *      }]
				 *	}
				 */
				case GetCustomPage:
				{
					var pageId = ActionParameters.GetIntOrNull("pageId");
					var customPages = (await NavigationManagementBL.GetCustomPageAsync(
						user.IdAppUser, pageId, !user.IsBroker)).ToList();

					var vendorPages = (await NavigationManagementBL.GetVendorPagesAsync(
						user.IdAppUser, isAgent: !user.IsBroker)).ToList();

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							CustomPages = customPages,
							VendorPages = vendorPages
						},
						Message = customPages.Any()
							? string.Empty
							: "The custom pages retrieval was empty. If this was not expected, please try again or contact support."
					};
				}

				case GetCustomPageLibrarySources:
				{
					var librarySources = (await NavigationManagementBL.GetLibrarySourcesAsync(
						user.IdAppUser, !user.IsBroker)).ToList();

					return new ProcessActionResult
					{
						Status = true,
						Data = librarySources,
						Message = librarySources.Any()
							? string.Empty
							: "The library source retrieval was empty. If this was not expected, please try again or contact support."
					};
				}

				/*
				 * request:
				 * {
				 *      customPage:
				 *      {
				 *          Id: 123,
				 *          Title: "Page 1",
				 *          Text: "Custom page text",
				 *          Enabled: true,
				 *          LastUpdated: "2023-08-21 14:55:34"
				 *      }
				 * }
				 *
				 * response:
				 * {
				 *      Status: true
				 * }
				 */
				case SaveCustomPage:
				{
					var customPage = (CustomPage)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("CustomPage", "null"), typeof(CustomPage)) ?? new CustomPage();

					var withResponse = ActionParameters.GetBoolOrNull("withResponse") ?? false;

					if (withResponse)
					{
						var result = await NavigationManagementBL.SaveCustomPageWithResponseAsync(
							user.IdAppUser, customPage, !user.IsBroker);
						return new ProcessActionResult
						{
							Status = true, Data = new { CustomPages = result }
						};
					}

					var response = await NavigationManagementBL.SaveCustomPageAsync(
						user.IdAppUser, customPage, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = true,
						Message = response
							? string.Empty
							: "Custom page saving was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * request:
				 * {
				 *      CustomPages:
				 *      [{
				 *          Id: 123,
				 *          Title: "Page 1",
				 *          Text: "Custom page text",
				 *          Enabled: true,
				 *          LastUpdated: "2023-08-21 14:55:34"
				 *      }, {
				 *          Id: 124,
				 *          Title: "Page 2",
				 *          Text: "Custom page text",
				 *          Enabled: false,
				 *          LastUpdated: "2023-08-21 14:55:34"
				 *      }]
				 * }
				 *
				 * response:
				 * {
				 *      Status: true
				 * }
				 */
				case SaveAllCustomPages:
				{
					var customPages = (List<CustomPage>)LeadManagementHelper.Deserialize(
						                  ActionParameters.GetString("CustomPages", "[]"), typeof(List<CustomPage>)) ??
					                  new List<CustomPage>();

					var response = await NavigationManagementBL.SaveAllCustomPagesAsync(
							user.IdAppUser, customPages, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Data = null,
						Message = response
							? string.Empty
							: "Custom pages couldn't be saved correctly. Please try again or contact support."
					};
				}

				/*
				 *	request:
				 *	{
				 *      CustomPage:
				 *      {
				 *          pageId: 123
				 *      }
				 *	}
				 *
				 *	response:
				 *	{
				 *		Status: true
				 *	}
				 */
				case RemoveCustomPage:
				{
					var pageId = ActionParameters.GetInt("pageId");

					var response = await NavigationManagementBL.RemoveCustomPageAsync(
						user.IdAppUser, pageId, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Custom Page removal was unsuccessful! Please try again or contact support."
					};
				}

				case ActivateCustomPage:
				{
					var pageId = ActionParameters.GetInt("pageId");
					var response = await NavigationManagementBL.EnableCustomPageAsync(
						user.IdAppUser, pageId, true);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Custom Page activation was unsuccessful! Please try again or contact support."
					};
				}

				case InactivateCustomPage:
				{
					var pageId = ActionParameters.GetInt("pageId");
					var response = await NavigationManagementBL.EnableCustomPageAsync(
						user.IdAppUser, pageId, false);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Custom Page inactivation was unsuccessful! Please try again or contact support."
					};
				}

				case GetCustomPageMeta:
				{
					var pageId = ActionParameters.GetInt("pageId");
					var customPageMeta = await NavigationManagementBL.GetCustomPageMetaAsync(
						user.IdAppUser, pageId);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							CustomPageMeta = customPageMeta,
						},
						Message = !string.IsNullOrWhiteSpace(customPageMeta)
							? string.Empty
							: "The custom page meta was empty. If this was not expected, please try again or contact support."
					};
				}

				case SetCustomPageMeta:
				{
					var pageId = ActionParameters.GetInt("pageId");
					var meta = ActionParameters.GetString("meta");
					var response = await NavigationManagementBL.SetCustomPageMetaAsync(
						user.IdAppUser, pageId, meta);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Custom Page Meta saving was unsuccessful! Please try again or contact support."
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
