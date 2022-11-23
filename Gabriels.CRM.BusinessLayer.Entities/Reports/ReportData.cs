using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Entities.Reports
{
	public class ReportData
	{
		public string[] Columns { get; set; }
		public string SubtotalKey { get; set; }
		public List<string> SubtotalColumns { get; set; }
		public List<Dictionary<string, string>> DataRows { get; set; }
		private string[] prefix = { "TOTAL", "AVERAGE", "SUBTOTAL", "SUBTOTALKEY" };
		public int TotalRecords { get; set; }

		public ReportData()
		{
			Columns = new List<string>().ToArray();
			DataRows = new List<Dictionary<string, string>>();
			SubtotalKey = "";
			SubtotalColumns = new List<string>();
			TotalRecords = 0;
		}
		public ReportData(DataTable DataTable)
		{
			DataRows = new List<Dictionary<string, string>>();
			SubtotalColumns = new List<string>();

			//display colums
			List<string> tempColumns = new List<string>();

			bool createSummaryRecord = false;

			foreach (DataColumn column in DataTable.Columns)
			{
				if (!column.ColumnName.EndsWith("_PRIVATE"))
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
						}
						else if (cols[0] == "SUBTOTALKEY")
						{
							SubtotalKey = colName;
						}
					}
					else
					{
						tempColumns.Add(cols[0]);
					}
				}
			}

			Columns = tempColumns.ToArray();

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
	}
}
