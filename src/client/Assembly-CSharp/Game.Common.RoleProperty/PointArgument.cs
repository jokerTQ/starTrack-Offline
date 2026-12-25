using UnityEngine;

namespace Game.Common.RoleProperty
{
	public class PointArgument : PropertyArgument<float>
	{
		public PointArgument(float value)
		{
			base.OriginalValue = value;
			base.State = EnEffectState.Buff;
			base.Operand = EnEffectOperand.Point;
		}

		public PointArgument(float value, EnEffectState state)
		{
			base.OriginalValue = value;
			base.State = state;
			base.Operand = EnEffectOperand.Point;
		}

		public float OnExecute(float pointValue)
		{
			return pointValue + base.OriginalValue;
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
			info.Value += num;
		}
	}
}
