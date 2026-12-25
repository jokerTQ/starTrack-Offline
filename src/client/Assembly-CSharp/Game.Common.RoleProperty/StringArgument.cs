namespace Game.Common.RoleProperty
{
	public class StringArgument : PropertyArgument<string>
	{
		public StringArgument(string value)
		{
			base.OriginalValue = value;
			base.State = EnEffectState.Buff;
			base.Operand = EnEffectOperand.None;
		}

		public StringArgument(string value, EnEffectState state)
		{
			base.OriginalValue = value;
			base.State = state;
			base.Operand = EnEffectOperand.None;
		}

		protected override void OnCalculate(string propertyOriginal, PropertyInfo<string> info)
		{
			string originalValue = base.OriginalValue;
			info.Current += 1f;
			info.Value = originalValue + info.Value;
		}
	}
}
