using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;

public partial class UserDefinedFunctions
{
    [Microsoft.SqlServer.Server.SqlFunction]
    public static SqlString udf_CRM_CLR_AddUpdatePropertyToJSON(string json, string property, string value)
    {
	    JToken token = null;
		int intVal = 0;
		bool boolVal = false;

		if (int.TryParse(value, out intVal))
		{
			token = JToken.FromObject(intVal);
		}
		else if( bool.TryParse(value, out boolVal))
		{
			token = JToken.FromObject(boolVal);
		}
		else if(!string.IsNullOrEmpty(value))
		{
			token = JToken.FromObject(value);
		}

		var jObject = JObject.Parse(json);

		if (token != null)
		{
			jObject[property] = token;
		}

		return new SqlString(jObject.ToString());
    }
}
