using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Gabriels.CRM.Common.Reflection
{
    public abstract class BaseReflector : IReflector
    {
		public virtual IEnumerable<T> GetAttributes<T>(Type type) where T : Attribute, new()
        {
            return type.GetCustomAttributes(typeof(T)).ToList().ConvertAll(item => item as T);
        }

		public virtual IEnumerable<T> GetAttributes<T>(MethodInfo methodInfo) where T : Attribute, new()
        {
			return methodInfo.GetCustomAttributes(typeof(T), false).ToList().ConvertAll(item => item as T); ;
        }
    }
}