using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.InternalClasses
{
	public static class ContactController
	{
		#region GetQuickSearchResult

		public static List<QuickSearchResult> GetQuickSearchResult(string AuthenticationToken, string Term)
		{
			var quickSearchResults = new List<QuickSearchResult>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@Term", Term)
			};

			try
			{
				var quicksearch = DbHelperSQL.RunProcedure("usp_CRM_GetQuickSearchResult", parameters, "QuickSearchResult");

				if (quicksearch != null && quicksearch.Tables.Count > 0)
				{
					quickSearchResults.AddRange(from DataRow record in quicksearch.Tables[0].Rows select new QuickSearchResult(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("CRM QuickSearch Result error", ex));
			}

			return quickSearchResults;
		}

		#endregion


		#region GetContactContext

		public static Dictionary<string, object> GetContactContext(string IdAgent, int IdAccount, int IdAccountGroup,
			string IdContact)
		{
			var contactContext = new Dictionary<string, object>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", string.IsNullOrEmpty(IdAgent) ? null : IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdContacts", IdContact)
			};

			try
			{
				var userContact = DbHelperSQL.RunProcedure("usp_CRM_GetContactsWithFilter", parameters, "Contact");
				if (userContact != null && userContact.Tables.Count > 0)
				{
					contactContext =
						userContact.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>()
							.ToDictionary(Column => Column.ColumnName, Column => userContact.Tables[0].Rows[0][Column.ColumnName]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM Retrieving contact context for {0} Error ", IdContact), ex));
			}

			return contactContext;
		}

		#endregion

		#region GetContacts

		public static FilteredTableSearchResult GetContacts(bool EnableAgentContactGroup, string IdAgent, int IdAccount,
			int IdAccountGroup, string IdContacts = null, int? IdContactGroup = null, string Tag = null, int RecordsFrom = 0, int? RecordsTo = null,
			string SearchTerm = null, string OrderBy = "name", bool OrderAscending = true)
		{
			// init return values
			var contacts = new List<BaseContact>();
			var totalResults = 0;

			// init query parameters
			IDataParameter[] parameters =
			{
				new SqlParameter("@EnableAgentContactGroup", EnableAgentContactGroup ? "Y" : "N"),
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdContacts", IdContacts),
				new SqlParameter("@IdContactGroup", IdContactGroup.HasValue ? (object) IdContactGroup.Value : null),
				new SqlParameter("@Tag", string.IsNullOrEmpty(Tag) ? null : Tag),
				new SqlParameter("@RecordsFrom", RecordsFrom + 1),
				new SqlParameter("@RecordsTo", RecordsTo.HasValue ? (object) RecordsTo.Value : null),
				new SqlParameter("@SearchTerm", string.IsNullOrEmpty(SearchTerm) ? null : SearchTerm),
				new SqlParameter("@OrderBy", string.IsNullOrEmpty(OrderBy) ? null : OrderBy),
				new SqlParameter("@OrderAscending", OrderAscending)
			};

			try
			{
				var userContacts = DbHelperSQL.RunProcedure("usp_CRM_GetContactsWithFilter", parameters, "Contacts");

				// if any data
				if (userContacts != null)
				{
					// read contacts
					contacts.AddRange(userContacts.Tables[0].AsEnumerable().Select(Record => new BaseContact(Record)));
					// read total results
					totalResults = (int)userContacts.Tables[0].Rows[0]["TotalResults"];
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("CRM Agent Retrieving contacts for {0} Error ",
							string.IsNullOrEmpty(IdAgent) ? IdAccount.ToString() : IdAgent), ex));

			}

			// return result set
			return new FilteredTableSearchResult { Data = contacts, TotalResults = totalResults };
		}

		#endregion

		#region GetContact

		public static Contact GetContact(int IdContact, string AuthenticationToken, string AllowAgentAccessBrokerContacts = "N")
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContact", IdContact),
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@AllowAgentAccessBrokerContacts", AllowAgentAccessBrokerContacts)
			};

			try
			{
				var contacts = DbHelperSQL.RunProcedure("usp_CRM_GetContactById", parameters, "Contact");
				if (contacts.Tables.Count > 0)
				{
					var rows = contacts.Tables[0].Rows;

					// the id is unique identifier we should have one contact
					if (rows.Count > 0)
					{
						var record = rows[0];
						return new Contact(record);
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("CRM GetContact {0}", IdContact), ex));
			}

			return null;
		}

		#endregion

		#region GetChildContacts

		public static List<Contact> GetChildContacts(int IdContact)
		{
			var childContacts = new List<Contact>();
			if (IdContact <= 0)
				return childContacts;

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdParentContact", IdContact)
			};

			try
			{
				var contacts = DbHelperSQL.RunProcedure("usp_CRM_GetContactByParentContactId", parameters, "ChildContacts");
				if (contacts != null)
				{
					childContacts.AddRange(from DataRow record in contacts.Tables[0].Rows select new Contact(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("LeadConteroller GetChildContacts  IdContact={0}", IdContact), ex));
			}

			return childContacts;
		}

		#endregion



		#region GetPredefinedTagValues

		public static List<string> GetPredefinedTagValues(int IdAccount, int IdAccountGroup)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup)
			};

			try
			{
				var tags = DbHelperSQL.RunProcedure("usp_CRM_GetPredefinedTags", parameters, "Tags");
				if (tags.Tables.Count > 0)
				{
					var rows = tags.Tables[0].Rows;

					// the id is unique identifier we should have one contact
					if (rows.Count > 0)
					{
						var record = rows[0];

						return
							Convert.ToString(Convert.ToString(record["PredefinedTags"]))
								.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
								.ToList();
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("CRM GetPredefinedTagValues {0}", IdAccount), ex));
			}

			return new List<string>();
		}

		#endregion

		#region GetShowingAgents

		public static List<Contact> GetShowingAgents(int IdAccount, int IdAccountGroup)
		{
			var contacts = new List<Contact>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),

			};

			try
			{
				var agentContacts = DbHelperSQL.RunProcedure("usp_Listing_GetShowingAgents", parameters, "Contacts");
				if (agentContacts != null)
				{
					contacts.AddRange(from DataRow record in agentContacts.Tables[0].Rows select new Contact(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("CRM GetShowingAgents for {0} Error ", IdAccount), ex));

			}

			return contacts;
		}

		#endregion


		#region GetContactGroups

		public static List<ContactGroup> GetContactGroups(UserType UserType, string IdUser, int IdAccount, int IdAccountGroup)
		{
			var contactGroups = new List<ContactGroup>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", (UserType == UserType.Agent) ? IdUser : null),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var groups = DbHelperSQL.RunProcedure("usp_CRM_GetContactGroup", parameters, "ContactGroups");
				if (groups != null)
				{
					contactGroups.AddRange(from DataRow record in groups.Tables[0].Rows select new ContactGroup(record));

					// order first 10 by id 
					// order the rest alphabetically
					var systemGroups =
						contactGroups.Where(Group => Group.IdContactGroup <= 10).OrderBy(Group => Group.IdContactGroup).ToList();
					var customGroups =
						contactGroups.Where(Group => Group.IdContactGroup > 10).OrderBy(Group => Group.IdContactGroup).ToList();

					for (var ind = 0; ind < systemGroups.Count; ind++)
					{
						customGroups.Insert(ind, systemGroups[ind]);
					}
					return customGroups;
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("usp_CRM_GetContactGroup for {0}", UserType == UserType.Agent ? IdUser : IdAccount.ToString()), ex));

			}

			return contactGroups;
		}

		#endregion

		#region GetContactTagsCount

		public static List<KeyValuePair<string, int>> GetContactTagsCount(int IdAccount, int IdAccountGroup, string IdAgent = null)
		{
			var result = new List<KeyValuePair<string, int>>();

			IDataParameter[] parameters =
			{
				// TODO: review if this parameter is needed
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount)
			};

			try
			{
				var tagCount = DbHelperSQL.RunProcedure("usp_Report_GetContactTagCount", parameters, "TagCount");
				if (tagCount != null)
				{
					result.AddRange(from DataRow record in tagCount.Tables[0].Rows
									select (new KeyValuePair<string, int>(Convert.ToString(record["Tag"]), Convert.ToInt32(record["Contacts"]))));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						string.Format("ContactController GetContactTagsCount  Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount,
							IdAccountGroup), ex));
			}

			return result;
		}

		#endregion

		#region GetContactTags

		public static List<KeyValuePair<string, int>> GetContactTags(int IdAccount, int IdAccountGroup, string IdAgent = null)
		{
			// init results
			var result = new List<KeyValuePair<string, int>>();

			// init query parameters
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAgent", IdAgent)
			};

			try
			{
				var tags = DbHelperSQL.RunProcedure("usp_CRM_GetContactTags", parameters, "Tags");

				// if any data
				if (tags != null)
				{
					result.AddRange(tags.Tables[0].AsEnumerable().Select(Record => new KeyValuePair<string, int>(Convert.ToString(Record["Tag"]), Convert.ToInt32(Record["Count"]))));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("ContactController GetContacTags  Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
			}

			// return results
			return result;
		}

		#endregion


		#region AddContactGroup

		public static int AddContactGroup(int IdAccount, int IdAccountGroup, string Name, string Description, string IsShared,
			string IdAgent = null)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@Name", Name),
				new SqlParameter("@IsShared", IsShared),
				new SqlParameter("@Description", Description)
			};

			try
			{

				var ds = DbHelperSQL.RunProcedure("usp_CRM_CreateContactGroup", parameters, "group");
				return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContactGroup"]);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("AddContactGroup IdAccount {0}", IdAccount), ex));
			}

			return -1;
		}

		#endregion

		#region AddContact

		public static KeyValuePair<int, string> AddContact(int IdContactGroup, int IdAccount, int IdAccountGroup, string Name, string Email,
			string Phone, string ExtraInfo, string Tag = null, int IdParentContact = 0, string IdAgent = null, int? LeadType = null,
			int? LeadStatus = null, string LeadFlag = null, bool AutoConvertToLead = false, string ContactFlag = null)
		{

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContactGroup", IdContactGroup),
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@Email", Email),
				new SqlParameter("@Phone", Phone),
				new SqlParameter("@Name", Name),
				new SqlParameter("@IdParentContact", IdParentContact),
				new SqlParameter("@ExtraInfo", string.IsNullOrEmpty(ExtraInfo) ? "{}" : ExtraInfo),
				new SqlParameter("@Tag", Tag),
				new SqlParameter("@IdLeadType", LeadType),
				new SqlParameter("@IdLeadStatus", LeadStatus),
				new SqlParameter("@LeadFlag", LeadFlag),
				new SqlParameter("@AutoConvertToLead", AutoConvertToLead ? "Y" : "N"),
				new SqlParameter("@ContactFlag", ContactFlag)
			};

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_CRM_CreateContact", parameters, "Contact");
				var id = AutoConvertToLead
					? Convert.ToInt32(ds.Tables[0].Rows[0]["IdLead"])
					: Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"]);
				return new KeyValuePair<int, string>(id, ds.Tables[0].Rows[0]["ErrorMessage"].ToString());
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("AddContact IdAccount {0}", IdAccount), ex));
			}

			return new KeyValuePair<int, string>(-1, "Add Contact failed. Please retry.");
		}

		#endregion

		#region AddShowingAgent

		public static int AddShowingAgent(int IdAccount, int IdAccountGroup, string Name, string Email, string Phone, string ExtraInfo)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@Email", Email),
				new SqlParameter("@Phone", Phone),
				new SqlParameter("@Name", Name),
				new SqlParameter("@ExtraInfo", string.IsNullOrEmpty(ExtraInfo) ? "{}" : ExtraInfo)
			};

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_Listing_CreateShowingAgent", parameters, "IdContact");
				return Convert.ToInt32(ds.Tables[0].Rows[0]["IdContact"]);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("Add Showing Agent IdAccount {0}-{1}", IdAccount, IdAccountGroup), ex));
			}

			return -1;
		}

		#endregion


		#region UpdateContact

		public static bool UpdateContact(string AuthenticationToken, int IdContact, int IdContactGroup, string Name, string Email, string Phone,
			string ExtraInfo, string IdAgent, int? IdEmailPreference = null, string Tag = null, string Active = null, string ContactFlag = null)
		{
			if (!string.IsNullOrEmpty(Tag))
			{
				var tags = Tag.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(T => T.Trim()).ToArray();
				Tag = string.Join(",", tags);
			}

			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@IdContactGroup", IdContactGroup),
				new SqlParameter("@IdContact", IdContact),
				new SqlParameter("@Name", Name),
				new SqlParameter("@Email", Email),
				new SqlParameter("@Phone", Phone),
				new SqlParameter("@ExtraInfo", ExtraInfo),
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@Tag", Tag),
				new SqlParameter("@IdEmailPreference", IdEmailPreference),
				new SqlParameter("@ACTIVE", string.IsNullOrEmpty(Active) ? null : Convert.ToBoolean(Active) ? "Y" : "N"),
				new SqlParameter("@ContactFlag", ContactFlag)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateContact", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("UpdateContact IdContact {0}", IdContact), ex));
			}

			return false;
		}

		#endregion

		#region MoveContactGroup

		public static bool MoveContactGroup(string IdContacts, string IdContactGroup)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContactGroup", IdContactGroup),
				new SqlParameter("@IdContacts", IdContacts)

			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_MoveContactGroup", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("UpdateContact IdContac {0} Move to Group {1} ", IdContacts, IdContactGroup), ex));
			}

			return false;
		}

		#endregion


		#region DeleteContact

		public static bool DeleteContact(int IdContact)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContact", IdContact)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteContact", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("DeleteContact IdContact {0}", IdContact), ex));
			}

			return false;
		}

		#endregion

		#region DeleteContactGroup

		public static bool DeleteContactGroup(int IdContactGroup, int IdAccount, int IdAccountGroup, string IdAgent)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdContactGroup", IdContactGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAgent", IdAgent)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteContactGroup", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					string.Format("DeleteContactGroup IdContactGroup {0}", IdContactGroup), ex));
			}

			return false;
		}

		#endregion


		#region ConvertToLead

		public static KeyValuePair<int, string> ConvertContactToLead(string AuthenticationToken, int IdContact)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@IdContact", IdContact)
			};

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_CRM_ConvertContactToLead", parameters, "Lead");
				var idlead = Convert.ToInt32(ds.Tables[0].Rows[0]["IdLead"]);
				return new KeyValuePair<int, string>(idlead,
					idlead > -1 ? "" : Convert.ToString(ds.Tables[0].Rows[0]["ErrorMessage"]));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("ConvertContactToLead AuthenticationToken {0}", AuthenticationToken), ex));
			}

			return new KeyValuePair<int, string>(-1, "DB Error");
		}

		#endregion


		#region TagContacts

		internal static bool TagContacts(string AuthenticationToken, string IdContacts, string Tag)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", AuthenticationToken),
				new SqlParameter("@IdContacts", IdContacts),
				new SqlParameter("@Tag", Tag)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_BatchUpdateContactTag", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(string.Format("TagContacts IdContactws [{0}] - tag {1}", IdContacts, Tag), ex));
			}

			return false;
		}

		#endregion

		#region RemoveContactsTag

		internal static bool RemoveContactsTag(string IdAgent, int IdAccount, int IdAccountGroup, string Tag)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", IdAgent),
				new SqlParameter("@IdAccountGroup", IdAccountGroup),
				new SqlParameter("@IdAccount", IdAccount),
				new SqlParameter("@Tag", Tag)
			};

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_Remove_ContactTag", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					string.Format("RemoveContactsTag agent [{0}] - tag {1}", IdAgent, Tag), ex));
			}

			return false;
		}

		#endregion
	}
}