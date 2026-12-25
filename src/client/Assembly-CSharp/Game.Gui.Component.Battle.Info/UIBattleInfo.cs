using System;
using Game.Battle.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Info
{
	public class UIBattleInfo : MonoBehaviour
	{
		private class InfoArray
		{
			private UIBattleRoleInfo[] _uiInfos;

			public UIBattleRoleInfo this[int i] => _uiInfos[i];

			public UIBattleRoleInfo this[BattleUnit item]
			{
				get
				{
					for (int i = 0; i < _uiInfos.Length; i++)
					{
						if (item == _uiInfos[i].Unit)
						{
							return _uiInfos[i];
						}
					}
					return null;
				}
			}

			public int Length => _uiInfos.Length;

			public InfoArray(UIBattleRoleInfo[] infos)
			{
				_uiInfos = infos;
			}

			public bool Contains(BattleUnit item)
			{
				for (int i = 0; i < _uiInfos.Length; i++)
				{
					if (item == _uiInfos[i].Unit)
					{
						return true;
					}
				}
				return false;
			}
		}

		private InfoArray _infoArray;

		private int _count;

		private UIWidget _widget;

		public Action OnFinish { get; set; }

		private InfoArray Infos
		{
			get
			{
				if (_infoArray == null)
				{
					_infoArray = new InfoArray(GetComponentsInChildren<UIBattleRoleInfo>());
					for (int i = 0; i < _infoArray.Length; i++)
					{
						_infoArray[i].Visible = false;
					}
				}
				return _infoArray;
			}
		}

		private bool IsFull => (_count >= Infos.Length) ? true : false;

		private bool IsCallBack { get; set; }

		public void Reset()
		{
			for (int num = _count; num >= 0; num--)
			{
				Infos[num].Reset();
			}
			_count = 0;
		}

		public void AddRole(BattleUnit unit)
		{
			if (unit != null && !Infos.Contains(unit) && !IsFull)
			{
				Infos[_count].Set(unit, OnBarCallBack);
				_count++;
			}
		}

		public void ChangeRole(BattleUnit unit, BattleUnit target)
		{
			if (unit != null && target != null && Infos.Contains(unit) && !Infos.Contains(target))
			{
				Infos[unit].Set(target, OnBarCallBack);
			}
		}

		public void Refresh()
		{
			IsCallBack = false;
			for (int i = 0; i < _count; i++)
			{
				Infos[i].UpDateAll();
			}
		}

		public void Hide()
		{
			_widget.alpha = 0f;
		}

		public void Show()
		{
			_widget.alpha = 1f;
		}

		public void Focus(BattleUnit unit)
		{
			for (int i = 0; i < _count; i++)
			{
				if (Infos[i].Unit == unit)
				{
					Infos[i].Focus(value: true);
				}
				else
				{
					Infos[i].Focus(value: false);
				}
			}
		}

		private void Start()
		{
			_widget = GetComponent<UIWidget>();
		}

		private void OnBarCallBack()
		{
			if (!IsCallBack)
			{
				if (OnFinish != null)
				{
					OnFinish();
				}
				IsCallBack = true;
			}
		}
	}
}
