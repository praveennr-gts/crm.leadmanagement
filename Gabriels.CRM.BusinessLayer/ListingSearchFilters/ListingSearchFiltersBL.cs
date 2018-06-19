using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters;
using Gabriels.CRM.Common.Logging;
using Newtonsoft.Json;

namespace Gabriels.CRM.BusinessLayer.ListingSearchFilters
{
    public class ListingSearchFiltersBL : BaseBL, IListingSearchFilters
    {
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

                    var dataContractSerializer = new DataContractSerializer(typeof(Entities.ListingSearchFilters.ListingSearchFilters), "searchParameters", "", new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) }, int.MaxValue, true, false, null);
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
    }
}
