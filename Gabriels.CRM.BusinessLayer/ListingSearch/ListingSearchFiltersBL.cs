using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.ListingSearch;
using Gabriels.CRM.Common.Interceptors.Attributes;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Xml;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Configuration;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public class ListingSearchFiltersBL : BaseBL, IListingSearchFilters
	{
		private readonly IListingSearchFiltersDAL _listingSearchFiltersDAL;
		private readonly IConfigurationBL _configurationBL;

		public ListingSearchFiltersBL(IListingSearchFiltersDAL listingSearchFiltersDAL, IConfigurationBL configurationBL)
		{
			_listingSearchFiltersDAL = listingSearchFiltersDAL;
			_configurationBL = configurationBL;
		}

		public string ToXml(string jsonFilters)
		{
			string xmlResult;
			try
			{
				var result = new Entities.ListingSearch.ListingSearchFilters();
				var filters = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonFilters);
				var tempLocations = new List<location>();
				var tempKeyword = string.Empty;
				var tempSi = string.Empty;
				foreach (var kvp in filters)
				{
					var tempValue = new List<string>();
					var temp = kvp.Value as string;
					if (temp != null)
					{
						if (temp.Trim() == string.Empty)
						{
							continue;
						}
						tempValue.Add(temp);
					}
					else
					{
						tempValue = ((Newtonsoft.Json.Linq.JArray)kvp.Value).ToObject<List<String>>();
						tempValue.RemoveAll(item => item == null);
					}

					if (tempValue.Count > 0)
					{
						#region read keys
						switch (kvp.Key)
						{
							case "location":
								{
									//result.locations
									tempLocations.AddRange(tempValue
										.Where(s => s.Contains("|"))
										.Select(s => new location
										{
											name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(),
											id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim(),
											type = "region"
										})
										.ToList());
									break;
								}
							case "areas":
								{
									//result.areas
									tempLocations.AddRange(tempValue
									.Where(s => s.Contains("|"))
									.Select(s => new location
									{
										name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(),
										id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim(),
										type = "area"
									})
									.ToList());
									break;
								}
							case "neighborhood":
								{
									//result.neighborhoods
									tempLocations.AddRange(tempValue
									.Where(s => s.Contains("|"))
									.Select(s => new location
									{
										name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(),
										id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim(),
										type = "customneighborhood"
									})
									.ToList());
									break;
								}
							case "propertytype":
								{
									result.propertyTypes = tempValue
										.Where(s => s.Contains("|"))
										.Select(s => new propertyType { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
										.ToList();
									break;
								}
							case "amenities":
								{
									result.popularFeatures = tempValue
										.Where(s => s.Contains("|"))
										.Select(s => new popularFeature { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
										.ToList();
									break;
								}
							case "lifestyle":
								{

									result.lifeStyles = tempValue
										.Where(s => s.Contains("|"))
										.Select(s => new lifeStyle { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
										.ToList();
									break;
								}
							case "petpolicy":
								{

									result.petPolicies = tempValue
										.Where(s => s.Contains("|"))
										.Select(s => new petPolicy { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
										.ToList();
									break;
								}
							case "parking":
								{
									result.parkings = tempValue
										.Where(s => s.Contains("|"))
										.Select(s => new parking { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] })
										.ToList();
									break;
								}
							case "baths":
								{
									result.bathrooms = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => new nameValueField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], value = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] }).FirstOrDefault();
									break;
								}
							case "beds":
								{
									result.bedrooms = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => new nameValueField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], value = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] }).FirstOrDefault();
									break;
								}
							case "openhouse":
								{
									result.openhouse = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => new nameValueField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], value = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] }).FirstOrDefault();
									break;
								}
							case "channel":
								{
									result.channel = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => new nameValueField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], value = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] }).FirstOrDefault();
									break;
								}
							case "datasourcetype":
								{
									result.datasourcetype = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => new nameValueField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], value = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] }).FirstOrDefault();
									break;
								}
							case "office":
								{
									result.office = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => new nameValueField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], value = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] }).FirstOrDefault();
									break;
								}
							case "lotacreage":
								{
									result.lotacreage = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => new nameValueField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], value = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] }).FirstOrDefault();
									break;
								}
							case "pricemin":
								{
									result.priceMin = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0]).FirstOrDefault();
									break;
								}
							case "pricemax":
								{
									result.priceMax = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0]).FirstOrDefault();
									break;
								}
							case "sizemin":
								{
									result.sizeMin = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0]).FirstOrDefault();
									break;
								}
							case "sizemax":
								{
									result.sizeMax = tempValue
									   .Where(s => s.Contains("|"))
									   .Select(s => s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0]).FirstOrDefault();
									break;
								}
							case "idlisting":
								{
									result.IdListing = tempValue[0];
									break;
								}
							case "keyword":
								{
									tempKeyword = tempValue[0];
									break;
								}
							case "si":
								{
									tempSi = tempValue[0];
									break;
								}

						}

						#endregion

					}
				}

				if (tempLocations.Count > 0)
				{
					result.locations = tempLocations;
				}

				switch (tempSi)
				{
					case "keyword":
						result.keyword = tempKeyword;
						break;
					case "address":
						result.searchAddress = tempKeyword;
						break;
					case "idmls":
						result.IdMLS = tempKeyword;
						break;
				}

				using (var output = new StringWriter())
				{

					using (var writer = new XmlTextWriter(output) { Formatting = System.Xml.Formatting.Indented })
					{
						var dataContractSerializer = new DataContractSerializer(
							typeof(Entities.ListingSearch.ListingSearchFilters), "searchParameters", string.Empty,
							new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) },
							int.MaxValue, true, false, null);
						dataContractSerializer.WriteObject(writer, result);
						xmlResult = output.GetStringBuilder().ToString();
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"ListingAlertSearchParameters:ToXml[{jsonFilters}]", ex));
				xmlResult = string.Empty;
			}

			return xmlResult;
		}

		[BypassCache]
		public string ToJson(string xmlFilters)
		{
			var tempJson = new Dictionary<string, object>();
			try
			{
				var serializer = new DataContractSerializer(typeof(Entities.ListingSearch.ListingSearchFilters));
				using (Stream stream = new MemoryStream())
				{

					var data = System.Text.Encoding.UTF8.GetBytes(xmlFilters);
					stream.Write(data, 0, data.Length);
					stream.Position = 0;

					var dataContractSerializer = new DataContractSerializer(
						typeof(Entities.ListingSearch.ListingSearchFilters), "searchParameters", string.Empty,
						new List<Type>
						{
							typeof(Entities.ListingSearch.ListingSearchFilters), typeof(searchLocation),
							typeof(nameIdField), typeof(nameValueField)
						}, int.MaxValue, true, false, null);
					var searchFilters = (Entities.ListingSearch.ListingSearchFilters)dataContractSerializer.ReadObject(stream);

					if (searchFilters.locations != null && searchFilters.locations.Count > 0)
					{
						tempJson.Add("location", searchFilters.locations.Where(s => s.type == "region")
							.Select(s => $"{s.id}|{s.name}").ToArray());
						tempJson.Add("areas", searchFilters.locations.Where(s => s.type == "area")
							.Select(s => $"{s.id}|{s.name}").ToArray());
						tempJson.Add("neighborhood", searchFilters.locations.Where(s => s.type == "customneighborhood")
							.Select(s => $"{s.id}|{s.name}").ToArray());
					}

					if (searchFilters.parkings != null && searchFilters.parkings.Count > 0)
					{
						tempJson.Add("parking", searchFilters.parkings.Select(s => $"{s.id}|{s.name}").ToArray());
					}

					if (searchFilters.lifeStyles != null && searchFilters.lifeStyles.Count > 0)
					{
						tempJson.Add("lifestyle", searchFilters.lifeStyles.Select(s => $"{s.id}|{s.name}").ToArray());
					}

					if (searchFilters.propertyTypes != null && searchFilters.propertyTypes.Count > 0)
					{
						tempJson.Add("propertytype", searchFilters.propertyTypes.Select(s => $"{s.id}|{s.name}").ToArray());
					}

					if (searchFilters.popularFeatures != null && searchFilters.popularFeatures.Count > 0)
					{
						tempJson.Add("amenities", searchFilters.popularFeatures.Select(s => $"{s.id}|{s.name}").ToArray());
					}

					if (searchFilters.petPolicies != null && searchFilters.petPolicies.Count > 0)
					{
						tempJson.Add("petpolicy", searchFilters.petPolicies.Select(s => $"{s.id}|{s.name}").ToArray());
					}

					if (searchFilters.bathrooms != null)
					{
						tempJson.Add("baths", $"{searchFilters.bathrooms.value}|{searchFilters.bathrooms.name}");
					}

					if (searchFilters.bedrooms != null)
					{
						tempJson.Add("beds", $"{searchFilters.bedrooms.value}|{searchFilters.bedrooms.name}");
					}

					if (searchFilters.openhouse != null)
					{
						tempJson.Add("openhouse", $"{searchFilters.openhouse.value}|{searchFilters.openhouse.name}");
					}

					if (searchFilters.channel != null)
					{
						tempJson.Add("channel", $"{searchFilters.channel.value}|{searchFilters.channel.name}");
					}

					if (searchFilters.datasourcetype != null)
					{
						tempJson.Add("datasourcetype", $"{searchFilters.datasourcetype.value}|{searchFilters.datasourcetype.name}");
					}

					if (searchFilters.office != null)
					{
						tempJson.Add("office", $"{searchFilters.office.value}|{searchFilters.office.name}");
					}

					if (searchFilters.lotacreage != null)
					{
						tempJson.Add("lotacreage", $"{searchFilters.lotacreage.value}|{searchFilters.lotacreage.name}");
					}

					if (searchFilters.priceMin != null)
					{
						//we need to format money
						tempJson.Add("pricemin", $"{searchFilters.priceMin}|{searchFilters.priceMin}");
					}

					if (searchFilters.priceMax != null)
					{
						tempJson.Add("pricemax", $"{searchFilters.priceMax}|{searchFilters.priceMax}");
					}

					if (searchFilters.sizeMin != null)
					{
						//we need to format money
						tempJson.Add("sizemin", $"{searchFilters.sizeMin}|{searchFilters.sizeMin}");
					}

					if (searchFilters.sizeMax != null)
					{
						tempJson.Add("sizemax", $"{searchFilters.sizeMax}|{searchFilters.sizeMax}");
					}

					tempJson.Add("keyword", string.Empty);
					if (searchFilters.keyword != null)
					{
						tempJson["keyword"] = searchFilters.keyword;
						tempJson.Add("si", "keyword");
					}

					if (searchFilters.IdMLS != null)
					{
						tempJson["keyword"] = searchFilters.IdMLS;
						tempJson.Add("si", "idmls");
					}

					if (searchFilters.searchAddress != null)
					{
						tempJson["keyword"] = searchFilters.searchAddress;
						tempJson.Add("si", "address");
					}

				}

				return JsonConvert.SerializeObject(tempJson, Newtonsoft.Json.Formatting.None);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"ListingAlertSearchParameters:ToXML[{xmlFilters}]", ex));
				return string.Empty;
			}
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetESSearchFiltersAsync(string accountHierarchy, int idWebsite, ListingsQueryType listingsQueryType)
		{
			var esFilters = await _listingSearchFiltersDAL.GetSearchFiltersAsync(accountHierarchy, idWebsite, listingsQueryType);

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableSignUp))
			{
				var datasourceTypes = new List<KeyValuePair<string, string>>();
				var datasourceKey = "DataSourceType";
				var sourceItem = "Broker Listings";
				var replaceItem = "My Listings";

				foreach (var filter in esFilters)
				{
					if (filter.Key.Equals(datasourceKey, StringComparison.OrdinalIgnoreCase))
					{
						var bl = filter.Value.Select(d => d.Key.Equals(sourceItem, StringComparison.OrdinalIgnoreCase));

						if (bl != null && bl.Count() > 0)
						{
							foreach (var dst in filter.Value)
							{
								if (dst.Key.Equals(sourceItem, StringComparison.OrdinalIgnoreCase))
								{
									datasourceTypes.Add(new KeyValuePair<string, string>(replaceItem, replaceItem + "|" + replaceItem));
								}
								else
								{
									datasourceTypes.Add(dst);
								}
							}
						}
					}
				}
				if (datasourceTypes != null && datasourceTypes.Count() > 0)
				{
					esFilters.Remove(datasourceKey);
					esFilters.Add(datasourceKey, datasourceTypes);
				}
			}
			return esFilters;
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetCountiesFiltersAsync(string accountHierarchy, int idAccountGroup, int idWebsite, ListingsQueryType listingsQueryType)
		{
			return await _listingSearchFiltersDAL.GetAreasFilterValuesAsync(accountHierarchy, idWebsite, listingsQueryType);
		}

		public Dictionary<string, IEnumerable<KeyValuePair<string, string>>> GetFixedSearchFilters()
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>
			{
				{"Open_House", new[] {new KeyValuePair<string, string>("YES", "YES|YES")}}
			};

			var lotAcreage = _listingSearchFiltersDAL.GetLotAcreageDisplayValues();
			filters.Add("Lot_Acreage", lotAcreage.Select(d => new KeyValuePair<string, string>(
				$"{d}", $"{d}|{d}"
			)));

			return filters;
		}

		public Dictionary<string, IEnumerable<KeyValuePair<string, string>>> GetChannelSearchFilters(int idAccountGroup,
			string listingType = null)
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			var channels = _listingSearchFiltersDAL.GetChannelDisplayValues(listingType);

			filters.Add("Channel", channels.Select(c => new KeyValuePair<string, string>(
				$"{c}", $"{_listingSearchFiltersDAL.GetChannelESFilterValue(idAccountGroup, c, listingType)}|{c}"
			)));

			return filters;
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetCustomFiltersAsync(
			int idAccountGroup, int idAccount)
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			var customFilters = await _listingSearchFiltersDAL.GetCustomFiltersAsync(idAccountGroup, idAccount);
			filters.Add("Custom Filters", customFilters.Select(f => new KeyValuePair<string, string>(
				$"{f.Name}", $"{f.IdFilter}|{f.Name}"
			)));

			return filters;
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetDbSearchFiltersAsync(
			int idWebsite)
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			var offices = await _listingSearchFiltersDAL.GetClientOfficeAsync(idWebsite);
			filters.Add("offices", offices.Select(
				o => new KeyValuePair<string, string>(
					$"{o.AccountName} ({o.IdAccount})", $"{o.AccountHierarchy}|{o.AccountName} ({o.IdAccount})"
				)));

			var customNeighborhoods = await _listingSearchFiltersDAL.GetCustomNeighborhoodsAsync(idWebsite);
			filters.Add("neighborhood", customNeighborhoods.Select(
				n => new KeyValuePair<string, string>(
					n.RegionName, $"{n.RegionName}:{n.IdRegion}|{n.RegionName}"
				)));

			var amenities = await _listingSearchFiltersDAL.GetAmenitiesAsync(idWebsite);
			filters.Add("amenities", amenities.Select(
				a => new KeyValuePair<string, string>(
					a, $"{a}|{a}"
				)));

			return filters;
		}
	}
}
