using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Xml;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters;
using Gabriels.CRM.Common.Interceptors.Attributes;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearchFilters;
using Newtonsoft.Json;

namespace Gabriels.CRM.BusinessLayer.ListingSearchFilters
{
	public class ListingSearchFilters : BaseBL, IListingSearchFilters
	{
		private readonly IDXServiceProxyBL _dxServiceProxyBL;
		private readonly IListingSearchFiltersDAL _listingSearchFiltersDAL;

		public ListingSearchFilters(IDXServiceProxyBL dxServiceProxyBL, IListingSearchFiltersDAL listingSearchFiltersDAL)
		{
			_listingSearchFiltersDAL = listingSearchFiltersDAL;
			_dxServiceProxyBL = dxServiceProxyBL;
		}

		[BypassCache]
		public KeyValuePair<string, string> ToXml(string jsonFilters)
		{
			string exception = "Error converting JSON Filters";
			string xmlResult = "";
			try
			{
				Entities.ListingSearchFilters.ListingSearchFilters result = new Entities.ListingSearchFilters.ListingSearchFilters();
				Dictionary<string, object> filters = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonFilters);
				List<location> tempLocations = new List<location>();
				string tempKeyword = "";
				string tempSi = "";
				foreach (KeyValuePair<string, object> kvp in filters)
				{
					List<string> tempValue = new List<string>();
					string temp = kvp.Value as string;
					if (temp != null)
					{
						if (temp.Trim() == "") continue;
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
						List<Type> types = new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) };
						var dataContractSerializer = new DataContractSerializer(typeof(Entities.ListingSearchFilters.ListingSearchFilters), "searchParameters", "", new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) }, int.MaxValue, true, false, null);
						dataContractSerializer.WriteObject(writer, result);
						exception = "";
						xmlResult = output.GetStringBuilder().ToString();

					}

				}


			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("ListingAlertSearchParameters:ToXml[{0}]", jsonFilters), ex));
				exception = ex.Message;
				xmlResult = "";
			}
			return new KeyValuePair<string, string>(exception, xmlResult);
		}

		[BypassCache]
		public string ToJson(string xmlFilters)
		{
			Dictionary<string, object> tempJson = new Dictionary<string, object>();
			try
			{
				DataContractSerializer serializer = new DataContractSerializer(typeof(Entities.ListingSearchFilters.ListingSearchFilters));
				using (Stream stream = new MemoryStream())
				{

					byte[] data = System.Text.Encoding.UTF8.GetBytes(xmlFilters);
					stream.Write(data, 0, data.Length);
					stream.Position = 0;

					var dataContractSerializer = new DataContractSerializer(typeof(Entities.ListingSearchFilters.ListingSearchFilters), "searchParameters", "", new List<Type> { typeof(Entities.ListingSearchFilters.ListingSearchFilters), typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) }, int.MaxValue, true, false, null);
					Entities.ListingSearchFilters.ListingSearchFilters searchFilters = (Entities.ListingSearchFilters.ListingSearchFilters)dataContractSerializer.ReadObject(stream);

					if (searchFilters.locations != null && searchFilters.locations.Count > 0)
					{
						tempJson.Add("location", searchFilters.locations.Where(S => S.type == "region").Select(s =>
							String.Format("{0}|{1}", s.id, s.name)).ToArray());
						tempJson.Add("areas", searchFilters.locations.Where(s => s.type == "area").Select(s =>
							String.Format("{0}|{1}", s.id, s.name)).ToArray());
						tempJson.Add("neighborhood", searchFilters.locations.Where(s => s.type == "customneighborhood").Select(s =>
							String.Format("{0}|{1}", s.id, s.name)).ToArray());
					}
					if (searchFilters.parkings != null && searchFilters.parkings.Count > 0)
					{
						tempJson.Add("parking", searchFilters.parkings.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
					}
					if (searchFilters.lifeStyles != null && searchFilters.lifeStyles.Count > 0)
					{
						tempJson.Add("lifestyle", searchFilters.lifeStyles.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
					}

					if (searchFilters.propertyTypes != null && searchFilters.propertyTypes.Count > 0)
					{
						tempJson.Add("propertytype", searchFilters.propertyTypes.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
					}

					if (searchFilters.petPolicies != null && searchFilters.petPolicies.Count > 0)
					{
						tempJson.Add("petpolicy", searchFilters.petPolicies.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
					}

					if (searchFilters.bathrooms != null)
					{
						tempJson.Add("baths", String.Format("{0}|{1}", searchFilters.bathrooms.value, searchFilters.bathrooms.name));
					}
					if (searchFilters.bedrooms != null)
					{
						tempJson.Add("beds", String.Format("{0}|{1}", searchFilters.bedrooms.value, searchFilters.bedrooms.name));
					}
					if (searchFilters.openhouse != null)
					{
						tempJson.Add("openhouse", String.Format("{0}|{1}", searchFilters.openhouse.value, searchFilters.openhouse.name));
					}
					if (searchFilters.channel != null)
					{
						tempJson.Add("channel", String.Format("{0}|{1}", searchFilters.channel.value, searchFilters.channel.name));
					}
					if (searchFilters.datasourcetype != null)
					{
						tempJson.Add("datasourcetype", String.Format("{0}|{1}", searchFilters.datasourcetype.value, searchFilters.datasourcetype.name));
					}
					if (searchFilters.office != null)
					{
						tempJson.Add("office", String.Format("{0}|{1}", searchFilters.office.value, searchFilters.office.name));
					}
					if (searchFilters.lotacreage != null)
					{
						tempJson.Add("lotacreage", String.Format("{0}|{1}", searchFilters.lotacreage.value, searchFilters.lotacreage.name));
					}

					if (searchFilters.priceMin != null)
					{
						//we need to format money
						tempJson.Add("pricemin", String.Format("{0}|{1}", searchFilters.priceMin, searchFilters.priceMin));
					}
					if (searchFilters.priceMax != null)
					{
						tempJson.Add("pricemax", String.Format("{0}|{1}", searchFilters.priceMax, searchFilters.priceMax));
					}
					if (searchFilters.sizeMin != null)
					{
						//we need to format money
						tempJson.Add("sizemin", String.Format("{0}|{1}", searchFilters.sizeMin, searchFilters.sizeMin));
					}
					if (searchFilters.sizeMax != null)
					{
						tempJson.Add("sizemax", String.Format("{0}|{1}", searchFilters.sizeMax, searchFilters.sizeMax));
					}
					tempJson.Add("keyword", "");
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
				ExceptionLogger.LogException(new CRMException(String.Format("ListingAlertSearchParameters:ToXML[{0}]", xmlFilters), ex));
				return "";

			}
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetESSearchFiltersAsync(string accountHierarchy, int idWebsite, ListingsQueryType listingsQueryType)
		{
			return await _listingSearchFiltersDAL.GetSearchFiltersAsync(accountHierarchy, idWebsite, listingsQueryType);
		}
		[BypassCache]
		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetCountiesFiltersAsync(string accountHierarchy, int idAccountGroup, int idWebsite, ListingsQueryType listingsQueryType)
		{
			var c = await _dxServiceProxyBL.GetRegionsByLevelWithCountAsync(idAccountGroup, idWebsite, 30);

			var countiesRegionIds = await _listingSearchFiltersDAL.GetCountiesRegionIdsAsync(accountHierarchy, idWebsite, listingsQueryType);

			var counties = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(countiesRegionIds);

			return new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>
			{
				{ "Areas", counties.ToList().Select(county => new KeyValuePair<string, string>(county.Name, $"{county.EndecaId}:{county.Id}|{county.Name}:{county.Id}")) }
			};

		}

		public Dictionary<string, IEnumerable<KeyValuePair<string, string>>> GetFixedSearchFilters()
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>
			{
				{"Open_House", new[] {new KeyValuePair<string, string>("YES", "YES|YES")}}
			};


			var lotAcreage = _listingSearchFiltersDAL.GetLotAcreageDisplayValues();
			filters.Add("Lot_Acreage", lotAcreage.Select(d => new KeyValuePair<string, string>(
				$"{d}",
				$"{d}|{d}"
			)));

			return filters;
		}

		public Dictionary<string, IEnumerable<KeyValuePair<string, string>>> GetChannelSearchFilters(int idWebsite, string listingType = null)
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			var channels = _listingSearchFiltersDAL.GetChannelDisplayValues(listingType);

			filters.Add("Channel", channels.Select(c => new KeyValuePair<string, string>(
				$"{c}",
				$"{_listingSearchFiltersDAL.GetESFilterValue(idWebsite, c)}|{c}"
			)));

			return filters;
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetCustomFiltersAsync(int idAccountGroup, int idAccount)
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			var customFilters = await _listingSearchFiltersDAL.GetCustomFiltersAsync(idAccountGroup, idAccount);
			filters.Add("Custom Filters", customFilters.Select(f => new KeyValuePair<string, string>(
				$"{f.Name}",
				$"{f.IdFilter}|{f.Name}"
			)));

			return filters;
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetDbSearchFiltersAsync(int idWebsite)
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			var offices = await _listingSearchFiltersDAL.GetClientOfficeAsync(idWebsite);
			filters.Add("offices", offices.Select(o => new KeyValuePair<string, string>(
				$"{o.AccountName} ({o.IdAccount})",
				$"{o.IdAccount}|{o.AccountName} ({o.IdAccount})"
			)));

			var customNeighborhoods = await _listingSearchFiltersDAL.GetCustomNeighborhoodsAsync(idWebsite);
			filters.Add("neighborhood", customNeighborhoods.Select(n => new KeyValuePair<string, string>(
				n.RegionName,
				string.Format("{0}:{1}|{0}", n.RegionName, n.IdRegion)
			)));

			return filters;
		}
	}
}
