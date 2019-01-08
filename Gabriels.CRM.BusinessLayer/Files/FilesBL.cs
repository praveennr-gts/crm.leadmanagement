using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Files;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Files;

namespace Gabriels.CRM.BusinessLayer.Files
{
	public class FilesBL : BaseBL, IFilesBL
	{
		private readonly IFilesDAL __filesDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public FilesBL(IFilesDAL filesDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			__filesDAL = filesDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}
		public async Task<IEnumerable<UploadedFile>> GetFilesAsync(int idFileType, string tag)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var uploadedFilesInfo = await __filesDAL.GetFilesAsync(user.CurrentContext.IdAppUserContext, idFileType, tag);

			var uploadedFiles = Mapper.Map<IEnumerable<UploadedFile>>(uploadedFilesInfo).ToList();

			foreach (var file in uploadedFiles)
			{
				if (string.IsNullOrEmpty(file.Url))
				{
					file.Type = "folder";
				}
				else
				{
					string ext = file.FileName.Substring(file.FileName.LastIndexOf('.') + 1);
					switch (ext)
					{
						case "gif":
						case "jpg":
						case "jpeg":
						case "png":
						case "bmp":
							{
								file.Type = "image";
								break;
							}
						default:
							{
								file.Type = "document";
								break;
							}
					}
				}

				file.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(file.DateCreated, user.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? string.Empty;
			}

			if (!string.IsNullOrEmpty(tag) && tag.ToLower() == "template_studio")
			{
				var logo = new UploadedFile
				{
					IdFile = 0,
					IdAgent = "",
					FileName = "Company Logo - Bright",
					Url = user.HeaderLogo,
					Type = "image",
					AllowDelete = false,
					Tag = "template_studio"
				};
				uploadedFiles.Add(logo);

				logo.FileName = "Company Logo - Dark";
				logo.Url = logo.Url.Replace("/bright/", "/dark/");
				uploadedFiles.Add(logo);
			}

			return uploadedFiles;
		}

		public async Task<IEnumerable<string>> GetFileTagsAsync(int idFileType)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await __filesDAL.GetFileTagsAsync(user.CurrentContext.IdAppUserContext, idFileType);
		}
	}
}
