using System;
using System.Collections.Generic;
using System.Linq;
using Castle.Core.Internal;

namespace Gabriels.CRM.LeadManagement
{
	public class ActionParams
	{
		Dictionary<string, object> _parameters = new Dictionary<string, object>();

		public string[] GetAllKeys()
		{
			return _parameters.Keys.ToArray();
		}

		public Dictionary<string, object> GetParameters()
		{
			return _parameters;
		}

		public bool Exists(string key)
		{
			return _parameters.ContainsKey(key.ToLower());
		}

		public void Deserialize(string request)
		{
			if (string.IsNullOrEmpty(request)) return;

			var temp = (Dictionary<string, object>)LeadManagementHelper.Deserialize(request, typeof(Dictionary<string, object>));

			foreach (string key in temp.Keys)
			{
				//duplicate keys will not be added
				if (!_parameters.ContainsKey(key))
					_parameters.Add(key.ToLower(), temp[key]);
			}
		}

		public void Add(string key, object value)
		{
			_parameters.Add(key.ToLower(), value);
		}

		public int GetInt(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? Convert.ToInt32(_parameters[key.ToLower()]) : 0;
		}

		public int? GetIntOrNull(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? Convert.ToInt32(_parameters[key.ToLower()]) : (int?)null;
		}

		public string GetString(string key, string defaultValue = null)
		{
			return Exists(key) ? Convert.ToString(_parameters[key.ToLower()]).Trim() : defaultValue;
		}

		public bool GetBool(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? Convert.ToBoolean(_parameters[key.ToLower()]) : false;
		}

		public bool? GetBoolOrNull(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? Convert.ToBoolean(_parameters[key.ToLower()]) : (bool?)null;
		}

		public object GetObject(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? _parameters[key.ToLower()] : null;
		}

		public decimal GetDecimal(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? Convert.ToDecimal(_parameters[key.ToLower()]) : 0;
		}

		public decimal? GetDecimalOrNull(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? Convert.ToDecimal(_parameters[key.ToLower()]) : (decimal?)null;
		}

		public double GetDouble(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? Convert.ToDouble(_parameters[key.ToLower()]) : 0;
		}

		public double? GetDoubleOrNull(string key)
		{
			return Exists(key) && !GetString(key).IsNullOrEmpty() ? Convert.ToDouble(_parameters[key.ToLower()]) : (double?)null;
		}

		public DateTime? GetDateTimeOrNull(string key)
		{
			if (!Exists(key)) return null;

			bool success = DateTime.TryParse(GetString(key), out var temp);
			return success ? temp : (DateTime?)null;

		}

		public object GetJSONParsed(string key, Type deserializationType)
		{
			if (!Exists(key)) return null;

			var jsonString = GetString(key);

			return LeadManagementHelper.Deserialize(jsonString, deserializationType);
		}
	}
}
