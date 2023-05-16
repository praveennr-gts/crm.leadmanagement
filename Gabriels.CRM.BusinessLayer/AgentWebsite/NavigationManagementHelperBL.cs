using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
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
				switch (parentName)
				{
					case "SALES":
					{
						newChildLink.seopath = $"sales/{link.seopath}";
						newChildLink.url = $"sales/{link.url}";
						break;
					}
					case "RENTALS":
					{
						newChildLink.seopath = $"rentals/{link.seopath}";
						newChildLink.url = $"rentals/{link.url}";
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
					nlc.type == "location" && nlc.IsServiceArea && nlc.ServiceAreaNumber.HasValue).ToList();

				// if the number of Service Area nodes is different, then something is definitely different
				if (serviceAreas.Count != serviceAreaChildrenNodes.Count)
				{
					return false;
				}

				foreach (var navLinkChild in serviceAreaChildrenNodes)
				{
					var childServiceAreaNumber = navLinkChild.ServiceAreaNumber ?? 0;

					// normal side by side comparision
					if (childServiceAreaNumber > 0 && navLinkChild.IdRegion > 0 &&
					    serviceAreas[childServiceAreaNumber - 1].IdRegion !=
					    navLinkChild.IdRegion.ToString(Thread.CurrentThread.CurrentCulture))
					{
						return false;
					}
				}
			}

			return true;
		}
	}
}