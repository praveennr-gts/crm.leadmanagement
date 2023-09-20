using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Files;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayerContracts.Files;

namespace Gabriels.CRM.BusinessLayer.Files
{
	public class FilesBL : BaseBL, IFilesBL
	{
		private readonly IFilesDAL _filesDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public FilesBL(IFilesDAL filesDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_filesDAL = filesDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<IEnumerable<UploadedFile>> GetFilesAsync(IEnumerable<int> idFileTypes, string tag, int? idParentFile, string idListing = "", bool checkForSubfolders = false, string searchTerm = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var uploadedFilesInfo = await _filesDAL.GetFilesAsync(user.CurrentContext.IdAppUserContext,
				(idFileTypes ?? new List<int>())
					.ToList()
					.ConvertAll(item => new DataAccessLayer.Entities.Common.IntValueInfo { Value = item }), 
				tag,
				idParentFile,
				idListing,
				checkForSubfolders,
				searchTerm);

			var uploadedFiles = Mapper.Map<IEnumerable<UploadedFile>>(uploadedFilesInfo).ToList();

			foreach (var file in uploadedFiles)
			{
				if (string.IsNullOrEmpty(file.Url))
				{
					file.Type = FileType.Folder;
				}
				else
				{
					var ext = file.FileName.Substring(file.FileName.LastIndexOf('.') + 1).ToLowerInvariant();
					switch (ext)
					{
						case "gif":
						case "jpg":
						case "jpeg":
						case "png":
						case "bmp":
						{
							file.Type = FileType.Image;
							break;
						}
						default:
						{
							file.Type = FileType.Document;
							break;
						}
					}
				}

				file.DateCreated = (DateTime) _timeZoneBL.ConvertToLocalDateTime(file.DateCreated, user.UTCOffsetMinutes);
			}

			if (string.IsNullOrEmpty(tag) || tag.ToLower() != "template_studio" || !idFileTypes.Contains((int) FileType.Image))
			{
				return uploadedFiles;
			}
			
			var companyLogoBright = GetCompanyLogo("Company Logo - Bright", user.TemplateHeaderLogo);
			if (string.IsNullOrEmpty(searchTerm) || companyLogoBright.FileName.ToLower().Contains(searchTerm.ToLower()))
            {
				uploadedFiles.Add(companyLogoBright);
			}
			
			var companyLogoDark = GetCompanyLogo("Company Logo - Dark", user.TemplateHeaderLogoDark);
			if (string.IsNullOrEmpty(searchTerm) || companyLogoDark.FileName.ToLower().Contains(searchTerm.ToLower()))
			{
				uploadedFiles.Add(companyLogoDark);
			}

			return uploadedFiles;
		}

		public async Task<IEnumerable<string>> GetFileTagsAsync(IEnumerable<int> idFileTypes)
		{
			
			var user = _applicationUserProvider.GetApplicationUser();
			return await _filesDAL.GetFileTagsAsync(user.CurrentContext.IdAppUserContext, (idFileTypes ?? new List<int>()).ToList()
					.ConvertAll(item => new DataAccessLayer.Entities.Common.IntValueInfo { Value = item }));
		}

		public async Task<UploadedFile> CreateFileAsync(int idFileType, int idParentFile, string fileName, string url,
			string tag, string idListing = "")
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _filesDAL.CreateFileAsync(user.CurrentContext.IdAppUserContext, idFileType, idParentFile,
				fileName, url, tag, idListing);
			return Mapper.Map<UploadedFile>(result);
		}

		public async Task<bool> UpdateFileAsync(int idFile, int idParentFile, string idAgent, string fileName,
			string tag, string idListing = "")
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _filesDAL.UpdateFileAsync(user.CurrentContext.IdAppUserContext, idFile, idParentFile,
				idAgent, fileName, tag, idListing);
			return result > 0;
		}

		public async Task<bool> DeleteFileAsync(int idFile)
		{
			var result = await _filesDAL.DeleteFileAsync(idFile);
			return result > 0;
		}

		public async Task<IEnumerable<UploadedProtectedFile>> GetProtectedFilesAsync(int idFileType, string idSource)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var uploadedProptectedFilesInfo = await _filesDAL.GetProtectedFilesAsync(user.CurrentContext.IdAppUserContext, idFileType, idSource);
			var uploadedProptectedFiles = Mapper.Map<IEnumerable<UploadedProtectedFile>>(uploadedProptectedFilesInfo).ToList();

			uploadedProptectedFiles?.ForEach(uploadedProtectedFile =>
			{
				uploadedProtectedFile.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
								uploadedProtectedFile.DateCreated, user.UTCOffsetMinutes), DateTimeFormat) ?? string.Empty;
			});

			return uploadedProptectedFiles;
		}

		public async Task<bool> UpdateProtectedFileAsync(int idFile, int idDocumentType)
		{
			var result = await _filesDAL.UpdateProtectedFileAsync(idFile, idDocumentType);
			return result > 0;
		}

		public async Task<bool> DeleteProtectedFileAsync(int idFile)
		{
			var result = await _filesDAL.DeleteProtectedFileAsync(idFile);
			return result > 0;
		}

		public UploadedFile GetCompanyLogo(string fileName, string url)
		{
			return new UploadedFile
			{
				IdFile = 0,
				IdAgent = "",
				FileName = fileName,
				Url = url,
				Type = FileType.Image,
				IdFileType = (int)FileType.Image,
				AllowDelete = false,
				Tag = "template_studio"
			};
		}

		public async Task<ShareOption> GetFileShareOptionAsync(int idAppUser, int idFile)
		{
			var result = await _filesDAL.GetFileShareOptionAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idFile);

			return Mapper.Map<ShareOption>(result);
		}

		public async Task<IEnumerable<SharingRule>> GetFileSharingRulesAsync(int idFile)
		{
			var result = await _filesDAL.GetFileSharingRulesAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idFile);

			return Mapper.Map<IEnumerable<SharingRule>>(result);
		}

		public async Task<int> SaveFileShareOptionAsync(int idFile, bool isShared,
			IEnumerable<IntValue> sharedIdAppUsers, IEnumerable<SharingRule> sharingRules)
		{
			return await _filesDAL.SaveFileShareOptionAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idFile,
				isShared,
				Mapper.Map<IEnumerable<IntValueInfo>>(sharedIdAppUsers),
				Mapper.Map<IEnumerable<SharingRuleInfo>>(sharingRules));
		}
	}
}