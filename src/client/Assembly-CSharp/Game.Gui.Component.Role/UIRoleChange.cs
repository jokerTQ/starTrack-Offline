using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleChange : UIRoleBase
	{
		[SerializeField]
		private UISprite _change;

		public override int Flag => 4;

		public Action OnClickCb { get; set; }

		private void OnClick()
		{
			OnClickCb.SafeInvoke();
		}

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_change)
			{
			}
		}
	}
}
