using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Common.Dropdown
{
	public abstract class UIDropdownBtnBase : UIClickBase
	{
		[SerializeField]
		private bool _cancel;

		[SerializeField]
		private UILabel _label;

		public Action<UIDropdownBtnBase> OnClickCb;

		public abstract int ID { get; }

		public bool IsCancel => _cancel;

		public string Text
		{
			get
			{
				return (!_label) ? string.Empty : _label.text;
			}
			set
			{
				_label.text = value;
			}
		}

		public void HandleSetLabelText()
		{
			BRLabel component = _label.gameObject.GetComponent<BRLabel>();
			if (component != null)
			{
				component.HandleSetLabelText();
			}
		}

		protected override void Update()
		{
			base.Update();
			if (IsCancel)
			{
				base.transform.position = Vector3.zero;
			}
		}

		protected override void OnDestroy()
		{
			OnClickCb = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			OnClickCb.SafeInvoke(this);
		}

		protected override void OnRightClick(bool isHeavy)
		{
			if (IsCancel)
			{
				OnClickCb.SafeInvoke(this);
			}
		}
	}
}
