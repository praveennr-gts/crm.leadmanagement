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
				.ForMember(dst => dst.IdListing, map => map.ResolveUsing(src => src.IdListing != null ? src.IdListing : string.Empty))				
				.ForMember(dst => dst.IdDocumentTemplate, map => map.ResolveUsing(src => src.IdDocumentTemplate != null ? src.IdDocumentTemplate : string.Empty))
				.ForMember(dst => dst.DocumentName, map => map.ResolveUsing(src => src.DocumentName != null ? src.DocumentName : string.Empty))
				.ForMember(dst => dst.DocumentContent, map => map.ResolveUsing(src => src.DocumentContent != null ? src.DocumentContent : string.Empty))
				.ForMember(dst => dst.DateCreated, map => map.ResolveUsing(src => src.DateCreated.HasValue ? src.DateCreated.ToString() : null))
				.ForMember(dst => dst.CreatedBy, map => map.ResolveUsing(src => src.CreatedBy != null ? src.CreatedBy : string.Empty))
				.ForMember(dst => dst.DateModified, map => map.ResolveUsing(src => src.DateModified.HasValue ? src.DateModified.ToString() : null))
				.ForMember(dst => dst.DocumentMetaData, map => map.ResolveUsing(src => src.DocumentMetaData != null ? src.DocumentMetaData : string.Empty))
				.ForMember(dst => dst.MkAutomationPackageName, map => map.ResolveUsing(src => src.MkAutomationPackageName != null ? src.MkAutomationPackageName : string.Empty));
		}
	}
}
