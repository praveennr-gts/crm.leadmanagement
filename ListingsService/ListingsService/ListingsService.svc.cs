using System;
using System.Collections.Generic;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.ModuleContainer;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.LeadCore.Utilities;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Text.RegularExpressions;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;
using System.Web.Script.Serialization;
using System.Web;

namespace ListingsService
{
	public class ListingsService : IListingsService
	{

		Regex RegexIdAgent = new Regex(@"([0-9]+)-a-([0-9]+-?+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		public ProcessResult GetListings(int idAccountGroup, int idWebsite, int searchType, string idListings, string idMLS, string zip, string recordAttributes, string token)
		{
			ElasticSearchType type;
			if (Enum.IsDefined(typeof(ElasticSearchType), searchType))
				type = (ElasticSearchType)searchType;
			else
				return new ProcessResult
				{
					Data = null,
					Message = "Invalid value for searchType parameter.",
					Success = false
				};

			if ((!string.IsNullOrEmpty(idListings) && idListings.Contains("-pocket")) || type == ElasticSearchType.PocketListings)
				return GetPocketListings(token, idListings);

			if (idAccountGroup == 0 || idWebsite == 0 || searchType == (int)ElasticSearchType.Contacts)
				return new ProcessResult
				{
					Data = null,
					Message = "Invalid parameters.",
					Success = false
				};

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

			Dictionary<string, object> filters = new Dictionary<string, object>();
			if (!string.IsNullOrEmpty(idListings))
				filters.Add("idlistings", idListings);

			if (!string.IsNullOrEmpty(idMLS))
				filters.Add("idmls", idMLS);

			if (!string.IsNullOrEmpty(zip))
				filters.Add("zip", zip);

			return GetListings(idAccountGroup, idWebsite, filters, fields, type);
		}

		private List<KeyValuePair<int, string>> GetListingMultimedia(string IdListing, int IdClient)
		{
			IdListing = IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
			List<KeyValuePair<int, string>> photos = new List<KeyValuePair<int, string>>();

			SqlParameter[] parameters = new SqlParameter[]
											{
											   new SqlParameter("@IdListing", IdListing),
											   new SqlParameter("@idWebsite", IdClient)
											};
			try
			{
				DataSet multimediaResult = DbHelperSQL.RunProcedure("usp_EnhanceListing_GetMultimedia", parameters, "Photos", ConfigurationManager.ConnectionStrings["CRMListingsConnectionString"].ConnectionString);
				if (multimediaResult != null && multimediaResult.Tables.Count > 0 && multimediaResult.Tables[0].Rows.Count > 0)
				{
					photos.AddRange(from DataRow record in multimediaResult.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt16(record["Type"]), Convert.ToString(record["Path"])));
				}

			}
			catch (Exception ex)
			{
				//log exception?
			}
			return photos;

		}

		private Dictionary<string, ListingAgent> GetContactInfos(string[] IdAgents, int IDClient)
		{
			List<ListingAgent> agents = new List<ListingAgent>();
			Dictionary<string, ListingAgent> agentsLookup = new Dictionary<string, ListingAgent>();
			if (IdAgents.Length > 0)
				try
				{
					string ids = String.Join(",", IdAgents);
					DataSet ds = DbHelperSQL.RunProcedure("usp_Utility_GetAgentContactInfo",
						new SqlParameter[]
						{
							new SqlParameter("@IdClient", IDClient),
							new SqlParameter("@IdAgent", ids)
						}, "Url");


					if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
					{
						agents.AddRange(from DataRow record in ds.Tables[0].Rows select new ListingAgent(record));
						foreach (ListingAgent agentContactInfo in agents)
						{
							agentsLookup.Add(agentContactInfo.AgentId, agentContactInfo);
						}
					}
				}
				catch (Exception ex)
				{
					// log exection
				}
			return agentsLookup;

		}

		private Dictionary<string, string> GetListingInfo(string IdListing, int IdWebsite)
		{
			var result = new Dictionary<string, string>();
			IdListing = IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
			SqlParameter[] parameters = new SqlParameter[]
										{
											   new SqlParameter("@IdListing", IdListing),
											   new SqlParameter("@IdWebsite", IdWebsite)
										};

			DataSet ds = DbHelperSQL.RunProcedure("usp_EnhanceListing_GetListingInfo", parameters, "ExtraInfo", ConfigurationManager.ConnectionStrings["CRMListingsConnectionString"].ConnectionString);

			if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
			{
				result.Add("CommentsLong", Convert.ToString(ds.Tables[0].Rows[0]["CommentsLong"]));
				result.Add("CommentsShort", Convert.ToString(ds.Tables[0].Rows[0]["CommentsShort"]));
				result.Add("SearchLastUpdate", Convert.ToString(ds.Tables[0].Rows[0]["SearchLastUpdate"]));

			}
			return result;
		}

