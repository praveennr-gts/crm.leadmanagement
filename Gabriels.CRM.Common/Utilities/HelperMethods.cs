using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json;
using System.Reflection;
using System.ComponentModel;
using Nest;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace Gabriels.CRM.Common.Utilities
{
	public static class HelperMethods
	{
		public static List<IntValue> ConvertFromObjectToIntValueList(object obj)
		{
			var arrayList = (ArrayList)obj;
			List<IntValue> intValueList;
			try
			{
				var intList = arrayList.OfType<int>().ToList();
				intValueList = intList.Select(value => new IntValue { Value = value }).ToList();
			}
			catch (Exception)
			{
				return null;
			}

			return intValueList;
		}

		public static List<IntValue> ConvertFromIntListToIntValueList(IEnumerable<int> values)
		{
			List<IntValue> intValueList;
			try
			{
				intValueList = values.Select(value => new IntValue { Value = value }).ToList();
			}
			catch (Exception)
			{
				return null;
			}

			return intValueList;
		}

		public static List<IntValueInfo> ConvertFromIntListToIntValueInfoList(IEnumerable<int> values)
		{
			List<IntValueInfo> intValueInfoList;
			try
			{
				intValueInfoList = values.Select(value => new IntValueInfo { Value = value }).ToList();
			}
			catch (Exception)
			{
				return null;
			}

			return intValueInfoList;
		}

		public static List<int> ConvertFromIntValueInfoListToIntList(IEnumerable<IntValueInfo> values)
		{
			List<int> intList;
			try
			{
				intList = values.Select(value => value.Value).ToList();
			}
			catch (Exception)
			{
				return null;
			}

			return intList;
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

		public static List<int> ConvertFromStringListToIntList(IList<string> values)
		{
			List<int> intList;
			try
			{
				intList = values.Select(value => Convert.ToInt32(value)).ToList();
			}
			catch (Exception)
			{
				return null;
			}

			return intList;
		}

		public static string SetUrlDomain(string url)
		{
			if (string.IsNullOrEmpty(url) ||
				!url.StartsWith("http", StringComparison.InvariantCultureIgnoreCase)) return null;
			try
			{
				var uriStr = url;
				if (!uriStr.Contains(Uri.SchemeDelimiter))
				{
					uriStr = string.Concat(Uri.UriSchemeHttp, Uri.SchemeDelimiter, uriStr);
				}
				var uri = new Uri(uriStr);
				return uri.Host.StartsWith("www.") ? uri.Host.Substring(4) : uri.Host;
			}
			catch (Exception)
			{
				return null;
			}
		}

		public static string SerializeXmlNode(string xml)
		{
			var d = XDocument.Parse(xml);
			foreach (var des in d.Descendants())
			{
				des.RemoveAttributes();
			}

			var doc = new XmlDocument();
			using (var xmlReader = d.CreateReader())
			{
				doc.Load(xmlReader);
			}

			return JsonConvert.SerializeXmlNode(doc);
		}

		public static string GetEnumDescription(this Enum value)
		{
			var field = value.GetType().GetField(value.ToString());
			var attribute = field.GetCustomAttribute<DescriptionAttribute>();

			return attribute == null ? value.ToString() : attribute.Description;
		}

        public static QueryContainer FieldValueIfExists<T>(Expression<Func<T, object>> field, object value)
			where T : class
        {
            return new QueryContainerDescriptor<T>()
                .Bool(b => b
                    .Should(
                        s => (value is IEnumerable enumerable && !(value is string))
                            ? s.Terms(t => t.Field(field).Terms(enumerable.Cast<object>()))
                            : s.Term(t => t.Field(field).Value(value)),
                        s => s.Bool(bb => bb.MustNot(mn => mn.Exists(e => e.Field(field))))
                    )
                );
        }

        public static string UsPhoneFormat(string input)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                    return input;

                // Only proceed if input looks like a US number
                bool hasExplicitUSCode = input.Trim().StartsWith("+1");

                // Keep digits only
                string digits = Regex.Replace(input, @"\D", "");

                // Remove US country code if present
                if (hasExplicitUSCode && digits.StartsWith("1"))
                    digits = digits.Substring(1);

                // Must be exactly 10 digits now
                if (digits.Length != 10)
                    return input;

                // If it had a country code but wasn't +1, leave it alone
                if (!hasExplicitUSCode && input.Trim().StartsWith("+"))
                    return input;

                // Format into +1 XXX.XXX.XXXX
                return "+1 " +
                    digits.Substring(0, 3) + "." +
                    digits.Substring(3, 3) + "." +
                    digits.Substring(6, 4);
            }
            catch
            {
                return input;
            }
        }
    }
}
