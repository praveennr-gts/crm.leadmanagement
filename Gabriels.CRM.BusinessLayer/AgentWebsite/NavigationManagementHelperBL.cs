using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.Common.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public partial class NavigationManagementBL
	{
		private static IEnumerable<NavigationLinks> RefreshServiceAreaNodes(
			IList<NavigationLinks> mainLinks, IEnumerable<SubMenuLinks> serviceAreaLinks, string parentName)
		{
			if (mainLinks?.Any() != true)
			{
				return mainLinks;
			}

			var newServiceAreaNavigationLinks = AddPrefixesToServiceAreaLinks(serviceAreaLinks, parentName);
			return ReplaceServiceAreaNodes(mainLinks, newServiceAreaNavigationLinks, parentName);
		}

		private static IEnumerable<NavigationLinks> ReplaceServiceAreaNodes(
			IList<NavigationLinks> mainLinks, IList<SubMenuLinks> serviceAreaLinks, string parentName)
		{
			if (mainLinks?.Any() != true)
			{
				return mainLinks;
			}

			foreach (var navLink in mainLinks.Where(nl => nl.name == parentName))
			{
				// get all nodes except service area ones
				var nonServiceAreaLinks = new List<SubMenuLinks>();
				nonServiceAreaLinks.AddRange(navLink.childs.Where(nlc => !nlc.IsServiceArea));

				// create a new sub-menu list with the default Service Area nodes 
				var newSubMenuLinks = new List<SubMenuLinks>(serviceAreaLinks);
				// followed by the existent non-service-area ones.
				newSubMenuLinks.AddRange(nonServiceAreaLinks);

				navLink.childs = newSubMenuLinks.ToArray();
			}

			return mainLinks;
		}

		private static IList<SubMenuLinks> AddPrefixesToServiceAreaLinks(
			IEnumerable<SubMenuLinks> serviceAreaLinks, string parentName)
		{
			var specificServiceAreaNavigationLinks = new List<SubMenuLinks>();
			foreach (var link in serviceAreaLinks.Where(nl => nl.type == "location" && nl.IsServiceArea))
			{
				var newChildLink = new SubMenuLinks(link);
				
				newChildLink.seopath = CleanupChannelNamePrefixesForLocationLinks(newChildLink.seopath);
				newChildLink.url = CleanupChannelNamePrefixesForLocationLinks(newChildLink.url);

				switch (parentName)
				{
					case "SALES":
					{
						newChildLink.seopath = $"sales/{link.seopath}";
						newChildLink.url = $"sales/{link.url}";
						newChildLink.editable = true;
						break;
					}
					case "RENTALS":
					{
						newChildLink.seopath = $"rentals/{link.seopath}";
						newChildLink.url = $"rentals/{link.url}";
						newChildLink.editable = true;
						break;
					}
				}

				specificServiceAreaNavigationLinks.Add(newChildLink);
			}

			return specificServiceAreaNavigationLinks;
		}

		private static bool AreServiceAreasEqualToTheNavigationOnes(
			IList<ServiceArea> serviceAreas, IEnumerable<NavigationLinks> navigationLinks)
		{
			// compare user's current Service Areas with the nodes of type service areas
			foreach (var navLink in navigationLinks.Where(nl => nl.name == "SALES" || nl.name == "RENTALS"))
			{
				// get only SALES and RENTALS' children of "location" type that are Service Area nodes
				var serviceAreaChildrenNodes = navLink.childs.Where(nlc =>
					nlc.type == "location" && nlc.IsServiceArea && nlc.ServiceAreaNumber != 0).ToList();

				// if the number of Service Area nodes is different, then something is definitely different
				if (serviceAreas.Count != serviceAreaChildrenNodes.Count)
				{
					return false;
				}

				// normal side by side comparision
				if (serviceAreaChildrenNodes.Where(nlc => nlc.ServiceAreaNumber > 0 && nlc.IdRegion > 0 &&
				                                          serviceAreas[nlc.ServiceAreaNumber - 1].IdRegion !=
				                                          nlc.IdRegion.ToString(Thread.CurrentThread.CurrentCulture))
				    .Select(navLinkChild => new { }).Any())
				{
					return false;
				}
			}

			return true;
		}

		/// <summary>
		/// check non-Service Area nodes if they had paths or not
		/// </summary>
		/// <param name="result"></param>
		/// <returns></returns>
		private static string ValidateAndCorrectNonServiceAreaNodes(string result)
		{
			var mainLinks = new JSSerializer().Deserialize<NavigationLinks[]>(result).ToList();
			if (!mainLinks.Any())
			{
				return result;
			}

			//CheckAndAddPrefixesToNonServiceAreaLinks(mainLinks);
			return new JSSerializer().Serialize(mainLinks);
		}

		/// <summary>
		/// This should be deleted after confirmation
		/// </summary>
		/// <param name="navigationLinks"></param>
		[Obsolete]
		private static void CheckAndAddPrefixesToNonServiceAreaLinks(IEnumerable<NavigationLinks> navigationLinks)
		{
			// compare user's current Service Areas with the nodes of type service areas
			foreach (var navLink in navigationLinks.Where(nl => nl.name == "SALES" || nl.name == "RENTALS"))
			{
				// get only SALES and RENTALS' children of "location" type that are non-Service Area nodes
				foreach (var nonServiceAreaChildrenNode in navLink.childs.Where(nlc =>
					         nlc.type == "location" && (!nlc.IsServiceArea || nlc.ServiceAreaNumber == 0)))
				{
					nonServiceAreaChildrenNode.seopath = CleanupChannelNamePrefixesForLocationLinks(nonServiceAreaChildrenNode.seopath);
					nonServiceAreaChildrenNode.url = CleanupChannelNamePrefixesForLocationLinks(nonServiceAreaChildrenNode.url);

					switch (navLink.name)
					{
						case "SALES":
						{
							if (!nonServiceAreaChildrenNode.seopath.StartsWith("sales/"))
							{
								nonServiceAreaChildrenNode.seopath = $"sales/{nonServiceAreaChildrenNode.seopath}";
								nonServiceAreaChildrenNode.url = $"sales/{nonServiceAreaChildrenNode.url}";
							}

							break;
						}
						case "RENTALS":
						{
							if (!nonServiceAreaChildrenNode.seopath.StartsWith("rentals/"))
							{
								nonServiceAreaChildrenNode.seopath = $"rentals/{nonServiceAreaChildrenNode.seopath}";
								nonServiceAreaChildrenNode.url = $"rentals/{nonServiceAreaChildrenNode.url}";
							}

							break;
						}
					}
				}
			}
		}

		private static string CleanupChannelNamePrefixesForLocationLinks(string link)
			=> link.Replace("sales/", string.Empty).Replace("rentals/", string.Empty);
	}
}
