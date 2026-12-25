using System;
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Utility;
using UnityEngine;

namespace Game.Gui.Component.Battle.Sbreak
{
	public class UISBreak : MonoBehaviour
	{
		[SerializeField]
		private UISbreakBtnCtrl _btn;

		[SerializeField]
		private UIWidget _menu;

		[SerializeField]
		private List<UISBreakChar> _chars;

		private UIWidget _widget;

		private Dictionary<BattleUnit, UISBreakChar> _pool = new Dictionary<BattleUnit, UISBreakChar>();

		private int _visible = 1;

		private bool _canSBreak;

		public Action OnSbreakingCB { get; set; }

		public Action OnSbreakCancelCB { get; set; }

		public Action<BattleUnit> OnClickCharCB { get; set; }

		public bool IsOrder
		{
			get
			{
				return _btn.IsOrder;
			}
			set
			{
				_btn.IsOrder = value;
			}
		}

		public bool NonSbreakTarget { get; set; }

		private bool IsSelect => _menu.gameObject.activeSelf;

		public void ShowSBreak()
		{
			for (int i = 0; i < _chars.Count; i++)
			{
				_chars[i].Show();
			}
			GlobalFunc.SetGOActive(_menu, bActive: true);
		}

		public void Cancel()
		{
			_btn.Cancel();
		}

		public void HideSBreak()
		{
			GlobalFunc.SetGOActive(_menu, bActive: false);
		}

		public void Show()
		{
			_visible = 1;
			_widget.alpha = 1f;
		}

		public void Hide()
		{
			_visible = 0;
			_widget.alpha = 0f;
		}

		public void ClearCallBack()
		{
			OnSbreakCancelCB = null;
			OnClickCharCB = null;
		}

		public void Reset()
		{
			foreach (UISBreakChar value in _pool.Values)
			{
				value.Reset();
			}
			_pool.Clear();
			Hide();
			ClearCallBack();
			Awake();
		}

		public void AddUnit(BattleUnit unit)
		{
			if (!_pool.ContainsKey(unit))
			{
				UISBreakChar uISBreakChar = _chars[_pool.Count];
				uISBreakChar.SetUnit(unit);
				uISBreakChar.gameObject.SetGoActive(bActive: true);
				uISBreakChar.OnClickCB = OnCharClick;
				_pool.Add(unit, uISBreakChar);
			}
		}

		public void ChangeRole(BattleUnit unit, BattleUnit target)
		{
			UISBreakChar uISBreakChar = _pool[unit];
			uISBreakChar.SetUnit(target);
			_pool.Remove(unit);
			_pool.Add(target, uISBreakChar);
		}

		private void Awake()
		{
			_widget = GetComponent<UIWidget>();
			for (int i = 0; i < _chars.Count; i++)
			{
				_chars[i].gameObject.SetGoActive(bActive: false);
			}
			_btn.OnClickCB = OnSBeakClick;
			HideSBreak();
		}

		private void Start()
		{
			InvokeRepeating("CheckSBreak", 0f, 0.7f);
		}

		private void CheckSBreak()
		{
			int num = 1;
			for (int i = 0; i < _chars.Count; i++)
			{
				if (_chars[i].IsSBreak)
				{
					num = 0;
				}
			}
			_widget.alpha = _visible * num;
			_canSBreak = false;
			for (int j = 0; j < _chars.Count; j++)
			{
				_chars[j].UpdateEnable(NonSbreakTarget);
				if (_chars[j].IsEnabled)
				{
					_canSBreak = true;
				}
			}
			if (_btn.IsEnabled != _canSBreak)
			{
				_btn.IsEnabled = _canSBreak;
			}
			if (IsOrder && !_canSBreak)
			{
				IsOrder = false;
			}
		}

		private void OnSBeakClick()
		{
			if (IsOrder && OnSbreakingCB != null)
			{
				OnSbreakingCB();
			}
			if (IsSelect && !IsOrder)
			{
				if (OnSbreakCancelCB != null)
				{
					OnSbreakCancelCB();
				}
				HideSBreak();
			}
		}

		private void OnCharClick(UISBreakChar uiChar)
		{
			_btn.IsOrder = false;
			if (OnClickCharCB != null)
			{
				OnClickCharCB(uiChar.Unit);
			}
			HideSBreak();
		}
	}
}
