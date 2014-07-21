

using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{

    public class UploadedFile
    {
        

        //var data = [{ "FileId": 1, 
        //"FileName": "Floormap.pdf", "FileSize": 1000, "DateCreated": 123456789, 
        //"Link": "http://placehold.it/240x100" }, 
        
        #region Fields and Properties

        public int IdListingFile { get; set; }
        public string IdListing { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set;  }
        public string StorageAccessKey { get; set;  }
        public string DateCreated { get; set; }

        #endregion
        #region Constructor
        public UploadedFile(DataRow Record)
        {
            IdListingFile = (Record.Table.Columns.Contains("IdListingFile")) ? Convert.ToInt32(Record["IdListingFile"]) : -1;
            IdListing = (Record.Table.Columns.Contains("IdListing")) ? Convert.ToString(Record["IdListing"]) : "";
            FileName = (Record.Table.Columns.Contains("FileName")) ? Convert.ToString(Record["FileName"]) : "";
            FileSize = (Record.Table.Columns.Contains("FileSize")) ? Convert.ToInt64(Record["FileSize"]) : -1;
            StorageAccessKey = (Record.Table.Columns.Contains("StorageAccessKey")) ? Convert.ToString(Record["StorageAccessKey"]) : ""; 
            DateCreated = (Record.Table.Columns.Contains("DateCreated")) ? Convert.ToString(Record["DateCreated"]) : "";
        }
        #endregion
    }
}