		private Dictionary<string, string> GetListingExtraInfo(int idAccountGroup, int idAccount, string idListing)
		{
			var result = new Dictionary<string, string>();
			string id = idListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
			var sqlparams = new SqlParameter[]
								{
									new SqlParameter("@IdAccountGroup", idAccountGroup),
									new SqlParameter("@IdAccount", idAccount),
									new SqlParameter("@IdListing", id)
								};
			DataSet ds = DbHelperSQL.RunProcedure("usp_Listing_GetExtraInfo", sqlparams, "ExtraInfo");

			if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
			{
				foreach (DataColumn dc in ds.Tables[0].Columns)
				{
					result.Add(dc.ColumnName, Convert.ToString(ds.Tables[0].Rows[0][dc.ColumnName]));
				}
			}
			return result;
		}

		private ProcessResult GetPocketListings(string token, string idListings)
		{
			if (string.IsNullOrEmpty(token))
				return new ProcessResult
				{
					Data = null,
					Message = "Bad Parameters",
					Success = false
				};

			SqlParameter[] parameters = new SqlParameter[]
								{
										new SqlParameter("@IdListing", idListings),
										new SqlParameter("@AuthenticationToken", token)
								};
			try
			{
				DataSet pListings = DbHelperSQL.RunProcedure("usp_Listing_GetPocketListingById", parameters, "pocketListing");
				if (pListings != null && pListings.Tables.Count > 0 && pListings.Tables[0].Rows.Count > 0)
				{

					List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
					foreach (DataRow record in pListings.Tables[0].Rows)
					{
						Dictionary<string, string> data = (Dictionary<string, string>)new JavaScriptSerializer().Deserialize(Convert.ToString(record["ListingInfo"]), typeof(Dictionary<string, string>));
						recList.Add(data);
					}

					return new ProcessResult
					{
						Data = recList.ToArray(),
						Message = "1",
						Success = true
					};
				}
				else
				{
					return new ProcessResult
					{
						Data = null,
						Message = string.Format("Pocket listing [{0}] not found", idListings),
						Success = false
					};
				}

			}
			catch (Exception ex)
			{
				return new ProcessResult
				{
					Data = null,
					Message = string.Format("Error getting  pocket listing {0} -ErrorDetails[{1}]", idListings, ex.Message),
					Success = false
				};

			}
		}

