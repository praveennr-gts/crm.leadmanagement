using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;

namespace LeadManagement.InternalClasses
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
		public string DateModified { get; set; }
		public string DocumentMetaData { get; set; }
		public int PrintApprovalStatus { get; set; }
		public int IdTask { get; set; }
		public int IdMkAutomationPackage { get; set; }
		public string MkAutomationPackageName { get; set; }

		#endregion

		#region Constructor

		public ListingDocument(DataRow record)
		{
			var timezoneBL = Container.Resolve<ITimeZoneBL>();

			IdDocument = !record.Table.Columns.Contains("IdDocument") || record["IdDocument"] is DBNull ? 0 : Convert.ToInt32(record["IdDocument"]);
			IdAppUser = !record.Table.Columns.Contains("IdAppUser") || record["IdAppUser"] is DBNull ? 0 : Convert.ToInt32(record["IdAppUser"]);
			IdListing = !record.Table.Columns.Contains("IdListing") || record["IdListing"] is DBNull ? "" : Convert.ToString(record["IdListing"]);
			IdDocumentTemplate = !record.Table.Columns.Contains("IdDocumentTemplate") || record["IdDocumentTemplate"] is DBNull ? "" : Convert.ToString(record["IdDocumentTemplate"]);
			IdDocumentType = !record.Table.Columns.Contains("IdDocumentType") || record["IdDocumentType"] is DBNull ? 0 : Convert.ToInt32(record["IdDocumentType"]);
			DocumentName = !record.Table.Columns.Contains("DocumentName") || record["DocumentName"] is DBNull ? "" : Convert.ToString(record["DocumentName"]);
			DocumentContent = !record.Table.Columns.Contains("DocumentContent") || record["DocumentContent"] is DBNull ? "" : Convert.ToString(record["DocumentContent"]);
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? string.Empty;
			DateModified = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(record["DateModified"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? string.Empty;
			DocumentMetaData = !record.Table.Columns.Contains("DocumentMetaData") || record["DocumentMetaData"] is DBNull ? "" : Convert.ToString(record["DocumentMetaData"]);
			PrintApprovalStatus = !record.Table.Columns.Contains("IdApprovalStatus") || record["IdApprovalStatus"] is DBNull ? 0 : Convert.ToInt32(record["IdApprovalStatus"]);
			IdTask = !record.Table.Columns.Contains("IdTask") || record["IdTask"] is DBNull ? 0 : Convert.ToInt32(record["IdTask"]);
			IdMkAutomationPackage = !record.Table.Columns.Contains("IdMkAutomationPackage") || record["IdMkAutomationPackage"] is DBNull ? 0 : Convert.ToInt32(record["IdMkAutomationPackage"]);
			MkAutomationPackageName = !record.Table.Columns.Contains("MkAutomationPackageName") || record["MkAutomationPackageName"] is DBNull ? "" : Convert.ToString(record["MkAutomationPackageName"]);
		}

		#endregion
	}
}