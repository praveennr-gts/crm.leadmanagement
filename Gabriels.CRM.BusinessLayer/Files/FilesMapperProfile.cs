using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Files;
using Gabriels.CRM.DataAccessLayer.Entities.Files;
using System;
using System.Globalization;

namespace Gabriels.CRM.BusinessLayer.Files
{
	public class FilesMapperProfile : Profile
	{
		public FilesMapperProfile()
		{
			CreateMap<UploadedFileInfo, UploadedFile>();

			CreateMap<UploadedProtectedFileInfo, UploadedProtectedFile>()
				.ForMember(dst => dst.DateCreated,
					map => map.ResolveUsing(src => src.DateCreated.HasValue ? src.DateCreated.Value.ToString(CultureInfo.InvariantCulture) : string.Empty))
				.ForMember(dst => dst.PasswordProtected,
					map => map.ResolveUsing(src => string.Equals(src.PasswordProtected, "Y", StringComparison.InvariantCultureIgnoreCase)))
				.ForMember(dst => dst.IdDocumentType,
					map => map.ResolveUsing(src => src.IdDocumentType ?? -1));
		}
	}
}
