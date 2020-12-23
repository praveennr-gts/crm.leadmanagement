using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Files;
using Gabriels.CRM.LeadManagement;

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

						var fileType = ActionParameters.GetInt("IdFileType");
						var idParentFile = ActionParameters.GetIntOrNull("IdParentFile");

						var idListing = ActionParameters.GetString("idlisting");

						var files = await FilesBL.GetFilesAsync(fileType, fileTag, idParentFile, idListing);
						var tags = await FilesBL.GetFileTagsAsync(fileType);

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								files,
								tags,
								root = currentUser.Website.WebsiteDisplayName + " Documents"
							}
						};


					}
				case GetFileTags:
					{
						var tags = await FilesBL.GetFileTagsAsync(ActionParameters.GetInt("IdFileType"));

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
							ActionParameters.GetString("Tag", string.Empty));

						return new ProcessActionResult
						{
							Status = createdFile.IdFile > -1,
							Message = createdFile.IdFile > -1 ? "Document has been created" : "Error creating document",
							Data = new { createdFile.IdFile }
						};
					}
				case UpdateFile:
					{
						var status = await FilesBL.UpdateFileAsync(
							ActionParameters.GetInt("IdFile"),
							ActionParameters.GetInt("IdParentFile"),
							ActionParameters.GetString("IdAgent"),
							ActionParameters.GetString("FileName"),
							ActionParameters.GetString("Tag"));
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
							Data = new { files = result }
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
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}