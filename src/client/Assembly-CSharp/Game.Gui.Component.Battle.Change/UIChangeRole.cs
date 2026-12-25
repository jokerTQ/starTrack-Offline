using System;
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Change
{
	public class UIChangeRole : MonoBehaviour
	{
		[SerializeField]
		private UIRoleBtnCtrl _ctrl;

		[SerializeField]
		private UIClick _cancelBtn;

		[SerializeField]
		private UITweener[] _tweens;

		private UIPanel _panel;

		private List<BattleUnit> _roles;

		private List<BattleUnit> _unAppearRoles = new List<BattleUnit>();

		public Action<BattleUnit> OnClickCb;

		public Action OnCancelCb;

		private UIPanel Panel
		{
			get
			{
				if (!_panel)
				{
					_panel = GetComponent<UIPanel>();
				}
				return _panel;
			}
		}

		private List<BattleUnit> UnAppearRoles
		{
			get
			{
				_unAppearRoles.Clear();
				for (int i = 0; i < _roles.Count; i++)
				{
					if (!_roles[i].Property.IsAppear)
					{
						_unAppearRoles.Add(_roles[i]);
					}
				}
				return _unAppearRoles;
			}
		}

		private BattleUnit CurrentUnit { get; set; }

		public bool HasSubstitute => UnAppearRoles.Count > 0;

		public bool IsShow { get; private set; }

		public void Reset()
		{
			_roles.Clear();
			_roles = null;
		}

		public void Init(List<BattleUnit> playerRoles)
		{
			_roles = playerRoles;
			if (UnAppearRoles.Count > 0)
			{
				_ctrl.OnClickCb = OnChangeBtnClick;
			}
			Hide();
		}

		public void Show(BattleUnit unit)
		{
			IsShow = true;
			CurrentUnit = unit;
			List<BattleUnit> units = new List<BattleUnit>(UnAppearRoles);
			_ctrl.Show(units);
			PlayTweens();
			Panel.alpha = 1f;
		}

		public void Hide()
		{
			IsShow = false;
			_ctrl.Hide();
			Panel.alpha = 0f;
		}

		private void Awake()
		{
			_cancelBtn.Event.AddNotExistListener(1, OnCancel);
			_cancelBtn.Event.AddNotExistListener(2, OnCancel);
		}

		private void OnDestroy()
		{
			_cancelBtn.Event.ClearListeners();
		}

		private void OnChangeBtnClick(BattleUnit unit)
		{
			if (unit != null && !unit.IsDeath)
			{
				if (CurrentUnit == unit)
				{
					OnCancelCb.SafeInvoke();
				}
				else
				{
					OnClickCb.SafeInvoke(unit);
				}
			}
		}

		private void OnCancel(UIClickEvent e)
		{
			OnCancelCb.SafeInvoke();
		}

		private void PlayTweens()
		{
			for (int i = 0; i < _tweens.Length; i++)
			{
				_tweens[i].ResetToBeginning();
				_tweens[i].Play(forward: true);
			}
		}
	}
}
