 using System;
 using System.Collections.Generic;
 using System.Data;
 using System.Data.SqlClient;
 using System.Diagnostics;
 using System.Linq;
 using Endeca.Navigation;
 using Gabriels.CRM.BusinessLayer.Entities.Enums;
 using Gabriels.CRM.Common.Configuration;
 using Gabriels.CRM.Common.Logging;
 using LeadCore.Utilities.EndecaSort;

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
		/// <param name="IdWebsite"></param>
		/// <param name="Refinements"></param>
		/// <returns></returns>
		public static Dictionary<string, List<KeyValuePair<string, string>>> GetWebsiteFilters(int IdWebsite, string AccountHierarchy, int ListingsQueryAccountFilterType, int IdAccount, int IdAccountGroup)
		{
			//we should not pass refinements but define it here. as we are cashing them...
			
			IdWebsite = new WebsiteConfigurationProvider().GetOverrideIdWebsite(IdWebsite);
			IEnumerable<string> refinements = new List<string>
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
			if (!RefinementsLookup.ContainsKey(AccountHierarchy) || RefinementsLookup[AccountHierarchy] == null)
			{
				List<KeyValuePair<string, string>> agents = new List<KeyValuePair<string, string>>();
				List<KeyValuePair<string, string>> offices = new List<KeyValuePair<string, string>>();
				SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdAgent", null),
												new SqlParameter("@IdAccountGroup", IdAccountGroup),
												new SqlParameter("@IdAccount", IdAccount)
											};
				try
				{
					DataSet agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
					if (agentslist != null)
					{
						foreach (DataRow record in agentslist.Tables[0].Rows)
						{
							string agentName = (record.Table.Columns.Contains("AgentNameFirst")) ? Convert.ToString(record["AgentNameFirst"]) : "";
							agentName += (record.Table.Columns.Contains("AgentNameLast")) ? " " + Convert.ToString(record["AgentNameLast"]) : "";
							agentName = agentName.Trim();

							string agentId = (record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(record["IdAgent"]) : "";
							agents.Add(new KeyValuePair<string, string>(agentName, agentId + "|" + agentName));
						}
					}

					DataSet officelist = DbHelperSQL.RunProcedure("usp_CRM_GetClientOffice", new SqlParameter[]
											{
												new SqlParameter("@IdWebsite", IdWebsite)
											}, "offices");
					if (officelist != null)
					{
						foreach (DataRow record in officelist.Tables[0].Rows)
						{
							string officeName = String.Format("{0} ({1})", Convert.ToString(record["AccountName"]), Convert.ToString(record["IdAccount"]));
							string officeId = Convert.ToString(record["IdAccount"]);
							offices.Add(new KeyValuePair<string, string>(officeName, officeId + "|" + officeName));
						}
					}
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(
						new CRMException(String.Format("EndecaUtility: CRM GetDBAgents for WebsiteFilters   {0} Error ", IdAccount), ex));

				}

				//get custom neighborhoods
				List<KeyValuePair<string, string>> customNeihgborhood = new List<KeyValuePair<string, string>>();
				parameters = new SqlParameter[]
											{
												new SqlParameter("@IdWebsite", IdWebsite)
											};
				try
				{
					DataSet customneighlist = DbHelperSQL.RunProcedure("usp_CRM_GetCustomNeighborhoods", parameters, "customeneighborhoods");
					if (customneighlist != null)
					{
						foreach (DataRow record in customneighlist.Tables[0].Rows)
						{
							string nName = Convert.ToString(record["Name"]);
							string nValue = String.Format("{0}:{1}|{0}", Convert.ToString(record["Name"]), Convert.ToString(record["RegionId"]));
							customNeihgborhood.Add(new KeyValuePair<string, string>(nName, nValue));
						}
					}

				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(
						new CRMException(String.Format("EndecaUtility: CRM usp_CRM_GetCustomNeighborhoods for WebsiteFilters   {0} Error ", IdWebsite), ex));

				}

				Dictionary<string, List<KeyValuePair<string, string>>> filters = GetSearchFilters(IdWebsite, AccountHierarchy, ListingsQueryAccountFilterType, IdAccount, IdAccountGroup, refinements);
				if (filters != null)
				{
					filters.Add("agents", agents);
					filters.Add("offices", offices);
					filters.Add("neighborhood", customNeihgborhood);
					RefinementsLookup.Add(AccountHierarchy, filters);
				}
			}
			return RefinementsLookup.ContainsKey(AccountHierarchy) ? RefinementsLookup[AccountHierarchy] : null;
		}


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
				erecSearchList.Add(i, new ERecSearch("IdAgent", idAgent));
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
								refFilter.AddRange(from DimVal dimVal in dvl where dimVal.Name != "Vacation Rentals" orderby dimVal.Name select new KeyValuePair<string, string>(dimVal.Name, Convert.ToString(dimVal.Id) + "|" + dimVal.Name));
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
