using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class RoleInfoAttributePreviewMenu : MonoBehaviour
	{
		private class PreviewData
		{
			public int ID;

			public int LevelMax;

			public int Rarity;

			public bool HasAvatar;
		}

		[SerializeField]
		private UIButton _btnOpen;

		[SerializeField]
		private UIButton _btnClose;

		[SerializeField]
		private UIButton _btnMaxLevelUp;

		[SerializeField]
		private UIButton _btnMaxLevelDown;

		[SerializeField]
		private UIButton _btnRarityUp;

		[SerializeField]
		private UIButton _btnRarityDown;

		[SerializeField]
		private UIButton _btnAvatarLevelUp;

		[SerializeField]
		private UIButton _btnAvatarLevelDown;

		[SerializeField]
		private GameObject _goAbilityMenu;

		[SerializeField]
		private UILabel _lbLevel;

		[SerializeField]
		private UILabel _lbRarity;

		[SerializeField]
		private UILabel _lbAvatarLevel;

		private int _curIndex;

		private int _avatarMaxLevel;

		private int _avatarMinLevel;

		private int _avatarCurLevel;

		private bool _lockBaseRole;

		private List<PreviewData> _previewDataList = new List<PreviewData>();

		private RoleData _baseRole;

		public bool IsPreviewing => _lockBaseRole;

		private void Awake()
		{
			_btnMaxLevelUp.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonMaxLevelUpOnClickAction;
			_btnMaxLevelDown.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonMaxLevelDownOnClickAction;
			_btnRarityUp.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonRarityUpOnClickAction;
			_btnRarityDown.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonRarityDownOnClickAction;
			_btnAvatarLevelUp.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonAvatarLevelUpOnClickAction;
			_btnAvatarLevelDown.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonAvatarLevelDownOnClickAction;
		}

		private void OnEnable()
		{
			ActivateMenu(active: false);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				ClosePreviewing();
			}
		}

		public void SetRole(RoleData role)
		{
			if (!_lockBaseRole)
			{
				_baseRole = role;
				ConstructPreviewData();
			}
		}

		public void OpenPreviewing()
		{
			if (_baseRole == null)
			{
				Log.Warn("Invalid role data");
				return;
			}
			_lockBaseRole = true;
			ActivateMenu(active: true);
			_curIndex = GetInitialPreviewDataIndex();
			_avatarCurLevel = _baseRole.GetAvatarLevel(_baseRole.AvatarId);
			UpdatePreviewInfo();
		}

		public void ClosePreviewing()
		{
			_lockBaseRole = false;
			ActivateMenu(active: false);
			ReplaceCurrentRoleInPanelCharInfo(_baseRole);
		}

		private void ButtonOpenOnClickAction(GameObject go)
		{
			OpenPreviewing();
		}

		private void ButtonCloseOnClickAction(GameObject go)
		{
			ClosePreviewing();
		}

		private void ButtonMaxLevelUpOnClickAction(GameObject go)
		{
			int num = -1;
			for (int i = _curIndex + 1; i < _previewDataList.Count; i++)
			{
				if (_previewDataList[i].LevelMax > _previewDataList[_curIndex].LevelMax)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				_curIndex = num;
				UpdatePreviewInfo();
			}
		}

		private void ButtonMaxLevelDownOnClickAction(GameObject go)
		{
			int num = -1;
			for (int num2 = _curIndex - 1; num2 >= 0; num2--)
			{
				if (_previewDataList[num2].LevelMax < _previewDataList[_curIndex].LevelMax)
				{
					num = num2;
					break;
				}
			}
			if (num != -1)
			{
				_curIndex = num;
				UpdatePreviewInfo();
			}
		}

		private void ButtonRarityUpOnClickAction(GameObject go)
		{
			int num = -1;
			for (int i = _curIndex + 1; i < _previewDataList.Count; i++)
			{
				if (_previewDataList[i].Rarity > _previewDataList[_curIndex].Rarity)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				_curIndex = num;
				UpdatePreviewInfo();
			}
		}

		private void ButtonRarityDownOnClickAction(GameObject go)
		{
			int num = -1;
			for (int num2 = _curIndex - 1; num2 >= 0; num2--)
			{
				if (_previewDataList[num2].Rarity < _previewDataList[_curIndex].Rarity)
				{
					num = num2;
					break;
				}
			}
			if (num != -1)
			{
				_curIndex = num;
				UpdatePreviewInfo();
			}
		}

		private void ButtonAvatarLevelUpOnClickAction(GameObject go)
		{
			if (_avatarCurLevel >= _avatarMaxLevel)
			{
				return;
			}
			_avatarCurLevel++;
			if (!_previewDataList[_curIndex].HasAvatar)
			{
				for (int i = _curIndex + 1; i < _previewDataList.Count; i++)
				{
					if (_previewDataList[i].HasAvatar)
					{
						_curIndex = i;
						break;
					}
				}
			}
			UpdatePreviewInfo();
		}

		private void ButtonAvatarLevelDownOnClickAction(GameObject go)
		{
			if (_avatarCurLevel > _avatarMinLevel)
			{
				_avatarCurLevel--;
				UpdatePreviewInfo();
			}
		}

		private void ActivateMenu(bool active)
		{
			_btnOpen.gameObject.SetGoActive(!active);
			_btnClose.gameObject.SetGoActive(active);
			_goAbilityMenu.SetGoActive(active);
		}

		private int GetInitialPreviewDataIndex()
		{
			for (int i = 0; i < _previewDataList.Count; i++)
			{
				if (_previewDataList[i].ID == _baseRole.id)
				{
					return i;
				}
			}
			return -1;
		}

		private void UpdatePreviewInfo()
		{
			if (!_previewDataList[_curIndex].HasAvatar)
			{
				_avatarCurLevel = 0;
			}
			if (_avatarCurLevel < 0)
			{
				_avatarCurLevel = 0;
			}
			_lbLevel.text = $"{_previewDataList[_curIndex].LevelMax}";
			_lbRarity.text = $"{_previewDataList[_curIndex].Rarity}";
			_lbAvatarLevel.text = $"+{_avatarCurLevel}";
			RoleData previewDummyRole = GetPreviewDummyRole(_curIndex, _avatarCurLevel);
			ReplaceCurrentRoleInPanelCharInfo(previewDummyRole);
		}

		private RoleData GetPreviewDummyRole(int previewIndex, int avatarLevel)
		{
			RoleData roleData = SingletonBase<PlayerRole>.Instance.CreateDummyRole(_previewDataList[previewIndex].ID, _previewDataList[previewIndex].LevelMax);
			roleData.Avatar = new Dictionary<int, int> { { _baseRole.AvatarId, avatarLevel } };
			roleData.quartz = new int[7];
			roleData.OnConstructRole();
			return roleData;
		}

		private void ConstructPreviewData()
		{
			_previewDataList.Clear();
			if (_baseRole == null)
			{
				return;
			}
			List<int> roleIdListByGroupId = RTDesignUtil.RoleForm.GetRoleIdListByGroupId(_baseRole.RoleGroup);
			for (int i = 0; i < roleIdListByGroupId.Count; i++)
			{
				R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleIdListByGroupId[i]);
				R_DesignLevelRow row2 = RTDesignUtil.LevelForm.GetRow(row.LevelGroup);
				if (row.AvatarId == _baseRole.AvatarId)
				{
					PreviewData previewData = new PreviewData();
					previewData.ID = row.Id;
					previewData.LevelMax = row2.LvMax;
					previewData.Rarity = row.Rarity;
					previewData.HasAvatar = row.SpecialNext != 0;
					PreviewData item = previewData;
					_previewDataList.Add(item);
				}
			}
			_avatarMinLevel = 0;
			_avatarMaxLevel = _baseRole.GetAvatarMaxLevel(_baseRole.AvatarId);
		}

		private void ReplaceCurrentRoleInPanelCharInfo(RoleData role)
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			if (panel != null)
			{
				panel.ReplaceCurrentRole(role);
			}
		}
	}
}
