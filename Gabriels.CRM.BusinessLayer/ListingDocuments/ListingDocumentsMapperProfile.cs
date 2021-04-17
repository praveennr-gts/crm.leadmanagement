using System;
using System.Globalization;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.ListinDocuments;
using Gabriels.CRM.DataAccessLayer.Entities.ListingDocuments;

namespace Gabriels.CRM.BusinessLayer.ListingDocuments
{
	public class ListingDocumentsMapperProfile : Profile
	{
		public ListingDocumentsMapperProfile()
		{
			CreateMap<ListingDocumentInfo, ListingDocument>()
				.ForMember(dst => dst.IdListing, map => map.MapFrom((src, dest, result) => src.IdListing != null ? src.IdListing : string.Empty))				
				.ForMember(dst => dst.IdDocumentTemplate, map => map.MapFrom((src, dest, result) => src.IdDocumentTemplate != null ? src.IdDocumentTemplate : string.Empty))
				.ForMember(dst => dst.DocumentName, map => map.MapFrom((src, dest, result) => src.DocumentName != null ? src.DocumentName : string.Empty))
				.ForMember(dst => dst.DocumentContent, map => map.MapFrom((src, dest, result) => src.DocumentContent != null ? src.DocumentContent : string.Empty))
				.ForMember(dst => dst.DateCreated, map => map.MapFrom((src, dest, result) => src.DateCreated.HasValue ? src.DateCreated.ToString() : null))
				.ForMember(dst => dst.CreatedBy, map => map.MapFrom((src, dest, result) => src.CreatedBy != null ? src.CreatedBy : string.Empty))
				.ForMember(dst => dst.DateModified, map => map.MapFrom((src, dest, result) => src.DateModified.HasValue ? src.DateModified.ToString() : null))
				.ForMember(dst => dst.DocumentMetaData, map => map.MapFrom((src, dest, result) => src.DocumentMetaData != null ? src.DocumentMetaData : string.Empty))
				.ForMember(dst => dst.MkAutomationPackageName, map => map.MapFrom((src, dest, result) => src.MkAutomationPackageName != null ? src.MkAutomationPackageName : string.Empty));
		}
	}
}
