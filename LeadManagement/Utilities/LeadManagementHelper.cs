using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Gabriels.CRM.LeadCore.Utilities;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using System.Collections;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.LeadManagement
{
	public static class LeadManagementHelper
	{
		public static string FileServiceUrl { get; set; }
		public static string ChartingServiceUrl { get; set; }
		public static string EmailServiceUrl { get; set; }
		public static string XcelerateConnectUrl { get; set; }
		public static string AdminV4SSOUrl { get; set; }
		public static bool IsDebugEnabled { get; set; }
		public static OAuthSyncConfiguration GoogleSyncConfiguration { get; set; }
		public static OAuthSyncConfiguration Office365SyncConfiguration { get; set; }
		public static OAuthSyncConfiguration BuySideSSOConfiguration { get; set; }
		public static Dictionary<int, Dictionary<string, string>> CustomTemplateCollection { get; set; }
		public static Dictionary<int, Dictionary<string, string>> CustomViewsCollection { get; set; }
		public static Hashtable SharedCustomTemplates = new Hashtable();

		//we can use DB to retrieve shared sites...
		static LeadManagementHelper()
		{
			SharedCustomTemplates.Add(288, new List<int> {398, 561, 395});
		}

		private static readonly object Locker = new object();

		public static string GetRefreshVersion(System.Web.Caching.Cache appCache)
		{
			var version = appCache["Version"] as string;
			if (string.IsNullOrEmpty(version))
			{
				lock (Locker)
				{
					version = appCache["Version"] as string;
					if (version == null)
					{
						version = GetEnvironmentVariable("ApplicationResourceVersion");
						appCache.Insert("Version", version, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
					}
				}
			}

			return version;
		}

		//not used - just in case...
		public static void OnVersionRemove(string key, object cacheItem,
			System.Web.Caching.CacheItemRemovedReason reason)
		{
			ExceptionLogger.LogException(new CRMException("Cached VERSION REMOVED " + reason.ToString()));
			if (key == "Version")
			{
				//update or do something
			}

		}

		#region GetCustomTemplates

		public static Dictionary<int, Dictionary<string, string>> GetCustomTemplates(string templatesPath,
			string[] subfolders = null)
		{
			var tempCollection = new Dictionary<int, Dictionary<string, string>>();

			// create the paths array as the current folder, plus any subfolders defined in the additional paths
			var paths = new[] {string.Empty}.Union(subfolders ?? new string[0]);

			foreach (var path in paths)
			{
				var searchPath = templatesPath + "\\" + path;

				if (!Directory.Exists(searchPath))
					continue;

				var templates = Directory.GetDirectories(searchPath);
				if (templates.Length > 0)
				{
					foreach (var t in templates)
					{
						if (t.EndsWith("\\" + path) && path != string.Empty)
						{
							continue;
						}

						var files = Directory.GetFiles(t);
						if (files.Length > 0)
						{
							foreach (var f in files)
							{
								var fileNameParts = f.Split('\\');
								var fileName = fileNameParts[fileNameParts.Length - 1];
								var idWebsite = Convert.ToInt32(fileName.Split('.')[0]);
								var directorNameParts = t.Split('\\');

								var templateKey = (path == string.Empty)
									? directorNameParts[directorNameParts.Length - 1]
									: $"/{path}/{directorNameParts[directorNameParts.Length - 1]}";
								templateKey = templateKey.Replace("//", "/");
								var template = $"/custom/{templateKey}/{idWebsite}".Replace("//", "/");

								if (!tempCollection.ContainsKey(idWebsite))
								{
									tempCollection.Add(idWebsite, new Dictionary<string, string>());
								}

								tempCollection[idWebsite].Add(templateKey, template);


								if (SharedCustomTemplates.Contains(idWebsite))
								{
									foreach (var sharedIdWebsite in (List<int>) SharedCustomTemplates[idWebsite])
									{
										if (!tempCollection.ContainsKey(sharedIdWebsite))
										{
											tempCollection.Add(sharedIdWebsite, new Dictionary<string, string>());
										}

										tempCollection[sharedIdWebsite].Add(templateKey, template);
									}
								}
							}
						}
					}
				}
			}

			return tempCollection;
		}

		#endregion

		#region ValidateSignature - Not used 

		/*public static bool ValidateSignature(string Signature, int IdAccount, int IdAccountGroup, string IdAgent=null)
        {
           SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@Signature", Signature),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAgent", IdAgent)
                                            };
            try
            {
                // call procedure usp_Utility_ValidateCacheSignature
                DataSet ds = DbHelperSQL.RunProcedure("usp_Utility_ValidateCacheSignature", parameters, "Signature");

                if (ds.Tables[0].Rows.Count > 0)
                {
                    return 1 == Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]);
                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("ValidateSignature", ex));
            }
            return false;
        }*/

		#endregion

		#region PushNotification

		public static ProcessActionResult RegisterPushNotification(ApplicationUser user, ActionParams actionParameters)
		{
			var result = new ProcessActionResult();
			if (string.IsNullOrEmpty(actionParameters.GetString("platform")) ||
				string.IsNullOrEmpty(actionParameters.GetString("idregistration")))
				result = new ProcessActionResult() {Status = false, Message = "Invalid Parameters"};

			IDataParameter[] sqlParameters =
			{
				new SqlParameter("@IdAccountGroup", user.IdAccountGroup),
				new SqlParameter("@IdAccount", user.IdAccount),
				new SqlParameter("@IdUser", user.IdUser),
				new SqlParameter("@Platform", actionParameters.GetString("platform")),
				new SqlParameter("@IdRegistration", actionParameters.GetString("idregistration"))
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_Mobile_RegisterPushNotification", sqlParameters, out rowsAffected);
				if (rowsAffected > 0)
				{
					result = new ProcessActionResult() {Status = true};
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"RegisterPushNotification for {user.IdUser} - {actionParameters.GetString("idregistration")}",
					ex));
				result = new ProcessActionResult() {Status = false, Message = "DBError"};
			}

			return result;
		}

		public static ProcessActionResult UnRegisterPushNotification(ApplicationUser user, ActionParams actionParameters)
		{
			var result = new ProcessActionResult();
			if (string.IsNullOrEmpty(actionParameters.GetString("platform")) ||
				string.IsNullOrEmpty(actionParameters.GetString("idregistration")))
				result = new ProcessActionResult() {Status = false, Message = "Invalid actionParameters"};

			IDataParameter[] sqlParameters =
			{
				new SqlParameter("@Platform", actionParameters.GetString("platform")),
				new SqlParameter("@IdRegistration", actionParameters.GetString("idregistration"))
			};
			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_Mobile_UnRegisterPushNotification", sqlParameters, out rowsAffected);
				if (rowsAffected > 0)
				{
					result = new ProcessActionResult() {Status = true};
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"UnRegisterPushNotification for {actionParameters.GetString("idregistration")}", ex));
				result = new ProcessActionResult() {Status = false, Message = "DBError"};

			}

			return result;
		}

		#endregion


		public static string GetEnvironmentVariable(string variableName)
		{
			try
			{
				//TODO: refactor DB Permissions
				var reader = DbHelperSQL.ExecuteReader(
					$"SELECT dbo.udf_CRM_GetEnvironmentVariable('{variableName}') AS Result");

				if (reader.HasRows)
				{
					while (reader.Read())
					{
						return reader.GetString(0);
					}
				}
				else
				{
					ExceptionLogger.LogException(
						new CRMException($"GetEnvironmentVariable [{variableName}]"));
				}

				reader.Close();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException($"GetEnvironmentVariable [{variableName}]", ex));
			}

			return null;
		}

		public static List<KeyValuePair<int, string>> GetActiveAccountGroups(string hostName)
		{
			var result = new List<KeyValuePair<int, string>>();
			IDataParameter[] parameters =
			{
				new SqlParameter("@WebsiteUrl ", hostName)
			};

			var ds = DbHelperSQL.RunProcedure("usp_CRM_GetActiveAccountGroups", parameters, "Accounts");

			if (ds.Tables[0].Rows.Count > 0)
			{
				return (from DataRow row in ds.Tables[0].Rows
					select new KeyValuePair<int, string>(
						int.Parse(row["IdAccountGroup"].ToString()), row["Description"].ToString())).ToList();
			}

			return result;
		}

		public static Agent AgentLookupById(IEnumerable<Agent> agentLookup, string idAgent)
		{
			var agent = agentLookup.FirstOrDefault(a => a.IdAgent == idAgent);
			return agent ?? new Agent();
		}

		public static string Serialize(Object obj)
		{
			// Is this limited by size / buffer
			// limited by number of records
			// limited by number of records * fields
			var serializer = new JavaScriptSerializer {MaxJsonLength = int.MaxValue};
			return serializer.Serialize(obj);
		}

		public static object[] SerializeToArray<T>(IEnumerable<T> objectList)
		{
			//in order to optimize the serialization we can limit the property list to be serialized.
			//but we need to use reflection on the type to get the property and its value from an object
			try
			{
				var t = typeof(T);
				var prop = t.GetProperties().ToList();
				return objectList.Select(obj => prop.Select(P => P.GetValue(obj, null))).ToArray();

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException($"LeadManagementHelper Serialize<{typeof(T).Name}>", ex));
			}

			return null;
		}

		public static string[] SerializeToType<T>()
		{
			try
			{
				var t = typeof(T);
				return t.GetProperties().Select(propertyInfo => propertyInfo.Name).ToArray();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException($"LeadManagementHelper SerializeToType<{typeof(T).Name}>", ex));
			}

			return null;
		}


		public static string ToXml<T>(T objectToSerialize)
		{
			var stringWriter = new StringWriter();
			var t = typeof(T);
			var serializer = new XmlSerializer(t);
			serializer.Serialize(stringWriter, objectToSerialize);
			return stringWriter.ToString();
		}

		public static string Serialize<T>(T objectToSerialize)
		{
			var serializedObject = string.Empty;
			var serializer = new JavaScriptSerializer {MaxJsonLength = int.MaxValue};
			try
			{
				serializedObject = serializer.Serialize(objectToSerialize);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"LeadManagementHelper Serialize<{typeof(T).Name}>", ex));
			}

			return serializedObject;
		}

		public static string Serialize<T>(T objectToSerialize, IEnumerable<string> propNames)
		{
			var serializedObject = string.Empty;
			var serializer = new JavaScriptSerializer {MaxJsonLength = int.MaxValue};
			try
			{
				var t = typeof(T);
				var prop = t.GetProperties().ToList();
				if (propNames != null)
				{
					prop = propNames.Select(t.GetProperty).ToList();
				}

				serializedObject = serializer.Serialize(
					prop.ToDictionary(p => p.Name, p => p.GetValue(objectToSerialize, null)));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"LeadManagementHelper Serialize<{typeof(T).Name}> - Properties [{Serialize(propNames)}]", ex));
			}

			return serializedObject;
		}

		public static object Deserialize(string jsonString, Type objectType)
		{
			return new JavaScriptSerializer().Deserialize(jsonString, objectType);
		}

		public static string ToCsv<T>(string separator, IEnumerable<T> objectList, List<string> propNames)
		{
			var t = typeof(T);
			var header = string.Join(",", propNames.ToArray());
			var prop = propNames.Select(t.GetProperty).ToList();
			var csvData = new StringBuilder();

			csvData.AppendLine(header);

			foreach (var o in objectList)
			{
				csvData.AppendLine(ToCsvProps(separator, prop, o));
			}

			return csvData.ToString();
		}

		private static string ToCsvProps(string separator, IEnumerable<PropertyInfo> props, object o)
		{
			var line = new StringBuilder();

			foreach (var f in props)
			{
				if (line.Length > 0)
				{
					line.Append(separator);
				}

				var x = f.GetValue(o, null);

				if (x != null && x.ToString() != "{}")
				{
					line.Append(x);
				}
			}

			return line.ToString();
		}

		public static string CsvToJson(string value, char delimiter = ',')
		{
			// Get lines.
			if (value == null) return null;
			var lines = value.Split(new[] {Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries);
			if (lines.Length < 2)
			{
				throw new InvalidDataException("Must have header line.");
			}

			// Get headers.
			var headers = SplitWhilePreservingQuotedValues(lines.First(), delimiter).ToArray();

			//BRIAN - question how to split quoted lines? what if we have there
			//something like Name - "Catherine The Greatest, Tzarica of Russia"
			// Build JSON array.

			var sb = new StringBuilder();
			sb.AppendLine("[");
			for (var i = 1; i < lines.Length; i++)
			{
				var fields = SplitWhilePreservingQuotedValues(lines[i], delimiter).ToArray();
				if (fields.Length != headers.Length)
				{
					throw new InvalidDataException("Field count must match header count.");
				}
				var jsonElements = headers.Zip(fields, (header, field) => $"{header}: {field}").ToArray();
				var jsonObject = $"{{{string.Join(",", jsonElements)}}}";
				if (i < lines.Length - 1)
				{
					jsonObject += ",";
				}
				sb.AppendLine(jsonObject);
			}

			sb.AppendLine("]");
			return sb.ToString();
		}

		public static IEnumerable<string> SplitWhilePreservingQuotedValues(string value, char delimiter)
		{
			var csvPreservingQuotedStrings = new Regex($"(\"[^\"]*\"|[^{delimiter}])+");
			var values =csvPreservingQuotedStrings.Matches(value)
					.Cast<Match>().Select(match => match.Value.Trim())
					.Where(s => !string.IsNullOrWhiteSpace(s));
			return values;
		}

		public static DataTable ConvertToDataTable<T>(IList<T> data)
		{
			var properties =TypeDescriptor.GetProperties(typeof(T));
			var table = new DataTable();
			foreach (PropertyDescriptor prop in properties)
			{
				table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
			}
			foreach (var item in data)
			{
				var row = table.NewRow();
				foreach (PropertyDescriptor prop in properties)
				{
					row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
				}
				table.Rows.Add(row);
			}

			return table;
		}
	}
}