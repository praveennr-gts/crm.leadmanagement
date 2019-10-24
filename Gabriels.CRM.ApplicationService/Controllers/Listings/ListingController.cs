using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.ApplicationService.Models;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Listings;
using System.Text.RegularExpressions;
using AutoMapper;
using System.Web;
using System.Web.Script.Serialization;

namespace Gabriels.CRM.ApplicationService.Controllers.Listings
{
	public class ListingController : ApiController
	{
		Regex RegexIdAgent = new Regex(@"([0-9]+)-a-([0-9]+-.+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		IMapper Mapper;
		private IListingsBL _listingsBL;
		//private IListingsDataBL _listingsDataBL;

		public ListingController(IListingsBL listingsBL)//, IListingsDataBL listingsDataBL)
		{
			_listingsBL = listingsBL;
			//_listingsDataBL = listingsDataBL;

			var listingProfile = new ListingsMapperProfile();
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile(listingProfile);
				cfg.ValidateInlineMaps = false;
			});

			Mapper = mapperConfiguration.CreateMapper();
		}

		public async Task<ProcessResult> Get(int idAccountGroup, int idWebsite, int searchType = 1, string idListings = null, string idMLS = null, string zip = null, string recordAttributes = null)
		{
			//ElasticSearchType type;
			//if (Enum.IsDefined(typeof(ElasticSearchType), searchType))
			//	type = (ElasticSearchType)searchType;
			//else
			//	return new ProcessResult
			//	{
			//		Data = null,
			//		Message = "Invalid value for searchType parameter.",
			//		Success = false
			//	};

			//if (idAccountGroup == 0 || idWebsite == 0 || searchType == (int)ElasticSearchType.Contacts)
			//	return new ProcessResult
			//	{
			//		Data = null,
			//		Message = "Invalid parameters.",
			//		Success = false
			//	};

			//var defaultRecordAttributes = new string[]
			//									 {
			//										 "meta.idWeb",
			//										 "agents",
			//										 "size.lot.imperial",
			//										 "price",
			//										 "account",
			//										 "meta.website",
			//										 "media.photos",
			//										 "media.virtualTour",
			//										 "media.videoTour"
			//									 };
			//var fields = !string.IsNullOrEmpty(recordAttributes)
			//					? recordAttributes.Split(',').Union(defaultRecordAttributes).ToArray()
			//					: null;

			//Dictionary<string, object> filters = new Dictionary<string, object>();
			//if (!string.IsNullOrEmpty(idListings))
			//	filters.Add("idlistings", idListings);

			//if (!string.IsNullOrEmpty(idMLS))
			//	filters.Add("idmls", idMLS);

			//if (!string.IsNullOrEmpty(zip))
			//	filters.Add("zip", zip);

			//var listingsES = await _listingsBL.GetListingsAsync(idAccountGroup, idWebsite, filters, fields, type);

			//if (listingsES.Item2 > 0)
			//{
			//	var idAgentsPerListing = new Dictionary<string, List<string>>();
			//	foreach (var listing in listingsES.Item1.Where(l => !string.IsNullOrEmpty(l.IdAgents)))
			//	{
			//		idAgentsPerListing.Add(listing.IdListing, listing.IdAgents.Split('^').Select(id => RegexIdAgent.Replace(id, "$2")).Distinct().ToList());
			//	}

			//	var allAgents = await _listingsBL.GetAgentContactInfoAsync(idWebsite, idAgentsPerListing.SelectMany(a => a.Value).Distinct());

			//	var listings = new List<Listing>();
			//	foreach (var listingES in listingsES.Item1)
			//	{
			//		Listing listing = Mapper.Map<Listing>(listingES);

			//		if (allAgents.Any())
			//		{
			//			var idAgents = idAgentsPerListing[listing.IdListing];
			//			var agents = allAgents.Where(a => idAgents.Contains(a.AgentId)).ToList();

			//			if (!string.IsNullOrEmpty(idListings))
			//				listing.ContactListingAgentInfo = agents;

			//			var agentPhotos = agents.Select(a => a.AgentPhoto);
			//			if (agentPhotos.Any())
			//			{
			//				listing.ContactPhotos = string.Join("^", agentPhotos);
			//				listing.PrimaryContactPhoto = agentPhotos.First();
			//			}

			//			var agentEmails = agents.Select(a => a.AgentEmail);
			//			if (agentEmails.Any())
			//			{
			//				listing.ContactEmails = string.Join("^", agentEmails);
			//				listing.PrimaryContactEmail = agentEmails.First();
			//			}

			//			var agentProfile = agents.Select(a => a.AgentProfile);
			//			if (agentProfile.Any())
			//			{
			//				listing.AgentProfile = string.Join("^", agentProfile);
			//				listing.PrimaryAgentProfile = agentProfile.First();
			//			}

			//			var agentTitle = agents.Select(a => a.AgentTitle);
			//			if (agentTitle.Any())
			//			{
			//				listing.AgentTitle = string.Join("^", agentTitle);
			//				listing.ContactTitle = listing.AgentTitle;
			//				listing.PrimaryContactTitle = agentTitle.First();
			//			}

			//			listing.AgentFax = string.Join("^", agents.Select(a => a.AgentFax));
			//			listing.AgentDesignation = string.Join("^", agents.Select(a => a.AgentDesignation));

			//			listing.FacebookUrl = string.Join("^", agents.Select(a => a.FacebookUrl));
			//			listing.TwitterUrl = string.Join("^", agents.Select(a => a.TwitterUrl));
			//			listing.LinkedInUrl = string.Join("^", agents.Select(a => a.LinkedInUrl));
			//			listing.InstagramUrl = string.Join("^", agents.Select(a => a.InstagramUrl));
			//		}

			//		if (type != ElasticSearchType.ExpiredListings)
			//		{
			//			string idListing = listing.IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
			//			var extraListingData = await _listingsBL.GetListingExtraInfoAsync(listing.IdAccountGroup, listing.IdAccount, idListing);
			//			if (extraListingData != null)
			//			{
			//				listing.ListingAreaDescription = extraListingData.ListingAreaDescription;
			//				listing.NoOfParkingPlaces = extraListingData.NoOfParkingPlaces;
			//				listing.LandTenure = extraListingData.LandTenure;
			//				listing.TemplateHeaderLogo = extraListingData.TemplateHeaderLogo;
			//				listing.Refreshments = extraListingData.Refreshments;
			//				if (!string.IsNullOrEmpty(extraListingData.SiteSettings))
			//				{
			//					listing.SiteSettings = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize(extraListingData.SiteSettings, typeof(object));
			//				}
			//			}

			//			if (type == ElasticSearchType.OfflineListings)
			//			{
			//				idListing += "-offline";
			//			}

			//			var listingInfo = await _listingsDataBL.GetListingInfoAsync(idWebsite, idListing);
			//			if (listingInfo != null)
			//			{
			//				listing.CommentsLong = listingInfo.CommentsLong;
			//				listing.CommentsShort = listingInfo.CommentsShort;
			//				listing.SearchLastUpdate = listingInfo.SearchLastUpdate;
			//			}

			//			var multimedia = await _listingsDataBL.GetListingMultimediaAsync(idWebsite, idListing);
			//			if (multimedia != null)
			//			{
			//				var photos = multimedia.Where(p => p.Type == 1).Select(p => p.Path);
			//				if (photos.Any())
			//				{
			//					listing.Photos = string.Join("^", photos);
			//					listing.PhotosUrlEncoded = string.Join("^", photos.Select(p => HttpUtility.UrlEncode(p)));
			//				}

			//				string[] virtualtours = multimedia.Where(p => p.Type == 16).Select(p => p.Path).ToArray();
			//				if (virtualtours.Length == 1)
			//				{
			//					listing.VirtualTour = virtualtours[0];
			//				}
			//				string[] videos = multimedia.Where(p => p.Type == 32).Select(p => p.Path).ToArray();
			//				if (videos.Length == 1)
			//				{
			//					listing.VideoTour = videos[0];
			//				}
			//			}
			//		}

			//		listings.Add(listing);
			//	}

			//	return new ProcessResult
			//	{
			//		Data = !string.IsNullOrEmpty(idListings) ? listings.OrderBy(l => l.IdListing).ToList() : listings,
			//		Message = listingsES.Item2.ToString(),
			//		Success = true
			//	};
			//}

			//return new ProcessResult
			//{
			//	Data = null,
			//	Message = listingsES.Item2 > 0 ? listingsES.Item2.ToString() : "No listings found.",
			//	Success = listingsES.Item2 > 0 ? true : false
			//};

			return null;
		}		
	}
}
