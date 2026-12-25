using System.Collections.Generic;
using Game.Battle;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Gui.Component.Common.UIStatus;
using Game.Player.Battle;
using Game.Player.Status;
using UnityEngine;

namespace Game.Gui.Component.Battle.UIStatus
{
	public class UIBattleStatusIconCtrl : MonoBehaviour
	{
		private UIStatusIconCtrl _iconCtrl;

		private UIStatusIconCtrl IconCtrl
		{
			get
			{
				if (!_iconCtrl)
				{
					_iconCtrl = GetComponent<UIStatusIconCtrl>();
				}
				return _iconCtrl;
			}
		}

		public Camera MainCamera
		{
			get
			{
				return IconCtrl.MainCamera;
			}
			set
			{
				IconCtrl.MainCamera = value;
			}
		}

		public bool HasBar(BattleUnit unit)
		{
			return IconCtrl.HasBar(unit.Doll.TopHP.gameObject);
		}

		public void Reset()
		{
			IconCtrl.Clear();
			Hide();
		}

		public void CreateBar(BattleUnit unit)
		{
			IconCtrl.CreateBar(unit.Doll.TopHP.gameObject);
		}

		public void RemoveBar(BattleUnit unit)
		{
			IconCtrl.RemoveBar(unit.Doll.TopHP.gameObject);
		}

		public void ShowBar(BattleUnit unit)
		{
			IconCtrl.ShowBar(unit.Doll.TopHP.gameObject);
		}

		public void HideBar(BattleUnit unit)
		{
			IconCtrl.HideBar(unit.Doll.TopHP.gameObject);
		}

		public void HandleStatus(BattleUnit unit, StatusData statusData)
		{
			if (statusData.Add)
			{
				AddStatus(unit, statusData.status);
				return;
			}
			if (statusData.Remove)
			{
				RemoveStatus(unit, statusData.status);
				return;
			}
			RemoveStatus(unit, statusData.status);
			AddStatus(unit, statusData.status);
		}

		public void UpdateBarVisiable(BattleUnit unit)
		{
			if (unit.GameTeam == EnTeam.Enemy)
			{
				if (unit.IsInvisible)
				{
					HideBar(unit);
				}
				else
				{
					ShowBar(unit);
				}
			}
		}

		public void AddStatus(BattleUnit unit, Status status)
		{
			IconCtrl.AddStatus(unit.Doll.TopHP.gameObject, status);
		}

		public void RemoveStatus(BattleUnit unit, Status status)
		{
			IconCtrl.RemoveStatus(unit.Doll.TopHP.gameObject, status);
		}

		public void ClearStatus(BattleUnit unit)
		{
			if ((bool)unit.Doll && (bool)unit.Doll.TopHP)
			{
				IconCtrl.ClearStatus(unit.Doll.TopHP.gameObject);
			}
		}

		public void UpdateStatus(BattleUnit unit)
		{
			ClearStatus(unit);
			List<Status> statuses = SingletonBase<PlayerStatus>.Instance.GetStatuses(unit.Property.UId, StatusContextFlag.ShowOnBattle);
			for (int i = 0; i < statuses.Count; i++)
			{
				AddStatus(unit, statuses[i]);
			}
			UpdateBarVisiable(unit);
		}

		public void Show()
		{
			IconCtrl.Show();
		}

		public void Hide()
		{
			IconCtrl.Hide();
		}
	}
}
