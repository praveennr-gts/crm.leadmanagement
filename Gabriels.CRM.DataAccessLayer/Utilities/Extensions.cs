using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using Dapper;

namespace Gabriels.CRM.DataAccessLayer.Utilities
{
	public static class Extensions
	{
		/// <summary>
		/// This extension converts an enumerable set to a Dapper TVP
		/// </summary>
		/// <typeparam name="T">Type of enumerable</typeparam>
		/// <param name="enumerable">List of values</param>
		/// <param name="typeName">Database type name</param>
		/// <param name="orderedColumnNames">If more than one column in a TVP, columns order must mtach order of columns in TVP</param>
		/// <returns>A custom query parameter</returns>
		public static SqlMapper.ICustomQueryParameter AsTableValuedParameter<T>(this IEnumerable<T> enumerable, string typeName, IEnumerable<string> orderedColumnNames = null)
		{
			var dataTable = new DataTable();
			if (typeof(T).IsValueType || typeof(T).FullName.Equals("System.String"))
			{
				dataTable.Columns.Add(orderedColumnNames == null ? "NoName" : orderedColumnNames.First(), typeof(T));
				foreach (T obj in enumerable)
				{
					dataTable.Rows.Add(obj);
				}
			}
			else
			{
				var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
				var readableProperties = properties.Where(property => property.CanRead).ToList();
				
				readableProperties.Sort((property1, property2) => String.Compare(property1.Name, property2.Name, StringComparison.Ordinal));

				if (readableProperties.Count > 1 && orderedColumnNames == null)
					throw new ArgumentException("Ordered list of column names must be provided when TVP contains more than one column");

				var columnNames = (orderedColumnNames ?? readableProperties.Select(s => s.Name)).ToArray();
				foreach (string name in columnNames)
				{
					var property = readableProperties.SingleOrDefault(prop => prop.Name.Equals(name));

					if (property != null)
					{
						dataTable.Columns.Add(name, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
					}				
				}

				foreach (T item in enumerable)
				{
					var row = (from column in columnNames select readableProperties.SingleOrDefault(prop => prop.Name.Equals(column)) into property where property != null select property.GetValue(item)).ToArray();
					dataTable.Rows.Add(row);
				}
			}

			return dataTable.AsTableValuedParameter(typeName);
		}
	}
}
