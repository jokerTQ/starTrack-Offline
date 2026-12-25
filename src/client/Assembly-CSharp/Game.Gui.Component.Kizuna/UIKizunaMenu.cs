using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Role;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Kizuna
{
	public class UIKizunaMenu : MonoBehaviour
	{
		[SerializeField]
		private UIRoleIconList _kizunaIconList;

		[SerializeField]
		private UILabel _additionLabel;

		[SerializeField]
		private UILabel _modifyAdditionLabel;

		[SerializeField]
		private Color _modifyPositiveColor;

		[SerializeField]
		private Color _modifyNegativeColor;

		[SerializeField]
		private List<UIKizunaSkill> _kizunaSkills;

		private UIRoleIconMouseHandler _mouseHandler;

		private UIRoleIconMouseHandler MouseHandler
		{
			get
			{
				if (!_mouseHandler)
				{
					_mouseHandler = GetComponent<UIRoleIconMouseHandler>();
				}
				return _mouseHandler;
			}
		}

		public EventDispatcher<UIRoleIconEvent> Event => MouseHandler.Event;

		public void SetRole(RoleData role, RoleData originalRole = null)
		{
			List<RoleData> kizunaMembers = SingletonBase<PlayerRole>.Instance.GetKizunaMembers(role);
			UIRoleData uIRoleData = null;
			for (int i = 0; i < _kizunaIconList.Count; i++)
			{
				uIRoleData = ((i >= kizunaMembers.Count) ? new UIRoleData(null) : new UIRoleData(kizunaMembers[i]));
				if (uIRoleData.Role == null)
				{
					uIRoleData.Type = (_kizunaIconList.ShowIconBG ? UIRoleType.BackGround : UIRoleType.None);
				}
				if (i >= role.KizunUnlockCount)
				{
					uIRoleData.Type |= UIRoleType.UnLock;
					uIRoleData.UnLockText = GetUnLockText(i);
				}
				_kizunaIconList.Icons[i].SetData(uIRoleData);
			}
			List<KizunaInfo> kizunaInfoList = RTDesignUtil.KizunaGroupForm.GetKizunaInfoList(role.RoleGroup);
			for (int j = 0; j < _kizunaSkills.Count; j++)
			{
				if (j < kizunaInfoList.Count)
				{
					KizunaInfo info = kizunaInfoList[j];
					_kizunaSkills[j].SetRole(role, info);
				}
				else
				{
					_kizunaSkills[j].Hide();
				}
			}
			SetAddition(role?.kizunaAdditionPercent ?? 0.0);
			if (role != null && originalRole != null)
			{
				SetModifyAddition(role.kizunaAdditionPercent, originalRole.kizunaAdditionPercent);
			}
			else if ((bool)_modifyAdditionLabel)
			{
				_modifyAdditionLabel.text = string.Empty;
			}
		}

		public void RefreshAllIcons()
		{
			for (int i = 0; i < _kizunaIconList.Count; i++)
			{
				_kizunaIconList.Icons[i].Refresh();
			}
		}

		private void SetAddition(object value)
		{
			if ((bool)_additionLabel)
			{
				_additionLabel.text = string.Format(CommonUtil.GetText(168), value);
			}
		}

		private void SetModifyAddition(double now, double before)
		{
			if ((bool)_modifyAdditionLabel)
			{
				double num = now - before;
				string arg = ((!(num >= 0.0)) ? string.Empty : "+");
				_modifyAdditionLabel.text = $"({arg}{num:0.##}%)";
				if (num > 0.0)
				{
					_modifyAdditionLabel.color = _modifyPositiveColor;
				}
				else if (num < 0.0)
				{
					_modifyAdditionLabel.color = _modifyNegativeColor;
				}
				else
				{
					_modifyAdditionLabel.color = Color.white;
				}
			}
		}

		private string GetUnLockText(int count)
		{
			return string.Format(RTDesignUtil.TextForm.GetText(164), RTDesignUtil.KizunaUnlockForm.GetRarityByCount(count));
		}
	}
}
