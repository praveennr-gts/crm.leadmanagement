using AutoMapper;
using Gabriels.CRM.ApplicationService.Models;
using Gabriels.CRM.BusinessLayer.Agents;
using Gabriels.CRM.BusinessLayer.Entities.Agents;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Gabriels.CRM.ApplicationService.Enums;
using Gabriels.CRM.ApplicationService.Models.Listings;
using Gabriels.CRM.ApplicationService.Responses;
using Gabriels.CRM.Common.Entities.Configuration;
using ListingsMapperProfile = Gabriels.CRM.ApplicationService.Mappers.ListingsMapperProfile;

namespace Gabriels.CRM.ApplicationService.Controllers
{
	using Gabriels.CRM.Common.Entities.Enums;

	public class ListingController : ApiController
	{
		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

		private readonly IMapper _mapper;
		private readonly IListingsBL _listingsBL;
		private readonly IAgentsBL _agentsBL;

		public ListingController(IListingsBL listingsBL, IAgentsBL agentsBL)
		{
			_listingsBL = listingsBL;
			_agentsBL = agentsBL;

			var listingProfile = new ListingsMapperProfile();
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile(listingProfile);
			});

			_mapper = mapperConfiguration.CreateMapper();
		}

		public async Task<ProcessResult> Get(string idListing, string accountHierarchy = null, int idAppUserContext = 0,
			int searchType = 1, string recordAttributes = null)
		{
			if (string.IsNullOrEmpty(idListing))
			{
				return new ProcessResult
				{
					Message = "Invalid idListing parameter.",
					Success = false
				};
			}

			if (!Enum.IsDefined(typeof(SearchType), searchType))
			{
				return new ProcessResult
				{
					Message = "Invalid value for searchType parameter.",
					Success = false
				};
			}

			try
			{
				if (idListing.Contains("-pocket") || searchType == (int) SearchType.PocketListings)
				{
					int id;
					if (idAppUserContext <= 0 || !int.TryParse(idListing.Replace("-pocket", ""), out id))
					{
						return new ProcessResult
						{
							Message = "Invalid parameter(s).",
							Success = false
						};
					}

					var pocketListing = await _listingsBL.GetPocketListingByIdAsync(id, idAppUserContext);
					
					var listing = _mapper.Map<Listing>(pocketListing);				

					IEnumerable<ListingAgent> listingAgents = new List<ListingAgent>();
					if (!string.IsNullOrEmpty(listing.IdAgents))
					{
						listingAgents = await _listingsBL.GetAgentContactInfoAsync(
							listing.IdAgents.Split('^').Distinct());
					}

					if (listingAgents.Any())
					{
						listing.ContactListingAgentInfo = listingAgents.ToList();
						var agentPhotos = listingAgents.Select(a => a.AgentPhoto).ToList();
						if (agentPhotos.Any())
						{
							listing.ContactPhotos = string.Join("^", agentPhotos);
							listing.PrimaryContactPhoto = agentPhotos.First();
						}

						var agentEmails = listingAgents.Select(a => a.AgentEmail).ToList();
						if (agentEmails.Any())
						{
							listing.ContactEmails = string.Join("^", agentEmails);
							listing.PrimaryContactEmail = agentEmails.First();
						}

						var agentProfile = listingAgents.Select(a => a.AgentProfile).ToList();
						if (agentProfile.Any())
						{
							listing.AgentProfile = string.Join("^", agentProfile);
							listing.PrimaryAgentProfile = agentProfile.First();
						}

						var agentTitle = listingAgents.Select(a => a.AgentTitle).ToList();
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
					
					// will adjust after discussion - seems the only place the photos are needed will be on the listing detail page
					// also seems the poker detail page will no longer exist
					// should we move existing photos to multimedia? 

					var multimedia = (await _listingsBL.GetListingMultimediaAsync(pocketListing.Account, pocketListing.IdListing))?.ToList();
					if (multimedia != null && multimedia.Any())
					{
						var photos = multimedia.Where(p => p.Type == 1).ToList();
						if (photos.Any())
						{
							listing.Photos = string.Join("^", photos.Select(p => p.Path));
							listing.PhotosUrlEncoded = string.Join("^", photos.Select(p => p.Path).Select(HttpUtility.UrlEncode));
							listing.PhotosEnhanced = photos;
						}

						var virtualTours = multimedia.Where(p => p.Type == 16).Select(p => p.Path).ToArray();
						if (virtualTours.Length == 1)
						{
							listing.VirtualTour = virtualTours[0];
						}

						var videos = multimedia.Where(p => p.Type == 32).Select(p => p.Path).ToArray();
						if (videos.Length == 1)
						{
							listing.VideoTour = videos[0];
						}
					}

					return new ProcessResult
					{
						Data = new[] { listing },
						Message = "1",
						Success = true
					};
				}

				var elasticSearchType = SetElasticSearchType((SearchType) searchType);
				var fields = SetFields(recordAttributes);

				var listingIds = idListing.Split('|');
				if (elasticSearchType == ElasticSearchType.OfflineListings)
				{
					listingIds = listingIds.Select(id => id.Replace("-offline", "")).ToArray();
				}

				var listingsES = await _listingsBL.GetESRecordsByIdsAsync(
					accountHierarchy, listingIds, fields, elasticSearchType);
				if (listingsES == null || listingsES.Item2 <= 0)
				{
					return new ProcessResult
					{
						Message = "No listings found.",
						Success = false
					};
				}

				var listings = await ProcessESListings(listingsES.Item1, elasticSearchType, accountHierarchy);
				return new ProcessResult
				{
					Data = listings.OrderBy(l => l.IdListing).ToList(),
					Message = listingsES.Item2.ToString(),
					Success = true
				};
			}
			catch (Exception ex)
			{
				Logger.Error("Execute error", ex);
				return new ProcessResult
				{
					Message = "Error.",
					Success = false
				};
			}
		}

		public async Task<ProcessResult> Get(string idAgent, string accountHierarchy = null, int searchType = 1,
			string recordAttributes = null)
		{
			if (string.IsNullOrEmpty(idAgent))
			{
				return new ProcessResult
				{
					Message = "Invalid 'idAgent' parameter.",
					Success = false
				};
			}

			if (!Enum.IsDefined(typeof(SearchType), searchType))
			{
				return new ProcessResult
				{
					Message = "Invalid value for searchType parameter.",
					Success = false
				};
			}

			var elasticSearchType = SetElasticSearchType((SearchType) searchType);
			var fields = SetFields(recordAttributes);

			var listingsES = await _listingsBL.GetRecordByIdAgentAsync(
				accountHierarchy, idAgent, fields, elasticSearchType);
			if (listingsES == null || listingsES.Item2 <= 0)
			{
				return new ProcessResult
				{
					Message = "No listings found.",
					Success = false
				};
			}

			var listings = await ProcessESListings(listingsES.Item1, elasticSearchType, accountHierarchy);
			return new ProcessResult
			{
				Data = listings.OrderBy(l => l.IdListing).ToList(),
				Message = listingsES.Item2.ToString(),
				Success = true
			};
		}

		public async Task<ProcessResult> Get(string idMls, string zip, string accountHierarchy = null,
			int searchType = 1, string recordAttributes = null)
		{
			if (string.IsNullOrEmpty(idMls))
			{
				return new ProcessResult
				{
					Message = "Invalid 'idMLS' parameter.",
					Success = false
				};
			}

			if (string.IsNullOrEmpty(zip))
			{
				return new ProcessResult
				{
					Message = "Invalid 'zip' parameter.",
					Success = false
				};
			}

			if (!Enum.IsDefined(typeof(SearchType), searchType))
			{
				return new ProcessResult
				{
					Message = "Invalid value for searchType parameter.",
					Success = false
				};
			}

			var elasticSearchType = SetElasticSearchType((SearchType) searchType);
			var fields = SetFields(recordAttributes);

			var channels = searchType == (int) SearchType.ExpiredListings
				? new[] {MetaTypeValue.Expired}
				: new[] {MetaTypeValue.Sales, MetaTypeValue.Rentals};
			var listingsES = await _listingsBL.GetListingsByIdMLSAndZipAsync(
				accountHierarchy, channels, idMls, zip, fields);
			if (listingsES == null || listingsES.Item2 <= 0)
			{
				return new ProcessResult
				{
					Message = "No listings found.",
					Success = false
				};
			}

			var listings = await ProcessESListings(listingsES.Item1, elasticSearchType, accountHierarchy);
			return new ProcessResult
			{
				Data = listings.OrderBy(l => l.IdListing).ToList(),
				Message = listingsES.Item2.ToString(),
				Success = true
			};
		}

		public async Task<ProcessResultAgents> Get(string idAgent, bool agentRecord, string accountHierarchy = null,
			string recordAttributes = null)
		{
			if (string.IsNullOrEmpty(idAgent))
			{
				return new ProcessResultAgents
				{
					Message = "Invalid 'idAgent' parameter.",
					Success = false
				};
			}

			if (!agentRecord)
			{
				return new ProcessResultAgents
				{
					Message = "Invalid 'agentRecord' parameter.",
					Success = false
				};
			}

			var fields = SetFields(recordAttributes);
			var agentsES = await _agentsBL.GetRecordsByIdsAsync(accountHierarchy, new[] {idAgent}, fields); //.ConfigureAwait(false);

			if (agentsES == null || agentsES.Item2 <= 0)
			{
				return new ProcessResultAgents
				{
					Message = "No agents found.",
					Success = false
				};
			}

			var agents = await ProcessESAgents(agentsES.Item1, accountHierarchy);
			return new ProcessResultAgents
			{
				Data = agents,
				Message = agentsES.Item2.ToString(),
				Success = true
			};
		}

		private async Task<IEnumerable<Listing>> ProcessESListings(IEnumerable<ListingES> listingsES,
			ElasticSearchType elasticSearchType, string accountHierarchy)
		{
			var listings = new List<Listing>();
			foreach (var listingES in listingsES)
			{
				var listing = _mapper.Map<Listing>(listingES);
				if (string.IsNullOrEmpty(accountHierarchy))
				{
					accountHierarchy = listingES.Account;
				}

				IEnumerable<ListingAgent> listingAgents = new List<ListingAgent>();
				if (!string.IsNullOrEmpty(listing.IdAgents))
				{
					listingAgents = await _listingsBL.GetAgentContactInfoAsync(
						listing.IdAgents.Split('^').Distinct());
				}

				if (listingAgents.Any())
				{
					listing.ContactListingAgentInfo = listingAgents.ToList();
					var agentPhotos = listingAgents.Select(a => a.AgentPhoto).ToList();
					if (agentPhotos.Any())
					{
						listing.ContactPhotos = string.Join("^", agentPhotos);
						listing.PrimaryContactPhoto = agentPhotos.First();
					}

					var agentEmails = listingAgents.Select(a => a.AgentEmail).ToList();
					if (agentEmails.Any())
					{
						listing.ContactEmails = string.Join("^", agentEmails);
						listing.PrimaryContactEmail = agentEmails.First();
					}

					var agentProfile = listingAgents.Select(a => a.AgentProfile).ToList();
					if (agentProfile.Any())
					{
						listing.AgentProfile = string.Join("^", agentProfile);
						listing.PrimaryAgentProfile = agentProfile.First();
					}

					var agentTitle = listingAgents.Select(a => a.AgentTitle).ToList();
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

				if (listingES.Channel != MetaTypeValue.Expired)
				{
					var partialIdListing = listing.IdListing.Split(new[] {"-l-"}, StringSplitOptions.None)
						.Skip(1).FirstOrDefault();
					if (!string.IsNullOrEmpty(partialIdListing))
					{
						var extraListingData = await _listingsBL.GetListingExtraInfoAsync(accountHierarchy,
							partialIdListing);
						if (extraListingData != null)
						{
							listing.ListingAreaDescription = extraListingData.ListingAreaDescription;
							listing.NoOfParkingPlaces = extraListingData.NoOfParkingPlaces;
							listing.LandTenure = extraListingData.LandTenure;
							listing.TemplateHeaderLogo = extraListingData.TemplateHeaderLogo;
							listing.Refreshments = extraListingData.Refreshments;
						}

						if (elasticSearchType == ElasticSearchType.OfflineListings)
						{
							partialIdListing += "-offline";
						}

						var listingInfo = await _listingsBL.GetListingInfoAsync(accountHierarchy, partialIdListing);
						if (listingInfo != null)
						{
							listing.CommentsLong = listingInfo.CommentsLong;
							listing.CommentsShort = listingInfo.CommentsShort;
							listing.SearchLastUpdate = listingInfo.SearchLastUpdate;
						}

						var multimedia = (await _listingsBL.GetListingMultimediaAsync(accountHierarchy,
							partialIdListing))?.ToList();
						if (multimedia != null && multimedia.Any())
						{
							var photos = multimedia.Where(p => p.Type == 1).ToList();
							if (photos.Any())
							{
								listing.Photos = string.Join("^", photos.Select(p => p.Path));
								listing.PhotosUrlEncoded = string.Join("^", photos.Select(p => p.Path).Select(HttpUtility.UrlEncode));
								listing.PhotosEnhanced = photos;
							}

							var virtualTours = multimedia.Where(p => p.Type == 16).Select(p => p.Path).ToArray();
							if (virtualTours.Length == 1)
							{
								listing.VirtualTour = virtualTours[0];
							}

							var videos = multimedia.Where(p => p.Type == 32).Select(p => p.Path).ToArray();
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

		private async Task<IEnumerable<AgentES>> ProcessESAgents(IEnumerable<AgentES> agentsES, string accountHierarchy)
		{
			var agents = new List<AgentES>();
			foreach (var agentES in agentsES)
			{
				if (string.IsNullOrEmpty(accountHierarchy))
				{
					accountHierarchy = agentES.Account;
				}

				var listingAgents = (await _listingsBL.GetAgentContactInfoAsync(new[] {agentES.IdAgent}))?.ToList();
				if (listingAgents != null && listingAgents.Any())
				{
					var agentPhotos = listingAgents.Select(a => a.AgentPhoto).ToList();
					if (agentPhotos.Any())
					{
						agentES.PrimaryContactPhoto = agentPhotos.First();
					}

					var agentEmails = listingAgents.Select(a => a.AgentEmail).ToList();
					if (agentEmails.Any())
					{
						agentES.PrimaryContactEmail = agentEmails.First();
					}

					var agentProfile = listingAgents.Select(a => a.AgentProfile).ToList();
					if (agentProfile.Any())
					{
						agentES.PrimaryAgentProfile = agentProfile.First();
					}

					var agentTitle = listingAgents.Select(a => a.AgentTitle).ToList();
					if (agentTitle.Any())
					{
						agentES.AgentTitle = string.Join("^", agentTitle);
					}

					agentES.AgentDesignation = string.Join("^", listingAgents.Select(a => a.AgentDesignation));

					agentES.FacebookUrl = string.Join("^", listingAgents.Select(a => a.FacebookUrl));
					agentES.LinkedInUrl = string.Join("^", listingAgents.Select(a => a.LinkedInUrl));
					agentES.InstagramUrl = string.Join("^", listingAgents.Select(a => a.InstagramUrl));
					agentES.TwitterUrl = string.Join("^", listingAgents.Select(a => a.TwitterUrl));
				}

				agents.Add(agentES);
			}

			return agents;
		}

		private static string[] SetFields(string recordAttributes)
		{
			var defaultRecordAttributes = new[]
			{
				"meta.idWeb",
				"agents",
				"size.lot.imperial",
				"price",
				"account",
				"meta.website",
				"media.photos",
				"media.virtualTour",
				"media.virtualTour3D",
				"media.videoTour",
				"features.propertyType",
				"features.baths.full",
				"features.baths.partial",
				"features.baths.half",
				"features.bedrooms"
			};

			return !string.IsNullOrEmpty(recordAttributes)
				? recordAttributes.Split(',').Union(defaultRecordAttributes).ToArray()
				: null;
		}

		private static ElasticSearchType SetElasticSearchType(SearchType searchType)
		{
			switch (searchType)
			{
				case SearchType.OfflineListings:
				{
					return ElasticSearchType.OfflineListings;
				}
				default:
				{
					return ElasticSearchType.Listings;
				}
			}
		}
	}
}