using System;
using System.Collections.Generic;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class WidgetConfig
    {
        public int IdChartWidget { get; set; }
        public string Title { get; set; }
        public string ToolbarConfiguration { get; set; }
        public int IdChartType { get; set; }
        
        public WidgetConfig(DataRow Record)
        {
            IdChartWidget = (Record.Table.Columns.Contains("IdChartWidget")) ? Convert.ToInt16(Record["IdChartWidget"]) : 0;
            Title = (Record.Table.Columns.Contains("Title")) ? Convert.ToString(Record["Title"]) : "";
            ToolbarConfiguration = (Record.Table.Columns.Contains("ToolbarConfiguration")) ? Convert.ToString(Record["ToolbarConfiguration"]) : "";
            IdChartType = (Record.Table.Columns.Contains("IdChartType")) ? Convert.ToInt16(Record["IdChartType"]) : 0;
           
        }
    }



}
