using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Common;

namespace Gabriels.CRM.Common.Utilities
{
	public static class HelperMethods
	{
		public static List<IntValue> ConvertFromObjectToIntValueList(object obj)
		{
			var arrList = (ArrayList)obj;
			List<IntValue> intValueList;
			try
			{
				intValueList = arrList.Cast<int>().Select(value => new IntValue { Value = value }).ToList();
			}
			catch (Exception)
			{
				return null;
			}

			return intValueList;
		}

		public static List<StringValue> ConvertFromObjectToStringValueList(object obj)
		{
			var arrList = (ArrayList)obj;
			List<StringValue> stringValueList;
			try
			{
				stringValueList = arrList.Cast<string>().Select(value => new StringValue { Value = value }).ToList();
			}
			catch (Exception)
			{
				return null;
			}

			return stringValueList;
		}
	}
}
