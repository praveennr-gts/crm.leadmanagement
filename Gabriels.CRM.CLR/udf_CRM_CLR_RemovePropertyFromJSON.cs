using System.Data.SqlTypes;
using Newtonsoft.Json.Linq;

public partial class UserDefinedFunctions
{
    [Microsoft.SqlServer.Server.SqlFunction]
    public static SqlString udf_CRM_CLR_RemovePropertyFromJSON(string json, string property)
    {
	    var jObject = JObject.Parse(json);
	    
	    jObject.Remove(property);

        return new SqlString (jObject.ToString());
    }
}
