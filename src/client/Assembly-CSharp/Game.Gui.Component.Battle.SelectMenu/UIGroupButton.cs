using System;
using Game.Battle.Skill;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.SelectMenu
{
	public class UIGroupButton : UIClickBase
	{
		[SerializeField]
		private EnSubType _subGroup;

		[SerializeField]
		private Vector3 _mainPos;

		[SerializeField]
		private Vector3 _normalPos;

		private UIToggle _toggle;

		public EnSubType SubGroup => _subGroup;

		public Action<UIGroupButton> OnClickCB { get; set; }

		public void SetMain(bool isMain)
		{
			_toggle.value = isMain;
			if (isMain)
			{
				base.transform.localPosition = _mainPos;
			}
			else
			{
				base.transform.localPosition = _normalPos;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_toggle = GetComponent<UIToggle>();
		}

		protected override void OnDestroy()
		{
			OnClickCB = null;
			_toggle = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			if (OnClickCB != null)
			{
				OnClickCB(this);
			}
		}
	}
}
