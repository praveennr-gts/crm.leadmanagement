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
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;

namespace Gabriels.CRM.ApplicationService.Controllers.Listings
{
	public class ListingController : ApiController
	{
		Regex RegexIdAgent = new Regex(@"([0-9]+)-a-([0-9]+-.+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		IMapper Mapper;
		private IListingsBL _listingsBL;
		private IListingsDataBL _listingsDataBL;

		public ListingController(IListingsBL listingsBL, IListingsDataBL listingsDataBL)
		{
			_listingsBL = listingsBL;
			_listingsDataBL = listingsDataBL;

			var listingProfile = new ListingsMapperProfile();
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile(listingProfile);
				cfg.ValidateInlineMaps = false;
			});

			Mapper = mapperConfiguration.CreateMapper();
		}

		public async Task<ProcessResult> Get(string ids, string idMLS, string zip, string idAgent, string accountHierarchy, int idAppUserContext, int searchType = 1, string recordAttributes = null)
		{
			ElasticSearchType elasticSearchType;
			if (!Enum.IsDefined(typeof(ElasticSearchType), searchType) || searchType == (int)ElasticSearchType.Contacts)
				return new ProcessResult
				{
					Data = null,
					Message = "Invalid value for searchType parameter.",
					Success = false
				};
			else
				elasticSearchType = (ElasticSearchType)searchType;

			if (string.IsNullOrEmpty(ids) && string.IsNullOrEmpty(idMLS) && string.IsNullOrEmpty(zip) && string.IsNullOrEmpty(idAgent))
				return new ProcessResult
				{
					Data = null,
					Message = "Invalid parameter(s).",
					Success = false
				};

			bool isPocketListing = (!string.IsNullOrEmpty(ids) && ids.Contains("-pocket")) || elasticSearchType == ElasticSearchType.PocketListings;
			if (isPocketListing)
			{
				int idListing;
				if (idAppUserContext <= 0 || !int.TryParse(ids.Replace("-pocket", ""), out idListing))
					return new ProcessResult
					{
						Data = null,
						Message = "Invalid parameter(s).",
						Success = false
					};

				var pocketListing = await _listingsBL.GetPocketListingByIdAsync(idListing, idAppUserContext);

				return new ProcessResult
				{
					Data = new[] { Mapper.Map<Listing>(pocketListing) },
					Message = "Invalid parameter(s).",
					Success = false
				};
			}

			var defaultRecordAttributes = new string[]
												 {
													 "meta.idWeb",
													 "agents",
													 "size.lot.imperial",
													 "price",
													 "account",
													 "meta.website",
													 "media.photos",
													 "media.virtualTour",
													 "media.videoTour"
												 };
			var fields = !string.IsNullOrEmpty(recordAttributes)
								? recordAttributes.Split(',').Union(defaultRecordAttributes).ToArray()
								: null;

			var listingsES = !string.IsNullOrEmpty(ids)
								? await _listingsBL.GeRecordsByIdsAsync(ids.Split('|'), fields, elasticSearchType)
								: !string.IsNullOrEmpty(idAgent)
									? await _listingsBL.GetRecordByIdAgentAsync(idAgent, fields, elasticSearchType)
									: await _listingsBL.GetListingsByIdMLSAndZipAsync(idMLS, zip, fields, elasticSearchType);

			if (!string.IsNullOrEmpty(ids))
			{
				var listingIds = ids.Split('|');
				if (elasticSearchType == ElasticSearchType.OfflineListings)
					listingIds = listingIds.Select(id => id.Replace("-offline", "")).ToArray();

				listingsES = await _listingsBL.GeRecordsByIdsAsync(listingIds, fields, elasticSearchType);
			}
			else if (!string.IsNullOrEmpty(idAgent))
				listingsES = await _listingsBL.GetRecordByIdAgentAsync(idAgent, fields, elasticSearchType);
			else
				listingsES = await _listingsBL.GetListingsByIdMLSAndZipAsync(idMLS, zip, fields, elasticSearchType);

			if (listingsES.Item2 > 0)
			{
				var listings = await ProcessESListings(listingsES.Item1, elasticSearchType, accountHierarchy);

				return new ProcessResult
				{
					Data = listings.OrderBy(l => l.IdListing).ToList(),
					Message = listingsES.Item2.ToString(),
					Success = true
				};
			}

			return new ProcessResult
			{
				Data = null,
				Message = listingsES.Item2 > 0 ? listingsES.Item2.ToString() : "No listings found.",
				Success = listingsES.Item2 > 0 ? true : false
			};
		}
		
