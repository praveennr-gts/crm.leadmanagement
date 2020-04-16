using Endeca.Navigation;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Configuration;
using Gabriels.CRM.Common.Logging;
using LeadCore.Utilities.EndecaSort;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;

namespace Gabriels.CRM.LeadCore.Utilities
{
	public class ConnectionInfo
	{
		private PipelineType _type = PipelineType.ActiveListings; //default;
		public PipelineType Type
		{
			get { return _type; }
		}
		private string _host = ""; //default;
		public string Host
		{
			get { return _host; }
		}
		private int _port = 0;
		public int Port
		{
			get { return _port; }
		}
		public ConnectionInfo(PipelineType ConnectionType, String Connection)
		{
			_type = ConnectionType;
			if (Connection.Contains(":"))
			{
				string[] arr = Connection.Split(':');
				_host = arr[0];
				_port = Convert.ToInt32(arr[1]);
			}
		}
	}
	
	public static class CustomFilterHelper
	{
		private enum CustomFilters
		{
			OpenHousesPlus2Days = 1,
			NewListingsLast7Days = 2,
			PriceChangesLast60Days = 3,
			OpenHousesWeekend = 4
		}

		public static List<KeyValuePair<string, string>> GetCustomFilters(int IdAccount, int IdAccountGroup)
		{
			List<KeyValuePair<string, string>> filters = new List<KeyValuePair<string, string>>();
			SqlParameter[] parameters = new SqlParameter[]
											{
											  new SqlParameter("@IdAccount", IdAccount),
											   new SqlParameter("@IdAccountGroup", IdAccountGroup)
											};
			try
			{
				DataSet custFilters = DbHelperSQL.RunProcedure("usp_Listing_GetCustomFilter", parameters, "filters");
				if (custFilters != null)
				{
					filters.AddRange(from DataRow record in custFilters.Tables[0].Rows
									 orderby Convert.ToString(record["Name"])
									 select new KeyValuePair<string, string>(Convert.ToString(record["Name"]),
										Convert.ToString(record["IdFilter"]) + "|" + Convert.ToString(record["Name"])));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(String.Format("Getting custom filters for {0}-{1} Error ", IdAccountGroup, IdAccount), ex));

			}

			return filters;
		}

		public static ENEQuery SetCustomFiltersToENEQuery(string IdFilters, ENEQuery EneQuery)
		{
			if (String.IsNullOrEmpty(IdFilters)) return EneQuery;
			List<CustomFilters> filters = IdFilters.Split(',').Select(S => (CustomFilters)Convert.ToInt32(S)).ToList();
			if (filters.Count == 0) return EneQuery;
			int ind = EneQuery.NavRangeFilters.Count;
			foreach (CustomFilters filter in filters)
			{
				switch (filter)
				{
					case CustomFilters.OpenHousesPlus2Days:
						{
							var now = DateTime.Now.ToUniversalTime();
							EneQuery.NavRangeFilters.Add(ind,
															 new RangeFilter(
																 String.Format("OpenHouse1Date|BTWN {0} {1}", GetUnixTimestampMilliseconds(now), GetUnixTimestampMilliseconds(now.AddDays(2)))));
							ind++;
							break;
						}
					case CustomFilters.NewListingsLast7Days:
						{
							EneQuery.NavRangeFilters.Add(ind, new RangeFilter(String.Format("DaysOnMarket|LTEQ {0}", 7)));
							ind += 1;
							break;
						}
					case CustomFilters.PriceChangesLast60Days:
						{
							int searchInd = EneQuery.NavERecSearches.Count;
							EneQuery.NavERecSearches.Add(searchInd, new ERecSearch("PriceChangeFlag", "Y"));
							break;
						}
					case CustomFilters.OpenHousesWeekend:
						{
							var today = DateTime.Today;
							var daysUntilSaturday = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
							var nextSaturday = today.AddDays(daysUntilSaturday);

							EneQuery.NavRangeFilters.Add(ind,
															 new RangeFilter(
																string.Format("OpenHouse1Date|BTWN {0} {1}", GetUnixTimestampMilliseconds(nextSaturday), GetUnixTimestampMilliseconds(nextSaturday.AddDays(2)))));
							ind++;
							break;
						}
				}
			}
			return EneQuery;
		}

		private static long GetUnixTimestampMilliseconds(DateTime utcDate)
		{
			var timeSpan = utcDate - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			return (long)Math.Ceiling(timeSpan.TotalMilliseconds);
		}
	}

	public static class EndecaUtility
	{
		#region Private Members
		/// <summary>
		/// the lookup to get Pipeline info by idwebsite
		/// </summary>
		private static List<KeyValuePair<int, List<ConnectionInfo>>> PipelinesInfoLookup { get; set; }

		private static Dictionary<string, Dictionary<string, List<KeyValuePair<string, string>>>> RefinementsLookup = new Dictionary<string, Dictionary<string, List<KeyValuePair<string, string>>>>();

