using System;

namespace Game.Gui.Component.Common
{
	public class UIClickDelegate : UIClickBase
	{
		[NonSerialized]
		public Action DoLeftClick;

		[NonSerialized]
		public Action DoRightClick;

		[NonSerialized]
		public Action DoMiddleClick;

		[NonSerialized]
		public Action DoDoubleLeftClick;

		[NonSerialized]
		public Action DoDoubleRightClick;

		[NonSerialized]
		public Action DoDoubleMiddleClick;

		protected override void OnDestroy()
		{
			DoLeftClick = null;
			DoRightClick = null;
			DoMiddleClick = null;
			DoDoubleLeftClick = null;
			DoDoubleRightClick = null;
			DoDoubleMiddleClick = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			if (DoLeftClick != null)
			{
				DoLeftClick();
			}
		}

		protected override void OnRightClick(bool isHeavy)
		{
			if (DoRightClick != null)
			{
				DoRightClick();
			}
		}

		protected override void OnMiddleClick(bool isHeavy)
		{
			if (DoMiddleClick != null)
			{
				DoMiddleClick();
			}
		}

		protected override void OnDoubleLeftClick(bool isHeavy)
		{
			if (DoDoubleLeftClick != null)
			{
				DoDoubleLeftClick();
			}
		}

		protected override void OnDoubleRightClick(bool isHeavy)
		{
			if (DoDoubleRightClick != null)
			{
				DoDoubleRightClick();
			}
		}

		protected override void OnDoubleMiddleClick(bool isHeavy)
		{
			if (DoDoubleMiddleClick != null)
			{
				DoDoubleMiddleClick();
			}
		}
	}
}
