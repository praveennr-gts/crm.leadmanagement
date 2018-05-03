using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class ListingDocument
    {
        #region Fields and Properties

        public int IdDocument { get; set; }
        public int IdAppUser { get; set; }
        public string IdListing { get; set; }
        public string IdDocumentTemplate { get; set; }
        public int IdDocumentType { get; set; }
        public string DocumentName { get; set; }
        public string DocumentContent { get; set; }
        public string DateCreated { get; set; }
        public string DateModified { get; set;  }
        public string DocumentMetaData { get; set; }
        public int PrintApprovalStatus { get; set; }
        public int IdTask { get; set;  }
        

        #endregion
        #region constructor
        public ListingDocument(DataRow Record)
        {
            IdDocument = (!Record.Table.Columns.Contains("IdDocument") || Record["IdDocument"] is DBNull) ?0 : Convert.ToInt32(Record["IdDocument"]) ;
            IdAppUser = (!Record.Table.Columns.Contains("IdAppUser") || Record["IdAppUser"] is DBNull) ?  0 :Convert.ToInt32(Record["IdAppUser"]) ;
            IdListing = (!Record.Table.Columns.Contains("IdListing") || Record["IdListing"] is DBNull) ? "": Convert.ToString(Record["IdListing"]) ;
            IdDocumentTemplate = (!Record.Table.Columns.Contains("IdDocumentTemplate") || Record["IdDocumentTemplate"] is DBNull) ? "" : Convert.ToString(Record["IdDocumentTemplate"]);
            IdDocumentType = (!Record.Table.Columns.Contains("IdDocumentType") || Record["IdDocumentType"] is DBNull) ? 0 : Convert.ToInt32(Record["IdDocumentType"]);
            DocumentName = (!Record.Table.Columns.Contains("DocumentName") || Record["DocumentName"] is DBNull) ? "" : Convert.ToString(Record["DocumentName"]);
            DocumentContent = (!Record.Table.Columns.Contains("DocumentContent") || Record["DocumentContent"] is DBNull) ? "" : Convert.ToString(Record["DocumentContent"]);
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? String.Empty;
			DateModified = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateModified"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? String.Empty;
            DocumentMetaData = (!Record.Table.Columns.Contains("DocumentMetaData") || Record["DocumentMetaData"] is DBNull) ? "": Convert.ToString(Record["DocumentMetaData"]);
            PrintApprovalStatus = (!Record.Table.Columns.Contains("PrintApprovalStatus") || Record["PrintApprovalStatus"] is DBNull) ? 0 : Convert.ToInt32(Record["PrintApprovalStatus"]);
            IdTask = (!Record.Table.Columns.Contains("IdTask") || Record["IdTask"] is DBNull) ? 0 : Convert.ToInt32(Record["IdTask"]);
        }

        #endregion
    }
}