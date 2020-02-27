using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Gabriels.CRM.BusinessLayer.Contacts.SyncApi
{
	/// <summary>
	/// 
	/// </summary>
	[DataContract]
	public class ApiResponseForList : Dictionary<String, List<ApiResponse>>
	{

		/// <summary>
		/// Get the string presentation of the object
		/// </summary>
		/// <returns>String presentation of the object</returns>
		public override string ToString()
		{
			var sb = new StringBuilder();
			sb.Append("class ApiResponseForList {\n");
			sb.Append("}\n");
			return sb.ToString();
		}

		/// <summary>
		/// Get the JSON string presentation of the object
		/// </summary>
		/// <returns>JSON string presentation of the object</returns>
		public string ToJson()
		{
			return JsonConvert.SerializeObject(this, Formatting.Indented);
		}
	}
}