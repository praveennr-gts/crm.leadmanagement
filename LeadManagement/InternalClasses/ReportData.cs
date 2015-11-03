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
       
        public ReportConfig(DataRow Record)
        {
            IdReport = (Record.Table.Columns.Contains("IdReport")) ? Convert.ToInt32(Record["IdReport"]) : 0;
            ReportName = (Record.Table.Columns.Contains("ReportName")) ? Convert.ToString(Record["ReportName"]) : "";
            ReportGroupName = (Record.Table.Columns.Contains("ReportGroupName")) ? Convert.ToString(Record["ReportGroupName"]) : "";
            string fields = (Record.Table.Columns.Contains("StoredProcedureParams")) ? Convert.ToString(Record["StoredProcedureParams"]) : "";
            StoredProcedureParams = fields==""? new string[ ]{}: fields.Split(',');
            StoredProcedureName = (Record.Table.Columns.Contains("StoredProcedureName")) ? Convert.ToString(Record["StoredProcedureName"]) : "";
           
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
            //display columns
            /*Columns = (from DataColumn column in DataTable.Columns
                       where
                           (!column.ColumnName.EndsWith("_PRIVATE") && !column.ColumnName.StartsWith("TOTAL_") &&
                            !column.ColumnName.StartsWith("AVERAGE_") && !column.ColumnName.EndsWith("_SUBTOTAL")&&
                            !column.ColumnName.EndsWith("_SUBTOTALKEY"))
                       select (column.ColumnName.EndsWith("_TBP") ? column.ColumnName.Split('_')[0] : column.ColumnName))
                .Union
                (from DataColumn column in DataTable.Columns
                 where (column.ColumnName.StartsWith("TOTAL_") || column.ColumnName.StartsWith("AVERAGE_"))
                 select (column.ColumnName.Split('_')[1]))
                .Union
                (from DataColumn column in DataTable.Columns
                 where (column.ColumnName.EndsWith("_SUBTOTAL") || column.ColumnName.EndsWith("_SUBTOTALKEY"))
                 select (column.ColumnName.Split('_')[0])).ToArray();*/
            
            //display colums
            List<string> tempColumns = new List<string>();

            foreach(DataColumn column in DataTable.Columns)
            {
                if(!column.ColumnName.EndsWith("_PRIVATE"))
                {
                    if( column.ColumnName.StartsWith("TOTAL_")||
                        column.ColumnName.StartsWith("AVERAGE_"))
                    {
                        tempColumns.Add(column.ColumnName.Split('_')[1]);                        
                    }
                    else if (column.ColumnName.EndsWith("_SUBTOTAL") ||
                        column.ColumnName.EndsWith("_SUBTOTALKEY"))
                    {
                        string colName = column.ColumnName.Split('_')[0];
                        tempColumns.Add(colName);
                        if (column.ColumnName.EndsWith("_SUBTOTAL"))
                        {
                            //add column to subtotal columns
                            SubtotalColumns.Add(colName);
                        }
                        if (column.ColumnName.EndsWith("_SUBTOTALKEY"))
                        {
                            SubtotalKey = colName;
                        }
                    }
                    else if (column.ColumnName.EndsWith("_TBP"))
                    {
                        tempColumns.Add(column.ColumnName.Split('_')[0]);
                    }
                    else
                    {
                        tempColumns.Add(column.ColumnName);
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
                                           //string name = c.ColumnName.StartsWith("AVERAGE_") || c.ColumnName.StartsWith("TOTAL_") ? c.ColumnName.Split('_')[1] : c.ColumnName;
                                           string name;
                                           if (c.ColumnName.StartsWith("AVERAGE_") || c.ColumnName.StartsWith("TOTAL_"))
                                           {
                                               name = c.ColumnName.Split('_')[1];
                                           }else if(c.ColumnName.EndsWith("_SUBTOTAL") || c.ColumnName.EndsWith("_SUBTOTALKEY"))
                                           {
                                               name = c.ColumnName.Split('_')[0];
                                           }else
                                           {
                                               name = c.ColumnName;
                                           }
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
                        //string name = c.ColumnName.StartsWith("AVERAGE_") || c.ColumnName.StartsWith("TOTAL_")? c.ColumnName.Split('_')[1]: c.ColumnName;
                        string name;
                        if (c.ColumnName.StartsWith("AVERAGE_") || c.ColumnName.StartsWith("TOTAL_"))
                        {
                            name = c.ColumnName.Split('_')[1];
                        }
                        else if (c.ColumnName.EndsWith("_SUBTOTAL") || c.ColumnName.EndsWith("_SUBTOTALKEY"))
                        {
                            name = c.ColumnName.Split('_')[0];
                        }
                        else
                        {
                            name = c.ColumnName;
                        }
                        record.Add(name, dr[c.ColumnName].ToString());
                    }

                    DataRows.Add(record);
                   
                    
                }
            }

            bool createSummaryRecord =
                     (from DataColumn column in DataTable.Columns
                      where (column.ColumnName.StartsWith("TOTAL_") || column.ColumnName.StartsWith("AVERAGE_") || column.ColumnName.EndsWith("_SUBTOTAL"))
                      select (column)).ToArray().Length > 0;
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

                    if (c.ColumnName.StartsWith("TOTAL_") || c.ColumnName.StartsWith("AVERAGE_") || c.ColumnName.EndsWith("_SUBTOTAL"))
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

            Dictionary<string, string> summaryRow = temp.Keys.ToDictionary(Key => 
                (Key.StartsWith("AVERAGE_") || Key.StartsWith("TOTAL_") ) ?  Key.Split('_')[1] :
                                                                            (Key.EndsWith("_SUBTOTALKEY") || Key.EndsWith("_SUBTOTAL")) ? Key.Split('_')[0] : Key,
                                                                            Key => temp[Key] == -1 ? "" : String.Format("{0}|{1}", Key.StartsWith("TOTAL_") || Key.EndsWith("_SUBTOTAL") ? "TOTAL" : "AVG", temp[Key]));
            summaryRow.Add("DataRowType", "SUMMARY");
            return summaryRow;
        }

        public ReportData()
        {
        }

        #endregion
    }
}