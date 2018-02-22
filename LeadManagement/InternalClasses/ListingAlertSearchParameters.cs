using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Runtime.Serialization;
using Gabriels.CRM.LeadCore.Exceptions;


namespace Gabriels.CRM.LeadManagement
{

    #region ListingAlertSearchParameters Main Type
    /// <remarks/>
    [Serializable]
    [DataContract(Name = "searchParameters", Namespace = "")]
    public partial class ListingAlertSearchParameters
    {

        private string priceMinField;
        private string priceMaxField;
        private string sizeMinField;
        private string sizeMaxField;

      

        private string searchAddressField;
        private string IdMLSField;
        private string keywordField;
        

        private nameValueField channelField;
        private nameValueField bedroomsField;
        private nameValueField bathroomsField;
        private nameValueField datasourcetypeField;
        private nameValueField officeField;
        private nameValueField lotacreageField;
        private nameValueField openhouseField;

        private List<location> locationsField;
        private List<propertyType> propertyTypesField;

        private List<lifeStyle> lifeStylesField;
        private List<petPolicy> petPoliciesField;
        private List<parking> parkingsField;

        /// <remarks/>
        [DataMember(Name = "IdMLS", IsRequired = false, EmitDefaultValue = false)]
        public string IdMLS
        {
            get
            {
                return this.IdMLSField;
            }
            set
            {
                this.IdMLSField = value;
            }
        }

        /// <remarks/>
        [DataMember(Name = "SearchAddress", IsRequired = false, EmitDefaultValue = false)]
        public string searchAddress
        {
            get
            {
                return this.searchAddressField;
            }
            set
            {
                this.searchAddressField = value;
            }
        }


        /// <remarks/>
        [DataMember(Name = "keyword", IsRequired = false, EmitDefaultValue = false)]
        public string keyword
        {
            get
            {
                return this.keywordField;
            }
            set
            {
                this.keywordField = value;
            }
        }

        
        /// <remarks/>  
        [DataMember(Name = "pricemin", IsRequired = false, EmitDefaultValue = false)]
        public string priceMin
        {
            get
            {
                return this.priceMinField;
            }
            set
            {
                this.priceMinField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "pricemax", IsRequired = false, EmitDefaultValue = false)]
        public string priceMax
        {
            get
            {
                return this.priceMaxField;
            }
            set
            {
                this.priceMaxField = value;
            }
        }


        /// <remarks/>        
        [DataMember(Name = "sizemin", IsRequired = false, EmitDefaultValue = false)]
        public string sizeMin
        {
            get
            {
                return this.sizeMinField;
            }
            set
            {
                this.sizeMinField = value;
            }
        }

