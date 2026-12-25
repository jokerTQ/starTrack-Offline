namespace Game.Common.RoleProperty
{
	public abstract class PropertyArgument<T> : BasicProperty<T>
	{
		public EnEffectOperand Operand { get; protected set; }

		public EnEffectState State { get; protected set; }

		public void Calculate(T propertyOriginal, PropertyInfo<T> info)
		{
			OnCalculate(propertyOriginal, info);
		}

		protected abstract void OnCalculate(T propertyOriginal, PropertyInfo<T> info);
	}
}
