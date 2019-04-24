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
        public static string XcelerateConnectUrl{ get; set; }
        public static string AdminV4SSOUrl { get; set; }
        public static bool IsDebugEnabled { get; set; }
        public static OAuthSyncConfiguration GoogleSyncConfiguration { get; set; }
        public static OAuthSyncConfiguration Office365SyncConfiguration { get; set; }
		public static Dictionary<int, Dictionary<string, string>> CustomTemplateCollection { get; set; }
		public static Dictionary<int, Dictionary<string, string>> CustomViewsCollection { get; set; }
		public static Hashtable sharedCustomTemplates = new Hashtable ();

        //we can use DB to retrieve shared sites...
        static LeadManagementHelper() {
            sharedCustomTemplates.Add(288, new List<int> { 398, 561, 395 } );            
        }

        private static readonly object locker = new object();     

        public static string GetRefreshVersion(System.Web.Caching.Cache appCache)
        {
            var version = appCache["Version"] as string;
            if(String.IsNullOrEmpty (version))
            {
                lock (locker)
                {
                    version = appCache["Version"] as string;
                    if(version == null)
                    {
                        version = GetEnvironmentVariable("ApplicationResourceVersion");
                        appCache.Insert("Version", version, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
                    }
                }
            }
            return version;
        }
        //not used - just in case...
        public static void OnVersionRemove(string Key, object cacheItem, System.Web.Caching.CacheItemRemovedReason reason) {
            ExceptionLogger.LogException(new CRMException("Cached VERSION REMOVED " + reason.ToString()));
            if (Key == "Version")
            {
                //update or do something
            }
            
        }
        #region GetCustomTemplates

	    public static Dictionary<int, Dictionary<string, string>> GetCustomTemplates(string templatesPath, string[] subfolders = null)
	    {
		    var tempCollection = new Dictionary<int, Dictionary<string, string>>();

			// create the paths array as the current folder, plus any subfolders defined in the additional paths
		    var paths = new[] { "" }.Union(subfolders ?? new string[0]);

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
					    if (t.EndsWith("\\" + path) && path != "")
					    {
						    continue;
					    }

					    var files = Directory.GetFiles(t);
					    if (files.Length > 0)
					    {
						    foreach (var f in files)
						    {
							    var filenameparts = f.Split('\\');
							    var filename = filenameparts[filenameparts.Length - 1];
							    var idWebsite = Convert.ToInt32(filename.Split('.')[0]);
							    var dirnameparts = t.Split('\\');

							    var templatekey = (path == "")
								    ? dirnameparts[dirnameparts.Length - 1]
								    : string.Format("/{0}/{1}", path, dirnameparts[dirnameparts.Length - 1]);
							    templatekey = templatekey.Replace("//", "/");
							    var template = string.Format("/custom/{0}/{1}", templatekey, idWebsite).Replace("//", "/");

							    if (!tempCollection.ContainsKey(idWebsite))
							    {
								    tempCollection.Add(idWebsite, new Dictionary<string, string>());
							    }
							    tempCollection[idWebsite].Add(templatekey, template);


							    if (sharedCustomTemplates.Contains(idWebsite))
							    {
								    foreach (var sharedIdWebsite in (List<int>) sharedCustomTemplates[idWebsite])
								    {
									    if (!tempCollection.ContainsKey(sharedIdWebsite))
									    {
										    tempCollection.Add(sharedIdWebsite, new Dictionary<string, string>());
									    }
									    tempCollection[sharedIdWebsite].Add(templatekey, template);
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
		public static ProcessActionResult RegisterPushNotification(ApplicationUser User, ActionParams Parameters)
        {
            var result = new ProcessActionResult();
            if (String.IsNullOrEmpty(Parameters.GetString("platform")) || String.IsNullOrEmpty(Parameters.GetString("idregistration")))
                result = new ProcessActionResult() {Status = false, Message = "Invalid Parameters"};

            var parameters = new SqlParameter[]{
                new SqlParameter("@IdAccountGroup", User.IdAccountGroup),
                new SqlParameter("@IdAccount", User.IdAccount),
                new SqlParameter("@IdUser", User.IdUser),
                new SqlParameter("@Platform", Parameters.GetString("platform")),
                new SqlParameter("@IdRegistration", Parameters.GetString("idregistration"))
            };

            try
            {
                var rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Mobile_RegisterPushNotification", parameters, out rowsAffected);
                if(rowsAffected > 0)
                {
                    result = new ProcessActionResult() {Status = true};
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("RegisterPushNotification for {0} - {1}", User.IdUser, Parameters.GetString("idregistration")), ex));
                result = new ProcessActionResult() {Status = false, Message = "DBError"};
                
            }
            return result;   
        }

        public static ProcessActionResult UnRegisterPushNotification(ApplicationUser User, ActionParams Parameters)
        {
            var result = new ProcessActionResult();
            if (String.IsNullOrEmpty(Parameters.GetString("platform")) || String.IsNullOrEmpty(Parameters.GetString("idregistration")))
                result = new ProcessActionResult() { Status = false, Message = "Invalid Parameters" };

            var parameters = new SqlParameter[]{
                new SqlParameter("@Platform", Parameters.GetString("platform")),
                new SqlParameter("@IdRegistration", Parameters.GetString("idregistration"))
            };
            try
            {
                var rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Mobile_UnRegisterPushNotification", parameters, out rowsAffected);
                if (rowsAffected > 0)
                {
                    result = new ProcessActionResult() { Status = true };
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UnRegisterPushNotification for {0}", Parameters.GetString("idregistration")), ex));
                result = new ProcessActionResult() { Status = false, Message = "DBError" };

            }
            return result;
        }

        #endregion


        public static string GetEnvironmentVariable(string VariableName)
        {
            try
            {
                //TODO: refactor DB Permissions
                var reader = DbHelperSQL.ExecuteReader(String.Format("SELECT dbo.udf_CRM_GetEnvironmentVariable('{0}') AS Result",
                                                         VariableName));

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        return reader.GetString(0);
                    }
                }
                else
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("GetEnvironmentVariable [{0}]", VariableName)));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("GetEnvironmentVariable [{0}]", VariableName), ex));
            }
            
            return null;
        }

        public static List<KeyValuePair<int, string>> GetActiveAccountGroups(string HostName)
        {
            var result = new List<KeyValuePair<int, string>>();
            var parameters = new SqlParameter[]{
                new SqlParameter("@WebsiteUrl ", HostName)
            };

            var ds = DbHelperSQL.RunProcedure("usp_CRM_GetActiveAccountGroups", parameters, "Accounts");

            if (ds.Tables[0].Rows.Count > 0)
            {
                return (from DataRow row in ds.Tables[0].Rows select new KeyValuePair<int, string>(Int32.Parse(row["IdAccountGroup"].ToString()), row["Description"].ToString())).ToList();
            }
            return result;  
        }
        
        public static AgentInfo AgentLookupById(List<AgentInfo> AgentLookup, string IdAgent)
        {
             var agentInfo = AgentLookup.FindAll(A => A.AgentId == IdAgent).FirstOrDefault();
             return agentInfo ?? new AgentInfo();
        }
        public static AgentInfo AgentLookupByName(List<AgentInfo> AgentLookup, string AgentName)
        {
            var agentInfo = AgentLookup.FindAll(A => A.AgentName.ToLower() == AgentName.ToLower()).FirstOrDefault();
            return agentInfo ?? new AgentInfo();
        }

       public static string Serialize(Object Obj)
        {
            // Is this limited by size / buffer
            // limited by number of records
            // limited by number of records * fields
            var serializedObject = "";
            var serializer = new JavaScriptSerializer {MaxJsonLength = Int32.MaxValue};
            return serializer.Serialize(Obj);
        }
       public static object[] SerializeToArray<T>(IEnumerable<T> ObjectList)
        {
            //in order to optimize the serialization we can limit the property list to be serialized.
            //but we need to use reflection on the type to get the property and its value from an object
            try
            {
                var t = typeof(T);
                var prop = t.GetProperties().ToList();
                return ObjectList.Select(Obj => prop.Select(P => P.GetValue(Obj, null))).ToArray();

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("LeadManagementHelper Serialize<{0}>", typeof(T).Name), ex));
            }
            return null;
        }

        public static string[] SerializeToType<T>()
        {
            try
            {
                var t = typeof(T);
                return t.GetProperties().Select(P => P.Name).ToArray();
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("LeadManagementHelper SerializeToType<{0}>", typeof(T).Name), ex));
            }
            return null;
        }


        public static string ToXML<T>(T ObjectToSerialize)
        {
            var stringwriter = new System.IO.StringWriter();
            var t = typeof(T);
            var serializer = new XmlSerializer(t);
            serializer.Serialize(stringwriter, ObjectToSerialize);
            return stringwriter.ToString();
        }

        public static string Serialize<T>(T ObjectToSerialize)
        {
            var serializedObject = "";
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            try
            {
                var t = typeof(T);
                serializedObject = serializer.Serialize(ObjectToSerialize);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("LeadManagementHelper Serialize<{0}>", typeof(T).Name), ex));
            }
            return serializedObject;
        }

        public static string Serialize<T>(T ObjectToSerialize, IEnumerable<string> PropNames)
        {
            var serializedObject = "";
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            try
            {
                var t = typeof(T);
                var prop = t.GetProperties().ToList();
                if(PropNames!=null)
                {
                    prop = PropNames.Select(t.GetProperty).ToList();
                }
                
                
                serializedObject = serializer.Serialize(prop.ToDictionary(P => P.Name, P => P.GetValue(ObjectToSerialize, null)));

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("LeadManagementHelper Serialize<{0}> - Properties [{1}]", typeof(T).Name, Serialize(PropNames)), ex));
            }
            return serializedObject;
        }


        public static object Deserialize(string JsonString, Type ObjectType)
        {
            return new JavaScriptSerializer().Deserialize(JsonString, ObjectType);
        }

        public static string ToCsv<T>(string Separator, IEnumerable<T> Objectlist, List<string> PropNames )
        {
            var t = typeof(T);
            var header = String.Join(",", PropNames.ToArray());
            var prop = PropNames.Select(t.GetProperty).ToList();
            var csvdata = new StringBuilder();
            
            csvdata.AppendLine(header);
            
            foreach (var o in Objectlist)
            {
                csvdata.AppendLine(ToCsvProps(Separator, prop, o));
            }
               
            return csvdata.ToString();
        }

        private static string ToCsvProps(string Separator, IEnumerable<PropertyInfo> Props, object O)
        {
            var linie = new StringBuilder();

            foreach (var f in Props)
            {
                if (linie.Length > 0)
                    linie.Append(Separator);

                var x = f.GetValue(O, null);

                if (x != null && x.ToString() != "{}")
                    linie.Append(x.ToString());
            }

            return linie.ToString();
        }
        public static string CsvToJson(string Value, char Delimiter = ',')
        {
            // Get lines.
            if (Value == null) return null;
            var lines = Value.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length < 2) throw new InvalidDataException("Must have header line.");

            // Get headers.
            var headers = SplitWhilePreservingQuotedValues(lines.First(), Delimiter).ToArray();
            
            //BRIAN - question how to split quoted lines? what if we have there
            //something like Name - "Catherine The Greatest, Tzarica of Russia"
            // Build JSON array.

            var sb = new StringBuilder();
            sb.AppendLine("[");
            for (var i = 1; i < lines.Length; i++)
            {
                var fields = SplitWhilePreservingQuotedValues(lines[i], Delimiter).ToArray();
                if (fields.Length != headers.Length) throw new InvalidDataException("Field count must match header count.");
                var jsonElements = headers.Zip(fields, (Header, Field) => String.Format("{0}: {1}", Header, Field)).ToArray();
                var jsonObject = "{" + String.Format("{0}", String.Join(",", jsonElements)) + "}";
                if (i < lines.Length - 1)
                    jsonObject += ",";
                sb.AppendLine(jsonObject);
            }
            sb.AppendLine("]");
            return sb.ToString();
        }

        public  static IEnumerable<string> SplitWhilePreservingQuotedValues(string Value, char Delimiter)
        {
            var csvPreservingQuotedStrings = new Regex(String.Format("(\"[^\"]*\"|[^{0}])+", Delimiter));
            var values =
                csvPreservingQuotedStrings.Matches(Value)
                .Cast<Match>()
                .Select(M => M.Value.Trim())
                .Where(V => !String.IsNullOrWhiteSpace(V));
            return values;
        }

        public static DataTable ConvertToDataTable<T>(IList<T> Data)
        {
            var properties =
                TypeDescriptor.GetProperties(typeof(T));
            var table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (var item in Data)
            {
                var row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;

        }

    }
}