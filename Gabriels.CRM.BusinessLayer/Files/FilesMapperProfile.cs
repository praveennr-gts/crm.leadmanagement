using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Files;
using Gabriels.CRM.DataAccessLayer.Entities.Files;

namespace Gabriels.CRM.BusinessLayer.Files
{
	public class FilesMapperProfile : Profile
	{
		public FilesMapperProfile()
		{
			CreateMap<UploadedFileInfo, UploadedFile>();
		}
	}
}
