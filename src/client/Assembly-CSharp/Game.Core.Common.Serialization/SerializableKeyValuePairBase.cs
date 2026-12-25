using System;
using UnityEngine;

namespace Game.Core.Common.Serialization
{
	[Serializable]
	public abstract class SerializableKeyValuePairBase<TKey, TValue>
	{
		[SerializeField]
		private TKey _key;

		[SerializeField]
		private TValue _value;

		public TKey Key => _key;

		public TValue Value => _value;

		public SerializableKeyValuePairBase(TKey key, TValue value)
		{
			_key = key;
			_value = value;
		}
	}
}
