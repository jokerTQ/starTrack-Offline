using System;

namespace Game.Gui.Component.Common
{
	public class UIClickObjName : UIClickBase
	{
		[NonSerialized]
		public Action<string> DoLeftClick;

		[NonSerialized]
		public Action<string> DoRightClick;

		[NonSerialized]
		public Action<string> DoMiddleClick;

		[NonSerialized]
		public Action<string> DoDoubleLeftClick;

		[NonSerialized]
		public Action<string> DoDoubleRightClick;

		[NonSerialized]
		public Action<string> DoDoubleMiddleClick;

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
				DoLeftClick(base.name);
			}
		}

		protected override void OnRightClick(bool isHeavy)
		{
			if (DoRightClick != null)
			{
				DoRightClick(base.name);
			}
		}

		protected override void OnMiddleClick(bool isHeavy)
		{
			if (DoMiddleClick != null)
			{
				DoMiddleClick(base.name);
			}
		}

		protected override void OnDoubleLeftClick(bool isHeavy)
		{
			if (DoDoubleLeftClick != null)
			{
				DoDoubleLeftClick(base.name);
			}
		}

		protected override void OnDoubleRightClick(bool isHeavy)
		{
			if (DoDoubleRightClick != null)
			{
				DoDoubleRightClick(base.name);
			}
		}

		protected override void OnDoubleMiddleClick(bool isHeavy)
		{
			if (DoDoubleMiddleClick != null)
			{
				DoDoubleMiddleClick(base.name);
			}
		}
	}
}
