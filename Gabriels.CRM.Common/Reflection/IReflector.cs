using System;
using System.Collections.Generic;
using System.Reflection;

namespace Gabriels.CRM.Common.Reflection
{
    public interface IReflector
    {
        IEnumerable<T> GetAttributes<T>(Type type) where T : Attribute, new();

		IEnumerable<T> GetAttributes<T>(MethodInfo methodInfo) where T : Attribute, new();
    }
}