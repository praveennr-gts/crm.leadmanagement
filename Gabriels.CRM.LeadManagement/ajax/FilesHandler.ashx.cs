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
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}