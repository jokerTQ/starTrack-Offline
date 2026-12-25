using System.Collections.Generic;

namespace Game.Common.RoleProperty
{
	public abstract class Property<T> : BasicProperty<T>
	{
		private class EnEffectOperandComparer : IEqualityComparer<EnEffectOperand>
		{
			private static EnEffectOperandComparer _inst;

			internal static EnEffectOperandComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new EnEffectOperandComparer();
					}
					return _inst;
				}
			}

			public bool Equals(EnEffectOperand x, EnEffectOperand y)
			{
				return x == y;
			}

			public int GetHashCode(EnEffectOperand x)
			{
				return (int)x;
			}
		}

		protected Dictionary<EnEffectOperand, PropertyInfo<T>> _effectDictionary;

		public T CurrentValue { get; protected set; }

		public Property()
		{
			_effectDictionary = new Dictionary<EnEffectOperand, PropertyInfo<T>>(EnEffectOperandComparer.CommInst);
		}

		public void AddEffect(PropertyArgument<T> propertyEffect)
		{
			OnAddEffect(propertyEffect);
			OnUpdateCurrentValue();
		}

		public void RemoveAllEffect()
		{
			OnRemoveEffect(EnEffectOperand.None);
			OnUpdateCurrentValue();
		}

		public void RemoveAllEffect(EnEffectOperand operand)
		{
			OnRemoveEffect(operand);
			OnUpdateCurrentValue();
		}

		private void OnAddEffect(PropertyArgument<T> propertyEffect)
		{
			if (_effectDictionary.ContainsKey(propertyEffect.Operand))
			{
				PropertyInfo<T> propertyInfo = _effectDictionary[propertyEffect.Operand];
				if (propertyInfo.CheckStateChange(propertyEffect))
				{
					RemoveAllEffect(propertyEffect.Operand);
				}
				if (!propertyInfo.CheckCurrentIsMax())
				{
					propertyEffect.Calculate(base.OriginalValue, propertyInfo);
					propertyInfo.Effects.Add(propertyEffect);
				}
			}
		}

		private void OnRemoveEffect(EnEffectOperand operand)
		{
			if (_effectDictionary.ContainsKey(operand))
			{
				PropertyInfo<T> propertyInfo = _effectDictionary[operand];
				propertyInfo.Value = default(T);
				propertyInfo.Current = 0f;
				propertyInfo.Effects.Clear();
			}
		}

		protected abstract void OnUpdateCurrentValue();
	}
}
