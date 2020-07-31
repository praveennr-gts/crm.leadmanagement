using Gabriels.CRM.LeadManagement;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.ServiceProviders;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for ServiceProvidersHandler
	/// </summary>
	public class ServiceProvidersHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string ViewAll = "ViewAll";
		internal const string Detail = "Detail";
		internal const string AddServiceProvider = "AddServiceProvider";
		internal const string UpdateServiceProvider = "UpdateServiceProvider";
		internal const string ReviewServiceProvider = "ReviewServiceProvider";
		internal const string DeleteServiceProvider = "DeleteServiceProvider";

		private const string ViewAllReviews = "ViewAllReviews";
		private const string ViewAllCategories = "ViewAllCategories";

		public IAccountBL AccountBL { get; set; }
		public IServiceProvidersBL ServiceProvidersBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case ViewAll:
					{
						var providers =
							await ServiceProvidersBL.GetServiceProvidersAsync(
								ActionParameters.GetIntOrNull("IdServiceProviderCategory"));
						var strAllTags = string.Join(",",
								providers.Select(serviceProvider => serviceProvider.Tag).ToArray());
						var allTags = strAllTags.Split(',').Distinct().ToArray();
						return new ProcessActionResult
						{
							Message = string.Empty,
							Status = true,
							Data = new { serviceProviders = providers, tags = allTags }
						};
					}

				case ViewAllReviews:
					{
						var reviews = await ServiceProvidersBL.GetServiceProviderReviewsAsync(
							ActionParameters.GetInt("IdServiceProvider"));

						var myAgents = await AccountBL.GetAgentsDetailsByIdsAsync(reviews.Select(review => new StringValue { Value = review.IdAgent }));

						foreach (var review in reviews)
						{
							var agent = LeadManagementHelper.AgentLookupById(myAgents, review.IdAgent);

							review.AgentName = string.IsNullOrEmpty(agent.AgentName) ? "Admin" : agent.AgentName;
						}

						return new ProcessActionResult
						{
							Message = string.Empty,
							Status = true,
							Data = new { serviceProviderReviews = reviews }
						};
					}

				case Detail:
					{
						var provider = await ServiceProvidersBL.GetServiceProviderByIdAsync(
							ActionParameters.GetInt("idserviceprovider"));
						if (provider == null)
						{
							HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized provider");
							break;
						}

						return new ProcessActionResult
						{
							Status = true,
							Data = new { serviceProvider = provider }
						};
					}

				case ViewAllCategories:
					{
						var categories = await ServiceProvidersBL.GetServiceProviderCategoriesAsync();
						return new ProcessActionResult
						{
							Status = true,
							Data = new { serviceProviderCategories = categories.ToArray() }
						};
					}

				case AddServiceProvider:
					{
						var extraInfo = ActionParameters.GetString("ExtraInfo");
						var tags = ActionParameters.GetString("Tag");
						if (!string.IsNullOrEmpty(tags))
						{
							tags = string.Join(",",
								tags.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()));
						}

						var status = await ServiceProvidersBL.AddServiceProviderAsync(
							ActionParameters.GetInt("IdServiceProviderCategory"),
							ActionParameters.GetString("Name"),
							ActionParameters.GetString("Email"),
							ActionParameters.GetString("Phone"),
							ActionParameters.GetString("Company"),
							string.IsNullOrEmpty(extraInfo) ? "{}" : extraInfo,
							ActionParameters.GetString("Website"),
							tags);

						return new ProcessActionResult
						{
							Status = status,
							Message = status
								? string.Empty
								: "Error Adding Service Provider",
						};
					}

				case UpdateServiceProvider:
					{
						var extraInfo = ActionParameters.GetString("ExtraInfo");
						var tags = ActionParameters.GetString("Tag");
						if (!string.IsNullOrEmpty(tags))
						{
							tags = string.Join(",",
								tags.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()));
						}

						var status = await ServiceProvidersBL.UpdateServiceProviderAsync(
						ActionParameters.GetInt("IdServiceProvider"),
						ActionParameters.GetInt("IdServiceProviderCategory"),
						ActionParameters.GetString("Name"),
						ActionParameters.GetString("Email"),
						ActionParameters.GetString("Phone"),
						ActionParameters.GetString("Company"),
						string.IsNullOrEmpty(extraInfo) ? "{}" : extraInfo,
						ActionParameters.GetString("Website"),
						tags
					   );

						return new ProcessActionResult
						{
							Status = status,
							Message = status
								? "Success Updating Service Provider"
								: "Error Updating Service Provider",
							Data = new
							{
								serviceProvider = status
									? await ServiceProvidersBL.GetServiceProviderByIdAsync(
										ActionParameters.GetInt("IdServiceProvider"))
									: null
							}
						};
					}

				case ReviewServiceProvider:
					{
						var status = await ServiceProvidersBL.ReviewServiceProviderAsync(
							ActionParameters.GetInt("IdServiceProvider"),
							ActionParameters.GetInt("Rating"),
							ActionParameters.GetString("Comments"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error Reviewing Service Provider"
						};
					}

				case DeleteServiceProvider:
					{
						var id = ActionParameters.GetInt("idserviceprovider");
						if (id > 0)
						{
							var provider = await ServiceProvidersBL.GetServiceProviderByIdAsync(id);
							if (provider == null)
							{
								HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized");
								break;
							}
						}

						var status = await ServiceProvidersBL.UpdateServiceProviderAsync(
							ActionParameters.GetInt("IdServiceProvider"), active: "N");
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success Deleting Service Provider" : "Error Deleting Service Provider"
						};
					}

				default:
					{
						throw new Exception($"Action implementation is missing for {action}.");
					}
			}

			if (!HttpContext.Current.Response.IsClientConnected)
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = "Error Processing Service Providers - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Service Providers."
			};
		}
	}
}