		private async Task<IEnumerable<Listing>> ProcessESListings(IEnumerable<ListingES> listingsES, ElasticSearchType elasticSearchType, string accountHierarchy)
		{
			var listings = new List<Listing>();
			foreach (var listingES in listingsES)
			{
				Listing listing = Mapper.Map<Listing>(listingES);

				if (string.IsNullOrEmpty(accountHierarchy))
					accountHierarchy = listingES.Account;

				IEnumerable<ListingAgent> listingAgents = new List<ListingAgent>();
				if (!string.IsNullOrEmpty(listing.IdAgents))
				{
					listingAgents = await _listingsBL.GetAgentContactInfoAsync(accountHierarchy, listing.IdAgents.Split('^').Select(id => RegexIdAgent.Replace(id, "$2")).Distinct());
				}
				
				if (listingAgents.Any())
				{
					listing.ContactListingAgentInfo = listingAgents.ToList();

					var agentPhotos = listingAgents.Select(a => a.AgentPhoto);
					if (agentPhotos.Any())
					{
						listing.ContactPhotos = string.Join("^", agentPhotos);
						listing.PrimaryContactPhoto = agentPhotos.First();
					}

					var agentEmails = listingAgents.Select(a => a.AgentEmail);
					if (agentEmails.Any())
					{
						listing.ContactEmails = string.Join("^", agentEmails);
						listing.PrimaryContactEmail = agentEmails.First();
					}

					var agentProfile = listingAgents.Select(a => a.AgentProfile);
					if (agentProfile.Any())
					{
						listing.AgentProfile = string.Join("^", agentProfile);
						listing.PrimaryAgentProfile = agentProfile.First();
					}

					var agentTitle = listingAgents.Select(a => a.AgentTitle);
					if (agentTitle.Any())
					{
						listing.AgentTitle = string.Join("^", agentTitle);
						listing.ContactTitle = listing.AgentTitle;
						listing.PrimaryContactTitle = agentTitle.First();
					}

					listing.AgentFax = string.Join("^", listingAgents.Select(a => a.AgentFax));
					listing.AgentDesignation = string.Join("^", listingAgents.Select(a => a.AgentDesignation));

					listing.FacebookUrl = string.Join("^", listingAgents.Select(a => a.FacebookUrl));
					listing.TwitterUrl = string.Join("^", listingAgents.Select(a => a.TwitterUrl));
					listing.LinkedInUrl = string.Join("^", listingAgents.Select(a => a.LinkedInUrl));
					listing.InstagramUrl = string.Join("^", listingAgents.Select(a => a.InstagramUrl));
				}

				if (elasticSearchType != ElasticSearchType.ExpiredListings)
				{
					string partialIdListing = listing.IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None).Skip(1).FirstOrDefault();
					if (!string.IsNullOrEmpty(partialIdListing))
					{
						var extraListingData = await _listingsBL.GetListingExtraInfoAsync(accountHierarchy, partialIdListing);
						if (extraListingData != null)
						{
							listing.ListingAreaDescription = extraListingData.ListingAreaDescription;
							listing.NoOfParkingPlaces = extraListingData.NoOfParkingPlaces;
							listing.LandTenure = extraListingData.LandTenure;
							listing.TemplateHeaderLogo = extraListingData.TemplateHeaderLogo;
							listing.Refreshments = extraListingData.Refreshments;
							if (!string.IsNullOrEmpty(extraListingData.SiteSettings))
							{
								listing.SiteSettings = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize(extraListingData.SiteSettings, typeof(object));
							}
						}

						if (elasticSearchType == ElasticSearchType.OfflineListings)
						{
							partialIdListing += "-offline";
						}

						var listingInfo = await _listingsDataBL.GetListingInfoAsync(accountHierarchy, partialIdListing);
						if (listingInfo != null)
						{
							listing.CommentsLong = listingInfo.CommentsLong;
							listing.CommentsShort = listingInfo.CommentsShort;
							listing.SearchLastUpdate = listingInfo.SearchLastUpdate;
						}

						var multimedia = await _listingsDataBL.GetListingMultimediaAsync(accountHierarchy, partialIdListing);
						if (multimedia != null)
						{
							var photos = multimedia.Where(p => p.Type == 1).Select(p => p.Path);
							if (photos.Any())
							{
								listing.Photos = string.Join("^", photos);
								listing.PhotosUrlEncoded = string.Join("^", photos.Select(p => HttpUtility.UrlEncode(p)));
							}

							string[] virtualtours = multimedia.Where(p => p.Type == 16).Select(p => p.Path).ToArray();
							if (virtualtours.Length == 1)
							{
								listing.VirtualTour = virtualtours[0];
							}
							string[] videos = multimedia.Where(p => p.Type == 32).Select(p => p.Path).ToArray();
							if (videos.Length == 1)
							{
								listing.VideoTour = videos[0];
							}
						}
					}
				}

				listings.Add(listing);
			}

			return listings;
		}
	}
}