		private static List<KeyValuePair<int, List<ConnectionInfo>>> GetPipelinesLookup()
		{
			List<KeyValuePair<int, List<ConnectionInfo>>> lookup = new List<KeyValuePair<int, List<ConnectionInfo>>>();
			try
			{
				SqlDataReader dataReader = DbHelperSQL.ExecuteReader("usp_CRM_GetPipelineConnectionString");
				while (dataReader.Read())
				{
					int IdWebsite = new WebsiteConfigurationProvider().GetOverrideIdWebsite(Convert.ToInt32(dataReader["IdWebsite"]));
					List<ConnectionInfo> temp = new List<ConnectionInfo>();
					temp.Add(new ConnectionInfo(PipelineType.ActiveListings, dataReader["ConnectionString"].ToString()));
					temp.Add(new ConnectionInfo(PipelineType.ExpiredListings, dataReader["ConnectionString_ExpiredListings"].ToString()));
					temp.Add(new ConnectionInfo(PipelineType.OfflineListings, dataReader["ConnectionString_OfflineListings"].ToString()));
					lookup.Add(new KeyValuePair<int, List<ConnectionInfo>>(IdWebsite, temp));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("EndecaUtility Initialization GetPipelinesLookup error", ex));
			}

			return lookup;
		}
		#endregion

		public static string AccountHierarchyRoot { get; set; }

		/// <summary>
		/// Returnes cached refinemntes for search filters
		/// </summary>
		/// <param name="idWebsite"></param>
		/// <param name="accountHierarchy"></param>
		/// <param name="listingsQueryAccountFilterType"></param>
		/// <param name="idAccount"></param>
		/// <param name="idAccountGroup"></param>
		/// <param name="idAppUserContext"></param>
		/// <returns></returns>
		public static Dictionary<string, List<KeyValuePair<string, string>>> GetWebsiteFilters(int idWebsite,
			string accountHierarchy, int listingsQueryAccountFilterType, int idAccount, int idAccountGroup, int idAppUserContext)
		{
			//we should not pass refinements but define it here. as we are cashing them...

			idWebsite = new WebsiteConfigurationProvider().GetOverrideIdWebsite(idWebsite);
			var refinements = new List<string>
			{
				"PropertyType",
				"Channel",
				"LifeStyle",
				"Open_House",
				"DataSourceType",
				"PetPolicy",
				"Areas",
				"Parking",
				"Lot_Acreage"
			};
			if (!RefinementsLookup.ContainsKey(accountHierarchy) || RefinementsLookup[accountHierarchy] == null)
			{
				var agents = new List<KeyValuePair<string, string>>();
				var offices = new List<KeyValuePair<string, string>>();
				IDataParameter[] parameters =
				{
					new SqlParameter("@IdAgent", null),
					new SqlParameter("@IdAccountGroup", idAccountGroup),
					new SqlParameter("@IdAccount", idAccount)
				};
				try
				{
					var agentsList = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
					if (agentsList != null)
					{
						foreach (DataRow record in agentsList.Tables[0].Rows)
						{
							var agentName = (record.Table.Columns.Contains("AgentNameFirst"))
								? Convert.ToString(record["AgentNameFirst"])
								: "";
							agentName += (record.Table.Columns.Contains("AgentNameLast"))
								? " " + Convert.ToString(record["AgentNameLast"])
								: "";
							agentName = agentName.Trim();

							var agentId = (record.Table.Columns.Contains("IdAgent"))
								? Convert.ToString(record["IdAgent"])
								: "";
							agents.Add(new KeyValuePair<string, string>(agentName, agentId + "|" + agentName));
						}
					}

					IDataParameter[] parameter = {new SqlParameter("@IdAppUserContext", idAppUserContext)};
					var officeList = DbHelperSQL.RunProcedure("usp_CRM_GetClientOffice", parameter, "offices");

					if (officeList != null)
					{
						foreach (DataRow record in officeList.Tables[0].Rows)
						{
							var officeName = String.Format("{0} ({1})", Convert.ToString(record["AccountName"]),
								Convert.ToString(record["IdAccount"]));
							var officeId = Convert.ToString(record["IdAccount"]);
							offices.Add(new KeyValuePair<string, string>(officeName, officeId + "|" + officeName));
						}
					}
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException(
						String.Format("EndecaUtility: CRM GetDBAgents for WebsiteFilters   {0} Error ", idAccount),
						ex));

				}

				//get custom neighborhoods
				var customNeighborhood = new List<KeyValuePair<string, string>>();
				parameters = new[]
				{
					new SqlParameter("@IdWebsite", idWebsite)
				};
				try
				{
					var customNeighborhoodsList = DbHelperSQL.RunProcedure("usp_CRM_GetCustomNeighborhoods", parameters,
						"customeneighborhoods");
					if (customNeighborhoodsList != null)
					{
						foreach (DataRow record in customNeighborhoodsList.Tables[0].Rows)
						{
							var nName = Convert.ToString(record["Name"]);
							var nValue = String.Format("{0}:{1}|{0}", Convert.ToString(record["Name"]),
								Convert.ToString(record["RegionId"]));
							customNeighborhood.Add(new KeyValuePair<string, string>(nName, nValue));
						}
					}

				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException(String.Format(
						"EndecaUtility: CRM usp_CRM_GetCustomNeighborhoods for WebsiteFilters   {0} Error ",
						idWebsite), ex));

				}

				var filters = GetSearchFilters(idWebsite, accountHierarchy, listingsQueryAccountFilterType, idAccount,
					idAccountGroup, refinements);
				if (filters != null)
				{
					filters.Add("agents", agents);
					filters.Add("offices", offices);
					filters.Add("neighborhood", customNeighborhood);
					RefinementsLookup.Add(accountHierarchy, filters);
				}
			}

