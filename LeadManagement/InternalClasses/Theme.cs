using System;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;


namespace Gabriels.CRM.LeadManagement
{
    public class ThemeWrapper {
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string themeGroup { get; set; }
        public string img { get; set; }
        public string font { get; set; }
        public string ThemeFlag { get; set; }
    }

    public class Theme
    {
        #region Properties & Fields        
        public string IdTheme { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ThemeGroup { get; set; }
        public string PreviewImageUrl { get; set; }
        public string Font { get; set; }
        public string ThemeFlag { get; set; }
        #endregion

        #region Constructor
        public Theme() { }
        public Theme(DataRow Record)
        {
            IdTheme = Convert.ToString(Record["IdTheme"]).Trim();
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
            ThemeGroup = (Record.Table.Columns.Contains("ThemeGroup")) ? Convert.ToString(Record["ThemeGroup"]) : "";
            PreviewImageUrl = (Record.Table.Columns.Contains("PreviewImageUrl")) ? Convert.ToString(Record["PreviewImageUrl"]) : "";
            ThemeFlag = (Record.Table.Columns.Contains("ThemeFlag")) ? Convert.ToString(Record["ThemeFlag"]) : "";
            Font = (Record.Table.Columns.Contains("Font")) ? Convert.ToString(Record["Font"]) : "";
        }
        #endregion

        #region Methods
        public ThemeWrapper ToWrapper()
        {
            ThemeWrapper tw = new ThemeWrapper();
            tw.id = IdTheme;
            tw.title = Name;
            tw.description = Description;
            tw.font = Font;
            tw.img = PreviewImageUrl;
            tw.ThemeFlag = ThemeFlag;
            tw.themeGroup = ThemeGroup;
            return tw;
        }
        #endregion
    }
}