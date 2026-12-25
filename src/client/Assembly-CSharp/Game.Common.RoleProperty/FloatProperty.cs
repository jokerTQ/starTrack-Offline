using System.Collections.Generic;

namespace Game.Common.RoleProperty
{
	public class FloatProperty : Property<float>
	{
		public float ExtraValue { get; private set; }

		public FloatProperty(float originalValue, float extraValue, float maxPercent)
		{
			base.OriginalValue = originalValue;
			ExtraValue = extraValue;
			_effectDictionary.Add(EnEffectOperand.Percent, new PropertyInfo<float>(maxPercent));
			_effectDictionary.Add(EnEffectOperand.Point, new PropertyInfo<float>(float.MaxValue));
			OnUpdateCurrentValue();
		}

		protected override void OnUpdateCurrentValue()
		{
			float num = 0f;
			foreach (KeyValuePair<EnEffectOperand, PropertyInfo<float>> item in _effectDictionary)
			{
				num += item.Value.Value;
			}
			base.CurrentValue = base.OriginalValue + ExtraValue + num;
		}
	}
}
