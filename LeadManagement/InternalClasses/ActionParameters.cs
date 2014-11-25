using System;
using System.Collections.Generic;

namespace Gabriels.CRM.LeadManagement
{
    public class ActionParams
    {
        #region Fields and Prop
        Dictionary<string, object> parameters = new Dictionary<string, object>();
        #endregion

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
        public object GetJSONParsed(string Key, Type Type)
        {
            try
            {
                string jsonString = GetString(Key);
                return
                    (Type)
                    LeadManagementHelper.Deserialize(jsonString, typeof(List<Type>));

            }
            catch (Exception ex)
            {
                return new List<Type>();
            }
        }
        public int? GetIntOrNull(string Key)
        {
            try
            {
                return Convert.ToInt32(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public string GetString(string Key)
        {
            try
            {
                return Convert.ToString(parameters[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return null;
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
        public bool Exists(string Key)
        {
            return parameters.ContainsKey(Key.ToLower());
        }
        public void Deserialize(string Request)
        {
            Dictionary<string, object> temp = (Dictionary<string, object>)LeadManagementHelper.Deserialize(Request, typeof(Dictionary<string, object>));
            
            foreach (string key in temp.Keys)
            {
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
    }
}
