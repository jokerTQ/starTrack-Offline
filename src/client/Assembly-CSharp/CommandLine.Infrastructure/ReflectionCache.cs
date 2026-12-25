using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace CommandLine.Infrastructure
{
	internal sealed class ReflectionCache
	{
		private static readonly ReflectionCache Singleton;

		private readonly IDictionary<Pair<Type, object>, WeakReference> _cache;

		public static ReflectionCache Instance => Singleton;

		public object this[Pair<Type, object> key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return (!_cache.ContainsKey(key)) ? null : _cache[key].Target;
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				_cache[key] = new WeakReference(value);
			}
		}

		private ReflectionCache()
		{
			_cache = new Dictionary<Pair<Type, object>, WeakReference>();
		}

		[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "Singleton, by design")]
		static ReflectionCache()
		{
			Singleton = new ReflectionCache();
		}
	}
}
