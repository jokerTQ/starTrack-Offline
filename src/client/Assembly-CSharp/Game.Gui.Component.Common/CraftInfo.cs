using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Role;
using Game.Player.StarPlate;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class CraftInfo : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spIcon;

		[SerializeField]
		private UILabel _lbName;

		[SerializeField]
		private UILabel _lbLevel;

		[SerializeField]
		private UILabel _lbMainDesc;

		[SerializeField]
		private UILabel _lbLevelDescTemp;

		[SerializeField]
		private List<UISprite> _spStars;

		[SerializeField]
		private UIToggle _toggle;

		[SerializeField]
		private GameObject _upgradeEffect;

		[SerializeField]
		private UITable _uiTable;

		[SerializeField]
		private UISprite _spBarBackground;

		[SerializeField]
		private UISprite _spWeaponIcon;

		[SerializeField]
		private UILabel _lbWeaponName;

		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private Transform _xAnchor;

		private readonly Color _SKILL_LV_LEARNED = new Color(1f, 0.7490196f, 0.12156863f);

		private readonly Color _SKILL_LV_NOT_LEARNED_YET = Color.gray;

		private readonly Color _SKILL_BAR_LEARNED = Color.white;

		private readonly Color _SKILL_BAR_NOT_LEARNED_YET = Color.gray;

		private List<UILabel> _descLabelList = new List<UILabel>();

		private void Awake()
		{
			UIEventListener.Get(_btn.gameObject).onClick = RepositionTable;
		}

		private void OnDestroy()
		{
			if (GameRuntime.IsShuttingDown || _descLabelList == null)
			{
				return;
			}
			for (int i = 0; i < _descLabelList.Count; i++)
			{
				if ((bool)_descLabelList[i])
				{
					_descLabelList[i].gameObject.SetGoActive(bActive: false);
					Object.Destroy(_descLabelList[i].gameObject);
				}
			}
		}

		public void ToggleReset()
		{
			_toggle.gameObject.SetGoActive(bActive: true);
			_toggle.Set(state: false);
			_toggle.gameObject.SetGoActive(bActive: false);
		}

		public void SetSkill(R_DesignSkillRow skillRow, bool learned, R_DesignCraftLearningRow learningRow, RoleData roleData)
		{
			_toggle.gameObject.SetGoActive(bActive: true);
			_lbName.text = skillRow.Name;
			_lbMainDesc.text = $"{skillRow.Note1Str}\n{skillRow.Note2Str}";
			_lbLevel.text = $"{skillRow.SkillLV}/{RTDesignUtil.SkillForm.SkillGroupList[skillRow.SkillGroup].Count}";
			_lbLevel.gameObject.SetGoActive(learned);
			_spIcon.spriteName = skillRow.Icon;
			_spBarBackground.color = ((!learned) ? _SKILL_BAR_NOT_LEARNED_YET : _SKILL_BAR_LEARNED);
			_btn.defaultColor = ((!learned) ? _SKILL_BAR_NOT_LEARNED_YET : _SKILL_BAR_LEARNED);
			int rarity = ((!learned && learningRow.Condition[0] == CraftLearningCond.Rarity) ? learningRow.Param[0, 0] : 0);
			OpenStarsByRarity(rarity);
			int groupID = ((!learned && learningRow.Condition[0] == CraftLearningCond.Equipment) ? learningRow.Param[0, 0] : 0);
			List<int> equipmentItemListByGroupID = RTDesignUtil.ItemForm.GetEquipmentItemListByGroupID(groupID);
			equipmentItemListByGroupID.Sort();
			int iRowId = ((equipmentItemListByGroupID.Count > 0) ? equipmentItemListByGroupID[0] : 0);
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(iRowId);
			if (row.IsAvailable())
			{
				AtlasUtil.LoadAtlas(row.Icon, _spWeaponIcon);
				_lbWeaponName.text = string.Empty;
			}
			else
			{
				_spWeaponIcon.spriteName = string.Empty;
				_lbWeaponName.text = string.Empty;
			}
			int skillGroup = skillRow.SkillGroup;
			int skillLV = skillRow.SkillLV;
			List<R_DesignSkillRow> list = RTDesignUtil.SkillForm.SkillGroupList[skillGroup];
			if (_descLabelList != null)
			{
				for (int i = 0; i < _descLabelList.Count; i++)
				{
					_descLabelList[i].gameObject.SetGoActive(bActive: false);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (j != 0)
				{
					SetdescLabelUI(j, list, skillLV, null);
				}
			}
			StarPlateData starPlateData = SingletonBase<PlayerStarPlate>.Instance.SafeGetStarPlateData(roleData);
			List<LevelSkillData> maxLvLevelSkillDataList = starPlateData.GetMaxLvLevelSkillDataList(roleData);
			_lbName.color = Color.white;
			int num = 0;
			for (int k = 0; k < maxLvLevelSkillDataList.Count; k++)
			{
				LevelSkillData levelSkillData = maxLvLevelSkillDataList[k];
				if (levelSkillData.skillGroup == skillGroup)
				{
					int order = list.Count + num;
					num++;
					SetdescLabelUI(order, list, 0, levelSkillData);
					_lbName.color = Color.green;
				}
			}
			_xAnchor.SetAsLastSibling();
			RepositionTable(null);
		}

		private void RepositionTable(GameObject go)
		{
			_uiTable.repositionNow = true;
			_spBarBackground.ResetAndUpdateAnchors();
		}

		private void SetdescLabelUI(int order, List<R_DesignSkillRow> skillRows, int skillLv, LevelSkillData levelSkillData)
		{
			if (_descLabelList.Count == order - 1)
			{
				GameObject gameObject = _upgradeEffect.AddChild(_lbLevelDescTemp.gameObject);
				gameObject.name = string.Format("Label{0}", order.ToString("00"));
				UILabel component = gameObject.GetComponent<UILabel>();
				_descLabelList.Add(component);
			}
			if (order - 1 >= _descLabelList.Count)
			{
				Log.Error("order = {0}, list Count = {1}, skill name = {2}, skillGroup = {3}, level = {4}, skillRows.Count = {5}", order, _descLabelList.Count, levelSkillData.GetSkillName(), levelSkillData.skillGroup, levelSkillData.level, skillRows.Count);
				return;
			}
			UILabel uILabel = _descLabelList[order - 1];
			uILabel.gameObject.SetActive(value: true);
			if (levelSkillData != null)
			{
				uILabel.text = levelSkillData.GetSkillNote();
				uILabel.color = Color.green;
			}
			else if (skillRows != null)
			{
				uILabel.text = skillRows[order].Note3Str;
				uILabel.color = ((skillRows[order].SkillLV > skillLv) ? _SKILL_LV_NOT_LEARNED_YET : _SKILL_LV_LEARNED);
			}
		}

		private void CloseAllStars()
		{
			for (int i = 0; i < _spStars.Count; i++)
			{
				_spStars[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void OpenStarsByRarity(int rarity)
		{
			CloseAllStars();
			for (int i = 0; i < rarity; i++)
			{
				_spStars[i].gameObject.SetGoActive(bActive: true);
			}
		}
	}
}
