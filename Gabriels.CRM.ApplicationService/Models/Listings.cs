//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using Gabriels.CRM.ModuleContainer;
//using Gabriels.CRM.BusinessLayer.Listings;
//using Gabriels.CRM.Common.Enums;
//using System.Text.RegularExpressions;
//using System.Web;
//using System.Threading.Tasks;
//using Gabriels.CRM.BusinessLayer.Base;
//using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
//using AutoMapper;
//using System.Reflection;
//using System.Web.Script.Serialization;

//namespace Gabriels.CRM.ApplicationService.Models
//{
//	public class Listings
//	{
//		Regex RegexIdAgent = new Regex(@"([0-9]+)-a-([0-9]+-.+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
//		IMapper Mapper;


//		public Listings()
//		{
//			var listingProfile = new ListingsMapperProfile();
//			var mapperConfiguration = new MapperConfiguration(cfg =>
//			{
//				cfg.AddProfile(listingProfile);
//				cfg.ValidateInlineMaps = false;
//			});

//			Mapper = mapperConfiguration.CreateMapper();

//		}

//		public async Task<ProcessResult> GetListings(int idAccountGroup, int idWebsite, Dictionary<string, object> filters, string[] fields, ElasticSearchType type)
//		{
//			//var listingsBL = Container.Resolve<IListingsBL>();
//			//var listingsES = await listingsBL.GetListingsAsync(idAccountGroup, idWebsite, filters, fields, type);

//			//if (listingsES.Item2 > 0)
//			//{
//			//	var listingsDataBL = Container.Resolve<IListingsDataBL>();

//			//	var idAgentsPerListing = new Dictionary<string, List<string>>();
//			//	foreach (var listing in listingsES.Item1.Where(l => !string.IsNullOrEmpty(l.IdAgents)))
//			//	{
//			//		idAgentsPerListing.Add(listing.IdListing, listing.IdAgents.Split('^').Select(id => RegexIdAgent.Replace(id, "$2")).Distinct().ToList());
//			//	}

//			//	var allAgents = await listingsBL.GetAgentContactInfoAsync(idWebsite, idAgentsPerListing.SelectMany(a => a.Value).Distinct());

//			//	var idListings = filters.ContainsKey("idlistings") ? filters["idlistings"].ToString() : string.Empty;

//			//	var listings = new List<Listing>();
//			//	foreach (var listingES in listingsES.Item1)
//			//	{
//			//		Listing listing = Mapper.Map<Listing>(listingES);

//			//		if (allAgents.Any())
//			//		{
//			//			var idAgents = idAgentsPerListing[listing.IdListing];
//			//			var agents = allAgents.Where(a => idAgents.Contains(a.AgentId)).ToList();

//			//			if (!string.IsNullOrEmpty(idListings))
//			//				listing.ContactListingAgentInfo = agents;

//			//			var agentPhotos = agents.Select(a => a.AgentPhoto);
//			//			if (agentPhotos.Any())
//			//			{
//			//				listing.ContactPhotos = string.Join("^", agentPhotos);
//			//				listing.PrimaryContactPhoto = agentPhotos.First();
//			//			}

//			//			var agentEmails = agents.Select(a => a.AgentEmail);
//			//			if (agentEmails.Any())
//			//			{
//			//				listing.ContactEmails = string.Join("^", agentEmails);
//			//				listing.PrimaryContactEmail = agentEmails.First();
//			//			}

//			//			var agentProfile = agents.Select(a => a.AgentProfile);
//			//			if (agentProfile.Any())
//			//			{
//			//				listing.AgentProfile = string.Join("^", agentProfile);
//			//				listing.PrimaryAgentProfile = agentProfile.First();
//			//			}

//			//			var agentTitle = agents.Select(a => a.AgentTitle);
//			//			if (agentTitle.Any())
//			//			{
//			//				listing.AgentTitle = string.Join("^", agentTitle);
//			//				listing.ContactTitle = listing.AgentTitle;
//			//				listing.PrimaryContactTitle = agentTitle.First();
//			//			}

//			//			listing.AgentFax = string.Join("^", agents.Select(a => a.AgentFax));
//			//			listing.AgentDesignation = string.Join("^", agents.Select(a => a.AgentDesignation));

//			//			listing.FacebookUrl = string.Join("^", agents.Select(a => a.FacebookUrl));
//			//			listing.TwitterUrl = string.Join("^", agents.Select(a => a.TwitterUrl));
//			//			listing.LinkedInUrl = string.Join("^", agents.Select(a => a.LinkedInUrl));
//			//			listing.InstagramUrl = string.Join("^", agents.Select(a => a.InstagramUrl));
//			//		}

//			//		if (type != ElasticSearchType.ExpiredListings)
//			//		{
//			//			string idListing = listing.IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
//			//			var extraListingData = await listingsBL.GetListingExtraInfoAsync(listing.IdAccountGroup, listing.IdAccount, idListing);
//			//			if (extraListingData != null)
//			//			{
//			//				listing.ListingAreaDescription = extraListingData.ListingAreaDescription;
//			//				listing.NoOfParkingPlaces = extraListingData.NoOfParkingPlaces;
//			//				listing.LandTenure = extraListingData.LandTenure;
//			//				listing.TemplateHeaderLogo = extraListingData.TemplateHeaderLogo;
//			//				listing.Refreshments = extraListingData.Refreshments;
//			//				if (!string.IsNullOrEmpty(extraListingData.SiteSettings))
//			//				{
//			//					listing.SiteSettings = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize(extraListingData.SiteSettings, typeof(object));
//			//				}
//			//			}

//			//			if (type == ElasticSearchType.OfflineListings)
//			//			{
//			//				idListing += "-offline";
//			//			}

//			//			var listingInfo = await listingsDataBL.GetListingInfoAsync(idWebsite, idListing);
//			//			if (listingInfo != null)
//			//			{
//			//				listing.CommentsLong = listingInfo.CommentsLong;
//			//				listing.CommentsShort = listingInfo.CommentsShort;
//			//				listing.SearchLastUpdate = listingInfo.SearchLastUpdate;
//			//			}

//			//			var multimedia = await listingsDataBL.GetListingMultimediaAsync(idWebsite, idListing);
//			//			if (multimedia != null)
//			//			{
//			//				var photos = multimedia.Where(p => p.Type == 1).Select(p => p.Path);
//			//				if (photos.Any())
//			//				{
//			//					listing.Photos = string.Join("^", photos);
//			//					listing.PhotosUrlEncoded = string.Join("^", photos.Select(p => HttpUtility.UrlEncode(p)));
//			//				}

//			//				string[] virtualtours = multimedia.Where(p => p.Type == 16).Select(p => p.Path).ToArray();
//			//				if (virtualtours.Length == 1)
//			//				{
//			//					listing.VirtualTour = virtualtours[0];
//			//				}
//			//				string[] videos = multimedia.Where(p => p.Type == 32).Select(p => p.Path).ToArray();
//			//				if (videos.Length == 1)
//			//				{
//			//					listing.VideoTour = videos[0];
//			//				}
//			//			}
//			//		}

//			//		listings.Add(listing);
//			//	}

//			//	return new ProcessResult
//			//	{
//			//		Data = !string.IsNullOrEmpty(idListings) ? listings.OrderBy(l => l.IdListing).ToList() : listings,
//			//		Message = listingsES.Item2.ToString(),
//			//		Success = true
//			//	};
//			//}

//			return new ProcessResult
//			{
//				Data = null,
//				Message = "No listings found.",
//				Success = false
//			};
//		}
//	}
//}