using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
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

		private const string GetTestimonials = "getTestimonials";
		private const string SaveTestimonial = "saveTestimonial";
		private const string RemoveTestimonial = "removeTestimonial";

		private const string GetPress = "getPress";
		private const string SavePress = "savePress";
		private const string RemovePress = "removePress";

		private const string GetCustomPage = "getCustomPage";
		private const string SaveCustomPage = "saveCustomPage";
		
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
                 *          childs:  []
                 *      }, {
                 *          name: "My Listings",
                 *          url: "https://myurl.net",
                 *          type: "page",
                 *          childs:
                 *          [{
                 *              name: "Sales",
                 *              url: "https://myurl.net",
                 *              type: "page",
                 *              childs:  []
                 *          }, {
                 *              name: "Rentals",
                 *              url: "https://myurl.net",
                 *              type: "page",
                 *              childs:  []
                 *          }, {
                 *              name: "Open Houses",
                 *              url: "https://myurl.net",
                 *              type: "page",
                 *              childs: []
                 *          }]
                 *      }, {
                 *          name: "SALES",
                 *          url: "https://myurl.net",
                 *          type: "placeholder",
                 *          isSortable: true,
                 *          childs:
                 *          [{
                 *              name: "Manhattan",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs:  []
                 *          }, {
                 *              name: "Brooklyn",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs:  []
                 *          }, {
                 *              name: "Queens",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs: []
                 *          }, {
                 *              name: "Bronx",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs: []
                 *          }, {
                 *              name: "Staten Island",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs: []
                 *          }, {
                 *              name: "Add +",
                 *              url: "https://myurl.net",
                 *              type: "add-location",
                 *              itemClass: "no-sort",
                 *              linkClass: "js-add-location",
                 *              childs: []
                 *          }]
                 *      }, {
                 *          name: "RENTALS",
                 *          url: "https://myurl.net",
                 *          type: "placeholder",
                 *          isSortable: true,
                 *          childs:
                 *          [{
                 *              name: "Manhattan",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs:  []
                },
                {
                 *              name: "Brooklyn",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs: []
                 *          }, {
                 *              name: "Queens",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs: []
                 *          }, {
                 *              name: "Bronx",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs: []
                 *          }, {
                 *              name: "Staten Island",
                 *              url: "https://myurl.net",
                 *              type: "location",
                 *              IdRegion: 2000220000326,
                 *              editable: true,
                 *              childs: []
                 *          }]
                 *      }, {
                 *          name: "ABOUT",
                 *          url: "https://myurl.net",
                 *          type: "page",
                 *          childs:  []
                 *      }, {
                 *          name: "Custom page #1",
                 *          url: "https://myurl.net",
                 *          editable: true,
                 *          type: "page",
                 *          childs:  []
                 *      }]
				 *	}
				 */
                case GetNavigation:
				{
                    var currentPages = await NavigationManagementBL.GetNavigation(user.IdAppUser);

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
			                Message = "The currentPages object provided is not valid. Please try again or contact support."
		                };
	                }

	                var response = await NavigationManagementBL.SaveNavigation(user.IdAppUser, currentPages);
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
				 *		testimonialId: 213  //Missing testimonialId from request will get all available testimonials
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
	                break;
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
	                var testimonial = ActionParameters.GetObject("Testimonial");
	                break;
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
	                break;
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
	                break;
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
	                var press = ActionParameters.GetObject("Press");
	                break;
                }

                /*
				 *	request:
				 *	{
                 *      Press:
                 *      {
                 *          Id: 123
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
	                break;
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
                 *          Enabled: true
                 *      }, {
                 *          Id: 124,
                 *          Title: "Page 2",
                 *          Text: "Custom page text",
                 *          Enabled: false
                 *      }]
                 *	}
                 */
                case GetCustomPage:
                {
	                var pageId = ActionParameters.GetIntOrNull("pageId");
	                break;
                }

                /*
                 * request:
                 * {
                 *      customPage:
                 *      {
                 *          Id: 123,
                 *          Title: "Page 1",
                 *          Text: "Custom page text",
                 *          Enabled: true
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
	                var customPage = ActionParameters.GetObject("customPage");
	                break;
                }

                default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}

			return null;
		}
	}
}