		private ProcessResult GetListings(int idAccountGroup, int idWebsite, Dictionary<string, object> filters, string[] fields, ElasticSearchType type)
		{
			var listingsES = Container.Resolve<IListingsBL>().GetListingsAsync(idAccountGroup, idWebsite, filters, fields, type);

			if (listingsES.Result.Item2 > 0)
			{
				var idAgentsPerListing = new Dictionary<string, List<string>>();
				foreach (var listing in listingsES.Result.Item1.Where(l => !string.IsNullOrEmpty(l.IdAgents)))
				{
					idAgentsPerListing.Add(listing.IdListing, listing.IdAgents.Split('^').Select(id => RegexIdAgent.Replace(id, "$2")).Distinct().ToList());
				}

				Dictionary<string, ListingAgent> allAgents = GetContactInfos(idAgentsPerListing.SelectMany(a => a.Value).Distinct().ToArray(), idWebsite);

				foreach (var listing in listingsES.Result.Item1)
				{
					if (allAgents.Count > 0)
					{
						var idAgents = idAgentsPerListing[listing.IdListing];
						var agents = idAgents.Where(id => allAgents.ContainsKey(id)).Select(i => allAgents[i]).ToList();

						if (!string.IsNullOrEmpty(filters["idListings"].ToString()))
							listing.ContactListingAgentInfo = agents;

						var agentPhotos = agents.Select(a => a.AgentPhoto);
						if (agentPhotos.Any())
						{
							listing.ContactPhotos = string.Join("^", agentPhotos);
							listing.PrimaryContactPhoto = agentPhotos.First();
						}

						var agentEmails = agents.Select(a => a.AgentEmail);
						if (agentEmails.Any())
						{
							listing.ContactEmails = string.Join("^", agentEmails);
							listing.PrimaryContactEmail = agentEmails.First();
						}

						var agentProfile = agents.Select(a => a.AgentProfile);
						if (agentProfile.Any())
						{
							listing.AgentProfile = string.Join("^", agentProfile);
							listing.PrimaryAgentProfile = agentProfile.First();
						}

						var agentTitle = agents.Select(a => a.AgentTitle);
						if (agentTitle.Any())
						{
							listing.AgentTitle = string.Join("^", agentTitle);
							listing.ContactTitle = listing.AgentTitle;
							listing.PrimaryContactTitle = agentTitle.First();
						}

						listing.AgentFax = string.Join("^", agents.Select(a => a.AgentFax));
						listing.AgentDesignation = string.Join("^", agents.Select(a => a.AgentDesignation));

						listing.FacebookUrl = string.Join("^", agents.Select(a => a.FacebookUrl));
						listing.TwitterUrl = string.Join("^", agents.Select(a => a.TwitterUrl));
						listing.LinkedInUrl = string.Join("^", agents.Select(a => a.LinkedInUrl));
						listing.InstagramUrl = string.Join("^", agents.Select(a => a.InstagramUrl));
					}

					if (type != ElasticSearchType.ExpiredListings)
					{
						Dictionary<string, string> extraListingData = GetListingExtraInfo(listing.IdAccountGroup, listing.IdAccount, listing.IdListing);
						foreach (string key in extraListingData.Keys)
						{
							if (!string.IsNullOrEmpty(extraListingData[key]))
							{
								if (key == "SiteSettings")
								{
									var ss = (object)(new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue }).Deserialize(
										extraListingData[key], typeof(object));
									listing.SiteSettings = ss;
								}
								else
								{
									if (key == "ListingAreaDescription")
										listing.ListingAreaDescription = extraListingData[key];
									if (key == "NoOfParkingPlaces")
										listing.NoOfParkingPlaces = extraListingData[key];
									if (key == "LandTenure")
										listing.LandTenure = extraListingData[key];
									if (key == "TemplateHeaderLogo")
										listing.TemplateHeaderLogo = extraListingData[key];
									if (key == "Refreshments")
										listing.Refreshments = extraListingData[key];
								}
							}
						}

						string id_listing = listing.IdListing;
						if (type == ElasticSearchType.OfflineListings)
						{
							id_listing += "-offline";
						}

						Dictionary<string, string> listingInfo = GetListingInfo(id_listing, idWebsite);
						foreach (string key in listingInfo.Keys)
						{
							if (!string.IsNullOrEmpty(listingInfo[key]))
							{
								if (key == "CommentsLong")
									listing.CommentsLong = listingInfo[key];
								if (key == "CommentsShort")
									listing.CommentsShort = listingInfo[key];
								if (key == "SearchLastUpdate")
									listing.SearchLastUpdate = listingInfo[key];

							}
						}

						List<KeyValuePair<int, string>> multimedia = GetListingMultimedia(id_listing, idWebsite);

						if (multimedia != null && multimedia.Count > 0)
						{
							string[] photos = multimedia.Where(p => p.Key == 1).Select(p => p.Value).ToArray();
							if (photos.Length > 0)
							{
								listing.Photos.Clear();
								listing.Photos.AddRange(photos.Where(p => !string.IsNullOrEmpty(p)).Select((t, j) => new KeyValuePair<int, string>(j + 1, t)));
								listing.PhotosUrlEncoded.AddRange(photos.Select((t, j) => new KeyValuePair<int, string>(j + 1, HttpUtility.UrlEncode(t))));

							}
							string[] virtualtours = multimedia.Where(p => p.Key == 16).Select(p => p.Value).ToArray();
							if (virtualtours.Length == 1)
							{
								listing.VirtualTour = virtualtours[0];
							}
							string[] videos = multimedia.Where(p => p.Key == 32).Select(p => p.Value).ToArray();
							if (videos.Length == 1)
							{
								listing.VideoTour = videos[0];
							}
						}
					}
				}



				return new ProcessResult
				{
					Data = !string.IsNullOrEmpty(filters["idListings"].ToString()) ? listingsES.Result.Item1.OrderBy(l => l.IdListing) : listingsES.Result.Item1,
					Message = listingsES.Result.Item2.ToString(),
					Success = true
				};
			}

			return new ProcessResult
			{
				Data = null,
				Message = "No listings found.",
				Success = false
			};
		}
	}
}
