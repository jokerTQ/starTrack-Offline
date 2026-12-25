using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Tips
{
	[RequireComponent(typeof(BoxCollider))]
	public class UITipsObject : MonoBehaviour
	{
		[SerializeField]
		private UITips _tips;

		[SerializeField]
		private GameObject _tipsAnchor;

		private TipsArgs _args = new TipsArgs();

		protected TipsArgs TipArgs => _args;

		public Action<UITipsObject> OnTipsCb { get; set; }

		public virtual void SetTipsInfo(string text)
		{
			TipArgs.Text = text;
			TipArgs.Anchor = _tipsAnchor;
			_tips.Show(TipArgs);
		}

		private void OnHover(bool hoverState)
		{
			if (hoverState)
			{
				OnTipsCb.SafeInvoke(this);
				OnTips();
			}
			else
			{
				_tips.Hide();
			}
		}

		protected virtual void OnTips()
		{
		}
	}
}
