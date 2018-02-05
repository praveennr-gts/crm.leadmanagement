
using Gabriels.CRM.LeadCore.Exceptions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace Gabriels.CRM.LeadManagement
{

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute("searchParameters", Namespace = "", IsNullable = false)]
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
        private nameValueField lotacreageField;

        private searchLocation[] locationsField;
        private searchLocation[] neighborhoodsField;
        private searchLocation[] areasField;

        private searchPropertyType[] propertyTypesField;
        private searchLifeStyle[] lifeStylesField;
        private searchPetPolicy[] petPoliciesField;
        private searchParking[] parkingsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute("channel", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute("datasourcetype", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute("lotacreage", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlArrayAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        [System.Xml.Serialization.XmlArrayItemAttribute("location", typeof(searchLocation), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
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
        [System.Xml.Serialization.XmlArrayAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        [System.Xml.Serialization.XmlArrayItemAttribute("neighborhood", typeof(searchLocation), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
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
        [System.Xml.Serialization.XmlArrayAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        [System.Xml.Serialization.XmlArrayItemAttribute("areas", typeof(searchLocation), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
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
        [System.Xml.Serialization.XmlElementAttribute("bedrooms", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute("bathrooms", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlArrayAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        [System.Xml.Serialization.XmlArrayItemAttribute("propertyType", typeof(searchPropertyType), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
        public searchPropertyType[] propertyTypes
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
        [System.Xml.Serialization.XmlArrayAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        [System.Xml.Serialization.XmlArrayItemAttribute("lifeStyle", typeof(searchLifeStyle), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
        public searchLifeStyle[] lifeStyles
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
        [System.Xml.Serialization.XmlArrayAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        [System.Xml.Serialization.XmlArrayItemAttribute("petPolicy", typeof(searchPetPolicy), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
        public searchPetPolicy[] petPolicies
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
        [System.Xml.Serialization.XmlArrayAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        [System.Xml.Serialization.XmlArrayItemAttribute("parking", typeof(searchParking), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
        public searchParking[] parkings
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

    /// <remarks/>   
    [System.SerializableAttribute()]
    public partial class nameValueField
    {

        private string nameField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
    [System.SerializableAttribute()]   
    public partial class searchLocation
    {

        private string nameField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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

   
    /// <remarks/>
    [System.SerializableAttribute()]  
    public partial class searchPropertyType
    {

        private string nameField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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

    /// <remarks/>
    [System.SerializableAttribute()]
    public partial class searchLifeStyle
    {

        private string nameField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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

    /// <remarks/>
    [System.SerializableAttribute()]  
    public partial class searchPetPolicy
    {

        private string nameField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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

    /// <remarks/>
    [System.SerializableAttribute()]
    public partial class searchParking
    {

        private string nameField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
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
                                        .Select(s => new searchPropertyType { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
                                        .ToArray();
                                    break;
                                }
                            case "lifestyle":
                                {

                                    result.lifeStyles = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new searchLifeStyle { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
                                        .ToArray();
                                    break;
                                }
                            case "petpolicy":
                                {

                                    result.petPolicies = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new searchPetPolicy { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0].Trim() })
                                        .ToArray();
                                    break;
                                }
                            case "parking":
                                {
                                    result.parkings = tempValue
                                        .Where(s => s.Contains("|"))
                                        .Select(s => new searchParking { name = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[1], id = s.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries)[0] })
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

                XmlSerializer serializer = new XmlSerializer(typeof(ListingAlertSearchParameters));
                using (var sww = new StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(sww, new XmlWriterSettings() { OmitXmlDeclaration = true }))
                    {
                        serializer.Serialize(writer, result);                        
                        return sww.ToString();
                    }
                }

            } catch(Exception ex)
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
                XmlSerializer serializer = new XmlSerializer(typeof(ListingAlertSearchParameters));
                

                using (StringReader sr = new StringReader(XMLFilters))
                {
                    ListingAlertSearchParameters searchFilters = (ListingAlertSearchParameters)serializer.Deserialize(sr);
                  
                    if (searchFilters.locations != null && searchFilters.locations.Length > 0 )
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
                        tempJson.Add("baths", String.Format("{0}|{1}" , searchFilters.bathrooms.value, searchFilters.bathrooms.name));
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

            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(ex));

            }
            return JsonConvert.SerializeObject(tempJson, Newtonsoft.Json.Formatting.None);


        }

    }
    
}
