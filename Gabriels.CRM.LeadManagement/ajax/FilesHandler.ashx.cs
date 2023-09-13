using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.BusinessLayer.Files;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeadManagement.ajax
{
	public class FilesHandler : AjaxHandler
	{
		private const string GetFiles = "GetFiles";
		private const string GetFileTags = "GetFileTags";
		private const string CreateFile = "CreateFile";
		private const string UpdateFile = "UpdateFile";
		private const string DeleteFile = "DeleteFile";
		private const string GetProtectedFiles = "GetProtectedFiles";
		private const string UpdateProtectedFile = "UpdateProtectedFile";
		private const string DeleteProtectedFile = "DeleteProtectedFile";
		private const string GetFileShareOption = "GetFileShareOption";
		private const string SetFileShareOption = "SetFileShareOption";

		public IFilesBL FilesBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			switch (action)
			{
				case GetFiles:
				{
					//null - all tags
					//"" - "default" no-tag tag for "unmarked" file
					var tag = ActionParameters.GetString("Tag");
					var fileTag = tag == null || tag == "all" ? null : tag;
					var fileTypes = new List<int>();
					// handle single int value
					if (ActionParameters.GetInt("IdFileType") > 0)
					{
						fileTypes.Add(ActionParameters.GetInt("IdFileType"));
					}
					else
					{
						fileTypes = (List<int>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("IdFileType", "[]"), typeof(List<int>));
					}

					var idParentFile = ActionParameters.GetIntOrNull("IdParentFile");
					var checkForSubfolders = ActionParameters.GetBoolOrNull("CheckForSubfolders") ?? false;					
					var idListing = ActionParameters.GetString("IdListing");
					var searchTerm = ActionParameters.GetString("SearchTerm");

					var files = (await FilesBL.GetFilesAsync(fileTypes, fileTag, idParentFile, idListing,
						checkForSubfolders, searchTerm)).ToList();

					if (ShouldMockData && checkForSubfolders)
					{
						var tempFolders = files.Where(f =>
							f.Type == Gabriels.CRM.BusinessLayer.Entities.Enums.FileType.Folder);
						foreach (var folder in tempFolders)
						{
							var temp = files.Where(f => f.IdParentFile == folder.IdFile && f.Type == Gabriels.CRM
								.BusinessLayer.Entities.Enums.FileType.Folder);
							if (temp.Any())
							{
								folder.HasSubfolders = true;
							}
						}
					}

					var tags = await FilesBL.GetFileTagsAsync(fileTypes);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							files,
							tags,
							root = ConfigurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableSignUp, currentUser.Configuration) ? "My Documents" : currentUser.Website.WebsiteDisplayName + " Documents"
						}
					};
				}
				case GetFileTags:
				{
					var fileTypes = new List<int>();
					// handle single int value
					if (ActionParameters.GetInt("IdFileType") > 0)
					{
						fileTypes.Add(ActionParameters.GetInt("IdFileType"));
					}
					else
					{
						fileTypes = (List<int>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("IdFileType", "[]"), typeof(List<int>));
					}

					var tags = await FilesBL.GetFileTagsAsync(fileTypes);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							tags
						}
					};
				}
				case CreateFile:
				{
					var createdFile = await FilesBL.CreateFileAsync(
						ActionParameters.GetInt("IdFileType"),
						ActionParameters.GetInt("IdParentFile"),
						ActionParameters.GetString("FileName"),
						ActionParameters.Exists("Url") ? ActionParameters.GetString("Url") : string.Empty,
						ActionParameters.GetString("Tag", string.Empty),
						ActionParameters.GetString("IdListing"));

					return new ProcessActionResult
					{
						Status = createdFile.IdFile > -1,
						Message = createdFile.IdFile > -1 ? "Document has been created" : "Error creating document",
						Data = new {createdFile.IdFile}
					};
				}
				case UpdateFile:
				{
					var status = await FilesBL.UpdateFileAsync(
						ActionParameters.GetInt("IdFile"),
						ActionParameters.GetInt("IdParentFile"),
						ActionParameters.GetString("IdAgent"),
						ActionParameters.GetString("FileName"),
						ActionParameters.GetString("Tag"),
						ActionParameters.GetString("IdListing"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Updating document"
					};
				}
				case DeleteFile:
				{
					var status = await FilesBL.DeleteFileAsync(ActionParameters.GetInt("IdFile"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Document has been deleted" : "Error deleting document"
					};
				}
				case GetProtectedFiles:
				{
					var result = await FilesBL.GetProtectedFilesAsync(
						ActionParameters.GetInt("IdFileType"),
						ActionParameters.GetString("IdSource"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new {files = result}
					};
				}
				case UpdateProtectedFile:
				{
					var status = await FilesBL.UpdateProtectedFileAsync(
						ActionParameters.GetInt("IdFile"),
						ActionParameters.GetInt("IdDocumentType"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Updating document"
					};
				}
				case DeleteProtectedFile:
				{
					var status = await FilesBL.DeleteProtectedFileAsync(ActionParameters.GetInt("IdFile"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Deleting document"
					};
				}
				case GetFileShareOption:
				{
					var idFile = ActionParameters.GetIntOrNull("idFile");
					if (idFile == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idFile' parameter."
						};
					}

					var shareOption = await FilesBL.GetFileShareOptionAsync(currentUser.IdAppUser, idFile.Value);

					var sharingRules = await FilesBL.GetFileSharingRulesAsync(idFile.Value);
					if (sharingRules.Count() > 0)
					{
						shareOption.Type = ShareType.ByRules;
					}

					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new { shareOption, sharingRules }
					};
				}
				case SetFileShareOption:
				{
					var idFile = ActionParameters.GetIntOrNull("idFile");
					if (idFile == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idFile' parameter."
						};
					}

					var isShared = ActionParameters.GetIntOrNull("isShared");
					/* isShared should have one of these values:
						*		0 - for public,
						*		1 - for private,
						*		2 - for custom shared with agents,
						*		3 - for custom shared by rules
						*/
					if (isShared == null || !Enum.IsDefined(typeof(ShareType), isShared))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'isShared' parameter."
						};
					}
					var shareType = (ShareType)isShared;

					var idAppUsers = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("sharedIdAppUsers"));
					if (idAppUsers == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'sharedIdAppUsers' parameter."
						};
					}

					List<SharingRule> sharingRules = new List<SharingRule>();
					if (shareType == ShareType.ByRules)
					{
						var rulesPresent = ActionParameters.Exists("sharingRules");
						var rules = (ArrayList)(rulesPresent ? ActionParameters.GetObject("sharingRules") : null);

						if (rules != null)
						{
							foreach (Dictionary<string, object> rule in rules)
							{
								var tsr = new SharingRule();

								int.TryParse(Convert.ToString(rule["Id"]), out int t);
								tsr.Id = t;

								int.TryParse(Convert.ToString(rule["IdRegion"]), out t);
								tsr.IdRegion = t;
								tsr.RegionName = Convert.ToString(rule["RegionName"]);

								int.TryParse(Convert.ToString(rule["IdAccount"]), out t);
								tsr.IdAccount = t;
								tsr.AccountName = Convert.ToString(rule["AccountName"]);

								int.TryParse(Convert.ToString(rule["IdRole"]), out t);
								tsr.IdRole = t;
								tsr.RoleName = Convert.ToString(rule["RoleName"]);

								sharingRules.Add(tsr);
							}
						}
					}

					var result = await FilesBL.SaveFileShareOptionAsync(idFile.Value,
						isShared.Equals(0), idAppUsers, sharingRules);

					return new ProcessActionResult
					{
						Status = result > 0,
						Message = "Success"
					};
				}
				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
