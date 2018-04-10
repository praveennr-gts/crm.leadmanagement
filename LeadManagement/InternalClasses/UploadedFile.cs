using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{

    public class UploadedFile
    {

        #region Fields and Properties

        public int IdFile { get; set; }
        public int id { get; set; }
        public string parent { get; set; }
        public string text { get; set; }
        public string type { get; set; }

        public string FileName { get; set; }
        public string Url { get; set; }
        public string DateCreated { get; set; }
        public string Tag { get; set; }
        public string IdAgent { get; set; }
        public bool AllowDelete { get; set; }
        #endregion
        #region Constructor
        public UploadedFile(string name, string url) {
            id = IdFile = 0;
            IdAgent = "";            
            text = FileName = name;
            Url = url;
            if (String.IsNullOrEmpty(Url))
            {
                type = "folder";
            }
            else
            {
                string ext = FileName.Substring(FileName.LastIndexOf('.') + 1);
                switch (ext)
                {
                    case "gif":
                    case "jpg":
                    case "jpeg":
                    case "png":
                    case "bmp":
                        {
                            type = "image";
                            break;
                        }
                    default:
                        {
                            type = "document";
                            break;
                        }
                }
            }
        }
        public UploadedFile(DataRow Record)
        {
            id = IdFile = (Record.Table.Columns.Contains("IdFile")) ? Convert.ToInt32(Record["IdFile"]) : 0;
            parent = (Record.Table.Columns.Contains("IdParentFile")) ? Convert.ToString(Record["IdParentFile"]) : "";
            text = FileName = (Record.Table.Columns.Contains("FileName")) ? Convert.ToString(Record["FileName"]) : "";
            Url = (Record.Table.Columns.Contains("Url")) ? Convert.ToString(Record["Url"]) : "";
            Tag = (Record.Table.Columns.Contains("Tag")) ? Convert.ToString(Record["Tag"]) : "";
            IdAgent = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : null;
            if(String.IsNullOrEmpty(Url))
            {
                type = "folder";
            }
            else
            {
                string ext = FileName.Substring(FileName.LastIndexOf('.') + 1);
                switch (ext)
                {
                    case "gif":
                    case "jpg":
                    case "jpeg":
                    case "png":
                    case "bmp":
                        {
                            type = "image";
                            break;
                        }
                    default:
                        {
                            type = "document";
                            break;
                        }
                }
            }

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? String.Empty;
        }


        #endregion
    }
}