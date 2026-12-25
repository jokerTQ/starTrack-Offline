namespace Game.Gui.Component
{
	public abstract class UIPageViewItemBase<T> : UIItemBase
	{
		protected T Data;

		public virtual void SetData(T data)
		{
			Data = data;
			OnSetData();
		}

		public virtual void OnSetData()
		{
		}

		public virtual void OnCancelData()
		{
		}
	}
}