        /// <remarks/>       
        [DataMember(Name = "sizemax", IsRequired = false, EmitDefaultValue = false)]
        public string sizeMax
        {
            get
            {
                return this.sizeMaxField;
            }
            set
            {
                this.sizeMaxField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "channel", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField channel
        {
            get
            {
                return this.channelField;
            }
            set
            {
                this.channelField = value;
            }
        }

        /// <remarks/>       
        [DataMember(Name = "datasourcetype", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField datasourcetype
        {
            get
            {
                return this.datasourcetypeField;
            }
            set
            {
                this.datasourcetypeField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "office", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField office
        {
            get
            {
                return this.officeField;
            }
            set
            {
                this.officeField = value;
            }
        }
        /// <remarks/>       
        [DataMember(Name = "lotacreage", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField lotacreage
        {
            get
            {
                return this.lotacreageField;
            }
            set
            {
                this.lotacreageField = value;
            }
        }

        /// <remarks/>
        [DataMember(Name = "locations", IsRequired = false, EmitDefaultValue = false)]
        public List<location> locations
        {
            get
            {
                return this.locationsField;
            }
            set
            {
                this.locationsField = value;
            }
        }
        
        /// <remarks/>        
        [DataMember(Name = "bedrooms", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField bedrooms
        {
            get
            {
                return this.bedroomsField;
            }
            set
            {
                this.bedroomsField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "bathrooms", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField bathrooms
        {
            get
            {
                return this.bathroomsField;
            }
            set
            {
                this.bathroomsField = value;
            }
        }
        /// <remarks/>        
        [DataMember(Name = "openHouse", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField openhouse
        {
            get
            {
                return this.openhouseField;
            }
            set
            {
                this.openhouseField = value;
            }
        }


        /// <remarks/>
        [DataMember(Name = "propertyTypes", IsRequired = false, EmitDefaultValue = false)]
        public List<propertyType> propertyTypes
        {
            get
            {
                return this.propertyTypesField;
            }
            set
            {
                this.propertyTypesField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "lifeStyles", IsRequired = false, EmitDefaultValue = false)]
        public List<lifeStyle> lifeStyles
        {
            get
            {
                return this.lifeStylesField;
            }
            set
            {
                this.lifeStylesField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "petPolicies", IsRequired = false, EmitDefaultValue = false)]
        public List<petPolicy> petPolicies
        {
            get
            {
                return this.petPoliciesField;
            }
            set
            {
                this.petPoliciesField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "parkings", IsRequired = false, EmitDefaultValue = false)]
        public List<parking> parkings
        {
            get
            {
                return this.parkingsField;
            }
            set
            {
                this.parkingsField = value;
            }
        }
    }
    #endregion

    #region serializable types
    /// <remarks/>
    [Serializable]
    [DataContract(Name = "location", Namespace = "")]
    public class location : searchLocation { }

    /// <remarks/>
    [Serializable]
    [DataContract(Name = "area", Namespace = "")]
    public class area : searchLocation { }

    /// <remarks/>
    [Serializable]
    [DataContract(Name = "neighborhood", Namespace = "")]
    public class neighborhood : searchLocation { }

    /// <remarks/>   
    [Serializable]
    [DataContract(Namespace = "")]
    public partial class searchLocation
    {
        private string nameField;
        private string idField;
        private string typeField;
        private string regionFilterValueField;

        /// <remarks/>        
        [DataMember(Name = "name", IsRequired = false, EmitDefaultValue = false)]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>

        [DataMember(Name = "id", IsRequired = false, EmitDefaultValue = false)]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }
        /// <remarks/>

        [DataMember(Name = "regionFilterValue", IsRequired = false, EmitDefaultValue = false)]
        public string regionFilterValue
        {
            get
            {
                return this.regionFilterValueField;
            }
            set
            {
                this.regionFilterValueField = value;
            }
        }

        [DataMember(Name = "type", IsRequired = false, EmitDefaultValue = false)]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

    }

    /// <remarks/>
    [Serializable]
    [DataContract(Name = "propertyType", Namespace = "")]
    public class propertyType : nameIdField { }

    /// <remarks/>
    [Serializable]
    [DataContract(Name = "lifeStyle", Namespace = "")]
    public class lifeStyle : nameIdField { }

    /// <remarks/>
    [Serializable]
    [DataContract(Name = "petPolicy", Namespace = "")]
    public class petPolicy : nameIdField { }

    /// <remarks/>
    [Serializable]
    [DataContract(Name = "parking", Namespace = "")]
    public class parking : nameIdField { }

    /// <remarks/>
    [Serializable]
    [DataContract(Namespace = "")]
    public class nameValueField
    {

        private string nameField;
        private string valueField;

        /// <remarks/>

        [DataMember(Name = "name")]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>

        [DataMember(Name = "value")]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [Serializable]
    [DataContract(Namespace = "")]
    public partial class nameIdField
    {

        private string nameField;
        private string idField;
        /// <remarks/>       
        [DataMember(Name = "name")]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "id")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }
    }
    #endregion


    public static class ListingAlertSearchParametersConverter
    {

        public static new KeyValuePair<string, string> ToXml(string JSONFilters)
        {
            string exception = "Error converting JSON Filters";
            string xml_result = "";
            try
            {
                ListingAlertSearchParameters result = new ListingAlertSearchParameters();
                Dictionary<string, object> filters = JsonConvert.DeserializeObject<Dictionary<string, object>>(JSONFilters);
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
                   
                    if (tempValue != null && tempValue.Count > 0)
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
                                            type="region"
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
                        var dataContractSerializer = new DataContractSerializer(typeof(ListingAlertSearchParameters), "searchParameters", "", new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) }, int.MaxValue, true, false, null);
                        dataContractSerializer.WriteObject(writer, result);
                        exception = "";
                        xml_result = output.GetStringBuilder().ToString();                        

                    }

                }


            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingAlertSearchParameters:ToXml[{0}]", JSONFilters), ex));
                exception = ex.Message;
                xml_result = "";
            }
            return new KeyValuePair<string, string>(exception, xml_result);

        }

        public static string ToJSON(string XMLFilters)
        {
            Dictionary<string, object> tempJson = new Dictionary<string, object>();
            try
            {
                DataContractSerializer serializer = new DataContractSerializer(typeof(ListingAlertSearchParameters));
                using (Stream stream = new MemoryStream())
                {

                    byte[] data = System.Text.Encoding.UTF8.GetBytes(XMLFilters);
                    stream.Write(data, 0, data.Length);
                    stream.Position = 0;

                    var dataContractSerializer = new DataContractSerializer(typeof(ListingAlertSearchParameters), "searchParameters", "", new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) }, int.MaxValue, true, false, null);
                    ListingAlertSearchParameters searchFilters = (ListingAlertSearchParameters)dataContractSerializer.ReadObject(stream);
                    
                    if (searchFilters.locations != null && searchFilters.locations.Count > 0)
                    {
                       tempJson.Add("location", searchFilters.locations.Where(S => S.type == "region").Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
                       tempJson.Add("areas", searchFilters.locations.Where(S => S.type == "area").Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
                       tempJson.Add("neighborhood", searchFilters.locations.Where(S => S.type == "customneighborhood").Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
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
                ExceptionLogger.LogException(new CRMException(String.Format("ListingAlertSearchParameters:ToXML[{0}]", XMLFilters), ex));
                return "";
                
            }



        }

    }



}
