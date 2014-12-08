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
        public int IdReport { get; set;  }
       
        public ReportConfig(DataRow Record)
        {
            IdReport = (Record.Table.Columns.Contains("IdReport")) ? Convert.ToInt32(Record["IdReport"]) : 0;
            ReportName = (Record.Table.Columns.Contains("ReportName")) ? Convert.ToString(Record["ReportName"]) : "";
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
        public List<Dictionary<string, string>> DataRows { get; set; }
       
        public ReportData (DataTable DataTable)
        {
            DataRows = new List<Dictionary<string, string>>();
            List<KeyValuePair<string, string>> enePropLookup = new List<KeyValuePair<string, string>>
                                                                   {
                                                                       new KeyValuePair<string, string>(
                                                                           "ListingAddressDisplay_TBP", "AddrDisplay"),
                                                                       new KeyValuePair<string, string>(
                                                                           "ListingPropertyThumbnail_TBP",
                                                                           "PropertyThumbnail")
                                                                   };

            Columns = (from DataColumn column in DataTable.Columns
                       where (!column.ColumnName.Contains("_PRIVATE"))
                       select (column.ColumnName.Contains( "_TBP")? column.ColumnName.Split('_')[0] : column.ColumnName)).ToArray();

            var eneIdProperty = (from DataColumn column in DataTable.Columns
                               where (column.ColumnName.Contains("_PRIVATE"))
                               select column.ColumnName).FirstOrDefault();
            
            var eneProperties = (from DataColumn column in DataTable.Columns
                               where (column.ColumnName.Contains("_TBP"))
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
                           List<Dictionary<string, string>> lookup = EndecaUtility.GetRecords(ids, eneProperties);
                           
                            //now I need to build the data from either the datatable or from lookup

                           foreach (DataRow dr in DataTable.Rows)
                           {
                               var record = new Dictionary<string, string>();
                               
                               foreach (DataColumn c in (from DataColumn column in DataTable.Columns where (!column.ColumnName.Contains("_PRIVATE")) select column))
                               {
                                   string eneproperty =
                                       enePropLookup.Where(Kvp => Kvp.Key == c.ColumnName).Select(Kvp => Kvp.Value).
                                           FirstOrDefault();
                                   if (c.ColumnName.Contains("_TBP"))
                                   {
                                       Dictionary<string, string> enerec =
                                           lookup.FirstOrDefault(R => R["IdListing"] == dr["IdListing_PRIVATE"].ToString());
                                       if (enerec != null)
                                           if (eneproperty != null) record.Add(c.ColumnName.Split('_')[0], enerec[eneproperty]);

                                   }
                                   else
                                   {
                                       if (!c.ColumnName.Contains("_PRIVATE"))
                                       {
                                           record.Add(c.ColumnName, dr[c.ColumnName].ToString());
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

                    foreach (DataColumn c in (from DataColumn column in DataTable.Columns where (!column.ColumnName.Contains("_PRIVATE")) select column))
                    {
                        record.Add(c.ColumnName, dr[c.ColumnName].ToString());
                    }
                    DataRows.Add(record);
                }              
                
            }

        }

        public ReportData()
        {
        }

        #endregion
    }
}