			return RefinementsLookup.ContainsKey(accountHierarchy) ? RefinementsLookup[accountHierarchy] : null;
		}


		/// <summary>
		/// Used to get record/records by search term
		/// </summary>
		/// <param name="SearchId"></param>
		/// <param name="Term"></param>
		/// <param name="RecordType"></param>
		/// <param name="RecordAttributes"></param>
		/// <returns></returns>
		public static List<Dictionary<string, string>> GetRecordsBySearchTerm(int IdWebsite,
			string AccountHierarchy,
			int ListingsQueryAccountFilterType,
			string SearchId,
			string Term,
			RecordType RecordType = RecordType.Undefined,
			List<string> RecordAttributes = null,
			PipelineType PipelineType = PipelineType.ActiveListings)
		{
			IdWebsite = new WebsiteConfigurationProvider().GetOverrideIdWebsite(IdWebsite);
			List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
			if (String.IsNullOrEmpty(SearchId))
			{
				return recList;
			}
		
			string type = SetRecordTypeForQuery(RecordType);

			ENEQuery eneQuery = new ENEQuery
			{
			    NavRecordStructureExpr = (!string.IsNullOrEmpty(type)) ? String.Format("collection()/record[RecordType=\"{0}\" {1}]", type, SetIdClient(IdWebsite, ListingsQueryAccountFilterType)) : "",
				NavDescriptors = new DimValIdList(),
				NavRangeFilters = new RangeFilterList(),
				NavNumERecs = 500,
				NavERecSearches = new ERecSearchList()
			};
			//that will create a navigation query?
			eneQuery.NavDescriptors.AddDimValueId(0);

			ERecSearchList erecSearchList = new ERecSearchList();
			int i = 0;
			ERecSearch accountFilter = SetAccountHierarchySearch(AccountHierarchy, ListingsQueryAccountFilterType);
			if (accountFilter != null)
			{
				erecSearchList.Add(i, accountFilter);
				i++;
			}
			erecSearchList.Add(i, new ERecSearch(Term, SearchId));

			eneQuery.NavERecSearches = erecSearchList;
			try
			{
				if (RecordAttributes != null && RecordAttributes.Any())
				{
					eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
				}
				HttpENEConnection httpEneConnection = SetConnection(IdWebsite, PipelineType);
				ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
				if (eneQueryResults == null)
				{
					return recList;
				}
				if (!eneQueryResults.ContainsNavigation())
				{
					return recList;
				}
				if (eneQueryResults.Navigation.ERecs == null) { return recList; }
				ERecList records = eneQueryResults.Navigation.ERecs;
				recList.AddRange(from ERec rec in records
								 select
									 rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));
				return recList;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetRecordsBySearchTerm {0}{1}", SearchId, Term)));
				return recList;
			}
		}

		public static Dictionary<string, string> GetRandomRecord(PipelineType pipelineType, int IdWebsite, RecordType recordType, List<string> recordAttributes = null)
		{
			IdWebsite = new WebsiteConfigurationProvider().GetOverrideIdWebsite(IdWebsite);
			var recType = SetRecordTypeForQuery(recordType);

			ENEQuery eneQuery = new ENEQuery
			{
				NavRecordStructureExpr = string.Format("collection()/record[RecordType=\"{0}\" and IdClient={1}]", recType, IdWebsite),
				NavDescriptors = new DimValIdList("0"),
				NavNumERecs = 1,

			};

			eneQuery.SetNavActiveSortKeys(SetRandomSortList());

			if (recordAttributes != null && recordAttributes.Any())
			{
				eneQuery.Selection = SetIncludedRecordAttributes(recordAttributes);
			}

			try
			{
				HttpENEConnection httpEneConnection = SetConnection(IdWebsite, pipelineType);
				ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
				if (eneQueryResults == null || !eneQueryResults.ContainsNavigation() || eneQueryResults.Navigation.ERecs == null)
				{
					return new Dictionary<string, string>();
				}

				ERec record = (ERec)eneQueryResults.Navigation.ERecs[0];

				return record.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => record.Properties[Key].ToString());
			}
			catch (Exception)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("Querying Endeca GetLastLoadedListing for RecordType={0} and IdClient={1}", recType, IdWebsite)));
				return new Dictionary<string, string>();
			}
		}

		private static string SetRecordTypeForQuery(RecordType recordType)
		{
			switch (recordType)
			{
				case RecordType.Listing:
					return "L";
				case RecordType.Agent:
					return "A";
				case RecordType.Broker:
					return "B";
				default:
					return "";
			}
		}

		private static ERecSortKeyList SetRandomSortList()
		{
			var sortCollection = new ERecSortKeyList();
			var randomFields = Enumerable.Range(1, 10).Select(i => String.Format("Random{0}", i)).ToList();
			var rnd = new Random();
			var j = 0;

			while (randomFields.Count > 0)
			{
				var randomIndex = rnd.Next(0, randomFields.Count - 1);

				var randomSortDirection = rnd.Next(0, 1);

				sortCollection.Add(j, new ERecSortKey(randomFields[randomIndex], Convert.ToBoolean(randomSortDirection)));
				j++;

				randomFields.RemoveAt(randomIndex);
			}

			return sortCollection;
		}


		#region GetRecord and GetRecords
		/// <summary>
		/// used to get the list of enerecords as Dictionary from Endeca
		/// </summary>
		/// <param name="Ids"></param>
		/// <param name="RecordAttributes"></param>
		/// <returns></returns>
		public static List<Dictionary<string, string>> GetRecords(int IdWebsite, List<string> Ids, List<string> RecordAttributes = null, PipelineType PipelineType = PipelineType.ActiveListings, int navERecsOffset = 0, int navNumERecs = 100)
		{
			List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
			if (Ids.Count == 0)
			{
				return recList;
			}
			return GetRecords(IdWebsite, Ids.ToArray(), RecordAttributes, PipelineType, navERecsOffset, navNumERecs);
		}
		/// <summary>
		/// 
		/// </summary>
		/// <param name="IdWebsite"></param>
		/// <param name="ErecsIds"></param>
		/// <param name="RecordAttributes"></param>
		/// <param name="PipelineType"></param>
		/// <returns></returns>
		public static List<Dictionary<string, string>> GetRecords(int IdWebsite, string[] Ids, List<string> RecordAttributes = null, PipelineType PipelineType = PipelineType.ActiveListings, int navERecsOffset = 0, int navNumERecs = 100)
		{
			IdWebsite = new WebsiteConfigurationProvider().GetOverrideIdWebsite(IdWebsite);
			// TODO: lets think of property list that we are not bringing heavy data
			List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
			if (Ids == null || !Ids.Any())
			{
				return recList;
			}

			ENEQuery eneQuery = new ENEQuery
			{
				NavDescriptors = new DimValIdList(),
				NavERecsOffset = navERecsOffset,
				NavNumERecs = navNumERecs,
				NavRecordStructureExpr = String.Format("collection()/record[{0}]", String.Join(" or ", Ids.Select(S => String.Format("IdListing=\"{0}\"", S)).ToList())),
				NavERecSearches = new ERecSearchList(),
				NavRangeFilters = new RangeFilterList()
			};
			eneQuery.NavDescriptors.AddDimValueId(0);

			ENEQueryResults eneQueryResults;
			try
			{
				if (RecordAttributes != null && RecordAttributes.Any())
				{
					eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
				}
				HttpENEConnection httpEneConnection = SetConnection(IdWebsite, PipelineType);
				eneQueryResults = httpEneConnection.Query(eneQuery);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca {0}", Ids)));
				return recList;
			}

			if (eneQueryResults == null)
			{
				return recList;
			}

			ERecList records = eneQueryResults.Navigation.ERecs;
			if (eneQueryResults.Navigation.ERecs == null) { return recList; }
			recList.AddRange(from ERec rec in records
							 select
								 rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));

			return recList;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="IdWebsite"></param>
		/// <param name="Id"></param>
		/// <param name="RecordAttributes"></param>
		/// <param name="PipelineType"></param>
		/// <returns></returns>
		public static Dictionary<string, string> GetRecord(int IdWebsite, string Id, List<string> RecordAttributes = null, PipelineType pipelineType = PipelineType.ActiveListings)
		{
			if (String.IsNullOrEmpty(Id))
			{
				return new Dictionary<string, string>();
			}
			List<Dictionary<string, string>> records = GetRecords(IdWebsite, new List<string> { Id }.ToArray(), RecordAttributes, pipelineType);

			if (records.Count == 0) return new Dictionary<string, string>();
			return records[0];
		}

		#endregion

		#region Expired Listings
		/// <summary>
		/// 
		/// </summary>
		/// <param name="IdWebsite"></param>
		/// <param name="SearchId"></param>
		/// <param name="Term"></param>
		/// <param name="RecordAttributes"></param>
		/// <returns></returns>
		public static List<Dictionary<string, string>> GetExpiredListingsBySearchTerm(
			int IdWebsite,
			string AccountHierarchy,
			int ListingsQueryAccountFilterType,
			string SearchId,
			string Term,
			string IdOffice,
			string IdAgent,
			out Int64 TotalRecords,
			int loadedDaysAgo,
			List<string> RecordAttributes = null)
		{
			List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
			IdWebsite = new WebsiteConfigurationProvider().GetOverrideIdWebsite(IdWebsite);

			TotalRecords = 0;
			ENEQuery eneQuery = new ENEQuery
			{
				NavDescriptors = new DimValIdList(),
				NavRangeFilters = new RangeFilterList(),
				NavNumERecs = 500

			};
			//that will create a navigation query?
			eneQuery.NavDescriptors.AddDimValueId(0);
			ERecSortKeyList sort = new ERecSortKeyList();
			sort.Add(0, new ERecSortKey("DateLastLoaded", false));
			eneQuery.SetNavActiveSortKeys(sort);

			ERecSearchList erecSearchList = new ERecSearchList();
			int i = 0;
			ERecSearch accountFilter = SetAccountHierarchySearch(AccountHierarchy, ListingsQueryAccountFilterType);
			if (accountFilter != null)
			{
				erecSearchList.Add(i, accountFilter);
				i++;
			}
			if (!String.IsNullOrEmpty(IdAgent))
			{
				erecSearchList.Add(i, new ERecSearch("IdAgent", IdAgent));
				i++;
			}

			if (!String.IsNullOrEmpty(SearchId))
			{
				erecSearchList.Add(i, new ERecSearch(Term, SearchId));
			}

			if (loadedDaysAgo > 0)
			{
				DateTime DaysAgo = DateTime.Now.AddDays(loadedDaysAgo * -1);
				double sevenDaysAgoLoaded = DaysAgo.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
				eneQuery.NavRangeFilters.Add(0, new RangeFilter(String.Format("DateLastLoaded|LTEQ {0}", Math.Round(sevenDaysAgoLoaded).ToString())));
			}

			var eqlExpressions = new List<string>();

			if (!string.IsNullOrEmpty(IdOffice))
				eqlExpressions.Add(string.Format("({0})", string.Join(" or ", IdOffice.Split(',').Select(s => string.Format("IdAccount={0}", s.Trim())))));

			if ((ListingsQueryAccountFilterType == (int)ListingsQueryType.UseAccountHierarchyAndIdClient ||
				ListingsQueryAccountFilterType == (int)ListingsQueryType.UseIdClient) && IdWebsite > 0)
				eqlExpressions.Add(string.Format("IdClient = {0}", IdWebsite));

			if (eqlExpressions.Any())
				eneQuery.NavRecordStructureExpr = string.Format("collection()/record[{0}]", string.Join(" and ", eqlExpressions));

			eneQuery.NavERecSearches = erecSearchList;
			try
			{
				if (RecordAttributes != null && RecordAttributes.Any())
				{
					eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
				}
				HttpENEConnection httpEneConnection = SetConnection(IdWebsite, PipelineType.ExpiredListings);
				ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
				if (eneQueryResults == null)
				{
					return recList;
				}
				if (!eneQueryResults.ContainsNavigation())
				{
					return recList;
				}
				if (eneQueryResults.Navigation.ERecs == null) { return recList; }
				ERecList records = eneQueryResults.Navigation.ERecs;
				TotalRecords = eneQueryResults.Navigation.TotalNumERecs;
				recList.AddRange(from ERec rec in records
								 select
									 rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));
				return recList;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetExpiredListingsBySearchTerm {0}{1}", SearchId, Term)));
				return recList;
			}
		}

		#endregion

		#region Filtered Listings
	
		public static List<Dictionary<string, string>> GetListingsByMarketStatusAndAddress(
			int idClient,
			string accountHierarchy,
			int listingsQueryAccountFilterType,
			string idAgent,
			string[] marketStatuses,
			string addressDisplay,
			int count,
			PipelineType pipelineType,
			out long totalRecords)
		{
			totalRecords = 0;
			List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();

			ENEQuery eneQuery = new ENEQuery
			{
				NavDescriptors = new DimValIdList("0"),
				NavERecsOffset = 0,
				NavNumERecs = count			
			};

			ERecSearchList erecSearchList = new ERecSearchList();
			int i = 0;

			ERecSearch accountFilter = SetAccountHierarchySearch(accountHierarchy, listingsQueryAccountFilterType);
			if (accountFilter != null)
			{
				erecSearchList.Add(i, accountFilter);
				i++;
			}

			if (listingsQueryAccountFilterType == (int)ListingsQueryType.UseAccountHierarchyAndIdClient || listingsQueryAccountFilterType == (int)ListingsQueryType.UseIdClient)
			{
				erecSearchList.Add(i, new ERecSearch("IdClient", idClient.ToString()));
				i++;
			}

			if (!string.IsNullOrEmpty(idAgent))
			{
				erecSearchList.Add(i, new ERecSearch("IdAgents", idAgent));
				i++;
			}

			if (!string.IsNullOrEmpty(addressDisplay))
			{
				erecSearchList.Add(i, new ERecSearch("Address", addressDisplay));
			}

			eneQuery.NavERecSearches = erecSearchList;
			
			if (marketStatuses.Length > 0)
			{
				var marketStatusQuery = new List<string>();
				foreach (var marketStatus in marketStatuses)
				{
					marketStatusQuery.Add(string.Format("MarketStatus=collection(\"dimensions\")/dval[name=\"MarketStatus\"]/dval[name=\"{0}\"]//id", marketStatus));
				}
				eneQuery.NavRecordStructureExpr = string.Format("collection()/record[{0}]", string.Join(" or ", marketStatusQuery));
			}
			
			try
			{
				var httpEneConnection = SetConnection(new WebsiteConfigurationProvider().GetOverrideIdWebsite(idClient), pipelineType);
				var eneQueryResults = httpEneConnection.Query(eneQuery);

				if (eneQueryResults == null)
				{
					return recList;
				}

				if (!eneQueryResults.ContainsNavigation())
				{
					return recList;
				}

				if (eneQueryResults.Navigation.ERecs == null)
				{
					return recList;
				}

				var records = eneQueryResults.Navigation.ERecs;
				totalRecords = eneQueryResults.Navigation.TotalNumERecs;

				foreach (ERec rec in records)
				{
					var dictionary = rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString());

					recList.Add(dictionary);
				}

				return recList;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetistingsByMarketStatusAndAddress {0}{1}", string.Join(", ", marketStatuses), addressDisplay)));
				return recList;
			}
		}

		public static IEnumerable<Dictionary<string, string>> GetFilteredListings
			(int idWebsite,
			IEnumerable<string> accountHierarchyList,
			int ListingsQueryAccountFilterType,
			IEnumerable<long> refinements,
			string idOffice,
			string keyword,
			IEnumerable<string> customNeighborhoods,
			out Int64 totalRecords,
			double priceMin = 0,
			double priceMax = 999000000,
			double sqFeetMin = 0,
			double sqFeetMax = 999000000,
			int bedroom = 0,
			int bathsFul = 0,
			List<string> recordAttributes = null,
			string customFilters = null,
			bool includeRecentSales = false,
			PipelineType pipelineType = PipelineType.ActiveListings,
			string searchInterface = null,
			List<string> idAgents = null,
			bool showCompanyListingsOnly = false,
			bool showMlsListingsOnly = false,
			string ids = null,
			bool usePriceLocal = false,
			long navERecsOffset = 0,
			long navNumERecs = 500,
			IEnumerable<IEndecaSort> sorts = null)
		{
			List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
			idWebsite = new WebsiteConfigurationProvider().GetOverrideIdWebsite(idWebsite);
			totalRecords = 0;
			var eqlMatchSelectedIds = "";
			var eqlCompanyListingsOnlyKeyword = "";
			var eqlMlsListingsOnlyKeyword = "";
			var eqlRecordType = "RecordType=\"L\"";
			//master accounts having 0 as idaccount - should not be passed, there are no listings with IdAccount=0 in endeca       
			var eqlMatchSelectedIdAccounts = String.IsNullOrEmpty(idOffice) || Convert.ToInt32(idOffice) == 0
				? ""
				: String.Format(" and ({0})",
					String.Join(" or ", idOffice.Split(',').Select(s => String.Format("IdAccount={0}", s)).ToList()));
			var eqlMatchKeyword = "";

			if (!String.IsNullOrEmpty(ids))
			{
				eqlMatchSelectedIds = String.Format(" and endeca:matches(., \"IdSearch\", \"{0}\" , \"any\")", ids);
			}

			if (includeRecentSales)
			{
				eqlRecordType = "RecordType=\"R\"";
			}

			var eneQuery = new ENEQuery
			{
				NavRecordStructureExpr = "",
				NavDescriptors = new DimValIdList(),
				NavRangeFilters = new RangeFilterList(),
				NavERecSearches = new ERecSearchList(),
				NavERecsOffset = navERecsOffset,
				NavNumERecs = navNumERecs
			};

			if (refinements != null && refinements.Any())
			{
				foreach (var refinement in refinements)
				{
					eneQuery.NavDescriptors.AddDimValueId(refinement);
				}

			}

			eneQuery.NavDescriptors.AddDimValueId(0);

			//max value of the price ?
			var ind = 0;
			if (priceMax != 999000000 || priceMin != 0)
			{
				if (priceMax >= priceMin) //valid filter values
				{
					eneQuery.NavRangeFilters.Add(ind,
						new RangeFilter(String.Format("{0}|BTWN {1} {2}", usePriceLocal ? "PriceLocal" : "Price", priceMin, priceMax)));
					ind++;
				}
			}

			if (sqFeetMax != 999000000 || sqFeetMin != 0)
			{
				if (sqFeetMax >= sqFeetMin) //valid filter values
				{
					eneQuery.NavRangeFilters.Add(ind,
						new RangeFilter(String.Format("SqFeetInterior|BTWN {0} {1}", sqFeetMin, sqFeetMax)));
					ind++;
				}
			}

			if (bedroom > 0)
			{
				eneQuery.NavRangeFilters.Add(ind, new RangeFilter(String.Format("Bedroom|GTEQ {0}", bedroom)));
				ind++;
			}

			if (bathsFul > 0)
			{
				eneQuery.NavRangeFilters.Add(ind, new RangeFilter(String.Format("BathsFull|GTEQ {0}", bathsFul)));
			}

			var erecSearchList = new ERecSearchList();
			
			var accountHierarchyEql = string.Empty;
			if (accountHierarchyList.Any() &&
				(ListingsQueryAccountFilterType == (int)ListingsQueryType.UseAccountHierarchy
				|| ListingsQueryAccountFilterType == (int)ListingsQueryType.UseAccountHierarchyAndIdClient))
			{
				accountHierarchyEql = string.Format(" and ({0})", string.Join(" or ", accountHierarchyList.Select(accountHierarchy => string.Format("endeca:matches(., \"AccountHierarchy\", \"{0}\", \"all\")", accountHierarchy))));
			}

			//let's keep an exact search if search interface is passed
			List<string> si_lookup = new List<string> { "address", "idmls", "keyword" };
			var i = 0;
			if (!string.IsNullOrEmpty(keyword))
			{
				if (si_lookup.Contains(searchInterface))
				{
					switch (searchInterface)
					{
						case "address":
							searchInterface = "SI_AddressFullSearch";
							break;
						case "idmls":
							searchInterface = "IdMLS";
							break;
						case "keyword":
							searchInterface = "SI_Keyword";
							break;
					}
					erecSearchList.Add(i, new ERecSearch(searchInterface, keyword));
					i++;
				}
				else
				{
					eqlMatchKeyword =
						String.Format(
							" and (endeca:matches(., \"SI_AddressFullSearch\", \"{0}\" , \"all\") or endeca:matches(., \"IdMLS\", \"{0}\" , \"all\") or endeca:matches(., \"SI_Keyword\", \"{0}\" , \"all\"))",
							keyword);
				}

			}
			/*if (!string.IsNullOrEmpty(IdOffice))
			{
				erecSearchList.Add(i, new ERecSearch("IdAccount", IdOffice));
				i++;
			}*/

			var customNeighborhoodsEql = string.Empty;
			// build the eql conditions for each custom neighborhood
			if (customNeighborhoods != null)
			{
				var customNeighborhoodsConditions = customNeighborhoods.Select(customNeighborhoodId => string.Format("endeca:matches(., \"AddrNeighborhood\", \"{0}\", \"all\")", customNeighborhoodId)).ToList();
				if (customNeighborhoodsConditions.Any())
				{
					customNeighborhoodsEql = string.Format(" and ({0})", string.Join(" or ", customNeighborhoodsConditions));
				}
			}

			var idAgentsEql = string.Empty;
			if (idAgents != null && idAgents.Any())
			{
				idAgentsEql = string.Format(" and ({0})", string.Join(" or ", idAgents.Select(idAgent => string.Format("endeca:matches(., \"IdAgentsShared\", \"{0}\", \"all\")", idAgent))));
			}

			// showCompanyListingsOnly and showMlsListingsOnly are exclusive conditions, however not Company may mean MLS/Agent or All listings
		
			if (showCompanyListingsOnly)
			{
				// include Broker Listings (dimension) and those Mls listings with IdAgents or IdBroker defined
				List<string> companyListings = new List<string>();
				companyListings.Add("DataSourceType=collection(\"dimensions\")/dval[name=\"DataSourceType\"]/dval[name=\"Broker Listings\"]//id");
				companyListings.Add("IdBroker or IdAgent");
				

				eqlCompanyListingsOnlyKeyword =
					 string.Format("and ({0})", string.Join(" or ", companyListings.ToArray()));


			} else if(showMlsListingsOnly)
			{
				// include Local MLS Listings (dimension) without IdBroker or IdAgents defined
				List<string> companyListings = new List<string>();
				companyListings.Add("DataSourceType=collection(\"dimensions\")/dval[name=\"DataSourceType\"]/dval[name=\"Local MLS Listings\"]//id");
				companyListings.Add("not(IdBroker or IdAgent)");

				eqlMlsListingsOnlyKeyword =
					 string.Format("and ({0})", string.Join(" and ", companyListings.ToArray()));
			}

			
			eneQuery.NavERecSearches = erecSearchList;
			//last step - custom filters

			eneQuery.NavRecordStructureExpr = String.Format("collection()/record[{0} {1} {2} {3} {4} {5} {6} {7} {8} {9}]",
				eqlRecordType, eqlMatchSelectedIds, accountHierarchyEql, eqlMatchSelectedIdAccounts, eqlMatchKeyword, customNeighborhoodsEql, idAgentsEql, SetIdClient(idWebsite, ListingsQueryAccountFilterType), eqlCompanyListingsOnlyKeyword, eqlMlsListingsOnlyKeyword);
			
			eneQuery = CustomFilterHelper.SetCustomFiltersToENEQuery(customFilters, eneQuery);

			if (sorts != null)
			{
				var sortList = new ERecSortKeyList();

				var j = 0;
				foreach (var sort in sorts)
				{
					sortList.Add(j, sort.GetEndecaERecSortKey());
					j++;
				}

				eneQuery.SetNavActiveSortKeys(sortList);
			}

			try
			{
				if (recordAttributes != null && recordAttributes.Any())
				{
					eneQuery.Selection = SetIncludedRecordAttributes(recordAttributes);
				}

				var watch1 = Stopwatch.StartNew();
				var httpEneConnection = SetConnection(idWebsite, pipelineType);
				var eneQueryResults = httpEneConnection.Query(eneQuery);
				watch1.Stop();
				var elapsedMs1 = watch1.ElapsedMilliseconds;

				if (eneQueryResults == null)
				{
					return recList;
				}

				if (!eneQueryResults.ContainsNavigation())
				{
					return recList;
				}

				if (eneQueryResults.Navigation.ERecs == null)
				{
					return recList;
				}

				var records = eneQueryResults.Navigation.ERecs;
				totalRecords = eneQueryResults.Navigation.TotalNumERecs;

				var watch2 = Stopwatch.StartNew();

				foreach(ERec rec in records){
					var dictionary = rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString());

					recList.Add(dictionary);
				}

				watch2.Stop();
				var elapsedMs2 = watch2.ElapsedMilliseconds;
				ExceptionLogger.LogException(
					new CRMException(String.Format("querying endeca - {0}; casting to return result - {1}", elapsedMs1, elapsedMs2)));

				return recList;
			}
			catch (Exception)
			{
				ExceptionLogger.LogException(
					new CRMException(String.Format("Querying Endeca GetFilteredListings IdWebsite = {0}", idWebsite)));
				totalRecords = 0;
				return recList;
			}
		}

		#endregion


		#region Helper Methods
		//used on listing to check isbrokerlisting 
		public static ConnectionInfo GetConnectionInfo(int IdWebsite, PipelineType PipelineType)
		{
			if (PipelinesInfoLookup == null)
			{
				PipelinesInfoLookup = GetPipelinesLookup();
			}

			KeyValuePair<int, List<ConnectionInfo>> websitePipeline = PipelinesInfoLookup.FindAll(A => A.Key == IdWebsite).FirstOrDefault();
			if (websitePipeline.Equals(default(KeyValuePair<int, List<ConnectionInfo>>)))
			{
				ExceptionLogger.LogException(new CRMException(String.Format("EneConnection data is not available for IdWebsite {0}", IdWebsite)));
				return null;
			}
			List<ConnectionInfo> listConnectionInfo = websitePipeline.Value;

			return listConnectionInfo.FindAll(C => C.Type == PipelineType).FirstOrDefault();
		}

		private static HttpENEConnection SetConnection(int IdWebsite, PipelineType PipelineType)
		{
			var connectionInfo = GetConnectionInfo(IdWebsite, PipelineType);
			if (connectionInfo != null && !String.IsNullOrEmpty(connectionInfo.Host))
			{
				return new HttpENEConnection(connectionInfo.Host, connectionInfo.Port);
			}
			return null;
		}

		private static Dictionary<string, List<KeyValuePair<string, string>>> GetSearchFilters(int IdWebsite, string accountHierarchy, int ListingsQueryAccountFilterType, int IdAccount, int IdAccountGroup, IEnumerable<string> Refinements = null, PipelineType PipelineType = PipelineType.ActiveListings)
		{

			Dictionary<string, List<KeyValuePair<string, string>>> filters =
				new Dictionary<string, List<KeyValuePair<string, string>>>();

			
			//List<Refinement> filters = new List<Refinement>();
			ENEQuery eneQuery = new ENEQuery
			{
				NavRecordStructureExpr = String.Format("collection()/record[RecordType=\"L\" {0}]", SetIdClient(IdWebsite, ListingsQueryAccountFilterType)),
				NavDescriptors = new DimValIdList(),
				NavNumERecs = 0,
				NavAllRefinements = true

			};
			//we dont need results we just need refinements for basic listing search of the site listings
			eneQuery.NavDescriptors.AddDimValueId(0);

			ERecSearchList erecSearchList = new ERecSearchList();
			
			// ERecSearchList erecSearchList = new ERecSearchList { { 0, new ERecSearch("IdClient", IdWebsite.ToString()) } };
			ERecSearch accountFilter = SetAccountHierarchySearch(accountHierarchy, ListingsQueryAccountFilterType);
			if (accountFilter != null)
			{
				erecSearchList.Add(0, accountFilter);
				eneQuery.NavERecSearches = erecSearchList;
			}						
			
			try
			{
				HttpENEConnection httpEneConnection = SetConnection(IdWebsite, PipelineType);
				ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
				if (eneQueryResults == null)
				{
					return null;
				}
				if (!eneQueryResults.ContainsNavigation())
				{
					return null;
				}

				if (eneQueryResults.Navigation.RefinementDimensions == null) { return null; }

				DimensionList dl = eneQueryResults.Navigation.RefinementDimensions;

				foreach (string refinementName in Refinements)
				{
					List<KeyValuePair<string, string>> refFilter = new List<KeyValuePair<string, string>>();
					Dimension d = dl.GetDimension(refinementName);

					if (d != null)
					{
						DimValList dvl = d.Refinements;
					
						if (refinementName == "Areas")
						{
							refFilter.AddRange(from DimVal dimVal in dvl orderby dimVal.Name select new KeyValuePair<string, string>(dimVal.Name.Split(':')[0], String.Format("{0}:{1}", Convert.ToString(dimVal.Id), dimVal.Name.Split(':')[1]) + "|" + dimVal.Name));

						}
						else
						{
							if (refinementName == "Lot_Acreage")
							{
								refFilter.AddRange(from DimVal dimVal in dvl select new KeyValuePair<string, string>(dimVal.Name, Convert.ToString(dimVal.Id) + "|" + dimVal.Name));
								refFilter.Sort((x, y) =>
								{
									string tempx = x.Key.Split(' ')[0];

									decimal sizex;
									decimal valuex = -1;
									if (decimal.TryParse(tempx, out sizex))
									{
										valuex = sizex;
									}
									else
									{
										try
										{
											valuex = decimal.Parse(tempx.Split('/')[0]) / decimal.Parse(tempx.Split('/')[1]);
										}
										catch
										{
											valuex = -1;
										}

									}
									string tempy = y.Key.Split(' ')[0];

									decimal sizey;
									decimal valuey = -1;
									if (decimal.TryParse(tempy, out sizey))
									{
										valuey = sizey;
									}
									else
									{
										try
										{
											valuey = decimal.Parse(tempy.Split('/')[0]) / decimal.Parse(tempy.Split('/')[1]);
										}
										catch
										{
											valuey = -1;
										}

									}
									return valuex.CompareTo(valuey);
								});
							}
							else
							{
								refFilter.AddRange(
									from DimVal dimVal in dvl
									where !dimVal.Name.Equals("Vacation Rentals", StringComparison.InvariantCultureIgnoreCase)
									orderby dimVal.Name
									select dimVal.Name.Equals("VacationRentals", StringComparison.InvariantCultureIgnoreCase)
												? new KeyValuePair<string, string>("Rentals", Convert.ToString(dimVal.Id) + "|" + "Rentals")
												: new KeyValuePair<string, string>(dimVal.Name, Convert.ToString(dimVal.Id) + "|" + dimVal.Name));
							}
						}
						
						filters.Add(refinementName, refFilter);
					}
				}

				List<KeyValuePair<string, string>> customFilters = CustomFilterHelper.GetCustomFilters(IdAccount, IdAccountGroup);
				if (customFilters.Count > 0)
				{
					filters.Add("Custom Filters", customFilters);
				}

				return filters;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetSearchFilters {0}", IdWebsite.ToString())));
				return null;
			}
		}

		private static FieldList SetIncludedRecordAttributes(IEnumerable<string> Attributes)
		{
			FieldList fieldList = new FieldList();
			foreach (string attr in Attributes)
				fieldList.AddField(attr);
			return fieldList;
		}

		private static ERecSearch SetAccountHierarchySearch(string AccountHierarchy, int ListingsQueryAccountFilterType)
		{
			switch (ListingsQueryAccountFilterType)
			{
				// UseAccountHierarchy and UseAccountHierarchyAndClient
				case 1: 
				case 2:
					{
						if (String.IsNullOrEmpty(AccountHierarchy))
						{
							return null;
						}

					return new ERecSearch("AccountHierarchy", String.Format("{0}/{1}/", AccountHierarchyRoot, AccountHierarchy));


					}
				default:
				{
					return null;
				}

			}
			
		}
		private static string SetIdClient(int IdWebsite, int ListingsQueryAccountFilterType)
		{

			switch (ListingsQueryAccountFilterType)
			{
				// UseAccountHierarchyAndClient and UseIdClient
				case 2:
				case 3:
					{
						if (IdWebsite <= 0)
						{
							return "";
						}
						return String.Format("and IdClient = {0}", IdWebsite);

					}
				default:
					{
						return "";
					}

			}

		}
		#endregion
	}
}
