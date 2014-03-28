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
            parameters.Add(Key, Value);
        }
        public int GetInt(string Key)
        {
            try
            {
                return Convert.ToInt32(parameters[Key]);;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public string GetString(string Key)
        {
            try
            {
                return Convert.ToString(parameters[Key]);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public bool GetBool(string Key)
        {
            return Convert.ToBoolean(parameters[Key]);
        }
        public bool Exists(string Key)
        {
            return parameters.ContainsKey(Key);
        }

        public void Deserialize(string Request)
        {
            parameters = (Dictionary<string, object>)LeadManagementHelper.Deserialize(Request, typeof(Dictionary<string, object>));
        }
      

     
       

    }
}
