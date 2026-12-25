using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui;
using Game.Design;
using Game.Player.Gacha;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UISupportBookIntroDetail : UIPageViewBase<RoleData>
	{
		[SerializeField]
		private UISupportBookIntro _uiSupportBookIntro;

		[SerializeField]
		private UIButton _closeBtn;

		[SerializeField]
		private List<UILabel> _reserveRolesTitle;

		[SerializeField]
		private List<UILabel> _reserveRoles;

		[SerializeField]
		private UIGrid _reserveUpper;

		[SerializeField]
		private GameObject _reserveRoleNumObj;

		[SerializeField]
		private UILabel _reserveRoleNum;

		[SerializeField]
		private GameObject _reserveLimitedNumObj;

		[SerializeField]
		private UILabel _reserveLimitedNum;

		private int _lastOneId;

		private void Start()
		{
			if (_uiSupportBookIntro != null)
			{
				EventDelegate.Add(_closeBtn.onClick, _uiSupportBookIntro.CloseUIDetail);
			}
		}

		private void OnEnable()
		{
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Right, base.ClickPreviousPage);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Left, base.ClickNextPage);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
			}
		}

		private static int SortRoleComparer(SortRole x, SortRole y)
		{
			int num = y.rarity.CompareTo(x.rarity);
			if (num != 0)
			{
				return num;
			}
			return x.idx.CompareTo(y.idx);
		}

		public void SetData(List<int> roleID)
		{
			List<SortRole> list = new List<SortRole>();
			for (int i = 0; i < roleID.Count; i++)
			{
				SortRole item = new SortRole(i, roleID[i], RTDesignUtil.RoleForm.GetRow(roleID[i]).Rarity);
				list.Add(item);
			}
			list.Sort(SortRoleComparer);
			List<RoleData> list2 = new List<RoleData>();
			if (_lastOneId > 0)
			{
				list.Insert(0, new SortRole(roleID.Count, _lastOneId, RTDesignUtil.RoleForm.GetRow(_lastOneId).Rarity));
			}
			for (int j = 0; j < list.Count; j++)
			{
				R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(list[j].id);
				R_DesignLevelRow row2 = RTDesignUtil.LevelForm.GetRow(row.LevelGroup);
				list2.Add(SingletonBase<PlayerRole>.Instance.CreateDummyRole(list[j].id, row2.LvMin));
			}
			base.Paging = 1;
			SetDatas(list2);
		}

		public void SetReserveRoleNumber(int boxId)
		{
			for (int i = 0; i < _reserveRolesTitle.Count; i++)
			{
				_reserveRolesTitle[i].text = CommonUtil.GetText(200002716);
			}
			for (int j = 0; j < _reserveRoles.Count; j++)
			{
				_reserveRoles[j].text = "[FF9F1C]" + SingletonBase<PlayerGacha>.Instance.GetBoxRarityProbability(boxId, j + 1).ToString("0.00%") + "[-]";
			}
			HideReserveRoleText(boxId, 6);
			ShowReserveRoleNumber(boxId);
			ShowReserveLimitedRoleNumber(boxId);
		}

		private void ShowReserveRoleNumber(int boxId)
		{
			bool flag = RTDesignUtil.GachaBoxForm.GetRow(boxId).BoxType == 0;
			_reserveRoleNumObj.SetGoActive(flag);
			if (flag)
			{
				int boxTotalRoleNumberWithoutLocked = SingletonBase<PlayerGacha>.Instance.GetBoxTotalRoleNumberWithoutLocked(boxId);
				int boxReserveRoleNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveRoleNumber(boxId);
				_reserveRoleNum.text = $"{boxReserveRoleNumber}/{boxTotalRoleNumberWithoutLocked}";
			}
		}

		private void ShowReserveLimitedRoleNumber(int boxId)
		{
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			bool flag = SingletonBase<PlayerGacha>.Instance.IsLimitedBox(boxId);
			_reserveLimitedNumObj.SetGoActive(flag);
			if (flag)
			{
				int boxReserveLimitNumber = SingletonBase<PlayerGacha>.Instance.GetBoxReserveLimitNumber(boxId);
				int limitNumber = SingletonBase<PlayerGacha>.Instance.GetLimitNumber(boxId);
				_reserveLimitedNum.text = $"{boxReserveLimitNumber}/{limitNumber}";
			}
		}

		private void HideReserveRoleText(int boxId, int rarity)
		{
			if (_reserveRoles.Count >= rarity)
			{
				if (SingletonBase<PlayerGacha>.Instance.GetBoxRarityProbability(boxId, rarity) == 0f)
				{
					_reserveRoles[rarity - 1].transform.parent.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					_reserveRoles[rarity - 1].transform.parent.gameObject.SetGoActive(bActive: true);
				}
			}
			_reserveUpper.Reposition();
		}

		public void SetLastOneData(int boxId)
		{
			if (RTDesignUtil.GachaBoxForm.GetRow(boxId).LastOne > 0)
			{
				_lastOneId = RTDesignUtil.GachaBoxForm.GetRow(boxId).LastOne;
			}
			else
			{
				_lastOneId = 0;
			}
		}
	}
}
