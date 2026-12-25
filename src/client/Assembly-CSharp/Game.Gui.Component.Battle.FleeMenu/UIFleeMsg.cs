using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.FleeMenu
{
	public class UIFleeMsg : UIClickBase
	{
		[SerializeField]
		private UIWidget _widget;

		[SerializeField]
		private UILabel _fleeText;

		private Action _cb;

		private string Msg => RTDesignUtil.TextForm.GetText((!SingletonBase<PlayerBattle>.Instance.IsRetreat) ? 2000002 : 2000001);

		public void Show(Action cb)
		{
			_fleeText.text = Msg;
			_widget.alpha = 1f;
			_cb = cb;
		}

		protected void Start()
		{
			Hide();
		}

		protected override void OnDestroy()
		{
			_cb = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			_cb.SafeInvoke();
			Hide();
		}

		private void Hide()
		{
			_widget.alpha = 0f;
			_cb = null;
		}
	}
}
