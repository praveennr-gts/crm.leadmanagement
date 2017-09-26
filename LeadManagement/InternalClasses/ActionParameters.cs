using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;

namespace Gabriels.CRM.LeadManagement
{
    public class ActionParams 
    {
        #region Fields and Prop
        Dictionary<string, object> parameters = new Dictionary<string, object>();
        #endregion
        
        public ActionParams(NameValueCollection NameValueCol)
        {
            try
            {
                var items = NameValueCol.AllKeys.SelectMany(NameValueCol.GetValues, (k, v) => new { key = k, value = v });
                foreach (var item in items)
                {
                    parameters.Add(item.key.ToLower(), item.value);
                }
            }catch(Exception ex)
            {
                //do nothing
            }
            
        }
        public ActionParams()
        {
        }

        public void Add(string Key, object Value )
        {
            parameters.Add(Key.ToLower(), Value);

        }
        public int GetInt(string Key)
        {
            try
            {
                return Convert.ToInt32(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public long GetInt64(string Key)
        {
            try
            {
                return Convert.ToInt64(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public object GetJSONParsed(string Key, Type DeserializationType)
        {
            try
            {
                string jsonString = GetString(Key);
                return
                    LeadManagementHelper.Deserialize(jsonString, DeserializationType);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int? GetIntOrNull(string Key)
        {
            try
            {
	            var value = (string)parameters[Key.ToLower()];
	            if (string.IsNullOrEmpty(value))
		            return null;

                return Convert.ToInt32(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public string GetString(string Key, string DefaultValue = null)
        {
            try
            {
                return Convert.ToString(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return DefaultValue;
            }
        }
        public bool GetBool(string Key)
        {
            //do not return default value rather check if parameter exists!!! IMPORTANT
            return Convert.ToBoolean(parameters[Key.ToLower()]);
        }
        public bool? GetBoolorNull(string Key)
        {
            try
            {
                return Convert.ToBoolean(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public string[] GetAllKeys ()
        {
            return parameters.Keys.ToArray();
        }

        public bool Exists(string Key)
        {
            return parameters.ContainsKey(Key.ToLower());
        }
        public void Deserialize(string Request)
        {
            Dictionary<string, object> temp = (Dictionary<string, object>)LeadManagementHelper.Deserialize(Request, typeof(Dictionary<string, object>));
            
            foreach (string key in temp.Keys)
            {
                //duplicate keys will not be added
                if(!parameters.ContainsKey(key))
                    parameters.Add(key.ToLower(), temp[key]);
            }
        }
        public object GetObject (string Key)
        {
            return parameters[Key.ToLower()];
        }
        public object GetObjectOrNull(string Key)
        {
            if (parameters.ContainsKey(Key.ToLower()) && GetString(Key) == "")
                return null;
            return parameters[Key.ToLower()];
        }

        public decimal GetDecimal(string Key)
        {
            try
            {
                return Convert.ToDecimal(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public decimal? GetDecimalOrNull(string Key)
        {
            try
            {
                return Convert.ToDecimal(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public double GetDouble(string Key)
        {
            try
            {
                return Convert.ToDouble(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public double? GetDoubleOrNull(string Key)
        {
            try
            {
                return Convert.ToDouble(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public DateTime? GetDateTimeOrNull(string Key)
        {
            try
            {
                DateTime temp;
                bool success = DateTime.TryParse(Convert.ToString(parameters[Key.ToLower()]), out temp);
                return success ? temp : (DateTime?)null; ;
            }
            catch (Exception ex)
            {
                return (DateTime?) null;
            }
        }
        public string GetShortDateStringOrNull(string Key)
        {
            try
            {
                DateTime temp;
                bool success = DateTime.TryParse(Convert.ToString(parameters[Key.ToLower()]), out temp);
                return success ? temp.ToShortDateString()  : null; 
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
