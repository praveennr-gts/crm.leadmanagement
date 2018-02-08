using Gabriels.CRM.LeadCore.Exceptions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Runtime.Serialization;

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

        private string siField;
        private string keywordField;

        private nameValueField channelField;
        private nameValueField bedroomsField;
        private nameValueField bathroomsField;
        private nameValueField datasourcetypeField;
        private nameValueField officeField;
        private nameValueField lotacreageField;

        private searchLocation[] locationsField;
        private searchLocation[] neighborhoodsField;
        private searchLocation[] areasField;

        private nameIdField[] propertyTypesField;
        private nameIdField[] lifeStylesField;
        private nameIdField[] petPoliciesField;
        private nameIdField[] parkingsField;

        /// <remarks/>
        [DataMember(Name = "keyword")]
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
        [DataMember(Name = "si")]
        public string si
        {
            get
            {
                return this.siField;
            }
            set
            {
                this.siField = value;
            }
        }

        /// <remarks/>  
        [DataMember(Name = "pricemin")]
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
        [DataMember(Name = "pricemax")]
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
        [DataMember(Name = "sizemin")]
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
        [DataMember(Name = "sizemax")]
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
        [DataMember(Name = "channel")]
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
        [DataMember(Name = "datasourcetype")]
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
        [DataMember(Name = "office")]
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
        [DataMember(Name = "lotacreage")]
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
        [DataMember(Name = "location")]
        public searchLocation[] locations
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
        [DataMember(Name = "neighborhood")]
        public searchLocation[] neighborhoods
        {
            get
            {
                return this.neighborhoodsField;
            }
            set
            {
                this.neighborhoodsField = value;
            }
        }

         /// <remarks/>        
        [DataMember(Name = "areas")]
        public searchLocation[] areas
        {
            get
            {
                return this.areasField;
            }
            set
            {
                this.areasField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "bedrooms")]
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
        [DataMember(Name = "bathrooms")]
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
        [DataMember(Name = "propertyType")]
        public nameIdField[] propertyTypes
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
        [DataMember(Name = "lifeStyle")]
        public nameIdField[] lifeStyles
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
        [DataMember(Name = "petPolicy")]
        public nameIdField[] petPolicies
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
        [DataMember(Name = "parking")]
        public nameIdField[] parkings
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
    public partial class nameValueField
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
    public partial class searchLocation
    {

        private string nameField;
        private string idField;
        private string regionFilterValueField; 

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
        /// <remarks/>
        
        [DataMember(Name = "regionFilterValue")]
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
        
    }

    /// <remarks/>
    [Serializable]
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


    public static class ListingAlertSearchParametersConverter {

        public static string ToXml(string JSONFilters) {
            try
            {
                ListingAlertSearchParameters result = new ListingAlertSearchParameters();
                Dictionary<string, object> filters = JsonConvert.DeserializeObject<Dictionary<string, object>>(JSONFilters);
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

                    }

                    if (tempValue != null && tempValue.Count > 0)
                    {
                       
                        switch (kvp.Key)
                        {
                            case "location":
                                {
                                    result.locations = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new searchLocation {
                                                        name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(),
                                                        id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim()
                                                    })
                                        .ToArray();
                                    break;
                                }
                            case "areas":
                                {
                                    result.areas = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new searchLocation
                                        {
                                            name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(),
                                            id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim()
                                        })
                                        .ToArray();
                                    break;
                                }
                            case "neighborhood":
                                {
                                    result.neighborhoods = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new searchLocation
                                        {
                                            name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(),
                                            id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim()
                                        })
                                        .ToArray();
                                    break;
                                }
                            case "propertytype":
                                {

                                    result.propertyTypes = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new nameIdField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
                                        .ToArray();
                                    break;
                                }
                            case "lifestyle":
                                {

                                    result.lifeStyles = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new nameIdField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
                                        .ToArray();
                                    break;
                                }
                            case "petpolicy":
                                {

                                    result.petPolicies = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new nameIdField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
                                        .ToArray();
                                    break;
                                }
                            case "parking":
                                {
                                    result.parkings = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new nameIdField { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] })
                                        .ToArray();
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
                                    result.keyword = tempValue[0];
                                      
                                    break;
                                }
                            case "si":
                                {
                                    result.si = tempValue[0];
                                    break;
                                }

                        }
                    }
                }
              

                using (var output = new StringWriter())
                {

                    using (var writer = new XmlTextWriter(output) { Formatting = System.Xml.Formatting.Indented })
                    {
                        List<Type> types = new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) };
                        var dataContractSerializer = new DataContractSerializer(typeof(ListingAlertSearchParameters), new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) }, int.MaxValue, true, true, null);
                        dataContractSerializer.WriteObject(writer, result);
                        return output.GetStringBuilder().ToString();

                    }

                }


            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(ex));
                return "";
            } 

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

                    var dataContractSerializer = new DataContractSerializer(typeof(ListingAlertSearchParameters), new List<Type> { typeof(searchLocation), typeof(nameIdField), typeof(nameValueField) }, int.MaxValue, true, true, null);
                    ListingAlertSearchParameters searchFilters = (ListingAlertSearchParameters)dataContractSerializer.ReadObject(stream);

                    if (searchFilters.locations != null && searchFilters.locations.Length > 0)
                    {
                        tempJson.Add("location", searchFilters.locations.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
                    }
                    if (searchFilters.areas != null && searchFilters.areas.Length > 0)
                    {
                        tempJson.Add("areas", searchFilters.areas.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
                    }
                    if (searchFilters.neighborhoods != null && searchFilters.neighborhoods.Length > 0)
                    {

                        tempJson.Add("neighborhood", searchFilters.neighborhoods.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
                    }

                    if (searchFilters.lifeStyles != null && searchFilters.lifeStyles.Length > 0)
                    {
                        tempJson.Add("lifestyle", searchFilters.lifeStyles.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
                    }

                    if (searchFilters.propertyTypes != null && searchFilters.propertyTypes.Length > 0)
                    {
                        tempJson.Add("propertytype", searchFilters.propertyTypes.Select(S => String.Format("{0}|{1}", S.id, S.name)).ToArray());
                    }

                    if (searchFilters.bathrooms != null)
                    {
                        tempJson.Add("baths", String.Format("{0}|{1}", searchFilters.bathrooms.value, searchFilters.bathrooms.name));
                    }
                    if (searchFilters.bedrooms != null)
                    {
                        tempJson.Add("beds", String.Format("{0}|{1}", searchFilters.bedrooms.value, searchFilters.bedrooms.name));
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

                    if (searchFilters.keyword != null)
                    {
                        tempJson.Add("keyword", searchFilters.keyword);
                    }

                    if (searchFilters.si != null)
                    {
                        tempJson.Add("si", searchFilters.si);
                    }


                }
                               
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(ex));

            }
            return JsonConvert.SerializeObject(tempJson, Newtonsoft.Json.Formatting.None);


        }

    }
    
    

}
