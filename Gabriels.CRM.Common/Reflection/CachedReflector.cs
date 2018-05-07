using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using Gabriels.CMS.Serialization.Reflection;

namespace Gabriels.CRM.Common.Reflection
{
    public class CachedReflector : BaseReflector
    {
		private readonly ConcurrentDictionary<IntPointerPair, IEnumerable<Attribute>> _attributeCache = new ConcurrentDictionary<IntPointerPair, IEnumerable<Attribute>>();

		public override IEnumerable<T> GetAttributes<T>(Type type)
        {
            var attributeType = typeof(T);
            IEnumerable<Attribute> attributes;

            var key = new IntPointerPair(type.TypeHandle.Value, attributeType.TypeHandle.Value);
			if (!_attributeCache.TryGetValue(key, out attributes))
            {
				_attributeCache.TryAdd(key, attributes = base.GetAttributes<T>(type));
            }

            return attributes as IEnumerable<T>;
        }

		public override IEnumerable<T> GetAttributes<T>(MethodInfo methodInfo)
        {
			var attributeType = typeof(T);
			IEnumerable<Attribute> attributes;

			var key = new IntPointerPair(methodInfo.MethodHandle.Value, attributeType.TypeHandle.Value);
			if (!_attributeCache.TryGetValue(key, out attributes))
			{
				_attributeCache.TryAdd(key, attributes = base.GetAttributes<T>(methodInfo));
			}

			return attributes as IEnumerable<T>;
        }
    }
}