using UnityEngine;

namespace Game.Common.RoleProperty
{
	public class PercentArgument : PropertyArgument<float>
	{
		public PercentArgument(float value)
		{
			base.OriginalValue = value;
			base.State = EnEffectState.Buff;
			base.Operand = EnEffectOperand.Percent;
		}

		public PercentArgument(float value, EnEffectState state)
		{
			base.OriginalValue = value;
			base.State = state;
			base.Operand = EnEffectOperand.Percent;
		}

		protected override void OnCalculate(float propertyOriginal, PropertyInfo<float> info)
		{
			float num = base.OriginalValue;
			info.Current += num;
			if (Mathf.Abs(info.Current) > info.Max)
			{
				num = info.Max - (info.Current - base.OriginalValue);
				info.Current = info.Max;
			}
			info.Value += propertyOriginal * num * 0.01f;
		}
	}
}
