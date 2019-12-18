using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public class ReportConfig
    {
        #region Fields and Properties

        public string[] StoredProcedureParams { get; set; }
        public string ReportName { get; set; }
        public string StoredProcedureName { get; set; }
        public string ReportGroupName { get; set; }
        public int IdReport { get; set;  }
		public bool AutoPopulate { get; set; }

		public ReportConfig(DataRow Record)
        {
            IdReport = (Record.Table.Columns.Contains("IdReport")) ? Convert.ToInt32(Record["IdReport"]) : 0;
            ReportName = (Record.Table.Columns.Contains("ReportName")) ? Convert.ToString(Record["ReportName"]) : "";
            ReportGroupName = (Record.Table.Columns.Contains("ReportGroupName")) ? Convert.ToString(Record["ReportGroupName"]) : "";
            string fields = (Record.Table.Columns.Contains("StoredProcedureParams")) ? Convert.ToString(Record["StoredProcedureParams"]) : "";
            StoredProcedureParams = fields==""? new string[ ]{}: fields.Split(',');
            StoredProcedureName = (Record.Table.Columns.Contains("StoredProcedureName")) ? Convert.ToString(Record["StoredProcedureName"]) : "";
			AutoPopulate = (!Record.Table.Columns.Contains("AutoPopulate") || Record["AutoPopulate"] is DBNull) ? false : Convert.ToBoolean(Record["AutoPopulate"]);
		}
        public ReportConfig()
        {
        }

        #endregion
    }
    public class ReportData
    {
        #region Fields and Properties

        public string[] Columns { get; set; }
        public string SubtotalKey { get; set; }
        public List<string> SubtotalColumns { get; set; }
        public List<Dictionary<string, string>> DataRows { get; set; }
        private string[] prefix = new string[] { "TOTAL", "AVERAGE", "SUBTOTAL", "SUBTOTALKEY" };
     
		public ReportData() 
		{
			Columns = new List<string>().ToArray();
			DataRows = new List<Dictionary<string, string>>();
			SubtotalKey = "";
			SubtotalColumns = new List<string>();
		}
        public ReportData (DataTable DataTable, int IdWebsite)
        {
            DataRows = new List<Dictionary<string, string>>();
            SubtotalColumns = new List<string>();
            List<KeyValuePair<string, string>> enePropLookup = new List<KeyValuePair<string, string>>
                                                                   {
                                                                       new KeyValuePair<string, string>(
                                                                           "ListingAddressDisplay_TBP", "AddrDisplay"),
                                                                       new KeyValuePair<string, string>(
                                                                           "ListingPropertyThumbnail_TBP",
                                                                           "PropertyThumbnail")
                                                                   };
            
            //display colums
            List<string> tempColumns = new List<string>();

            bool createSummaryRecord = false;

            foreach(DataColumn column in DataTable.Columns)
            {
                if(!column.ColumnName.EndsWith("_PRIVATE"))
                {                    
                    string[] cols = column.ColumnName.Split('_');
                    
                    if (prefix.Contains(cols[0]))
                    {
                        createSummaryRecord = true;

                        string colName = cols[1];
                        tempColumns.Add(colName);

                        if (cols[0] == "SUBTOTAL")
                        {
                            SubtotalColumns.Add(colName);
                        }else if (cols[0] == "SUBTOTALKEY")
                        {
                            SubtotalKey = colName;
                        }
                    }else
                    {
                        tempColumns.Add(cols[0]);
                    }
                }
            }

            Columns = tempColumns.ToArray();

            var eneIdProperty = (from DataColumn column in DataTable.Columns
                                 where (column.ColumnName.EndsWith("_PRIVATE"))
                               select column.ColumnName).FirstOrDefault();
            
            var eneProperties = (from DataColumn column in DataTable.Columns
                                 where (column.ColumnName.EndsWith("_TBP"))
                               select enePropLookup.Where(Kvp => Kvp.Key == column.ColumnName).Select(Kvp => Kvp.Value).FirstOrDefault()).ToList();               
            
            if(!string.IsNullOrEmpty(eneIdProperty))
            {
                switch (eneIdProperty)
                {
                    case "IdListing_PRIVATE":
                        {
                           List<string> ids = (from DataRow record in DataTable.Rows
                                               select record[eneIdProperty].ToString()).Distinct().ToList();
                            eneProperties.Add("IdListing");
                           List<Dictionary<string, string>> lookup = EndecaUtility.GetRecords(IdWebsite,ids, eneProperties);
                           
                            //now I need to build the data from either the datatable or from lookup

                           foreach (DataRow dr in DataTable.Rows)
                           {
                               var record = new Dictionary<string, string>();

                               foreach (DataColumn c in (from DataColumn column in DataTable.Columns where (!column.ColumnName.EndsWith("_PRIVATE")) select column))
                               {
                                   string eneproperty =
                                       enePropLookup.Where(Kvp => Kvp.Key == c.ColumnName).Select(Kvp => Kvp.Value).
                                           FirstOrDefault();
                                   if (c.ColumnName.EndsWith("_TBP"))
                                   {
                                       Dictionary<string, string> enerec =
                                           lookup.FirstOrDefault(R => R["IdListing"] == dr["IdListing_PRIVATE"].ToString());
                                       if (enerec != null)
                                           if (eneproperty != null) record.Add(c.ColumnName.Split('_')[0], enerec[eneproperty]);

                                   }
                                   else
                                   {
                                       if (!c.ColumnName.EndsWith("_PRIVATE"))
                                       {
                                           string[] cols = c.ColumnName.Split('_');

                                           string name = (prefix.Contains(cols[0])) ? cols[1] : cols[0];

                                           record.Add(name, dr[c.ColumnName].ToString());
                                       }
                                   }
                               }

                               DataRows.Add(record);
                           }                            
                           break;
                        }
                }
            }
            else
            {
                
                

                foreach (DataRow dr in DataTable.Rows)
                {
                    var record = new Dictionary<string, string>();
                    foreach (DataColumn c in (from DataColumn column in DataTable.Columns where (!column.ColumnName.EndsWith("_PRIVATE")) select column))
                    {
                        string[] cols = c.ColumnName.Split('_');

                        string name = (prefix.Contains(cols[0])) ? cols[1] : cols[0];                      

                        record.Add(name, dr[c.ColumnName].ToString());
                    }

                    DataRows.Add(record);
                   
                    
                }
            }

            if (createSummaryRecord)
            {
                DataRows.Add(CreateSummaryRow(DataTable.Rows, DataTable.Columns));
            }
        }

        private Dictionary<string, string> CreateSummaryRow(DataRowCollection DataTableRows, DataColumnCollection DataTableColumns)
        {
            var temp = (from DataColumn column in DataTableColumns 
                        where (!column.ColumnName.EndsWith("_PRIVATE")) 
                        select column).ToDictionary<DataColumn, string, double>(C => C.ColumnName, C => 0);

            foreach (DataRow dr in DataTableRows)
            {
                
                foreach (DataColumn c in (from DataColumn column in DataTableColumns where (!column.ColumnName.EndsWith("_PRIVATE")) select column))
                {
                    string[] cols = c.ColumnName.Split('_');

                    if (prefix.Contains(cols[0]) && cols[0] != "SUBTOTALKEY")
                        {
                            double result;
                            if (Double.TryParse(dr[c.ColumnName].ToString(), out result))
                            {
                                temp[c.ColumnName] += result;
                            }
                        }
                        else
                        {
                            temp[c.ColumnName] = -1;
                        }                                        
                }

            }
 
            foreach (string key in temp.Keys)
            {
                if (key.StartsWith("AVERAGE_"))
                {
                    temp[key] = Math.Round(temp[key] / DataTableRows.Count, 2); 
                }
            }

            Dictionary<string, string> summaryRow = new Dictionary<string, string>();
            
            foreach (string key in temp.Keys)
            {
                string[] cols = key.Split('_');
                string t = (prefix.Contains(cols[0])) ? cols[1] : key;
                string v = "";

                if (temp[key] != -1)
                    v = String.Format("{0}|{1}", cols[0] == "AVERAGE" ? "AVG" : "TOTAL", temp[key]);

                summaryRow.Add(t, v);
            }

            summaryRow.Add("DataRowType", "SUMMARY");
            return summaryRow;
        }


        #endregion
    }
}